using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpenAI;
using OpenAI.Chat;
using UnityEngine;

/// <summary>One scene object the Word Naming game can ask about.</summary>
public class WordNamingItem
{
    public Interactive Interactive;
    /// <summary>GameObject name — what CommandsCenter/the HUD card slot look it up by.</summary>
    public string Key;
    public string Name;
    public string Category;
    public string Color;
    public string Description;
}

/// <summary>
/// Item selection and AI prompts for the Word Naming game. Candidates are the scene's
/// <see cref="Interactive"/> objects, preferring those whose profile carries a description
/// (Meta["description"]) since that is what makes a good clue.
/// </summary>
public static class WordNamingGame
{
    private static readonly string[] NameSuffixes = { "_Fridge", "_Stove", "_Bar", "_Table" };

    public static List<WordNamingItem> CollectItems()
    {
        Interactive[] all = Object.FindObjectsByType<Interactive>(FindObjectsSortMode.None);
        var described = new List<WordNamingItem>();
        var anyNamed  = new List<WordNamingItem>();
        var seen      = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);

        foreach (Interactive it in all)
        {
            // Card clones (HUD previews) have no Meta; skip them and anything not live in the scene.
            if (it == null || it.Meta == null || !it.gameObject.activeInHierarchy) continue;
            if (it.name.Contains("_Card")) continue;

            string name = Meta(it, "name");
            if (string.IsNullOrWhiteSpace(name)) name = CleanName(it.name);
            if (string.IsNullOrWhiteSpace(name) || !seen.Add(name)) continue;

            var item = new WordNamingItem
            {
                Interactive = it,
                Key         = it.name,
                Name        = name,
                Category    = Meta(it, "type"),
                Color       = Meta(it, "color"),
                Description = Meta(it, "description")
            };
            anyNamed.Add(item);
            if (!string.IsNullOrWhiteSpace(item.Description)) described.Add(item);
        }

        // Need a target plus at least one distractor, so fall back to every named object when too
        // few have descriptions.
        return described.Count >= 2 ? described : anyNamed;
    }

    /// <summary>Picks distractors, preferring the target's own category (similar/related items).</summary>
    public static List<WordNamingItem> PickDistractors(WordNamingItem target, List<WordNamingItem> pool, int count)
    {
        var others = pool.Where(p => p != target).OrderBy(_ => Random.value).ToList();
        var sameCategory = string.IsNullOrWhiteSpace(target.Category)
            ? new List<WordNamingItem>()
            : others.Where(p => string.Equals(p.Category, target.Category, System.StringComparison.OrdinalIgnoreCase)).ToList();

        var result = new List<WordNamingItem>(sameCategory.Take(count));
        foreach (WordNamingItem o in others)
        {
            if (result.Count >= count) break;
            if (!result.Contains(o)) result.Add(o);
        }
        return result;
    }

    /// <summary>Which version of the answer step a round uses.</summary>
    public enum Mode { ChoiceAudio, ChoiceText, Letters }

    public const int MinLetters = 3;
    public const int MaxLetters = 9;

    public static string LettersOf(string word)
        => new string(word.Where(char.IsLetter).ToArray()).ToUpperInvariant();

    public static bool CanSpell(WordNamingItem item)
    {
        int n = LettersOf(item.Name).Length;
        return n >= MinLetters && n <= MaxLetters;
    }

    public static List<Message> BuildInitialMessages(WordNamingItem target, List<WordNamingItem> distractors,
                                                     CharacterProfile character, Mode mode)
    {
        string charName     = !string.IsNullOrEmpty(character?.displayName) ? character.displayName : "Lumiere";
        string charIdentity = character == null
            ? "Adult Human"
            : $"{character.ageRange} {(character.gender == CharacterGender.Unspecified ? "" : character.gender + " ")}{character.CreatureLabel}";
        string charBio      = !string.IsNullOrEmpty(character?.bio) ? character.bio : "A friendly resident of the house";
        string others       = distractors.Count > 0 ? string.Join(", ", distractors.Select(d => d.Name)) : "(none)";
        FindObjectDifficultySettings difficulty = FindObjectDifficultyManager.CurrentSettings;
        string ending = mode == Mode.Letters
            ? "spell its name by tapping the letters on the screen in the right order"
            : "pick the right word for it from the choices and press Submit";

        string prompt =
$@"Role-play as {charName} ({charIdentity}), talking directly to a player with aphasia (a speech-therapy
word-naming game). Speak in FIRST PERSON the whole time; never say ""{charName}"" or refer to yourself in
third person. Your character: {charBio}

