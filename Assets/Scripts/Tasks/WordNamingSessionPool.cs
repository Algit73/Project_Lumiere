using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using OpenAI;
using OpenAI.Chat;
using UnityEngine;

/// <summary>
/// One Word Naming round prepared ahead of time: the word and its answer choices, the character's story
/// (already written by the AI) and the speech for every line it can say, ready to play with no wait.
/// </summary>
public class WordNamingPreparedRound
{
    public WordNamingGame.Mode Mode;
    public string              TargetKey;
    public List<string>        OptionKeys = new List<string>();
    public CharacterProfile    Profile;
    public string              Engine;
    /// <summary>Speech speed the audio was generated at; a round is only used while the slider still matches.</summary>
    public float               Speed;
    public List<Message>       Conversation;
    public List<string>        Lines;
    public List<string>        Keywords;
    public bool                Ready;
    public string              FolderPath;

    /// <summary>Speech by line text: the story lines, the success line and each answer name.</summary>
    public readonly Dictionary<string, AudioClip> Clips = new Dictionary<string, AudioClip>();
    /// <summary>Audio file of each clip while this run's generation is in flight (used to save it).</summary>
    public readonly Dictionary<string, string> ClipPaths = new Dictionary<string, string>();

    // Filled in by WordNamingSessionPool.TryTake: the live scene objects for the saved keys.
    public WordNamingItem       Target;
    public List<WordNamingItem> Options;
}

/// <summary>
/// Prepares Word Naming rounds in the background, like <see cref="FindObjectSessionPool"/> does for Find Object.
/// <list type="bullet">
/// <item>Before the game starts: keeps <see cref="TargetPoolSize"/> first rounds ready (story + speech), saved to
/// disk so the next app start has them straight away.</item>
/// <item>During the game: <see cref="RequestAhead"/> prepares the next round for the same character while the
/// current one is being played.</item>
/// </list>
/// A saved round refers to its word and choices by scene object name, so it is only used when those objects are
/// in the current scene.
/// </summary>
public static class WordNamingSessionPool
{
    public const int TargetPoolSize = 2;

    private const int MaxRounds = 8;
    private const int MaxConsecutiveFailures = 3;
    private const int RetryDelayMs = 2000;
    private const int CurrentSchemaVersion = 3; // 3: speech speed saved

    private static readonly string Root = Path.Combine(Application.persistentDataPath, "WordNamingSessionPool");

    private static CharacterProfileSO _registry;
    private static List<WordNamingItem> _items = new List<WordNamingItem>();
    private static List<string> _sceneCharacterIds = new List<string>();
    private static readonly List<WordNamingPreparedRound> _rounds = new List<WordNamingPreparedRound>();
    private static bool _diskScanned;
    private static int _failures;

    // ── Public API ────────────────────────────────────────────────────────────

    /// <summary>
    /// Call at scene start. <paramref name="items"/> are the scene's nameable objects; with fewer than two,
    /// only rounds saved earlier are used and nothing new is generated.
    /// </summary>
    public static void Initialize(CharacterProfileSO registry, List<WordNamingItem> items)
    {
        _registry = registry;
        if (items != null && items.Count >= 2) _items = items;
        _failures = 0;
        _sceneCharacterIds = WordNamingTask.EligibleAgents()
            .Select(a => a.characterID).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();

        if (!_diskScanned)
        {
            _diskScanned = true;
            _ = LoadFromDiskThenTopUpAsync();
        }
        else TopUp();
    }

