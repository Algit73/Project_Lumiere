// TTSManager.cs

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpenAI;
using UnityEngine;

/// <summary>
/// The one place speech is requested from. Routes lines to the selected <see cref="ISpeechEngine"/> (online or
/// on-device), prepares lines ahead of time, and falls back to OpenAI if the selected engine cannot speak.
/// Add an engine with <see cref="RegisterEngine"/>; pick which one is used in the Settings panel.
/// </summary>
public class TTSManager : MonoBehaviour
{
    private const string FallbackEngineName = "openai";

    private static TTSManager instance;
    private float speechSpeed = 1f;
    private int speakRequest;

    // ── Engines ───────────────────────────────────────────────────────────────

    private class EngineEntry
    {
        public string Name, DisplayName;
        public Func<TTSManager, ISpeechEngine> Factory;
    }

    private static readonly List<EngineEntry> Entries = new List<EngineEntry>();
    private readonly Dictionary<string, ISpeechEngine> engines = new Dictionary<string, ISpeechEngine>();

    static TTSManager()
    {
        RegisterEngine("kitten", "On device (Kitten)", m => m.gameObject.AddComponent<KittenTtsProvider>());
        RegisterEngine("openai", "OpenAI (online)", m => new OpenAiSpeechEngine(m.FindOpenAi));
    }

    /// <summary>Makes an engine selectable. The factory runs only when the engine is first needed.</summary>
    public static void RegisterEngine(string name, string displayName, Func<TTSManager, ISpeechEngine> factory)
    {
        Entries.RemoveAll(e => e.Name == name);
        Entries.Add(new EngineEntry { Name = name, DisplayName = displayName, Factory = factory });
    }

    public static IReadOnlyList<string> EngineNames => Entries.Select(e => e.Name).ToList();

    public static string DisplayNameOf(string engineName)
        => Entries.FirstOrDefault(e => e.Name == engineName)?.DisplayName ?? engineName;

    /// <summary>The engine selected in the settings (the fallback one if that name is unknown).</summary>
    public ISpeechEngine ActiveEngine => GetEngine(AccessibilitySettings.VoiceEngine) ?? GetEngine(FallbackEngineName);

    public ISpeechEngine GetEngine(string name)
    {
        if (engines.TryGetValue(name, out ISpeechEngine existing)) return existing;
        EngineEntry entry = Entries.FirstOrDefault(e => e.Name == name);
        if (entry == null) return null;
        ISpeechEngine created = entry.Factory(this);
        engines[name] = created;
        return created;
    }

    /// <summary>Name of the engine new speech is requested from, e.g. "kitten" or "openai".</summary>
    public string EngineName => ActiveEngine?.Name ?? FallbackEngineName;

    public bool UsesOnDeviceVoice => ActiveEngine != null && ActiveEngine.IsOnDevice;

    private OpenAITTSManager FindOpenAi()
        => GetComponent<OpenAITTSManager>() ?? FindFirstObjectByType<OpenAITTSManager>();

    // ── Singleton ─────────────────────────────────────────────────────────────

