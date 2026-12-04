using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// using UnityEngine;
using OpenAI;
using OpenAI.Assistants;

using OpenAI.Models;
using OpenAI.Chat;
// using Mono.Cecil.Cil;
using System.Threading.Tasks;
using System.IO;
// using UnityEngine;
// using UnityEngine.Assertions;



public class OpenAIBasics //: MonoBehaviour
{
    // Start is called before the first frame update
    string GPT4_TURBO_MODEL = "gpt-4-turbo";
    string GPT4_O_MODEL = "gpt-4o";
    string GPT35_TURBO_MODEL = "gpt-3.5-turbo";
    string GPT35_TURBO_MODEL_125 = "gpt-3.5-turbo-0125";
    string GPT4_VISION_MODEL_1106 = "gpt-4-1106-vision-preview";
    string GPT4_VISION_MODEL= "gpt-4-vision-preview";
    string GPT_5_MINI= "gpt-5-mini";

    /// <summary>
    /// Every chat-completion model candidate actually benchmarked for Find Object's follow-up
    /// turns (wrong-guess nudge, hint, success line — see RunFollowupAsync/FAST_MODEL below),
    /// via Assets/Scripts/OpenAI/Tools/test_model_speed.py (3 trials each, real API calls).
    /// Kept here, named, so swapping FAST_MODEL later is a one-line change instead of needing to
    /// re-run the benchmark or remember these strings. Re-run that script to refresh these numbers
    /// if it's ever worth re-evaluating (new model release, pricing change, etc.) — avg latencies
    /// below are from the run on 2026-10-14/15 and will drift over time.
    /// </summary>
    public static class FollowUpModelCandidates
    {
        public const string Gpt5Mini    = "gpt-5-mini";    // avg ~4.2-5.5s — current MAIN STORY model (see GPT_5_MINI above), NOT used for follow-ups
        public const string Gpt5Nano    = "gpt-5-nano";     // avg ~8.9-9.1s — SLOWEST despite the name; gpt-5 family carries high latency regardless of tier
        public const string Gpt5_6Luna  = "gpt-5.6-luna";   // avg ~2.3s — gpt-5.6 family's low-cost/high-volume tier; faster than rest of gpt-5, still ~3.5x slower than the two below
        public const string Gpt4oMini   = "gpt-4o-mini";    // avg ~0.6-0.7s — FASTEST tier, currently FAST_MODEL
        public const string Gpt41Nano   = "gpt-4.1-nano";   // avg ~0.6-0.7s — tied with Gpt4oMini, untested for output-quality/instruction-following vs. it
        public const string Gpt35Turbo  = "gpt-3.5-turbo";  // avg ~1.0-1.3s — older, fine if the newer ones ever become unavailable
    }

    /// <summary>
    /// Used for low-stakes, latency-sensitive follow-up turns (wrong-guess nudge, hint, success
    /// line) where response quality matters far less than speed, since the main story (which sets
    /// up the whole session) still goes through GPT_5_MINI. See KitchenFindGame.SendAsync(useFastModel:).
    /// Change this to any other FollowUpModelCandidates entry to try a different one.
    /// </summary>
    public const string FAST_MODEL = FollowUpModelCandidates.Gpt4oMini;

    // Instructions instruction;

    OpenAIClient api;

    public OpenAIBasics()
    {
    // async void Start()
    // {
        Debug.Log("Start");

        // The key file only exists in the project folder (Editor). Builds use the git-ignored
        // Resources/OpenAIConfiguration asset, the same one OpenAITTSManager uses.
        // Note: that asset ships inside the app, so only do this for builds you don't share.
        string path_openai_key = "Assets/Scripts/OpenAI/OPENAI_KEY.txt";
        api = File.Exists(path_openai_key)
            ? new OpenAIClient(File.ReadAllText(path_openai_key).Trim())
            : new OpenAIClient(Resources.Load<OpenAIConfiguration>("OpenAIConfiguration"));
        // instruction = new Instructions();
        // TextMesh textMesh = FindAnyObjectByType(typeof(TextMesh)) as TextMesh;
        // open_ai_get_models();
        // retrieve_model();
        // list_assistants();
        // chat_classic();
        // chat_stream();
        /*
        Models:
        gpt-4
        gpt-4-0613
        gpt-4-1106-preview
        gpt-4-vision-preview
        gpt-3.5-turbo-1106
        gpt-3.5-turbo-instruct
        */
        // var story_obj = await create_story("farm","shovel, male farmer, sheep");
        // Debug.Log($"story preface: {story_obj.preface}, story para_0: {story_obj.paragraphs[0].text}");

    }

    async void open_ai_get_models()
    {
        // var api = new OpenAIClient(OPENAI_KEY);
        var models = await api.ModelsEndpoint.GetModelsAsync();

        foreach (var model in models)
        {
            Debug.Log("Inside For");
            Debug.Log(model.ToString());
        }

    }
    
    async void retrieve_model()
    {
        var model = await api.ModelsEndpoint.GetModelDetailsAsync("gpt-4-turbo");
        Debug.Log(model.ToString());
    }

    async void list_assistants()
    {
        var assistantsList = await api.AssistantsEndpoint.ListAssistantsAsync();
        // Debug.Log($"length: {assistantsList.Count()}");
        foreach (var assistant in assistantsList.Items)
        {Debug.Log($"{assistant} -> {assistant.CreatedAt}");}
    }

