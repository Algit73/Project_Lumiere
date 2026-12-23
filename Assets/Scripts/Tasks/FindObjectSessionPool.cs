using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using OpenAI;
using OpenAI.Chat;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>State of a single pooled Find-Object session.</summary>
public enum FindObjectSessionState
{
    GeneratingStory,
    GeneratingAudio,
    Ready
}

/// <summary>One line of a prepared session's story, with its pre-synthesized audio.</summary>
public class FindObjectPreparedLine
{
    public string    Text;
    public AudioClip Clip;

    /// <summary>On-disk mp3 path for the clip while this run's generation is in-flight (used to persist it). Not set for sessions loaded back from disk.</summary>
    public string SourceCachePath;
}

/// <summary>A fully-prepared Find-Object session: item, character, story lines, and pre-baked audio — ready to play back instantly.</summary>
public class FindObjectPreparedSession
{
    public KitchenFindGame.KitchenGameItem Item;
    public CharacterProfile                Profile;
    public List<Message>                   Conversation;
    public string                          CharacterLastUpdate;
    public string                          SpeakerName;
    public List<FindObjectPreparedLine>    Lines;
    public FindObjectSessionState          State;

    /// <summary>Short keywords summarizing the story (character's reason, item traits, setting —
    /// never the item's name), from the AI's initial response. Shown at the bottom of
    /// SpeechBubbleUI once guessing starts — see FindObjectTask.EnterGuessingPhase().</summary>
    public List<string>                    Keywords;

    /// <summary>Folder this session is (or will be) persisted under.</summary>
    public string FolderPath;
}

/// <summary>
/// Maintains a small pool (default 2) of fully-prepared Find-Object sessions — item picked,
/// AI story generated, and every line's TTS audio pre-synthesized — so tapping "Find Object"
/// plays back instantly instead of waiting on the OpenAI story + TTS round-trips.
///
/// PARALLEL PIPELINE: whenever the pool has fewer than <see cref="TargetPoolSize"/> sessions
/// (ready or still generating), it fires enough new <see cref="GenerateAsync"/> calls IN PARALLEL
/// to top back up. Consuming a session (<see cref="TryConsume"/>) immediately triggers a top-up,
/// so there are always up to two sessions in flight.
///
/// DISK PERSISTENCE: every completed session is written to
/// <c>Application.persistentDataPath/FindObjectSessionPool/&lt;guid&gt;/</c> as
/// <c>session.json</c> (item key, character id, conversation, line texts) plus one
/// <c>line_N.mp3</c> per line. On <see cref="Initialize"/>, saved sessions are loaded from disk
/// first (near-instant — no network) before any shortfall is filled via fresh API calls. This
/// means repeated test runs (Editor Play, app relaunch) usually start with a full pool already
/// on hand instead of waiting every time.
///
/// OUT OF SCOPE (for now): real-time AI-generated explanations during a session (wrong-guess
/// nudges, hints, success line) still use live API calls / the pre-recorded FillerLineBankSO —
/// only the *initial* story is pooled here.
/// </summary>
public static class FindObjectSessionPool
{
    public const int TargetPoolSize = 2;

    private const int MaxConsecutiveFailures = 3;
    private const int RetryDelayMs = 2000;
    private static int _consecutiveFailures;

    private static readonly string PoolRoot =
        Path.Combine(Application.persistentDataPath, "FindObjectSessionPool");

    private static CharacterProfileSO _registry;
    private static readonly List<FindObjectPreparedSession> _sessions = new List<FindObjectPreparedSession>();
    private static bool _diskScanned;

    /// <summary>Fired whenever the pool's ready/pending counts change — drive a UI indicator from this.</summary>
    public static event Action OnPoolChanged;

    public static int ReadyCount   => _sessions.Count(s => s.State == FindObjectSessionState.Ready);
    public static int PendingCount => _sessions.Count(s => s.State != FindObjectSessionState.Ready);

    // ── Public API ────────────────────────────────────────────────────────────

    /// <summary>
    /// Call once at app/scene start (e.g. Lumier_MainController.Start()). First call scans disk
    /// for previously-saved sessions and loads what it finds; every call (first or not) tops the
    /// pool back up to <see cref="TargetPoolSize"/> via parallel background generation.
    /// </summary>
    public static void Initialize(CharacterProfileSO registry)
    {
        _registry = registry;
        _consecutiveFailures = 0;

        if (!_diskScanned)
        {
            _diskScanned = true;
            _ = LoadFromDiskThenTopUpAsync();
        }
        else
        {
            TopUp();
        }
    }

