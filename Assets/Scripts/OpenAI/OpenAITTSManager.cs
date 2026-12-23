using System;
using System.Threading;
using System.Threading.Tasks;
using OpenAI;
using OpenAI.Audio;
using OpenAI.Models;
using UnityEngine;

// NOTE: we deliberately call AudioEndpoint.GetSpeechAsync() directly instead of the
// obsolete CreateSpeechAsync()/CreateSpeechStreamAsync() wrappers. Those wrappers pass a
// non-null internal callback into GetSpeechAsync() even when the caller wants no streaming
// callback, which forces the request into PCM streaming mode and then does
// `partialClipCallback.Invoke(...)` on the caller's null Action — an SDK bug that throws an
// unhandled NullReferenceException deep in an unawaited continuation (and appears to also
// leak the SpeechClip's native buffers, since disposal never runs on that failure path).

public class OpenAITTSManager : MonoBehaviour
{
    [Header("OpenAI Config (optional)")]
    [SerializeField] private OpenAIConfiguration configuration;

    [Header("Voice Settings")]
    [SerializeField] private SpeechVoice voice = SpeechVoice.Nova;
    [SerializeField] private bool useHighDefinitionModel = true;
    [SerializeField] private SpeechResponseFormat responseFormat = SpeechResponseFormat.MP3;
    [SerializeField, Range(0.25f, 4f)] private float speed = 1.0f;

    [Header("Startup")]
    [SerializeField] private bool playOnStart;
    [SerializeField, TextArea(2, 5)] private string startupText = "Hello, welcome. This is Lumiere!";

    private OpenAIClient client;
    private AudioSource audioSource;
    private CancellationTokenSource ttsCts;

    /// <summary>
    /// True from the moment <see cref="Speak"/>/<see cref="SpeakAsync"/> is called until playback
    /// actually finishes — covers the network round-trip BEFORE <c>AudioSource.Play()</c> is
    /// reached, not just the time the clip is actually playing. Without this, <see cref="IsPlaying"/>
    /// reads false for the whole fetch (often 1-3+ seconds), so anything waiting on "!IsPlaying"
    /// to mean "done speaking" falls through instantly instead of waiting for speech to even start.
    /// </summary>
    private bool _isFetching;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        client = configuration != null ? new OpenAIClient(configuration) : new OpenAIClient();
    }

    private void Start()
    {
        if (playOnStart && !string.IsNullOrWhiteSpace(startupText))
        {
            Speak(startupText);
        }
    }

    private void OnDestroy()
    {
        ttsCts?.Cancel();
        ttsCts?.Dispose();
        ttsCts = null;
    }

    /// <param name="voiceOverride">Per-call voice (see <see cref="CharacterVoiceMap"/>) — falls back to the Inspector-configured default <see cref="voice"/> when null.</param>
    /// <param name="pitch">Applied to the AudioSource at playback (not baked into the synthesized audio) — used to give non-human characters an animal-ish voice.</param>
    public void Speak(string text, Voice voiceOverride = null, float pitch = 1f)
    {
        _ = SpeakAsync(text, voiceOverride, pitch);
    }

    /// <summary>
    /// Changes the speech rate for all subsequent Speak() calls.
    /// Speed is clamped to the OpenAI-supported range [0.25, 4.0].
    /// </summary>
    public void SetSpeed(float newSpeed)
    {
        speed = Mathf.Clamp(newSpeed, 0.25f, 4f);
    }

    /// <summary>True while fetching speech audio (live SpeakAsync in flight) or while it's actually playing.</summary>
    public bool IsPlaying => _isFetching || (audioSource != null && audioSource.isPlaying);

    /// <summary>Cancels a line being fetched and stops playback.</summary>
    public void Stop()
    {
        ttsCts?.Cancel();
        if (audioSource != null) audioSource.Stop();
    }

    /// <summary>
    /// Synthesizes speech audio WITHOUT playing it, for background pre-warming
    /// (see <see cref="FindObjectSessionPool"/>). Returns the decoded clip plus the
    /// SDK's on-disk cache path (mp3) so the caller can copy it into persistent storage.
    /// </summary>
    /// <param name="voiceOverride">Per-call voice (see <see cref="CharacterVoiceMap"/>) — falls back to the Inspector-configured default <see cref="voice"/> when null. Baked into the synthesized audio, unlike pitch.</param>
    public async Task<(AudioClip clip, string cachePath)> SynthesizeAsync(string text, Voice voiceOverride = null)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            Debug.LogWarning("OpenAI TTS: text is empty.");
            return (null, null);
        }

        try
        {
            var model = useHighDefinitionModel ? Model.TTS_1HD : Model.TTS_1;
            var request = new SpeechRequest(text, model: model, voice: voiceOverride ?? (Voice)voice,
                responseFormat: responseFormat, speed: speed);
            using var speechClip = await client.AudioEndpoint.GetSpeechAsync(request);
            return (speechClip?.AudioClip, speechClip?.CachePath);
        }
        catch (Exception ex)
        {
            Debug.LogError($"OpenAI TTS synth error: {ex.Message}");
            return (null, null);
        }
    }

    /// <summary>Plays a previously synthesized clip (e.g. from <see cref="SynthesizeAsync"/>) through this manager's AudioSource.</summary>
    /// <param name="pitch">Applied at playback — see <see cref="Speak"/>.</param>
    public void PlayClip(AudioClip clip, float pitch = 1f)
    {
        if (clip == null || audioSource == null) return;
        audioSource.pitch = pitch;
        audioSource.clip = clip;
        audioSource.Play();
    }

    public async Task SpeakAsync(string text, Voice voiceOverride = null, float pitch = 1f)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            Debug.LogWarning("OpenAI TTS: text is empty.");
            return;
        }

        // Set synchronously, before the first await, so IsPlaying already reads true on the very
        // next frame after Speak() is called — not just once the fetch finishes.
        _isFetching = true;
        try
        {
            ttsCts?.Cancel();
            ttsCts?.Dispose();
            ttsCts = new CancellationTokenSource();

            var model = useHighDefinitionModel ? Model.TTS_1HD : Model.TTS_1;
            var request = new SpeechRequest(text, model: model, voice: voiceOverride ?? (Voice)voice,
                responseFormat: responseFormat, speed: speed);

            using var speechClip = await client.AudioEndpoint.GetSpeechAsync(request, cancellationToken: ttsCts.Token);
            var clip = speechClip?.AudioClip;

            if (clip == null)
            {
                Debug.LogError("OpenAI TTS: received empty AudioClip.");
                return;
            }

            audioSource.pitch = pitch;
            audioSource.clip = clip;
            audioSource.Play();
        }
        catch (OperationCanceledException)
        {
            // Replaced by a newer line, or stopped.
        }
        catch (Exception ex)
        {
            Debug.LogError($"OpenAI TTS error: {ex.Message}");
        }
        finally
        {
            _isFetching = false;
        }
    }
}
