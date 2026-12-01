using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Creates and maintains the <see cref="FillerPhraseBankSO"/> asset — the stitched, per-character-
/// voice filler system that superseded <see cref="FillerLineBankSO"/>.
///
/// Workflow:
///   1. Tools > Lumiere > Create Filler Phrase Bank Asset
///        Creates the asset pre-populated with the predefined phrase texts below (no audio yet).
///   2. Tools > Lumiere > Export Filler Phrases To JSON
///        Writes filler_phrases.json (phrase texts + the voice list) for the offline Python
///        generator (generate_filler_audio.py) to synthesize ONE clip per phrase PER VOICE.
///   3. Run generate_filler_audio.py (see Assets/Scripts/OpenAI/Tools/).
///   4. Tools > Lumiere > Auto-Assign Filler Phrase Clips
///        Matches the generated clips back onto the bank by parsing their filenames.
/// </summary>
public static class FillerPhraseBankTools
{
    private const string DefaultFolder    = "Assets/ScriptableObjects";
    private const string DefaultAssetPath = DefaultFolder + "/FillerPhraseBank.asset";
    private const string JsonExportPath   = "Assets/Scripts/OpenAI/Tools/filler_phrases.json";
    private const string AudioFolder      = "Assets/Audio/FillerPhrases";

    // Must match CharacterVoiceMap.cs's voice set — deliberately only the 6 "classic" voices
    // (ash/ballad/coral/sage/verse 400 on the tts-1/tts-1-hd models actually used by
    // OpenAITTSManager; see CharacterVoiceMap's class comment). Kept as a plain string array here
    // since the Python generator can't reference the C# enum/class.
    public static readonly string[] VoiceIds =
    {
        "alloy", "echo", "fable", "onyx", "nova", "shimmer"
    };

    // ── Predefined phrase texts (source of truth — also exported to JSON for narration) ──

    private static readonly string[] WrongPart1 = { "Hmmmm", "Oooh", "Ahaaaa", "Let's see", "OK" };
    private static readonly string[] WrongPart2 = { "I see", "Nice try", "Interesting", "Nice shot" };
    private static readonly string[] WrongPart3 = { "We're not far", "It's still not there" };
    private static readonly string[] WrongPart4 = { "Let's think again", "Let's try again", "Let me explain it again" };

    private static readonly string[] HintPart1 = { "Sure", "OK", "No problem", "Alright" };
    private static readonly string[] HintPart2 = { "Let's help", "I'll give you a hint", "Here's something" };
    private static readonly string[] HintPart3 = { "Let's narrow it down", "Let's take a closer look" };
    private static readonly string[] HintPart4 = { "Here's a clue", "Let me point you closer", "Let's figure it out together" };