    /// <summary>Characters that have a ready round of this kind, so the game can start with one of them.</summary>
    public static HashSet<string> ReadyProfiles(WordNamingGame.Mode mode)
    {
        string engine = TTSManager.Manager != null ? TTSManager.Manager.EngineName : null;
        return new HashSet<string>(
            _rounds.Where(r => r.Ready && r.Mode == mode && r.Engine == engine && MatchesSpeed(r) && r.Profile != null)
                   .Select(r => r.Profile.characterID), StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Takes a ready round for this character and kind, if its word and choices exist in <paramref name="live"/>.
    /// Starts preparing a replacement. Returns null when there is none, so the caller can generate live.
    /// </summary>
    public static WordNamingPreparedRound TryTake(string profileId, WordNamingGame.Mode mode,
                                                  List<WordNamingItem> live, string excludeKey)
    {
        if (string.IsNullOrEmpty(profileId) || TTSManager.Manager == null) return null;
        string engine = TTSManager.Manager.EngineName;

        foreach (WordNamingPreparedRound r in _rounds.ToList())
        {
            if (!r.Ready || r.Mode != mode || r.Engine != engine || !MatchesSpeed(r) || r.TargetKey == excludeKey) continue;
            if (!string.Equals(r.Profile?.characterID, profileId, StringComparison.OrdinalIgnoreCase)) continue;

            WordNamingItem target = live.Find(i => i.Key == r.TargetKey);
            var options = r.OptionKeys.Select(k => live.Find(i => i.Key == k)).ToList();
            if (target == null || options.Any(o => o == null)) continue;

            r.Target  = target;
            r.Options = options;
            _rounds.Remove(r);
            FindObjectSessionPool.TryDeleteFolder(r.FolderPath);
            TopUp();
            return r;
        }
        return null;
    }

    /// <summary>
    /// Starts preparing a round of this kind for this character (unless one is already prepared or on its way),
    /// avoiding the word that is being played now.
    /// </summary>
    public static void RequestAhead(CharacterProfile profile, WordNamingGame.Mode mode,
                                    List<WordNamingItem> items, string excludeKey)
    {
        if (profile == null || items == null || items.Count < 2) return;
        _items = items;

        bool exists = _rounds.Any(r => r.Mode == mode && r.TargetKey != excludeKey &&
                                       string.Equals(r.Profile?.characterID, profile.characterID, StringComparison.OrdinalIgnoreCase));
        if (!exists) Begin(profile, mode, excludeKey);
    }

    // ── Generation ────────────────────────────────────────────────────────────

    private static bool MatchesSpeed(WordNamingPreparedRound r)
        => TTSManager.Manager != null && Mathf.Approximately(r.Speed, TTSManager.Manager.SpeechSpeed);

    private static void TopUp()
    {
        if (_items.Count < 2 || TTSManager.Manager == null) return;
        int have = _rounds.Count(r => r.Mode == WordNamingGame.Mode.ChoiceAudio);
        for (int i = have; i < TargetPoolSize; i++)
        {
            CharacterProfile profile = PickProfile();
            if (profile == null) return;
            Begin(profile, WordNamingGame.Mode.ChoiceAudio, null);
        }
    }

    private static CharacterProfile PickProfile()
    {
        if (_registry == null || _registry.characters == null || _registry.characters.Count == 0) return null;
        var candidates = _sceneCharacterIds.Count == 0
            ? _registry.characters
            : _registry.characters.Where(c => _sceneCharacterIds.Contains(c.characterID)).ToList();
        if (candidates.Count == 0) candidates = _registry.characters;
        return candidates[UnityEngine.Random.Range(0, candidates.Count)];
    }

    private static void Begin(CharacterProfile profile, WordNamingGame.Mode mode, string excludeKey)
    {
        var round = new WordNamingPreparedRound
        {
            Mode       = mode,
            Profile    = profile,
            FolderPath = Path.Combine(Root, Guid.NewGuid().ToString("N"))
        };
        _rounds.Add(round);
        while (_rounds.Count > MaxRounds)
        {
            WordNamingPreparedRound oldest = _rounds.FirstOrDefault(r => r.Ready && r != round);
            if (oldest == null) break;
            _rounds.Remove(oldest);
            FindObjectSessionPool.TryDeleteFolder(oldest.FolderPath);
        }
        _ = GenerateAsync(round, new List<WordNamingItem>(_items), excludeKey);
    }

    private static async Task GenerateAsync(WordNamingPreparedRound round, List<WordNamingItem> items, string excludeKey)
    {
        try
        {
            if (TTSManager.Manager == null) throw new InvalidOperationException("No TTSManager.");
            round.Engine = TTSManager.Manager.EngineName;
            round.Speed  = TTSManager.Manager.SpeechSpeed;

            var candidates = items.Where(p => p.Key != excludeKey).ToList();
            if (round.Mode == WordNamingGame.Mode.Letters)
            {
                var spellable = candidates.Where(WordNamingGame.CanSpell).ToList();
                if (spellable.Count > 0) candidates = spellable;
                else round.Mode = WordNamingGame.Mode.ChoiceAudio;
            }
            WordNamingItem target = candidates[UnityEngine.Random.Range(0, candidates.Count)];

            List<WordNamingItem> options = WordNamingGame.PickDistractors(target, items, 3);
            var distractors = new List<WordNamingItem>(options);
            options.Add(target);
            options = options.OrderBy(_ => UnityEngine.Random.value).ToList();

            round.TargetKey  = target.Key;
            round.OptionKeys = options.Select(o => o.Key).ToList();
            round.Conversation = WordNamingGame.BuildInitialMessages(target, distractors, round.Profile, round.Mode);

            WordNamingGame.Reply reply = await WordNamingGame.SendAsync(round.Conversation,
                                                                       WordNamingGame.FallbackLines(target, round.Mode));
            if (reply.FromFallback) throw new Exception("The story request failed.");
            round.Lines    = reply.Lines;
            round.Keywords = reply.Keywords;

            // Everything this round can say: its lines, the success line, then the answer names.
            OpenAI.Voice voice = CharacterVoiceMap.GetVoice(round.Profile);
            var texts = new List<string>(round.Lines) { WordNamingGame.SuccessLine(target) };
            texts.AddRange(options.Select(o => o.Name));
            foreach (string text in texts.Distinct())
            {
                (AudioClip clip, string path) = await TTSManager.Manager.PreSynthesizeAsync(text, voice);
                if (clip == null) throw new Exception("Speech could not be prepared.");
                round.Clips[text] = clip;
                if (!string.IsNullOrEmpty(path)) round.ClipPaths[text] = path;
            }

            if (!MatchesSpeed(round)) throw new Exception("The speech speed changed while this round was being prepared.");

            round.Ready = true;
            _failures = 0;
            Debug.Log($"[WordNamingSessionPool] Round ready: '{target.Name}' ({round.Mode}) for {round.Profile?.displayName}");
            await PersistAsync(round);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[WordNamingSessionPool] Round preparation failed: {e.Message}");
            _rounds.Remove(round);

            if (++_failures < MaxConsecutiveFailures)
            {
                await Task.Delay(RetryDelayMs * _failures);
                TopUp();
            }
        }
    }

    // ── Persistence ───────────────────────────────────────────────────────────

    [Serializable] private class PersistedMessage { public string role; public string content; }
    [Serializable] private class PersistedAudio   { public string text; public string file; }

    [Serializable]
    private class PersistedRound
    {
        public int schemaVersion;
        public string engine;
        public float speed;
        public int mode;
        public string characterId;
        public string targetKey;
        public List<string> optionKeys;
        public List<PersistedMessage> conversation;
        public List<string> lines;
        public List<string> keywords;
        public List<PersistedAudio> audio;
    }

    private static async Task PersistAsync(WordNamingPreparedRound round)
    {
        try
        {
            Directory.CreateDirectory(round.FolderPath);
            var meta = new PersistedRound
            {
                schemaVersion = CurrentSchemaVersion,
                engine        = round.Engine,
                speed         = round.Speed,
                mode          = (int)round.Mode,
                characterId   = round.Profile?.characterID ?? "",
                targetKey     = round.TargetKey,
                optionKeys    = round.OptionKeys,
                lines         = round.Lines,
                keywords      = round.Keywords,
                conversation  = round.Conversation
                    .Select(m => new PersistedMessage { role = m.Role.ToString(), content = m.Content?.ToString() ?? "" })
                    .ToList(),
                audio = new List<PersistedAudio>()
            };

            int n = 0;
            foreach (KeyValuePair<string, string> pair in round.ClipPaths)
            {
                if (!File.Exists(pair.Value)) continue;
                string file = $"audio_{n++}{Path.GetExtension(pair.Value)}";
                File.Copy(pair.Value, Path.Combine(round.FolderPath, file), overwrite: true);
                meta.audio.Add(new PersistedAudio { text = pair.Key, file = file });
            }

            await File.WriteAllTextAsync(Path.Combine(round.FolderPath, "round.json"),
                                         JsonConvert.SerializeObject(meta, Formatting.Indented));
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[WordNamingSessionPool] Could not save a round: {e.Message}"); // still usable this run
        }
    }

    private static async Task LoadFromDiskThenTopUpAsync()
    {
        try
        {
            Directory.CreateDirectory(Root);
            foreach (string dir in Directory.GetDirectories(Root))
            {
                WordNamingPreparedRound loaded = await TryLoadAsync(dir);
                if (loaded != null && _rounds.Count < MaxRounds) _rounds.Add(loaded);
                else FindObjectSessionPool.TryDeleteFolder(dir); // incomplete, stale or surplus
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[WordNamingSessionPool] Disk scan failed: {e.Message}");
        }
        TopUp();
    }

    private static async Task<WordNamingPreparedRound> TryLoadAsync(string dir)
    {
        try
        {
            string metaPath = Path.Combine(dir, "round.json");
            if (!File.Exists(metaPath) || TTSManager.Manager == null) return null;

            PersistedRound meta = JsonConvert.DeserializeObject<PersistedRound>(await File.ReadAllTextAsync(metaPath));
            if (meta?.lines == null || meta.lines.Count == 0 || meta.audio == null) return null;
            if (meta.schemaVersion != CurrentSchemaVersion || meta.engine != TTSManager.Manager.EngineName) return null;

            CharacterProfile profile = _registry != null ? _registry.GetProfile(meta.characterId) : null;
            if (profile == null) return null;

            var round = new WordNamingPreparedRound
            {
                Mode         = (WordNamingGame.Mode)meta.mode,
                TargetKey    = meta.targetKey,
                OptionKeys   = meta.optionKeys,
                Profile      = profile,
                Engine       = meta.engine,
                Speed        = meta.speed,
                Lines        = meta.lines,
                Keywords     = meta.keywords,
                FolderPath   = dir,
                Conversation = meta.conversation
                    .Select(m => new Message(Enum.TryParse(m.role, out Role r) ? r : Role.User, m.content))
                    .ToList()
            };

            foreach (PersistedAudio a in meta.audio)
            {
                string path = Path.Combine(dir, a.file);
                if (!File.Exists(path)) return null;
                AudioClip clip = await FindObjectSessionPool.LoadClipFromDiskAsync(path);
                if (clip == null) return null;
                round.Clips[a.text] = clip;
            }
            if (round.Lines.Any(l => !round.Clips.ContainsKey(l))) return null;

            round.Ready = true;
            return round;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[WordNamingSessionPool] Could not load a saved round from '{dir}': {e.Message}");
            return null;
        }
    }
}
