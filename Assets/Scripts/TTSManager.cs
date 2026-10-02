// TTSManager.cs

using System.Threading.Tasks;
using UnityEngine;

public class TTSManager : MonoBehaviour
{
    private static TTSManager instance;
    private OpenAITTSManager openAiTts;

    // Reference to the LMNTSpeech component
    // private LMNT_Rev speech;
    

    // Singleton property to access the instance
    public static TTSManager Manager
    {
        get
        {
            if (instance == null)
            {
                // Create the instance if it doesn't exist
                instance = FindObjectOfType<TTSManager>();
                if (instance == null)
                {
                    // If no TTSManager exists in the scene, create an empty GameObject
                    GameObject managerObj = new GameObject("TTSManager");
                    instance = managerObj.AddComponent<TTSManager>();
                }
            }
            return instance;
        }
    }

    private void Awake()
    {
        // Ensure there's only one instance
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        CacheProviders();
    }

    // ── Public API ────────────────────────────────────────────────────────────

    /// <summary>Sets speech playback speed on the underlying OpenAI TTS provider.</summary>
    /// <param name="newSpeed">Clamped to [0.25, 4.0].</param>
    public void SetSpeechSpeed(float newSpeed)
    {
        if (openAiTts == null) CacheProviders();
        var openAi = GetComponent<OpenAITTSManager>() ?? openAiTts;
        openAi?.SetSpeed(newSpeed);
    }

    /// <summary>True while TTS audio is actively playing.</summary>
    public bool IsPlaying
    {
        get
        {
            if (openAiTts == null) CacheProviders();
            var openAi = GetComponent<OpenAITTSManager>() ?? openAiTts;
            return openAi != null && openAi.IsPlaying;
        }
    }

    // Public method to trigger speech
    public void Speak(string dialogue)
    {
        if (string.IsNullOrWhiteSpace(dialogue))
            return;

        if (openAiTts == null)
            CacheProviders();

        var openAi = GetComponent<OpenAITTSManager>();
        if (openAi != null)
        {
            openAi.Speak(dialogue);
            return;
        }

        if (openAiTts != null)
        {
            openAiTts.Speak(dialogue);
            return;
        }

        Debug.LogWarning("TTSManager: OpenAITTSManager not found. Add it to an active GameObject in scene.");
    }

    /// <summary>Synthesizes speech WITHOUT playing it — used by <see cref="FindObjectSessionPool"/> to pre-warm audio in the background.</summary>
    public async Task<(AudioClip clip, string cachePath)> PreSynthesizeAsync(string text)
    {
        if (openAiTts == null) CacheProviders();
        var openAi = GetComponent<OpenAITTSManager>() ?? openAiTts;
        if (openAi == null)
        {
            Debug.LogWarning("TTSManager: OpenAITTSManager not found. Cannot pre-synthesize.");
            return (null, null);
        }
        return await openAi.SynthesizeAsync(text);
    }

    /// <summary>Plays a previously synthesized clip (e.g. from <see cref="PreSynthesizeAsync"/>) instead of making a live TTS request.</summary>
    public void PlayClip(AudioClip clip)
    {
        if (clip == null) return;
        if (openAiTts == null) CacheProviders();
        var openAi = GetComponent<OpenAITTSManager>() ?? openAiTts;
        openAi?.PlayClip(clip);
    }

    private void CacheProviders()
    {
        openAiTts = GetComponent<OpenAITTSManager>();
        if (openAiTts == null)
            openAiTts = FindObjectOfType<OpenAITTSManager>();
    }
}



// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using LMNT;

// public class TTS : MonoBehaviour
// {
//     private LMNTSpeech speech;
//     bool once = true;

//   void Start() 
//   {
//     // ... your code here ...
//     speech = GetComponent<LMNTSpeech>();
//   }

//   void Update() 
//   {
//     // ... your code here ...
//     if (once) 
//     {
//         speech.dialogue = "Helloooo, welcome. This is Lumiere!";
//         StartCoroutine(speech.Talk());
//         once = false;
//     }
//   }
// }

