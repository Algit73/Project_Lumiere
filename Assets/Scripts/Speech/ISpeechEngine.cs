using System.Collections.Generic;
using System.Threading.Tasks;
using OpenAI;
using UnityEngine;

/// <summary>One voice an engine can speak with, described well enough to give each character a fitting, distinct one.</summary>
public readonly struct EngineVoice
{
    /// <summary>Token passed to the engine. Its <c>Id</c> is meaningful only to that engine.</summary>
    public readonly Voice Voice;
    /// <summary>Which characters it suits. Never <see cref="CharacterGender.Unspecified"/>.</summary>
    public readonly CharacterGender Gender;
    /// <summary>Order within its gender, deepest/oldest-sounding first (0), brightest/youngest-sounding last.</summary>
    public readonly int Brightness;

    public EngineVoice(Voice voice, CharacterGender gender, int brightness)
    {
        Voice = voice; Gender = gender; Brightness = brightness;
    }
}

/// <summary>
/// A speech engine, online or on-device. <see cref="TTSManager"/> routes every line through the selected one, so
/// supporting another model means implementing this and registering it with <see cref="TTSManager.RegisterEngine"/>.
/// </summary>
public interface ISpeechEngine
{
    /// <summary>Stable key, stored in the settings.</summary>
    string Name { get; }
    string DisplayName { get; }
    /// <summary>Runs without internet. Decides, for example, which filler clips can be used.</summary>
    bool IsOnDevice { get; }
    bool IsPlaying { get; }

    /// <summary>The voices <see cref="VoiceCast"/> chooses from when giving characters their voices.</summary>
    IReadOnlyList<EngineVoice> Voices { get; }

    /// <summary>Speaks a line, replacing whatever this engine was saying. False if it could not speak at all.</summary>
    Task<bool> SpeakAsync(string text, Voice voice, float pitch, float speed);

    /// <summary>Generates a line without playing it. <paramref name="save"/> asks for an audio file too (path in the result).</summary>
    Task<(AudioClip clip, string cachePath)> SynthesizeAsync(string text, Voice voice, float speed, bool save);

    /// <summary>Plays a clip made by <see cref="SynthesizeAsync"/>.</summary>
    void PlayClip(AudioClip clip, float pitch);

    void Stop();
}
