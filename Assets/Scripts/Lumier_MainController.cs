using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Lumier_MainController : MonoBehaviour
{
    public Image buttonImage;
    public Color startColor = Color.white;
    public Color glowColor = Color.yellow;
    public float glowDuration = 0.5f;
    [SerializeField] private Button lumiere_button;

    [Header("Task Menu")]
    [Tooltip("Assign the LumiereMenuOverlay GameObject (created by Tools > Build Lumiere Task Menu).")]
    [SerializeField] private TaskMenuController taskMenu;

    [Header("Find Object Task")]
    [Tooltip("Handles the Find Object dialogue sequence. Auto-adds if missing.")]
    [SerializeField] private FindObjectTask findObjectTask;

    [Tooltip("Character registry asset (Assets › Create › Lumiere › Character Registry). "
           + "Used to pre-warm the Find-Object session pool at startup.")]
    [SerializeField] private CharacterProfileSO findGameRegistry;

    [Tooltip("Shows background Find-Object prep progress until the session pool is fully stocked. Auto-added if missing.")]
    [SerializeField] private FindObjectPoolIndicatorUI poolIndicator;

    [Header("General Settings")]
    [Tooltip("The scene's existing gear-icon Settings button (previously wired to UIManager.BackToMenu()). " +
             "Its onClick is rebound at runtime to open the general display-settings panel instead.")]
    [SerializeField] private Button settingsButton;
    private AccessibilitySettingsUI accessibilitySettingsUI;
    private FindObjectDifficultyUI  findObjectDifficultyUI;

    [Tooltip("3D scene to load when a task begins. Must be added to Build Settings.")]
    [SerializeField] private string dialogueSceneName = "Farm";

    [Header("HUD")]
    [SerializeField] public Image hud_selected_objects;

    [Header("Legacy Scene Controllers (keep assigned)")]
    [SerializeField] private GameObject lumiere_story;
    [SerializeField] private GameObject lumiere_word;
    [SerializeField] private GameObject lumiere_find;

    private SinusoidalGlowEffect sgEffect;


    void Awake()
    {
        // Auto-create FindObjectTask on this GameObject if not assigned
        if (findObjectTask == null)
            findObjectTask = GetComponent<FindObjectTask>() ?? gameObject.AddComponent<FindObjectTask>();

        if (poolIndicator == null)
            poolIndicator = GetComponent<FindObjectPoolIndicatorUI>() ?? gameObject.AddComponent<FindObjectPoolIndicatorUI>();

        // Each gets its own dedicated child GameObject (not added directly onto this one) —
        // every one of these auto-builds a full ScreenSpaceOverlay Canvas + CanvasScaler +
        // GraphicRaycaster, and stacking several of those on a single shared GameObject is
        // fragile (ambiguous sort/raycast order between same-GameObject canvases).
        if (accessibilitySettingsUI == null)
        {
            GameObject accessGO = new GameObject("AccessibilitySettingsUI");
            accessGO.transform.SetParent(transform, false);
            accessibilitySettingsUI = accessGO.AddComponent<AccessibilitySettingsUI>();
            accessibilitySettingsUI.SettingsButtonOverride = settingsButton;
        }

        if (findObjectDifficultyUI == null)
        {
            GameObject diffGO = new GameObject("FindObjectDifficultyUI");
            diffGO.transform.SetParent(transform, false);
            findObjectDifficultyUI = diffGO.AddComponent<FindObjectDifficultyUI>();
        }

        if (hud_selected_objects == null)
        {
            var hud = GameObject.Find("HUD_Selected_Objects");
            if (hud != null)
            {
                hud_selected_objects = hud.GetComponent<Image>();
            }
        }

        if (hud_selected_objects == null)
            Debug.LogWarning("HUD_Selected_Objects Image is not assigned/found. HUD show/hide will be skipped.");
    }

    // Start is called before the first frame update
    void Start()
    {
        if (lumiere_button == null)
        {
            Debug.LogError("Lumier_MainController: Assign lumiere_button in the Inspector.");
            return;
        }

        hide_hud();

        // Top up the Find-Object session pool (2 fully-prepared sessions: item, story, pre-baked
        // TTS audio) so tapping "Find Object" plays back instantly instead of waiting.
        VoiceCast.Initialize(findGameRegistry); // every character's voice, fixed before anything is spoken
        FindObjectSessionPool.Initialize(findGameRegistry);

        // Same for Word Naming: prepare its first rounds (story and speech) before the game is opened.
        WordNamingSessionPool.Initialize(findGameRegistry, WordNamingGame.CollectItems());

        // Make the filler phrases for every character's voice now (saved to disk, so only slow the first time).
        FindObjectTask fillerHost = FindFirstObjectByType<FindObjectTask>();
        if (fillerHost != null && findGameRegistry != null)
            FillerVoiceCache.Prepare(fillerHost.FillerPhraseBank,
                WordNamingTask.EligibleAgents()
                    .Select(a => CharacterVoiceMap.GetVoice(findGameRegistry.GetProfile(a.characterID))));

        // Glow effect on the main button
        lumiere_glow_effect_init(lumiere_button);

        // Open the task menu when the main button is pressed
        lumiere_button.onClick.AddListener(() =>
        {
            if (taskMenu != null)
                taskMenu.Open();
            else
                Debug.LogWarning("Lumier_MainController: taskMenu is not assigned. " +
                                 "Run Tools > Build Lumiere Task Menu and assign the result.");
        });

        // Subscribe to task-type selection from the new menu
        if (taskMenu != null)
        {
            taskMenu.OnTaskSelected += HandleTaskSelected;
            taskMenu.OnMenuClosed   += () => { if (sgEffect != null) sgEffect.StartGlow(); };
        }
    }

    private void HandleTaskSelected(TaskType type)
    {
        show_hud();
        if (sgEffect != null) sgEffect.StopGlow();

        switch (type)
        {
            case TaskType.Story:
                if (lumiere_story != null)
                    lumiere_story.GetComponent<Story_Telling>()?.on_lumiere_story_clicked();
                break;

            case TaskType.Name:
                // Word Naming replaces the old Word_Exercise (left in the project, no longer wired).
                StartFocusSceneTask(TaskType.Name);
                break;

            case TaskType.Find:
                // Gate behind the difficulty picker instead of starting the game immediately —
                // the scene transition (or Begin(), in the no-transition-manager fallback) only
                // happens once a level is actually chosen; closing the panel without choosing one
                // just cancels, same as closing any other menu.
                findObjectDifficultyUI.OnDifficultyChosen = () =>
                {
                    findObjectDifficultyUI.Close();
                    StartFindObjectGame();
                };
                findObjectDifficultyUI.Open();
                break;

            case TaskType.Manipulate:
            case TaskType.Sort:
            case TaskType.Match:
                Debug.Log($"[Lumier_MainController] Task type '{type}' selected — handler not yet implemented.");
                break;
        }
    }

    /// <summary>Actually starts the Find Object task — called once a difficulty has been chosen
    /// in <see cref="findObjectDifficultyUI"/>, not directly from task-menu selection anymore.</summary>
    private void StartFindObjectGame() => StartFocusSceneTask(TaskType.Find);

    private void StartFocusSceneTask(TaskType task)
    {
        // Save the AR anchor pose (if an anchor controller exists) and switch to the 3D scene.
        // The task's component in the Focus Scene (FindObjectTask, or WordNamingTask via
        // WordNamingBootstrap) consumes the pending task and auto-calls Begin().
        Debug.Log($"[Lumier_MainController] Starting focus-scene task {task} → scene '{dialogueSceneName}' " +
                  $"(SceneTransitionManager {(SceneTransitionManager.Instance != null ? "found" : "MISSING")})");
        Pose anchorPose = default;
        bool hasAnchor  = false;
        var anchor = FindFirstObjectByType<ARSceneAnchorController>();
        if (anchor != null)
        {
            anchorPose = new Pose(anchor.transform.position, anchor.transform.rotation);
            hasAnchor  = true;
        }

        if (SceneTransitionManager.Instance != null)
            SceneTransitionManager.Instance.GoTo(
                dialogueSceneName, task,
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name,
                anchorPose, hasAnchor);
        else if (task == TaskType.Find)
            findObjectTask?.Begin(); // fallback: no transition manager (editor testing)
        else if (task == TaskType.Name && FindFirstObjectByType<FindObjectTask>() != null)
        {
            // No transition manager (running the Focus Scene directly in the editor): start Word Naming in place.
            var wordNaming = FindFirstObjectByType<WordNamingTask>();
            if (wordNaming == null) wordNaming = new GameObject("WordNamingTask").AddComponent<WordNamingTask>();
            wordNaming.Begin();
        }
        else
            Debug.LogWarning($"[Lumier_MainController] {task} needs a SceneTransitionManager (start from XR_Home) " +
                             "or a FindObjectTask in this scene to run.");
    }

    private void hide_lumiere_menu()
    {
        if (taskMenu != null && taskMenu.IsOpen) taskMenu.Close();
    }


    public void hide_hud()
    {if (hud_selected_objects !=null) hud_selected_objects.gameObject.SetActive(false);}

    public void show_hud()
    {if (hud_selected_objects !=null) hud_selected_objects.gameObject.SetActive(true);}

    private void lumiere_glow_effect_init(Button button)
    {
        sgEffect = gameObject.AddComponent<SinusoidalGlowEffect>();
        // Initialize the glow effect with the button
        sgEffect.Initialize(lumiere_button);
        // Start the glow effect
        sgEffect.StartGlow();
    }

    IEnumerator GlowEffect()
    {
        float elapsedTime = 0f;
        while (elapsedTime < glowDuration)
        {
            buttonImage.color = Color.Lerp(startColor, glowColor, (elapsedTime / glowDuration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        buttonImage.color = glowColor;
    }

    // Update is called once per frame
    void Update() {}
}
