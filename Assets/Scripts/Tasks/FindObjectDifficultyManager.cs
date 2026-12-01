using System;
using System.Collections.Generic;

/// <summary>Difficulty level for the Find Object task.</summary>
public enum FindObjectDifficulty
{
    Easy,
    Medium,
    Hard
}

/// <summary>Per-difficulty tunables — read by the AI prompt builder (vocabulary/story length) and
/// by gameplay (how many wrong taps before the glow-reveal hint unlocks).</summary>
[Serializable]
public struct FindObjectDifficultySettings
{
    public int wrongAttemptsForHint;
    public int maxStoryLines;

    /// <summary>Plain-language instruction fed into the AI prompt — see KitchenFindGame (item 4
    /// of the roadmap; not consumed yet as of this struct's introduction).</summary>
    public string vocabularyGuidance;
}

/// <summary>
/// Shared, runtime-changeable difficulty state for the Find Object task — the single source of
/// truth both the AI prompt builder and the demo/config panel (roadmap items 4 and 6) read from
/// and write to. Deliberately a plain static singleton, not a ScriptableObject asset: the whole
/// point is for a presenter to change it live during a demo, not to author it once at design time.
/// Not persisted across app restarts — always starts at <see cref="FindObjectDifficulty.Medium"/>.
/// </summary>
public static class FindObjectDifficultyManager
{
    public static FindObjectDifficulty Current { get; private set; } = FindObjectDifficulty.Medium;

    /// <summary>Fired whenever <see cref="Current"/> changes — drive a UI indicator from this.</summary>
    public static event Action OnDifficultyChanged;

    private static readonly Dictionary<FindObjectDifficulty, FindObjectDifficultySettings> Table = new()
    {
        [FindObjectDifficulty.Easy] = new FindObjectDifficultySettings
        {
            wrongAttemptsForHint = 5,
            maxStoryLines        = 5,
            vocabularyGuidance   = "Use very simple, short sentences and common everyday words."
        },
        [FindObjectDifficulty.Medium] = new FindObjectDifficultySettings
        {
            wrongAttemptsForHint = 3,
            maxStoryLines        = 4,
            vocabularyGuidance   = "Use clear, moderately descriptive language."
        },
        [FindObjectDifficulty.Hard] = new FindObjectDifficultySettings
        {
            wrongAttemptsForHint = 2,
            maxStoryLines        = 3,
            vocabularyGuidance   = "Use richer vocabulary, subtler clues, and more complex sentences."
        },
    };

    public static FindObjectDifficultySettings CurrentSettings => Table[Current];

    public static void SetDifficulty(FindObjectDifficulty difficulty)
    {
        if (Current == difficulty) return;
        Current = difficulty;
        OnDifficultyChanged?.Invoke();
    }
}
