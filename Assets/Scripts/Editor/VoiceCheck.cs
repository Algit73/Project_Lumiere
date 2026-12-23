using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Tools > Lumiere > Voice Check (in Play mode): lists which voice every character gets on every speech engine,
/// then has each character say a sample line with the selected engine, one after another, so the whole cast can be
/// heard in one go. Uses the same code path the games use.
/// </summary>
public static class VoiceCheck
{
    private const string RegistryPath = "Assets/ScriptableObjects/CharacterRegistry.asset";

    [MenuItem("Tools/Lumiere/Voice Check")]
    private static async void Run()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("[VoiceCheck] Enter Play mode first, so the speech engines can run.");
            return;
        }

        var registry = AssetDatabase.LoadAssetAtPath<CharacterProfileSO>(RegistryPath);
        if (registry == null || registry.characters.Count == 0)
        {
            Debug.LogWarning($"[VoiceCheck] No characters found at {RegistryPath}.");
            return;
        }
        VoiceCast.Initialize(registry);
        TTSManager manager = TTSManager.Manager;

        var table = new StringBuilder("[VoiceCheck] Voices by character\n");
        foreach (CharacterProfile c in registry.characters)
        {
            table.Append($"  {c.displayName,-10} {c.ageRange} {c.gender} {c.CreatureLabel}, pitch {CharacterVoiceMap.GetPitch(c):0.00}:");
            foreach (string engineName in TTSManager.EngineNames)
            {
                ISpeechEngine engine = manager.GetEngine(engineName);
                table.Append($"  {engineName}={VoiceCast.Resolve(c, engine).Id}");
            }
            table.AppendLine();
        }
        Debug.Log(table.ToString());

        Debug.Log($"[VoiceCheck] Speaking with '{manager.EngineName}'. Each character says one line.");
        foreach (CharacterProfile c in registry.characters)
        {
            if (!Application.isPlaying) return;
            Debug.Log($"[VoiceCheck] {c.displayName}");
            manager.Speak($"Hello, I am {c.displayName}. I am thinking of something you can find around the house.",
                          CharacterVoiceMap.GetVoice(c), CharacterVoiceMap.GetPitch(c));

            // Wait for the line to start, then to end (generation can take a few seconds).
            float waited = 0f;
            while (Application.isPlaying && !manager.IsPlaying && waited < 15f) { waited += Time.unscaledDeltaTime; await Awaitable.NextFrameAsync(); }
            while (Application.isPlaying && manager.IsPlaying) await Awaitable.NextFrameAsync();
            await Awaitable.WaitForSecondsAsync(0.6f);
        }
        Debug.Log("[VoiceCheck] Done.");
    }
}