You are secretly thinking of ONE object and want the player to figure out its name. The object only appears
on screen after your last line. NEVER say its name or spell it.
Object: {target.Name}
Category: {Fallback(target.Category)}. Color: {Fallback(target.Color)}. Detail: {Fallback(target.Description)}.
Similar or related items (for contrast in your clues only, do not list them): {others}.

Tell it as a short story split into up to {difficulty.maxStoryLines} separate short lines (1 simple sentence each,
easy to read one at a time on screen):
- Start with WHY you are thinking of it right now (invent something plausible and different each time).
- Give clues: its color, what it is used for, where you would find it, or how it differs from similar things.
- End by inviting the player to look at it and {ending}.
{difficulty.vocabularyGuidance}
Also give 3 to 5 short keywords (single words, never the object's name) capturing the clues.

Respond ONLY with this JSON - no extra commentary, no markdown fences:
{{""lines"":[""<line 1>"",""...""],""keywords"":[""<word>"",""...""]}}";

        return new List<Message> { new Message(Role.System, prompt) };
    }

    public static Message BuildWrongMessage(WordNamingItem target, string wrongAnswer)
    {
        string prompt =
$@"The player answered ""{wrongAnswer}"", which is NOT right. Stay in first person, kind and
encouraging (never judgmental). In 1-2 short lines, say it is not quite right and give ONE new clue about the
object (a use, a color, a place, or how it differs from ""{wrongAnswer}""). Never say ""{target.Name}"".

Respond ONLY with this JSON - no extra commentary, no markdown fences:
{{""lines"":[""<line 1>"",""...""]}}";
        return new Message(Role.User, prompt);
    }

    public class Reply
    {
        public List<string> Lines;
        public List<string> Keywords;
        /// <summary>True when the AI request failed and the built-in lines were used instead.</summary>
        public bool FromFallback;
    }

    public static string SuccessLine(WordNamingItem target) => $"Yes, that's right: {target.Name}! Well done.";

    public static List<string> FallbackLines(WordNamingItem target, Mode mode) => new List<string>
    {
        "I am thinking of something special today.",
        !string.IsNullOrWhiteSpace(target.Description) ? target.Description : "It is something you can find around the house.",
        mode == Mode.Letters ? "Let me show you, then spell its name." : "Let me show you, then pick its name."
    };

    public static async Task<Reply> SendAsync(List<Message> conversation, List<string> fallbackLines)
    {
        try
        {
            string json = await new OpenAIBasics().ContinueChatAsync(conversation, OpenAIBasics.FAST_MODEL);
            if (!string.IsNullOrEmpty(json))
            {
                conversation.Add(new Message(Role.Assistant, json));
                var parsed = KitchenFindGame.ParseLinesResponse(json);
                if (parsed.Lines != null && parsed.Lines.Count > 0)
                    return new Reply { Lines = parsed.Lines, Keywords = parsed.Keywords };
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[WordNamingGame] Request failed: {e.Message}");
        }
        return new Reply { Lines = fallbackLines, FromFallback = true };
    }

    private static string Meta(Interactive it, string key)
        => it.Meta.TryGetValue(key, out string v) ? v : null;

    private static string Fallback(string s) => string.IsNullOrWhiteSpace(s) ? "(not specified)" : s;

    private static string CleanName(string goName)
    {
        string n = goName.Replace("(Clone)", "").Trim();
        foreach (string suffix in NameSuffixes)
        {
            if (n.EndsWith(suffix)) { n = n.Substring(0, n.Length - suffix.Length); break; }
        }
        return n.Replace("_", " ").Trim();
    }
}
