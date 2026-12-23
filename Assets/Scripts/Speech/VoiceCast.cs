using System;
using System.Collections.Generic;
using System.Linq;
using OpenAI;

/// <summary>
/// Gives every character one fixed voice per speech engine, chosen from the engine's own voice list by the
/// character's gender and age, and different from the other characters' voices whenever the engine has enough.
/// This is the single source of "who sounds like what": every path that speaks asks here, so a character sounds
/// the same everywhere (story, hints, fillers, answers), and a new engine only has to describe its voices.
/// </summary>
public static class VoiceCast
{
    private static CharacterProfileSO _registry;
    private static readonly Dictionary<string, Voice> Assigned = new Dictionary<string, Voice>();

    /// <summary>Set the character list once it is known. Voices are assigned in this list's order.</summary>
    public static void Initialize(CharacterProfileSO registry)
    {
        if (registry == null || registry == _registry) return;
        _registry = registry;
        Assigned.Clear();
    }

    /// <summary>The voice for this character on the selected engine.</summary>
    public static Voice Resolve(CharacterProfile profile)
    {
        ISpeechEngine engine = TTSManager.Manager != null ? TTSManager.Manager.ActiveEngine : null;
        return engine == null ? Voice.Alloy : Resolve(profile, engine);
    }

    public static Voice Resolve(CharacterProfile profile, ISpeechEngine engine)
    {
        if (engine.Voices.Count == 0) return Voice.Alloy;
        if (profile == null) return engine.Voices[0].Voice;

        string key = engine.Name + "|" + profile.characterID;
        if (!Assigned.TryGetValue(key, out Voice voice))
        {
            AssignAll(engine, profile);
            if (!Assigned.TryGetValue(key, out voice)) voice = engine.Voices[0].Voice;
        }
        return voice;
    }

    private static void AssignAll(ISpeechEngine engine, CharacterProfile requested)
    {
        var members = new List<CharacterProfile>();
        if (_registry != null && _registry.characters != null) members.AddRange(_registry.characters);
        if (!members.Contains(requested)) members.Add(requested);

        // People first, so a pet never takes the voice a person with the same age and gender would have had.
        var ordered = members.Where(IsHuman).Concat(members.Where(m => !IsHuman(m)));
        var used = new HashSet<string>();
        foreach (CharacterProfile member in ordered)
        {
            Voice voice = Pick(engine, member, used);
            Assigned[engine.Name + "|" + member.characterID] = voice;
            used.Add(voice.Id);
        }
    }

    private static bool IsHuman(CharacterProfile p) => p.creatureType == CreatureType.Human;

    private static Voice Pick(ISpeechEngine engine, CharacterProfile profile, HashSet<string> used)
    {
        // Gender decides the group. With none given, any voice of the engine will do.
        List<EngineVoice> group = engine.Voices
            .Where(v => profile.gender == CharacterGender.Unspecified || v.Gender == profile.gender)
            .OrderBy(v => v.Gender).ThenBy(v => v.Brightness).ToList();
        if (group.Count == 0) group = engine.Voices.ToList();

        // Age decides where in the group: oldest = deepest, youngest = brightest.
        float target = profile.ageRange switch
        {
            CharacterAgeRange.Senior => 0f,
            CharacterAgeRange.Adult  => 0.15f,
            CharacterAgeRange.Teen   => 0.6f,
            _                        => 1f
        };

        List<EngineVoice> free = group.Where(v => !used.Contains(v.Voice.Id)).ToList();
        if (free.Count == 0) free = group; // more characters than voices: share, keeping the best fit

        return free.OrderBy(v => Math.Abs(Position(group, v) - target)).First().Voice;
    }

    /// <summary>0 for the first voice of the group, 1 for the last.</summary>
    private static float Position(List<EngineVoice> group, EngineVoice v)
    {
        if (group.Count <= 1) return 0f;
        return group.FindIndex(g => g.Voice.Id == v.Voice.Id) / (float)(group.Count - 1);
    }
}
