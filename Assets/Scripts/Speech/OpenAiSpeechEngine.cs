using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpenAI;
using UnityEngine;

/// <summary>OpenAI's online voices, through the scene's <see cref="OpenAITTSManager"/>.</summary>
public class OpenAiSpeechEngine : ISpeechEngine
{
    private readonly Func<OpenAITTSManager> _manager;

    /// <summary>
    /// Only the six voices the tts-1 models accept (the newer ones fail with a 400). Brightness is a subjective order
    /// within each gender, deepest first; alloy is neutral and is listed with the female voices.
    /// </summary>
    public IReadOnlyList<EngineVoice> Voices { get; } = new[]
    {
        new EngineVoice(Voice.Onyx,    CharacterGender.Male,   0),
        new EngineVoice(Voice.Fable,   CharacterGender.Male,   1),
        new EngineVoice(Voice.Echo,    CharacterGender.Male,   2),
        new EngineVoice(Voice.Shimmer, CharacterGender.Female, 0),
        new EngineVoice(Voice.Nova,    CharacterGender.Female, 1),
        new EngineVoice(Voice.Alloy,   CharacterGender.Female, 2)
    };

    public OpenAiSpeechEngine(Func<OpenAITTSManager> manager) => _manager = manager;

    public string Name => "openai";
    public string DisplayName => "OpenAI (online)";
    public bool IsOnDevice => false;
    public bool IsPlaying => _manager() is OpenAITTSManager m && m.IsPlaying;

    /// <summary>A voice from another engine would be rejected by the service, so it falls back to the default voice.</summary>
    private Voice Usable(Voice voice) => voice != null && Voices.Any(v => v.Voice.Id == voice.Id) ? voice : null;

    public async Task<bool> SpeakAsync(string text, Voice voice, float pitch, float speed)
    {
        OpenAITTSManager m = _manager();
        if (m == null)
        {
            Debug.LogWarning("TTSManager: OpenAITTSManager not found. Add it to an active GameObject in scene.");
            return false;
        }
        m.SetSpeed(speed);
        await m.SpeakAsync(text, Usable(voice), pitch);
        return true;
    }

    public async Task<(AudioClip clip, string cachePath)> SynthesizeAsync(string text, Voice voice, float speed, bool save)
    {
        OpenAITTSManager m = _manager();
        if (m == null) return (null, null);
        m.SetSpeed(speed);
        return await m.SynthesizeAsync(text, Usable(voice));
    }

    public void PlayClip(AudioClip clip, float pitch) => _manager()?.PlayClip(clip, pitch);

    public void Stop() => _manager()?.Stop();
}
