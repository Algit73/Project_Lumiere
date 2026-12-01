using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// One pre-recorded clip for a single OpenAI TTS voice (see CharacterVoiceMap / OpenAI.Voice).
/// </summary>
[Serializable]
public class VoiceClip
{
    [Tooltip("OpenAI voice id this clip was recorded in — must match OpenAI.Voice.Id exactly " +
             "(e.g. \"alloy\", \"nova\", \"fable\").")]
    public string voiceId;
    public AudioClip clip;
}

/// <summary>
/// A single short filler phrase (e.g. "Hmmmm", "nice try") with one pre-recorded clip per
/// character voice, so every character's filler speech matches their own TTS voice instead of
/// one fixed narrator voice.
/// </summary>
[Serializable]
public class FillerPhrase
{
    [Tooltip("Short phrase text, e.g. \"Hmmmm\" or \"let's see\".")]
    public string text;

    [Tooltip("One clip per voice. Generate via generate_filler_audio.py, then " +
             "Tools > Lumiere > Auto-Assign Filler Phrase Clips.")]
    public List<VoiceClip> voiceClips = new List<VoiceClip>();

    /// <summary>Returns the clip recorded for <paramref name="voiceId"/>, or — if that exact
    /// voice wasn't generated for this phrase — whatever clip IS available, rather than silence.</summary>
    public AudioClip GetClip(string voiceId)
    {
        if (voiceClips == null || voiceClips.Count == 0) return null;

        if (!string.IsNullOrEmpty(voiceId))
        {
            foreach (VoiceClip vc in voiceClips)
                if (string.Equals(vc.voiceId, voiceId, StringComparison.OrdinalIgnoreCase) && vc.clip != null)
                    return vc.clip;
        }

        foreach (VoiceClip vc in voiceClips)
            if (vc.clip != null) return vc.clip;
        return null;
    }
}

/// <summary>
/// Four pools of short phrases, stitched together at playback into one longer filler line — e.g.
/// "Hmmmm... nice try... we're not far... let's try again." Long enough to actually cover the
/// real API round-trip (the old single-sentence fillers were too short, leaving a dead gap with no
/// indicator before the real response arrived — see SpeechBubbleUI.PlayStitchedFiller()).
/// </summary>
[Serializable]
public class FillerPhraseSet
{
    public List<FillerPhrase> part1 = new List<FillerPhrase>(); // acknowledgment: "Hmmmm", "Let's see", "OK"
    public List<FillerPhrase> part2 = new List<FillerPhrase>(); // reaction: "I see", "nice try", "interesting"
    public List<FillerPhrase> part3 = new List<FillerPhrase>(); // status: "we're not far", "it's still not there"
    public List<FillerPhrase> part4 = new List<FillerPhrase>(); // transition: "let's try again", "let me explain again"

    /// <summary>Picks one random phrase from each non-empty part, in order.</summary>
    public List<FillerPhrase> PickRandomPhrases()
    {
        var result = new List<FillerPhrase>(4);
        AddRandom(result, part1);
        AddRandom(result, part2);
        AddRandom(result, part3);
        AddRandom(result, part4);
        return result;
    }

    private static void AddRandom(List<FillerPhrase> into, List<FillerPhrase> from)
    {
        if (from == null || from.Count == 0) return;
        into.Add(from[UnityEngine.Random.Range(0, from.Count)]);
    }
}

/// <summary>
/// Bank of stitchable filler phrases for Find Object's wrong-guess and hint-request reactions.
/// Replaces FillerLineBankSO's flat pre-written sentences — see FillerPhraseSet for why (longer,
/// more natural, per-character-voice fillers instead of short single-voice ones).
/// Create via <b>Assets › Create › Lumiere › Filler Phrase Bank</b>.
/// </summary>
[CreateAssetMenu(fileName = "FillerPhraseBank", menuName = "Lumiere/Filler Phrase Bank")]
public class FillerPhraseBankSO : ScriptableObject
{
    [Tooltip("Stitched together on a wrong tap.")]
    public FillerPhraseSet wrongGuessPhrases = new FillerPhraseSet();

    [Tooltip("Stitched together right after a hint/reveal is requested.")]
    public FillerPhraseSet hintPhrases = new FillerPhraseSet();
}