    [MenuItem("Tools/Lumiere/Create Filler Phrase Bank Asset")]
    public static void CreateBankAsset()
    {
        if (AssetDatabase.LoadAssetAtPath<FillerPhraseBankSO>(DefaultAssetPath) != null)
        {
            Debug.LogWarning($"[FillerPhraseBankTools] Asset already exists at {DefaultAssetPath} — selecting it instead.");
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<FillerPhraseBankSO>(DefaultAssetPath);
            EditorGUIUtility.PingObject(Selection.activeObject);
            return;
        }

        if (!AssetDatabase.IsValidFolder(DefaultFolder))
            AssetDatabase.CreateFolder("Assets", "ScriptableObjects");

        var bank = ScriptableObject.CreateInstance<FillerPhraseBankSO>();

        bank.wrongGuessPhrases.part1 = ToPhrases(WrongPart1);
        bank.wrongGuessPhrases.part2 = ToPhrases(WrongPart2);
        bank.wrongGuessPhrases.part3 = ToPhrases(WrongPart3);
        bank.wrongGuessPhrases.part4 = ToPhrases(WrongPart4);

        bank.hintPhrases.part1 = ToPhrases(HintPart1);
        bank.hintPhrases.part2 = ToPhrases(HintPart2);
        bank.hintPhrases.part3 = ToPhrases(HintPart3);
        bank.hintPhrases.part4 = ToPhrases(HintPart4);

        AssetDatabase.CreateAsset(bank, DefaultAssetPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Selection.activeObject = bank;
        EditorGUIUtility.PingObject(bank);

        Debug.Log("[FillerPhraseBankTools] Created FillerPhraseBank.asset (text only, no audio yet). " +
                  "Next: Tools > Lumiere > Export Filler Phrases To JSON, then run generate_filler_audio.py, " +
                  "then Tools > Lumiere > Auto-Assign Filler Phrase Clips.");
    }

    [MenuItem("Tools/Lumiere/Export Filler Phrases To JSON")]
    public static void ExportPhrasesToJson()
    {
        string dir = Path.GetDirectoryName(JsonExportPath);
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

        var export = new FillerPhraseJsonExport
        {
            voices = VoiceIds,
            wrong = new FillerPartsJson { part1 = WrongPart1, part2 = WrongPart2, part3 = WrongPart3, part4 = WrongPart4 },
            hint  = new FillerPartsJson { part1 = HintPart1,  part2 = HintPart2,  part3 = HintPart3,  part4 = HintPart4 },
        };
        string json = JsonUtility.ToJson(export, prettyPrint: true);
        File.WriteAllText(JsonExportPath, json);
        AssetDatabase.Refresh();

        int totalPhrases = WrongPart1.Length + WrongPart2.Length + WrongPart3.Length + WrongPart4.Length +
                            HintPart1.Length + HintPart2.Length + HintPart3.Length + HintPart4.Length;
        Debug.Log($"[FillerPhraseBankTools] Exported {totalPhrases} phrases x {VoiceIds.Length} voices " +
                  $"({totalPhrases * VoiceIds.Length} clips) to {JsonExportPath}. Run generate_filler_audio.py next.");
    }

    [MenuItem("Tools/Lumiere/Auto-Assign Filler Phrase Clips")]
    public static void AutoAssignClips()
    {
        var bank = AssetDatabase.LoadAssetAtPath<FillerPhraseBankSO>(DefaultAssetPath);
        if (bank == null)
        {
            Debug.LogWarning("[FillerPhraseBankTools] No FillerPhraseBank.asset found — run " +
                              "'Create Filler Phrase Bank Asset' first.");
            return;
        }

        if (!AssetDatabase.IsValidFolder(AudioFolder))
        {
            Debug.LogWarning($"[FillerPhraseBankTools] Folder not found: {AudioFolder} — generate audio there first.");
            return;
        }

        // Filenames look like: wrong_part1_00_alloy.mp3 — <context>_<part>_<index>_<voiceId>.mp3
        string[] guids = AssetDatabase.FindAssets("t:AudioClip", new[] { AudioFolder });
        var clipsByName = guids
            .Select(AssetDatabase.GUIDToAssetPath)
            .ToDictionary(Path.GetFileNameWithoutExtension, p => AssetDatabase.LoadAssetAtPath<AudioClip>(p));

        int assigned = 0;
        assigned += AssignSet(bank.wrongGuessPhrases.part1, "wrong", "part1", clipsByName);
        assigned += AssignSet(bank.wrongGuessPhrases.part2, "wrong", "part2", clipsByName);
        assigned += AssignSet(bank.wrongGuessPhrases.part3, "wrong", "part3", clipsByName);
        assigned += AssignSet(bank.wrongGuessPhrases.part4, "wrong", "part4", clipsByName);
        assigned += AssignSet(bank.hintPhrases.part1, "hint", "part1", clipsByName);
        assigned += AssignSet(bank.hintPhrases.part2, "hint", "part2", clipsByName);
        assigned += AssignSet(bank.hintPhrases.part3, "hint", "part3", clipsByName);
        assigned += AssignSet(bank.hintPhrases.part4, "hint", "part4", clipsByName);

        EditorUtility.SetDirty(bank);
        AssetDatabase.SaveAssets();

        Debug.Log($"[FillerPhraseBankTools] Assigned {assigned} clip(s) across all phrases/voices.");
    }

    private static int AssignSet(List<FillerPhrase> phrases, string context, string part,
        Dictionary<string, AudioClip> clipsByName)
    {
        int assigned = 0;
        for (int i = 0; i < phrases.Count; i++)
        {
            FillerPhrase phrase = phrases[i];
            foreach (string voiceId in VoiceIds)
            {
                string key = $"{context}_{part}_{i:00}_{voiceId}";
                if (!clipsByName.TryGetValue(key, out AudioClip clip) || clip == null) continue;

                VoiceClip existing = phrase.voiceClips.Find(vc => vc.voiceId == voiceId);
                if (existing != null) existing.clip = clip;
                else phrase.voiceClips.Add(new VoiceClip { voiceId = voiceId, clip = clip });
                assigned++;
            }
        }
        return assigned;
    }

    private static List<FillerPhrase> ToPhrases(string[] texts) =>
        texts.Select(t => new FillerPhrase { text = t }).ToList();

    [System.Serializable]
    private class FillerPartsJson
    {
        public string[] part1;
        public string[] part2;
        public string[] part3;
        public string[] part4;
    }

    [System.Serializable]
    private class FillerPhraseJsonExport
    {
        public string[] voices;
        public FillerPartsJson wrong;
        public FillerPartsJson hint;
    }
}