    public static TTSManager Manager
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<TTSManager>();
                if (instance == null)
                {
                    GameObject managerObj = new GameObject("TTSManager");
                    instance = managerObj.AddComponent<TTSManager>();
                }
            }
            return instance;
        }
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        _ = ActiveEngine; // create the selected engine now, so an on-device model loads before the first line
    }

    // ── Speaking ──────────────────────────────────────────────────────────────

    /// <summary>Sets the speech speed for subsequent lines (clamped to [0.25, 4.0]).</summary>
    public void SetSpeechSpeed(float newSpeed) => speechSpeed = Mathf.Clamp(newSpeed, 0.25f, 4f);

    /// <summary>The speed new speech is generated at (the Settings / bubble slider).</summary>
    public float SpeechSpeed => speechSpeed;

    /// <summary>True while any engine is generating or playing speech.</summary>
    public bool IsPlaying => engines.Values.Any(e => e.IsPlaying);

    /// <param name="voiceOverride">The character's voice (see <see cref="CharacterVoiceMap"/>); null uses the engine's default.</param>
    /// <param name="pitch">Applied at playback — used to give non-human characters an animal-ish voice.</param>
    public void Speak(string dialogue, Voice voiceOverride = null, float pitch = 1f)
    {
        if (string.IsNullOrWhiteSpace(dialogue)) return;

        // A line that was prepared ahead of time plays at once.
        if (prefetched.TryGetValue(PrefetchKey(dialogue, voiceOverride), out var ready) &&
            ready.IsCompleted && ready.Result != null)
        {
            PlayClip(ready.Result, pitch);
            return;
        }

        StopSpeaking();
        SpeakVia(ActiveEngine, dialogue, voiceOverride, pitch);
    }

    private async void SpeakVia(ISpeechEngine engine, string dialogue, Voice voice, float pitch)
    {
        int request = speakRequest;
        bool spoke = await engine.SpeakAsync(dialogue, voice, pitch, speechSpeed);
        if (spoke || request != speakRequest) return;

        ISpeechEngine fallback = engine.Name != FallbackEngineName ? GetEngine(FallbackEngineName) : null;
        if (fallback == null) return;
        Debug.LogWarning($"TTSManager: '{engine.Name}' could not speak this line, using '{fallback.Name}' for it.");
        await fallback.SpeakAsync(dialogue, voice, pitch, speechSpeed);
    }

    /// <summary>Synthesizes speech WITHOUT playing it — used to prepare lines in the background.</summary>
    public async Task<(AudioClip clip, string cachePath)> PreSynthesizeAsync(string text, Voice voiceOverride = null, bool save = true)
    {
        ISpeechEngine engine = ActiveEngine;
        var result = await engine.SynthesizeAsync(text, voiceOverride, speechSpeed, save);
        if (result.clip != null || engine.Name == FallbackEngineName) return result;

        ISpeechEngine fallback = GetEngine(FallbackEngineName);
        return fallback == null ? result : await fallback.SynthesizeAsync(text, voiceOverride, speechSpeed, save);
    }

    /// <summary>Plays a clip made earlier (e.g. by <see cref="PreSynthesizeAsync"/>) instead of making a live request.</summary>
    public void PlayClip(AudioClip clip, float pitch = 1f)
    {
        if (clip == null) return;
        StopSpeaking();
        ActiveEngine?.PlayClip(clip, pitch);
    }

    /// <summary>Silences every engine so two voices never overlap.</summary>
    private void StopSpeaking()
    {
        speakRequest++;
        foreach (ISpeechEngine engine in engines.Values) engine.Stop();
    }

    // ── Preparing lines ahead of time ─────────────────────────────────────────

    private const int MaxPrefetched = 60;
    private readonly Dictionary<string, Task<AudioClip>> prefetched = new Dictionary<string, Task<AudioClip>>();
    private readonly Queue<string> prefetchOrder = new Queue<string>();

    private string PrefetchKey(string text, Voice voice) => $"{EngineName}|{voice?.Id}|{speechSpeed}|{text}";

    /// <summary>
    /// Generates these lines in the background, in order, so <see cref="Speak"/> can play them without a wait.
    /// Lines already prepared or in progress are skipped.
    /// </summary>
    public void Prefetch(IEnumerable<string> lines, Voice voice = null)
    {
        var pending = new List<string>();
        foreach (string line in lines)
            if (!string.IsNullOrWhiteSpace(line) && !prefetched.ContainsKey(PrefetchKey(line, voice)))
                pending.Add(line);
        if (pending.Count > 0) _ = PrefetchAll(pending, voice);
    }

    /// <summary>Adds an already generated clip, so <see cref="Speak"/> plays it at once.</summary>
    public void Preload(string text, Voice voice, AudioClip clip)
    {
        if (clip == null || string.IsNullOrWhiteSpace(text)) return;
        string key = PrefetchKey(text, voice);
        if (prefetched.ContainsKey(key)) return;
        prefetched[key] = Task.FromResult(clip);
        Remember(key);
    }

    private void Remember(string key)
    {
        prefetchOrder.Enqueue(key);
        while (prefetchOrder.Count > MaxPrefetched)
        {
            string oldest = prefetchOrder.Dequeue();
            if (prefetched.Remove(oldest, out var old) && old.IsCompleted && old.Result != null)
                Destroy(old.Result);
        }
    }

    private async Task PrefetchAll(List<string> lines, Voice voice)
    {
        foreach (string line in lines)
        {
            string key = PrefetchKey(line, voice);
            if (prefetched.ContainsKey(key)) continue;

            var job = PrefetchOne(line, voice);
            prefetched[key] = job;
            Remember(key);
            await job; // one at a time, in order
        }
    }

    private async Task<AudioClip> PrefetchOne(string text, Voice voice)
    {
        try { return (await PreSynthesizeAsync(text, voice, save: false)).clip; }
        catch (Exception e)
        {
            Debug.LogWarning("TTSManager: could not prepare a line ahead of time: " + e.Message);
            return null;
        }
    }
}