    /// <summary>Removes and returns a ready session, if any, and immediately starts generating its replacement. Returns null if none are ready yet.</summary>
    public static FindObjectPreparedSession TryConsume()
    {
        FindObjectPreparedSession session = _sessions.FirstOrDefault(s => s.State == FindObjectSessionState.Ready);
        if (session == null) return null;

        _sessions.Remove(session);
        TryDeleteFolder(session.FolderPath);
        TopUp();
        OnPoolChanged?.Invoke();
        return session;
    }

    /// <summary>
    /// Waits (polling) for a ready session, up to <paramref name="timeoutSeconds"/>. Used only as a
    /// safety net for the rare case the user taps Find Object before the pool has anything ready
    /// (e.g. right at a cold app start). Returns null on timeout so the caller can fall back.
    /// </summary>
    public static async Task<FindObjectPreparedSession> ConsumeWhenReadyAsync(float timeoutSeconds = 20f)
    {
        float elapsed = 0f;
        while (elapsed < timeoutSeconds)
        {
            FindObjectPreparedSession session = TryConsume();
            if (session != null) return session;
            await Task.Delay(150);
            elapsed += 0.15f;
        }
        return null;
    }

    // ── Generation ────────────────────────────────────────────────────────────

    private static void TopUp()
    {
        int need = TargetPoolSize - _sessions.Count;
        if (need <= 0) return;

        for (int i = 0; i < need; i++)
        {
            var session = new FindObjectPreparedSession
            {
                State      = FindObjectSessionState.GeneratingStory,
                FolderPath = Path.Combine(PoolRoot, Guid.NewGuid().ToString("N"))
            };
            _sessions.Add(session);
            _ = GenerateAsync(session); // fire in parallel — not awaited
        }
        OnPoolChanged?.Invoke();
    }

    private static async Task GenerateAsync(FindObjectPreparedSession session)
    {
        try
        {
            var game = new KitchenFindGame();
            session.Item    = game.PickRandomItem();
            session.Profile = PickRandomProfile(_registry);

            // No live scene description available yet (we run before the Farm scene loads) —
            // the prompt already degrades gracefully without it (uses location/neighbor data instead).
            session.Conversation = game.BuildInitialMessages(session.Item, session.Profile, itemDescription: null);

            string json = await game.SendAsync(session.Conversation);
            session.Conversation.Add(new Message(Role.Assistant, json));

            KitchenFindGame.ClueLinesResponse story = KitchenFindGame.ParseLinesResponse(json);
            session.CharacterLastUpdate = story.CharacterLastUpdate;
            session.Keywords = story.Keywords;
            Debug.Log(story.Keywords != null && story.Keywords.Count > 0
                ? $"[FindObjectSessionPool] Keywords for '{session.Item?.DisplayName}': {string.Join(", ", story.Keywords)}"
                : "[FindObjectSessionPool] AI response had no keywords (null or empty) — " +
                  $"raw json: {json}");
            session.SpeakerName = !string.IsNullOrEmpty(session.Profile?.displayName)
                ? session.Profile.displayName
                : "Lumiere";

            session.State = FindObjectSessionState.GeneratingAudio;
            OnPoolChanged?.Invoke();

            // Baked into the audio at synthesis time (unlike pitch, which is a playback property —
            // see SpeechBubbleUI.SetVoice()) so the pooled story already sounds like this character.
            OpenAI.Voice voice = CharacterVoiceMap.GetVoice(session.Profile);
            Debug.Log($"[FindObjectSessionPool] '{session.Profile?.displayName ?? "(no profile)"}' " +
                      $"(age={session.Profile?.ageRange}, gender={session.Profile?.gender}, " +
                      $"creature={session.Profile?.creatureType}) -> voice '{voice.Id}', " +
                      $"pitch {CharacterVoiceMap.GetPitch(session.Profile)}");

            var lines = new List<FindObjectPreparedLine>();
            foreach (string text in story.Lines)
            {
                (AudioClip clip, string cachePath) = await TTSManager.Manager.PreSynthesizeAsync(text, voice);
                lines.Add(new FindObjectPreparedLine { Text = text, Clip = clip, SourceCachePath = cachePath });
            }
            session.Lines = lines;
            session.State = FindObjectSessionState.Ready;
            _consecutiveFailures = 0;

            await PersistAsync(session);
        }
        catch (Exception e)
        {
            Debug.LogError($"[FindObjectSessionPool] Session generation failed: {e.Message}");
            _sessions.Remove(session);

            // Replace the failed slot, but never immediately: a failure that happens synchronously
            // (e.g. a missing API key) would otherwise recurse until the stack overflows.
            if (++_consecutiveFailures < MaxConsecutiveFailures)
            {
                await Task.Delay(RetryDelayMs * _consecutiveFailures);
                TopUp();
            }
            else
            {
                Debug.LogWarning("[FindObjectSessionPool] Giving up after repeated failures; " +
                                 "will try again on the next Initialize().");
            }
        }

        OnPoolChanged?.Invoke();
    }

