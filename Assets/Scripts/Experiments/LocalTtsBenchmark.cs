using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using PonyuDev.SherpaOnnx.Common.Platform;
using PonyuDev.SherpaOnnx.Tts;
using PonyuDev.SherpaOnnx.Tts.Config;
using PonyuDev.SherpaOnnx.Tts.Data;
using UnityEngine;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;

/// <summary>
/// Experiment: times offline (sherpa-onnx) TTS models on typical game lines, in the editor or on a phone.
/// Lists the profiles imported under Project Settings > Sherpa-ONNX > TTS; pick one, pick a voice, and
/// run. Reports generation time, audio length and real-time factor (below 1 = faster than real time).
///
/// Two modes: whole line (generate everything, then play) and pipeline (split into pieces, generate the
/// next while the previous plays). Each run also reports time to first sound, silent gaps, frame rate and
/// (on Android) memory. The object survives scene changes so the same test runs with and without XR.
/// Results are appended to tts-benchmark.txt in Application.persistentDataPath.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class LocalTtsBenchmark : MonoBehaviour
{
    [TextArea]
    [SerializeField] private string[] lines =
    {
        "Hello there!",
        "I am looking for something we use to keep our food cold.",
        "Yes, that's right: refrigerator! Well done.",
        "That's not quite it. This one is round, red and sweet, and you can find it on the kitchen table."
    };

    private readonly ITtsService _tts = new TtsService();
    private readonly List<TtsProfile> _profiles = new List<TtsProfile>();
    private readonly List<string> _report = new List<string>();
    private const string PlainScene = "TtsBenchmark";
    private const string XrScene = "XR_Home";
    private const int MaxPieceLength = 60;
    private const int StressRounds = 10;

    private static LocalTtsBenchmark _instance;

    private AudioSource _audio;
    private string _status = "Loading...";
    private int _speakerId;
    private bool _busy = true;
    private Vector2 _scroll;
    private bool _pipeline = true;
    private bool _hidden;

    // Frame timing, sampled in Update while a run is active.
    private bool _sampling;
    private int _frames;
    private float _frameTime;
    private float _worstFrame;
    private float _idleFps;

    private void Awake()
    {
        if (_instance != null) { Destroy(gameObject); return; }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }

    private async void Start()
    {
        if (_instance != this) return;
        _audio = GetComponent<AudioSource>();
        try
        {
            var settings = await TtsSettingsLoader.LoadAsync(null, destroyCancellationToken);
            // Pocket needs a reference voice recording this test does not supply, so it is not offered.
            if (settings?.profiles != null) _profiles.AddRange(settings.profiles.Where(p => p.modelType != TtsModelType.Pocket));

            var watch = Stopwatch.StartNew();
            await _tts.InitializeAsync(null, destroyCancellationToken);
            _status = _tts.IsReady
                ? $"Ready: {_tts.ActiveProfile.profileName} (loaded in {watch.ElapsedMilliseconds} ms)"
                : "No model loaded. Import one under Project Settings > Sherpa-ONNX > TTS.";
        }
        catch (Exception e)
        {
            _status = "Failed: " + e.Message;
            Debug.LogException(e);
        }
        _busy = false;
    }

    private async void LoadProfile(TtsProfile profile)
    {
        string profileName = profile.profileName;
        _busy = true;
        _status = "Loading " + profileName + "...";
        try
        {
            // On Android the plugin only unpacks the startup model from the APK; switching to another one
            // without unpacking it first crashes the app inside the native library.
            if (!await ProfileSourceResolver.EnsureLocalReadyAsync(profile, "tts-models", nameof(LocalTtsBenchmark),
                                                                   null, destroyCancellationToken))
            {
                _status = "Could not unpack " + profileName;
                _busy = false;
                return;
            }

            var watch = Stopwatch.StartNew();
            await _tts.SwitchProfileAsync(profileName, destroyCancellationToken);
            _status = _tts.IsReady
                ? $"Ready: {profileName} (loaded in {watch.ElapsedMilliseconds} ms)"
                : "Failed to load " + profileName;
        }
        catch (Exception e)
        {
            _status = "Failed: " + e.Message;
            Debug.LogException(e);
        }
        _busy = false;
    }

    private async void Run(int rounds)
    {
        _busy = true;
        try
        {
            string model = _tts.ActiveProfile.profileName;
            string scene = SceneManager.GetActiveScene().name;

            // Warm-up: the first generation after loading a model is much slower than later ones.
            _status = "Warming up...";
            using (await _tts.GenerateAsync("Ready.", 1f, _speakerId, destroyCancellationToken)) { }

            for (int round = 1; round <= rounds; round++)
            {
                BeginSampling();
                float generated = 0f, audio = 0f, gaps = 0f;
                var firstSounds = new List<float>();

                foreach (string line in lines)
                {
                    _status = $"Round {round}/{rounds}: {line}";
                    var pieces = _pipeline ? Split(line) : new List<string> { line };
                    LineTiming timing = await SpeakAsync(pieces);
                    if (timing.Failed) { Report($"{model}: generation failed for \"{line}\""); continue; }

                    generated += timing.Generation;
                    audio += timing.Audio;
                    gaps += timing.Gaps;
                    firstSounds.Add(timing.FirstSound);
                    if (rounds == 1)
                        Report($"{model} voice {_speakerId}: first sound {timing.FirstSound:F2}s, gaps {timing.Gaps:F2}s, " +
                               $"RTF {timing.Generation / timing.Audio:F2}, {pieces.Count} piece(s) \"{line}\"");
                }

                _sampling = false;
                if (firstSounds.Count == 0) continue;
                Report($"SUMMARY {scene} | {model} | {(_pipeline ? "pipeline" : "whole line")} | round {round} | " +
                       $"first sound avg {firstSounds.Average():F2}s max {firstSounds.Max():F2}s | gaps {gaps:F2}s | " +
                       $"RTF {generated / audio:F2} | fps idle {_idleFps:F0} avg {_frames / Mathf.Max(0.001f, _frameTime):F0} " +
                       $"worst frame {_worstFrame * 1000f:F0}ms | {MemoryText()}");
            }
            _status = "Done: " + model;
        }
        catch (OperationCanceledException) { return; }
        catch (Exception e)
        {
            _status = "Failed: " + e.Message;
            Debug.LogException(e);
        }
        _sampling = false;
        _busy = false;
    }

    private struct LineTiming
    {
        public bool Failed;
        public float FirstSound, Gaps, Generation, Audio;
    }

    /// <summary>
    /// Generates the pieces one at a time (never two at once) and plays each as soon as it is ready and the
    /// previous one has finished. With a single piece this is plain "generate, then play".
    /// </summary>
    private async Awaitable<LineTiming> SpeakAsync(List<string> pieces)
    {
        var timing = new LineTiming();
        var ready = new Queue<AudioClip>();
        var total = Stopwatch.StartNew();
        double playingUntil = 0;
        int next = 0;
        System.Threading.Tasks.Task<PonyuDev.SherpaOnnx.Tts.Engine.TtsResult> job = null;

        while (next < pieces.Count || job != null || ready.Count > 0 || _audio.isPlaying)
        {
            if (job == null && next < pieces.Count)
            {
                var watch = Stopwatch.StartNew();
                job = _tts.GenerateAsync(pieces[next++], 1f, _speakerId, destroyCancellationToken);
                while (!job.IsCompleted)
                {
                    PlayNext(ready, total, ref playingUntil, ref timing);
                    await Awaitable.NextFrameAsync(destroyCancellationToken);
                }
                using var result = await job;
                job = null;
                if (result == null || !result.IsValid) { timing.Failed = true; break; }
                timing.Generation += (float)watch.Elapsed.TotalSeconds;
                timing.Audio += result.DurationSeconds;
                ready.Enqueue(result.ToAudioClip());
            }

            PlayNext(ready, total, ref playingUntil, ref timing);
            await Awaitable.NextFrameAsync(destroyCancellationToken);
        }

        await Awaitable.WaitForSecondsAsync(0.3f, destroyCancellationToken);
        return timing;
    }

    private void PlayNext(Queue<AudioClip> ready, Stopwatch total, ref double playingUntil, ref LineTiming timing)
    {
        if (_audio.isPlaying || ready.Count == 0) return;
        double now = total.Elapsed.TotalSeconds;
        if (playingUntil <= 0) timing.FirstSound = (float)now;
        else timing.Gaps += Mathf.Max(0f, (float)(now - playingUntil));

        AudioClip clip = ready.Dequeue();
        _audio.clip = clip;
        _audio.Play();
        playingUntil = now + clip.length;
        Destroy(clip, clip.length + 1f);
    }

    /// <summary>Splits at sentence ends, and splits long sentences again at commas, colons and semicolons.</summary>
    private static List<string> Split(string line)
    {
        var pieces = new List<string>();
        foreach (string sentence in Regex.Split(line, @"(?<=[.!?])\s+"))
        {
            if (sentence.Length <= MaxPieceLength) pieces.Add(sentence);
            else pieces.AddRange(Regex.Split(sentence, @"(?<=[,;:])\s+"));
        }
        pieces.RemoveAll(string.IsNullOrWhiteSpace);
        return pieces;
    }

    private void BeginSampling()
    {
        _frames = 0;
        _frameTime = 0f;
        _worstFrame = 0f;
        _sampling = true;
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;
        if (_sampling)
        {
            _frames++;
            _frameTime += dt;
            _worstFrame = Mathf.Max(_worstFrame, dt);
        }
        else if (!_busy && dt > 0f)
        {
            _idleFps = _idleFps <= 0f ? 1f / dt : Mathf.Lerp(_idleFps, 1f / dt, 0.05f);
        }
    }

    private static string MemoryText()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        using var debug = new AndroidJavaClass("android.os.Debug");
        return $"app memory {debug.CallStatic<long>("getPss") / 1024} MB";
#else
        return "app memory n/a";
#endif
    }

    private void Report(string text)
    {
        _report.Insert(0, text);
        Debug.Log("[LocalTtsBenchmark] " + text);
        try { File.AppendAllText(Path.Combine(Application.persistentDataPath, "tts-benchmark.txt"), $"{DateTime.Now:s} {text}\n"); }
        catch (IOException e) { Debug.LogWarning("[LocalTtsBenchmark] " + e.Message); }
    }

    private void OnGUI()
    {
        float scale = Mathf.Max(1f, Screen.height / 720f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        GUILayout.BeginArea(new Rect(10, 10, Screen.width / scale - 20, Screen.height / scale - 20));
        GUILayout.Label(_status);
        if (GUILayout.Button(_hidden ? "Show benchmark" : "Hide benchmark", GUILayout.Width(160), GUILayout.Height(32)))
            _hidden = !_hidden;
        if (_hidden) { GUILayout.EndArea(); return; }

        GUI.enabled = !_busy;
        foreach (TtsProfile profile in _profiles)
            if (GUILayout.Button("Load " + profile.profileName, GUILayout.Height(36))) LoadProfile(profile);

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Voice -", GUILayout.Height(36))) _speakerId = Mathf.Max(0, _speakerId - 1);
        GUILayout.Label("Voice " + _speakerId, GUILayout.Width(70));
        if (GUILayout.Button("Voice +", GUILayout.Height(36))) _speakerId++;
        GUILayout.EndHorizontal();

        if (GUILayout.Button("Mode: " + (_pipeline ? "pipeline (split)" : "whole line"), GUILayout.Height(36)))
            _pipeline = !_pipeline;
        bool inXr = SceneManager.GetActiveScene().name == XrScene;
        string otherScene = inXr ? PlainScene : XrScene;
        if (Application.CanStreamedLevelBeLoaded(otherScene) &&
            GUILayout.Button(inXr ? "Back to plain scene" : "Switch to XR scene", GUILayout.Height(36)))
            SceneManager.LoadScene(otherScene);

        GUI.enabled = !_busy && _tts.IsReady;
        if (GUILayout.Button("Run benchmark", GUILayout.Height(48))) Run(1);
        if (GUILayout.Button($"Stress test ({StressRounds} rounds, checks heating)", GUILayout.Height(36))) Run(StressRounds);
        GUI.enabled = true;

        _scroll = GUILayout.BeginScrollView(_scroll);
        foreach (string entry in _report) GUILayout.Label(entry);
        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }

    private void OnDestroy()
    {
        _tts.Dispose();
        if (_instance == this) _instance = null;
    }
}
