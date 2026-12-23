using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using OpenAI;
using UnityEngine;

/// <summary>
/// On-device filler phrases ("Hmmmm", "nice try"...) for each on-device speaker. The recorded fillers in
/// <see cref="FillerPhraseBankSO"/> exist only for the OpenAI voices, so they would not match a Kitten voice.
/// Each speaker's clips are made once, saved to disk, and loaded from there on later runs. With the on-device
/// voice the speech bubble uses only these (never the recorded OpenAI clips); a phrase that isn't ready yet is skipped.
/// </summary>
public static class FillerVoiceCache
{
    // Bump when the voices or the way clips are made change, so old files are not reused.
    private const string Version = "v1";

    private static readonly string Root = Path.Combine(Application.persistentDataPath, "FillerVoiceCache");
    private static readonly Dictionary<string, AudioClip> Clips = new Dictionary<string, AudioClip>();
    private static readonly HashSet<string> Started = new HashSet<string>();

    private static string Key(Voice voice, string text) => voice.Id + "|" + text;

    private static bool OnDevice => TTSManager.Manager != null && TTSManager.Manager.UsesOnDeviceVoice;

    /// <summary>Prepares fillers for these voices, one speaker after another. Speakers already started are skipped.</summary>
    public static void Prepare(FillerPhraseBankSO bank, IEnumerable<Voice> voices)
    {
        if (bank == null || voices == null || !OnDevice) return;
        var speakers = new List<(string id, Voice voice)>();
        foreach (Voice v in voices)
        {
            if (v == null) continue;
            if (speakers.All(s => s.id != v.Id) && Started.Add(v.Id)) speakers.Add((v.Id, v));
        }
        if (speakers.Count > 0) _ = PrepareAsync(bank, speakers);
    }

    public static void Prepare(FillerPhraseBankSO bank, Voice voice) => Prepare(bank, new[] { voice });

    private static async Task PrepareAsync(FillerPhraseBankSO bank, List<(string id, Voice voice)> speakers)
    {
        // Wrong-guess phrases first, since those are needed soonest.
        var texts = new List<string>();
        foreach (FillerPhraseSet set in new[] { bank.wrongGuessPhrases, bank.hintPhrases })
            foreach (List<FillerPhrase> part in new[] { set.part1, set.part2, set.part3, set.part4 })
                texts.AddRange(part.Select(p => p.text));
        texts = texts.Where(t => !string.IsNullOrWhiteSpace(t)).Distinct().ToList();

        foreach ((string speaker, Voice voice) in speakers)
        {
            string dir = Path.Combine(Root, $"{Version}_{speaker}");
            Directory.CreateDirectory(dir);
            int made = 0;

            foreach (string text in texts)
            {
                if (TTSManager.Manager == null) return;
                try
                {
                    string file = Path.Combine(dir, Hash(text) + ".wav");
                    AudioClip clip = null;
                    if (File.Exists(file)) clip = await FindObjectSessionPool.LoadClipFromDiskAsync(file);

                    if (clip == null)
                    {
                        (AudioClip generated, string path) = await TTSManager.Manager.PreSynthesizeAsync(text, voice);
                        // No clip, or not a Kitten one (the manager fell back to OpenAI): try again on a later call.
                        if (generated == null || string.IsNullOrEmpty(path) || !path.EndsWith(".wav", StringComparison.OrdinalIgnoreCase))
                        {
                            Started.Remove(speaker);
                            break;
                        }
                        File.Move(path, file);
                        clip = generated;
                        made++;
                    }
                    Clips[Key(voice, text)] = clip;
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[FillerVoiceCache] Could not prepare '{text}': {e.Message}");
                }
            }
            Debug.Log($"[FillerVoiceCache] Voice {speaker} ready ({made} new, {texts.Count} total).");
        }
    }

    private static string Hash(string text)
    {
        using var md5 = MD5.Create();
        return BitConverter.ToString(md5.ComputeHash(Encoding.UTF8.GetBytes(text))).Replace("-", "");
    }

    /// <summary>The on-device clip for this phrase in this voice, or null if it isn't ready (or on-device is off).</summary>
    public static AudioClip TryGet(Voice voice, string text)
    {
        if (voice == null || !OnDevice) return null;
        return Clips.TryGetValue(Key(voice, text), out AudioClip clip) ? clip : null;
    }
}
