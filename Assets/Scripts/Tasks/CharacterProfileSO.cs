using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Broad age bracket for a character — drives both AI prompt tone and voice selection.</summary>
public enum CharacterAgeRange
{
    Child,
    Teen,
    Adult,
    Senior
}

/// <summary>Voice/pronoun gender for a character — drives voice selection (§2 of the character
/// metadata work). Unspecified falls back to a neutral default voice.</summary>
public enum CharacterGender
{
    Unspecified,
    Male,
    Female
}

/// <summary>What kind of creature this character is. Covers the common cases directly;
/// <see cref="CharacterProfile.creatureDetail"/> holds specifics for <see cref="OtherAnimal"/>
/// (e.g. "rabbit", "parrot") since this isn't meant to be an exhaustive species list.</summary>
public enum CreatureType
{
    Human,
    Cat,
    Dog,
    OtherAnimal
}

/// <summary>
/// Data for a single NPC character in the Lumiere system.
///
/// <c>characterID</c> is the link key — it must exactly match the
/// <c>CharacterAgent.characterID</c> field set on the NPC's GameObject in the scene.
/// </summary>
[Serializable]
public class CharacterProfile
{
    [Tooltip("Unique ID that must match CharacterAgent.characterID on the NPC in the scene.")]
    public string characterID;

    [Tooltip("Display name used in AI prompts and the speech bubble header (e.g. 'Layla').")]
    public string displayName;

    [Header("Identity (drives AI prompt tone and voice selection)")]
    [Tooltip("Broad age bracket (e.g. a grandparent vs. a young child) — shapes both how the AI " +
             "writes this character and which TTS voice is picked for it.")]
    public CharacterAgeRange ageRange = CharacterAgeRange.Adult;

    public CharacterGender gender = CharacterGender.Unspecified;

    [Tooltip("What kind of creature this is. Pick OtherAnimal and fill in creatureDetail for " +
             "anything not directly listed (e.g. 'rabbit').")]
    public CreatureType creatureType = CreatureType.Human;

    [Tooltip("Only used when creatureType is OtherAnimal — free text, e.g. 'rabbit', 'parrot'.")]
    public string creatureDetail;

    [Tooltip("Brief bio sent to the AI as personality context " +
             "(e.g. 'A friendly baker who loves teaching new recipes').")]
    [TextArea(2, 4)]
    public string bio;

    [Tooltip("Latest narrative update for this character — written by the AI after each session " +
             "and stored here so future sessions can build on it. Leave blank initially.")]
    [TextArea(2, 4)]
    public string lastUpdate;

    /// <summary>Human-readable creature label for prompts/logging — e.g. "Dog" or "rabbit" (from
    /// creatureDetail) rather than the generic "OtherAnimal" enum name.</summary>
    public string CreatureLabel =>
        creatureType == CreatureType.OtherAnimal && !string.IsNullOrWhiteSpace(creatureDetail)
            ? creatureDetail
            : creatureType.ToString();
}

/// <summary>
/// ScriptableObject that acts as the single unified registry of all NPC characters.
///
/// Create one asset via <b>Assets › Create › Lumiere › Character Registry</b> and assign
/// it to the <c>FindObjectTask.characterRegistry</c> field in each scene.
///
/// At runtime the registry is looked up by <c>characterID</c>, which must match the
/// <c>CharacterAgent.characterID</c> set on the NPC GameObject.
/// </summary>
[CreateAssetMenu(fileName = "CharacterRegistry", menuName = "Lumiere/Character Registry")]
public class CharacterProfileSO : ScriptableObject
{
    [Tooltip("All known characters. Add one entry per NPC that participates in tasks.")]
    public List<CharacterProfile> characters = new List<CharacterProfile>();

    /// <summary>
    /// Returns the profile whose <c>characterID</c> matches the given ID,
    /// or <c>null</c> if not found.
    /// </summary>
    public CharacterProfile GetProfile(string characterID)
    {
        if (string.IsNullOrEmpty(characterID)) return null;
        return characters.Find(p =>
            string.Equals(p.characterID, characterID, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Writes the AI-generated <paramref name="lastUpdate"/> back to the in-memory profile
    /// so subsequent sessions in the same Play session see the updated text.
    /// (Does not persist to disk — use a separate save mechanism for that.)
    /// </summary>
    public void SetLastUpdate(string characterID, string lastUpdate)
    {
        CharacterProfile p = GetProfile(characterID);
        if (p != null) p.lastUpdate = lastUpdate;
    }
}