    private static CharacterProfile PickRandomProfile(CharacterProfileSO registry)
    {
        if (registry == null || registry.characters == null || registry.characters.Count == 0)
            return null;
        return registry.characters[UnityEngine.Random.Range(0, registry.characters.Count)];
    }

    // ── Persistence ───────────────────────────────────────────────────────────

    [Serializable]
    private class PersistedMessage
    {
        public string role;
        public string content;
    }

    [Serializable]
    private class PersistedLine
    {
        public string text;
        public string audioFile;
    }

    [Serializable]
    private class PersistedSession
    {
        public int schemaVersion;
        public string voiceEngine;
        public string itemKey;
        public string characterId;
        public string characterLastUpdate;
        public string speakerName;
        public List<PersistedMessage> conversation;
        public List<PersistedLine> lines;
        public List<string> keywords;
    }

    /// <summary>
    /// Bump whenever a change affects what a saved session's audio/content should look like (e.g.
    /// the per-character voice mapping added in 2026-10-07) — a session persisted under an older
    /// version is treated as stale and silently discarded/regenerated on next load instead of
    /// being reused as-is. Without this, a code change like that one can go unnoticed for a long
    /// time: the pool loads from disk first and only regenerates once the existing (now-outdated)
    /// cached sessions are actually consumed, which can take several play-throughs to even reach.
    /// Bumped to 3 for story keywords (2026-11-01) — an older session's story was never asked for
    /// keywords, so it'd otherwise silently load with none.
    /// </summary>
    private const int CurrentSchemaVersion = 5; // 5: voices now chosen by VoiceCast

    private static async Task PersistAsync(FindObjectPreparedSession session)
    {
        try
        {
            Directory.CreateDirectory(session.FolderPath);

            var meta = new PersistedSession
            {
                schemaVersion        = CurrentSchemaVersion,
                voiceEngine          = TTSManager.Manager.EngineName,
                itemKey              = session.Item.Key,
                characterId          = session.Profile?.characterID ?? "",
                characterLastUpdate  = session.CharacterLastUpdate ?? "",
                speakerName          = session.SpeakerName,
                keywords             = session.Keywords,
                conversation         = session.Conversation
                    .Select(m => new PersistedMessage { role = m.Role.ToString(), content = m.Content?.ToString() ?? "" })
                    .ToList(),
                lines = new List<PersistedLine>()
            };

            for (int i = 0; i < session.Lines.Count; i++)
            {
                FindObjectPreparedLine line = session.Lines[i];
                // OpenAI audio is mp3, on-device audio is wav.
                string extension = string.IsNullOrEmpty(line.SourceCachePath) ? ".mp3" : Path.GetExtension(line.SourceCachePath);
                string audioFile = $"line_{i}{extension}";

                if (!string.IsNullOrEmpty(line.SourceCachePath) && File.Exists(line.SourceCachePath))
                    File.Copy(line.SourceCachePath, Path.Combine(session.FolderPath, audioFile), overwrite: true);

                meta.lines.Add(new PersistedLine { text = line.Text, audioFile = audioFile });
            }

            string json = JsonConvert.SerializeObject(meta, Formatting.Indented);
            await File.WriteAllTextAsync(Path.Combine(session.FolderPath, "session.json"), json);
        }
        catch (Exception e)
        {
            // Non-fatal — the session is still usable in-memory this run, it just won't be
            // instantly available next run.
            Debug.LogWarning($"[FindObjectSessionPool] Failed to persist session to disk: {e.Message}");
        }
    }

