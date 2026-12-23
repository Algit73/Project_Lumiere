using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using OpenAI;
using PonyuDev.SherpaOnnx.Common.Platform;
using PonyuDev.SherpaOnnx.Tts;
using PonyuDev.SherpaOnnx.Tts.Config;
using PonyuDev.SherpaOnnx.Tts.Data;
using PonyuDev.SherpaOnnx.Tts.Engine;
using UnityEngine;

/// <summary>
/// On-device speech with the Kitten model (sherpa-onnx), used through <see cref="TTSManager"/>.
/// Uses the active profile under Project Settings > Sherpa-ONNX > TTS. A line is split into pieces and
/// each piece is generated while the previous one plays, one generation at a time.
/// </summary>
public class KittenTtsProvider : MonoBehaviour, ISpeechEngine
{
    private const int MaxPieceLength = 60;
    private const int StartupTimeoutMs = 60000;   // model load + warm-up
    private const int GenerateTimeoutMs = 20000;  // one piece of a line

    private readonly ITtsService _tts = new TtsService();
    private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);
    private AudioSource _audio;
    private Task<bool> _ready;
    private int _sequence;      // bumped by Speak/Stop so a superseded line stops quietly
    private int _liveRequests;  // background pre-synthesis waits while a line is being spoken
    private bool _speaking;
    private bool _broken;       // a generation hung; use another voice for the rest of the session

    public string Name => "kitten";
    public string DisplayName => "On device (Kitten)";
    public bool IsOnDevice => true;

    /// <summary>
    /// The eight voices of Kitten mini 0.8. Even numbers are male and odd numbers female (measured: each even voice
    /// is lower than its odd partner). Brightness is the measured pitch order within each gender, deepest first.
    /// </summary>
    public IReadOnlyList<EngineVoice> Voices { get; } = new[]
    {
        new EngineVoice(new Voice("kitten-2"), CharacterGender.Male,   0), // ~135 Hz, clearly deep
        new EngineVoice(new Voice("kitten-0"), CharacterGender.Male,   1), // ~214 Hz
        new EngineVoice(new Voice("kitten-4"), CharacterGender.Male,   2), // ~227 Hz
        new EngineVoice(new Voice("kitten-6"), CharacterGender.Male,   3), // ~229 Hz
        new EngineVoice(new Voice("kitten-5"), CharacterGender.Female, 0), // ~238 Hz
        new EngineVoice(new Voice("kitten-3"), CharacterGender.Female, 1), // ~240 Hz
        new EngineVoice(new Voice("kitten-1"), CharacterGender.Female, 2), // ~261 Hz
        new EngineVoice(new Voice("kitten-7"), CharacterGender.Female, 3)  // ~273 Hz, brightest
    };

    public void PlayClip(AudioClip clip, float pitch)
    {
        if (clip == null || _audio == null) return;
        Stop();
        _audio.pitch = pitch;
        _audio.clip = clip;
        _audio.Play();
    }

    public bool IsPlaying => _speaking || (_audio != null && _audio.isPlaying);

    private void Awake()
    {
        _audio = gameObject.AddComponent<AudioSource>();
        _audio.playOnAwake = false;
        _ready = InitializeAsync();
    }

    private async Task<bool> InitializeAsync()
    {
        try
        {
            TtsSettingsData settings = await TtsSettingsLoader.LoadAsync(null, destroyCancellationToken);
            TtsProfile profile = TtsSettingsLoader.GetActiveProfile(settings);
            if (profile == null || profile.modelType != TtsModelType.Kitten)
            {
                Debug.LogWarning("[KittenTts] The active TTS profile is not a Kitten model.");
                return false;
            }
            if (!await ProfileSourceResolver.EnsureLocalReadyAsync(profile, "tts-models", nameof(KittenTtsProvider),
                                                                   null, destroyCancellationToken))
                return false;

            // A missing file crashes the whole app inside the native library, so check first.
            string dir = TtsModelPathResolver.GetModelDirectory(profile.profileName, profile.modelSource);
            foreach (string file in new[] { profile.kittenModel, profile.kittenVoices, profile.kittenTokens })
            {
                if (!string.IsNullOrEmpty(file) && File.Exists(Path.Combine(dir, file))) continue;
                Debug.LogWarning($"[KittenTts] Model file '{file}' is missing in {dir}.");
                return false;
            }

            await _tts.InitializeAsync(null, destroyCancellationToken);
            if (!_tts.IsReady) return false;

            // The first generation is much slower than later ones, so spend it on a silent line.
            Debug.Log("[KittenTts] Warming up...");
            using (TtsResult warm = await GenerateAsync("Ready.", 0, 1f, background: false))
                if (warm == null) return false;
            Debug.Log($"[KittenTts] Ready: {profile.profileName}");
            return true;
        }
        catch (OperationCanceledException) { return false; }
        catch (Exception e)
        {
            Debug.LogWarning("[KittenTts] Could not start: " + e.Message);
            return false;
        }
    }

    /// <summary>True once the model is loaded; false if loading failed or took too long.</summary>
    private async Task<bool> WaitReadyAsync()
    {
        if (_broken) return false;
        Task finished = await Task.WhenAny(_ready, Task.Delay(StartupTimeoutMs));
        if (finished == _ready) return await _ready;
        Debug.LogWarning("[KittenTts] The model did not finish loading in time.");
        _broken = true;
        return false;
    }

    /// <summary>
    /// Speaks a line, replacing whatever this provider was saying. Returns false only if nothing could be
    /// spoken, so the caller can fall back to another voice.
    /// </summary>
    public async Task<bool> SpeakAsync(string text, Voice voice, float pitch, float speed)
    {
        Stop();
        int sequence = _sequence;
        _speaking = true;
        _liveRequests++;
        bool spoke = false;
        try
        {
            if (!await WaitReadyAsync()) return false;

            foreach (string piece in Split(text))
            {
                if (sequence != _sequence) return true;
                using TtsResult result = await GenerateAsync(piece, SpeakerIdFor(voice), speed, background: false);
                if (result == null || !result.IsValid) return spoke;

                // Wait for the previous piece to finish before starting this one.
                while (sequence == _sequence && _audio.isPlaying)
                    await Awaitable.NextFrameAsync(destroyCancellationToken);
                if (sequence != _sequence) return true;

                AudioClip clip = result.ToAudioClip("kitten");
                _audio.pitch = pitch;
                _audio.clip = clip;
                _audio.Play();
                Destroy(clip, clip.length / Mathf.Max(0.1f, pitch) + 1f);
                spoke = true;
            }
            return true;
        }
        catch (OperationCanceledException) { return true; }
        catch (Exception e)
        {
            Debug.LogWarning("[KittenTts] Speaking failed: " + e.Message);
            return spoke;
        }
        finally
        {
            _liveRequests--;
            if (sequence == _sequence) _speaking = false;
        }
    }

    /// <summary>Generates a whole line without playing it, and saves it as a WAV file.</summary>
    public async Task<(AudioClip clip, string cachePath)> SynthesizeAsync(string text, Voice voice, float speed, bool save)
    {
        try
        {
            if (!await WaitReadyAsync()) return (null, null);

            var samples = new List<float>();
            int sampleRate = 0;
            foreach (string piece in Split(text))
            {
                using TtsResult result = await GenerateAsync(piece, SpeakerIdFor(voice), speed, background: true);
                if (result == null || !result.IsValid) return (null, null);
                sampleRate = result.SampleRate;
                samples.AddRange(result.Samples);
            }
            if (samples.Count == 0) return (null, null);

            float[] data = samples.ToArray();
            AudioClip clip = AudioClip.Create("kitten", data.Length, 1, sampleRate, false);
            clip.SetData(data, 0);

            if (!save) return (clip, null);

            string folder = Path.Combine(Application.temporaryCachePath, "KittenTts");
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, Guid.NewGuid().ToString("N") + ".wav");
            WriteWav(path, data, sampleRate);
            return (clip, path);
        }
        catch (OperationCanceledException) { return (null, null); }
        catch (Exception e)
        {
            Debug.LogWarning("[KittenTts] Pre-synthesis failed: " + e.Message);
            return (null, null);
        }
    }

    public void Stop()
    {
        _sequence++;
        _speaking = false;
        if (_audio != null) _audio.Stop();
    }

    private async Task<TtsResult> GenerateAsync(string text, int speaker, float speed, bool background)
    {
        while (background && _liveRequests > 0)
            await Awaitable.NextFrameAsync(destroyCancellationToken);
        if (_broken) return null;

        await _gate.WaitAsync(destroyCancellationToken);
        if (_broken) { _gate.Release(); return null; }

        var timer = System.Diagnostics.Stopwatch.StartNew();
        Task<TtsResult> job = _tts.GenerateAsync(text, speed, speaker, destroyCancellationToken);
        Task finished = await Task.WhenAny(job, Task.Delay(GenerateTimeoutMs));
        if (finished != job)
        {
            // The native call cannot be cancelled. Keep the gate closed so nothing else enters the engine.
            Debug.LogWarning($"[KittenTts] Generation did not finish after {GenerateTimeoutMs} ms; using another voice.");
            _broken = true;
            return null;
        }

        try
        {
            TtsResult result = await job;
            Debug.Log($"[KittenTts] {text.Length} chars in {timer.ElapsedMilliseconds} ms");
            return result;
        }
        finally { _gate.Release(); }
    }

    /// <summary>
    /// Speaker number for a voice: "kitten-N" is speaker N. Anything else (a voice from another engine, or none)
    /// gets a fixed neutral speaker rather than a surprise.
    /// </summary>
    public static int SpeakerIdFor(Voice voice)
    {
        const string prefix = "kitten-";
        string id = voice?.Id;
        if (id != null && id.StartsWith(prefix) && int.TryParse(id.Substring(prefix.Length), out int n) && n >= 0 && n < 8)
            return n;
        return 1;
    }

    /// <summary>Splits at sentence ends, and splits long sentences again at commas, colons and semicolons.</summary>
    private static List<string> Split(string text)
    {
        var pieces = new List<string>();
        foreach (string sentence in Regex.Split(text.Trim(), @"(?<=[.!?])\s+"))
        {
            if (sentence.Length <= MaxPieceLength) pieces.Add(sentence);
            else pieces.AddRange(Regex.Split(sentence, @"(?<=[,;:])\s+"));
        }
        pieces.RemoveAll(string.IsNullOrWhiteSpace);
        return pieces;
    }

    private static void WriteWav(string path, float[] samples, int sampleRate)
    {
        using var writer = new BinaryWriter(File.Create(path));
        int bytes = samples.Length * 2;
        writer.Write("RIFF".ToCharArray());
        writer.Write(36 + bytes);
        writer.Write("WAVEfmt ".ToCharArray());
        writer.Write(16);
        writer.Write((short)1);       // PCM
        writer.Write((short)1);       // mono
        writer.Write(sampleRate);
        writer.Write(sampleRate * 2); // bytes per second
        writer.Write((short)2);       // block align
        writer.Write((short)16);      // bits per sample
        writer.Write("data".ToCharArray());
        writer.Write(bytes);
        foreach (float sample in samples)
            writer.Write((short)(Mathf.Clamp(sample, -1f, 1f) * short.MaxValue));
    }

    private void OnDestroy()
    {
        // Disposing while the native engine is generating crashes the editor, so only dispose when it is idle.
        if (_gate.Wait(0)) _tts.Dispose();
        else Debug.LogWarning("[KittenTts] Engine was busy at shutdown; leaving it loaded.");
    }
}
