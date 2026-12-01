using OpenAI;

/// <summary>
/// Maps a character's identity (<see cref="CharacterProfile"/> — age range, gender, creature type)
/// to an OpenAI TTS voice and a playback pitch multiplier, so a character's spoken voice actually
/// reflects who they are instead of every NPC sharing one fixed voice.
///
/// Voice choice is a best-effort, subjective mapping — OpenAI doesn't officially label its voices
/// by age/gender, so these pairings are a starting point to retune by ear. This is the single
/// place to change if a pairing doesn't land right.
///
/// DELIBERATELY restricted to the 6 "classic" voices (alloy/echo/fable/onyx/nova/shimmer) —
/// the newer additions (ash/ballad/coral/sage/verse) 400 on the tts-1/tts-1-hd models actually used
/// by OpenAITTSManager (confirmed via generate_filler_phrase_audio.py failing on "ballad"); they're
/// only supported by other models/endpoints this project doesn't use. Fewer distinct voices means
/// some age/gender combinations necessarily share one (e.g. all Seniors use Fable) — an accepted
/// tradeoff over silently generating unplayable audio.
///
/// Pitch is applied at PLAYBACK time (AudioSource.pitch), not baked into the synthesized audio —
/// it's how non-human creature types (cat/dog/etc.) get an animal-ish voice without OpenAI TTS
/// actually supporting that. Unity's simple AudioSource couples pitch with playback speed as a
/// side effect; an acceptable tradeoff for this use, not worth a pitch-shifting DSP effect.
/// </summary>
public static class CharacterVoiceMap
{
    public static Voice GetVoice(CharacterProfile profile)
    {
        if (profile == null) return Voice.Alloy;

        return (profile.ageRange, profile.gender) switch
        {
            (CharacterAgeRange.Child, CharacterGender.Male)    => Voice.Nova,
            (CharacterAgeRange.Child, CharacterGender.Female)  => Voice.Shimmer,
            (CharacterAgeRange.Child, _)                       => Voice.Nova,

            (CharacterAgeRange.Teen, CharacterGender.Male)     => Voice.Echo,
            (CharacterAgeRange.Teen, CharacterGender.Female)   => Voice.Nova,
            (CharacterAgeRange.Teen, _)                        => Voice.Alloy,

            (CharacterAgeRange.Adult, CharacterGender.Male)    => Voice.Onyx,
            (CharacterAgeRange.Adult, CharacterGender.Female)  => Voice.Shimmer,
            (CharacterAgeRange.Adult, _)                       => Voice.Alloy,

            (CharacterAgeRange.Senior, CharacterGender.Male)   => Voice.Fable,
            (CharacterAgeRange.Senior, CharacterGender.Female) => Voice.Fable,
            (CharacterAgeRange.Senior, _)                      => Voice.Fable,

            _ => Voice.Alloy
        };
    }

    public static float GetPitch(CharacterProfile profile)
    {
        if (profile == null) return 1f;

        return profile.creatureType switch
        {
            CreatureType.Cat        => 1.35f,
            CreatureType.Dog        => 0.85f,
            CreatureType.OtherAnimal => 1.15f,
            _                        => 1f // Human
        };
    }
}