    private static async Task LoadFromDiskThenTopUpAsync()
    {
        try
        {
            Directory.CreateDirectory(PoolRoot);

            foreach (string dir in Directory.GetDirectories(PoolRoot))
            {
                if (_sessions.Count(s => s.State == FindObjectSessionState.Ready) >= TargetPoolSize)
                    break;

                FindObjectPreparedSession loaded = await TryLoadSessionAsync(dir);
                if (loaded != null)
                {
                    _sessions.Add(loaded);
                    OnPoolChanged?.Invoke();
                    Debug.Log($"[FindObjectSessionPool] Loaded saved session from disk — item: {loaded.Item.DisplayName}");
                }
                else
                {
                    TryDeleteFolder(dir); // incomplete/corrupt/stale — clean up
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[FindObjectSessionPool] Disk scan failed: {e.Message}");
        }

        TopUp();
    }

    private static async Task<FindObjectPreparedSession> TryLoadSessionAsync(string dir)
    {
        try
        {
            string metaPath = Path.Combine(dir, "session.json");
            if (!File.Exists(metaPath)) return null;

            string json = await File.ReadAllTextAsync(metaPath);
            PersistedSession meta = JsonConvert.DeserializeObject<PersistedSession>(json);
            if (meta?.lines == null || meta.lines.Count == 0) return null;
            // Older sessions (saved before schemaVersion existed) deserialize this as 0 — also stale.
            if (meta.schemaVersion != CurrentSchemaVersion) return null;
            // Saved with the other voice engine — regenerate so the story matches the live lines.
            if (meta.voiceEngine != TTSManager.Manager.EngineName) return null;

            var game = new KitchenFindGame();
            KitchenFindGame.KitchenGameItem item = game.GetItemByKey(meta.itemKey);
            if (item == null) return null; // stale key from an older build's kitchen map

            CharacterProfile profile = !string.IsNullOrEmpty(meta.characterId) && _registry != null
                ? _registry.GetProfile(meta.characterId)
                : null;

            var conversation = meta.conversation
                .Select(m => new Message(Enum.TryParse(m.role, out Role r) ? r : Role.User, m.content))
                .ToList();

            var lines = new List<FindObjectPreparedLine>();
            foreach (PersistedLine lm in meta.lines)
            {
                string audioPath = Path.Combine(dir, lm.audioFile);
                if (!File.Exists(audioPath)) return null; // incomplete session

                AudioClip clip = await LoadClipFromDiskAsync(audioPath);
                if (clip == null) return null;

                lines.Add(new FindObjectPreparedLine { Text = lm.text, Clip = clip });
            }

            return new FindObjectPreparedSession
            {
                Item                 = item,
                Profile              = profile,
                Conversation         = conversation,
                CharacterLastUpdate  = meta.characterLastUpdate,
                SpeakerName          = meta.speakerName,
                Keywords             = meta.keywords,
                Lines                = lines,
                State                = FindObjectSessionState.Ready,
                FolderPath           = dir
            };
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[FindObjectSessionPool] Failed to load session from '{dir}': {e.Message}");
            return null;
        }
    }

    internal static async Task<AudioClip> LoadClipFromDiskAsync(string path)
    {
        string url = "file://" + path.Replace("\\", "/");
        AudioType type = path.EndsWith(".wav", StringComparison.OrdinalIgnoreCase) ? AudioType.WAV : AudioType.MPEG;
        using var www = UnityWebRequestMultimedia.GetAudioClip(url, type);
        var op = www.SendWebRequest();
        while (!op.isDone) await Task.Yield();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.LogWarning($"[FindObjectSessionPool] Failed to decode cached audio '{path}': {www.error}");
            return null;
        }
        return DownloadHandlerAudioClip.GetContent(www);
    }

    internal static void TryDeleteFolder(string dir)
    {
        try
        {
            if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                Directory.Delete(dir, recursive: true);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[FindObjectSessionPool] Failed to delete session folder '{dir}': {e.Message}");
        }
    }
}