    async void creat_assist()
    {
        var api = new OpenAIClient();
        var request = new CreateAssistantRequest("gpt-3.5-turbo-1106");
        var assistant = await api.AssistantsEndpoint.CreateAssistantAsync(request);
    }

    

    public async Task<StoryObject> create_story(string scene, string items)
    {
        var system_prompt = Instructions.teacher_story_role_v01;
        system_prompt = system_prompt.Replace("scene", scene);
        system_prompt = system_prompt.Replace("items", items);


        var llm_return = await llm_do_task(system_prompt);
        var story_object = JsonUtility.FromJson<StoryObject>(llm_return);
        return story_object;
    }

    public async Task<string> hint_maker(StoryParagraph story_paragraph, string user_answer)
    {
        var system_prompt = Instructions.examiner_hint_role;
        system_prompt = system_prompt.Replace("{paragraph}", story_paragraph.text);
        system_prompt = system_prompt.Replace("{question}", story_paragraph.question);
        system_prompt = system_prompt.Replace("{right_answer}", story_paragraph.answer);
        system_prompt = system_prompt.Replace("{wrong_answer}", user_answer);

        var llm_return = await llm_do_task(system_prompt);
        return llm_return;
    }

    public async Task<string> llm_do_task(string system_prompt)
    {
        Debug.Assert(api.ChatEndpoint != null);
        var messages = new List<Message>
        {new Message(Role.System, system_prompt)};

        // gpt-5-mini only supports the default temperature (1) — passing any other value 400s.
        var chatRequest = new ChatRequest(messages, GPT_5_MINI);
        // var chatRequest = new ChatRequest(messages, GPT4_TURBO_MODEL, temperature:1);
        var response = await api.ChatEndpoint.GetCompletionAsync(chatRequest);
        
        Debug.Assert(response != null);
        Debug.Assert(response.Choices != null);
        Debug.Assert(response.Choices.Count > 0);

        var choice = response.Choices[0];    
        Debug.Log($"[{choice.Index}] {choice.Message.Role}: {choice} | Finish Reason: {choice.FinishReason}");

        var message_content = choice.Message.Content;
        response.GetUsage();
        
        return message_content.ToString();
    }

    /// <summary>
    /// Sends a full multi-turn conversation (system + prior assistant/user turns) to the model
    /// and returns the assistant's reply text. Used for the Find-Object flow where the story,
    /// wrong-guess reactions, and hint requests must all stay aware of prior context instead of
    /// each being a stateless one-shot prompt.
    /// </summary>
    public async Task<string> ContinueChatAsync(List<Message> messages, string model = null)
    {
        Debug.Assert(api.ChatEndpoint != null);
        Debug.Assert(messages != null && messages.Count > 0);

        // gpt-5-mini only supports the default temperature (1) — passing any other value 400s.
        var chatRequest = new ChatRequest(messages, model ?? GPT_5_MINI);
        var response = await api.ChatEndpoint.GetCompletionAsync(chatRequest);

        Debug.Assert(response != null);
        Debug.Assert(response.Choices != null);
        Debug.Assert(response.Choices.Count > 0);

        var choice = response.Choices[0];
        Debug.Log($"[{choice.Index}] {choice.Message.Role}: {choice} | Finish Reason: {choice.FinishReason}");

        response.GetUsage();
        return choice.Message.Content.ToString();
    }

    async void chat_classic()
    {
        Debug.Assert(api.ChatEndpoint != null);
        var messages = new List<Message>
            {
                new Message(Role.System, "You are a helpful assistant."),
                new Message(Role.User, "Who won the world series in 2020?"),
                new Message(Role.Assistant, "The Los Angeles Dodgers won the World Series in 2020."),
                new Message(Role.User, "Where was it played?"),
            };
            var chatRequest = new ChatRequest(messages, "gpt-4-1106-preview");
            var response = await api.ChatEndpoint.GetCompletionAsync(chatRequest);
            Debug.Assert(response != null);
            Debug.Assert(response.Choices != null);
            Debug.Assert(response.Choices.Count > 0);

            foreach (var choice in response.Choices)
            {
                Debug.Log($"[{choice.Index}] {choice.Message.Role}: {choice} | Finish Reason: {choice.FinishReason}");
            }

            response.GetUsage();
    }

    async void chat_stream()
    {
        var messages = new List<Message>
        {
            new Message(Role.System, "You are a helpful assistant."),
            new Message(Role.User, "Who won the world series in 2020?"),
            new Message(Role.Assistant, "The Los Angeles Dodgers won the World Series in 2020."),
            new Message(Role.User, "Where was it played?"),
        };
        var chatRequest = new ChatRequest(messages,temperature:0);
        var response = await api.ChatEndpoint.StreamCompletionAsync(chatRequest, partialResponse =>
        {
            // Console.Write(partialResponse.FirstChoice.Delta.ToString());
            Debug.Log(partialResponse.FirstChoice.Delta.ToString());
        });
        var choice = response.FirstChoice;
        Debug.Log($"[{choice.Index}] {choice.Message.Role}: {choice.Message} | Finish Reason: {choice.FinishReason}");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
