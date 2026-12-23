using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpenAI;
using OpenAI.Chat;
using UnityEngine;

/// <summary>
/// Orchestrates the full "Find Object" dialogue sequence:
///
///   1. Picks a random eligible NPC (has <see cref="CharacterAgent"/> component).
///   2. Computes an optimal camera pose in front of the NPC:
///        • Gets the NPC's Collider bounds.
///        • If bounds.y / bounds.x > 1 (humanoid), frames the upper half (waist → head).
///        • Otherwise (animal etc.), frames the full bounding box.
///        • Camera distance ensures framed region fills ~65 % of screen height,
///          leaving the top 35 % for the speech bubble.
///        • Also checks width fit and uses whichever constraint requires more distance.
///   3. Pauses the NPC's movement (NPCRouteWander / NPCPatrol / NPCWander).
///   4. Calls <see cref="ARDialogueMode.EnterDialogueMode"/> (fade → snap → fade).
///   5. Shows a world-space <see cref="SpeechBubbleUI"/> above the NPC.
///   6. Shows on-screen ◀ ▶ arrows via <see cref="DialogueNavigationUI"/>.
///   7. Pages through <see cref="FindObjectDialogueData"/> lines on arrow press.
///   8. On the last line, ▶ is replaced by a "Look Around" button. Tapping it reverses the NPC
///      close-up camera framing back to a normal room view (bubble stays up, NPC stays frozen),
///      then starts guessing: taps on any scene object route through the ubiquitous
///      <see cref="Interactive.OnAnyInteractiveClicked"/> event while this task is listening.
///   9. Wrong guesses get an AI nudge in the bubble's secondary helper panel (never overwriting
///      the story text above); a correct guess gets a celebration in the main bubble, then ends
///      the session (resumes NPC, exits dialogue mode if still active, returns to the AR/Home scene).
///
/// SETUP:
///   • Add this component to the same GameObject as Lumier_MainController
///     (or any persistent scene object).
///   • Optionally assign a <see cref="FindObjectDialogueData"/> asset; if left
///     null, built-in hardcoded fallback lines are used automatically.
///   • ARDialogueMode and DialogueNavigationUI are instantiated automatically
///     on the same GameObject if not already present.
///   • SpeechBubbleUI is instantiated per-NPC at runtime.
///
/// CALLED FROM: Lumier_MainController.HandleTaskSelected(TaskType.Find)
/// </summary>
public class FindObjectTask : MonoBehaviour
{
    // ── Inspector ──────────────────────────────────────────────────────────────
    [Header("Dialogue Content")]
    [Tooltip("Optional per-character dialogue asset. Leave null to use the built-in fallback lines.")]
    [SerializeField] private FindObjectDialogueData dialogueData;

    [Header("Characters")]
    [Tooltip("Unified character registry asset (Assets › Create › Lumiere › Character Registry). "
           + "Looked up by CharacterAgent.characterID to personalise the AI clue.")]
    [SerializeField] private CharacterProfileSO characterRegistry;

    [Header("Wrong Guess / Hints")]
    [Tooltip("Legacy flat filler-sentence bank — superseded by fillerPhraseBank below. Left here " +
             "only so an existing assignment doesn't silently break; leave unassigned for new setups.")]
    [SerializeField] private FillerLineBankSO fillerBank;

    [Tooltip("Stitched 4-part filler phrases (with per-voice pre-recorded audio) played instantly " +
             "on a wrong tap or hint request, masking the OpenAI round-trip latency — long enough " +
             "to actually cover it, with a \"Thinking…\" indicator picking up afterward if needed. " +
             "See FillerPhraseBankSO.")]
    [SerializeField] private FillerPhraseBankSO fillerPhraseBank;

    // Number of wrong taps before the glowing hint button appears — now driven by
    // FindObjectDifficultyManager.CurrentSettings.wrongAttemptsForHint (Easy/Medium/Hard) instead
    // of a fixed Inspector value, so the demo/config panel (roadmap item 6) can change it live.

    [Header("Camera Framing")]
    // ── Commented out: new bubble-aware framing (caused floating — now superseded) ──
    // [SerializeField] private float bubbleReservedPx = 280f;
    // [SerializeField, Range(0f, 0.15f)] private float edgeMarginFrac = 0.05f;
    // ──────────────────────────────────────────────────────────────────────────

    [Tooltip("Fraction of screen height the framed region should occupy (0.1\u20130.9).")]
    [SerializeField, Range(0.1f, 0.9f)] private float screenFillFraction = 0.50f;

    [Tooltip("Fraction of screen height occupied by the speech bubble panel (topMargin + panelHeight / screenHeight). " +
             "Default 0.26 = 280px on a 1080p screen. Camera aim is raised so the character appears below the panel.")]
    [SerializeField, Range(0f, 0.5f)] private float bubbleScreenFraction = 0.26f;

    [Tooltip("Humanoid threshold: bounds.y/bounds.x > this value \u2192 focus on upper half.")]
    [SerializeField] private float humanoidRatioThreshold = 1.0f;

    [Tooltip("Minimum camera distance from the NPC (safety clamp).")]
    [SerializeField] private float minCameraDistance = 0.5f;

    [Tooltip("Maximum camera distance from the NPC (safety clamp).")]
    [SerializeField] private float maxCameraDistance = 8f;

    [Header("Dialogue Anchor")]
    [Tooltip("How far above the NPC's collider top edge the bubble appears (world units).")]
    [SerializeField] private float bubbleAboveHead = 0.25f;

    [Tooltip("Shifts the camera focus point up (+) or down (-) relative to the mesh bounds centre. " +
             "Use this to compensate if the character mesh sits low inside its capsule.")]
    [SerializeField] private float framingVerticalBias = 0f;

    [Header("Speech Bubble")]
    [Tooltip("Optional prefab created via Tools > Create Speech Bubble Prefab. " +
             "Assign it here to use your custom-designed bubble. " +
             "Leave null to use the default code-built bubble.")]
    [SerializeField] private GameObject speechBubblePrefab;

    [Header("Shared Dialogue Stack (HUD_Selected_Objects + bubble)")]
    [Tooltip("Drag the scene's \"HUD_Selected_Objects\" GameObject here directly. REQUIRED for it " +
             "to start hidden with no visible flash: GameObject.Find() only searches ACTIVE objects " +
             "and is a timing race against when that object is actually instantiated/active — a " +
             "direct reference is resolved before any script's Awake() runs, so it's hidden from " +
             "frame one with no race at all. If left empty, falls back to GameObject.Find() (a " +
             "brief visible flash before it's found and hidden is then possible).")]
    [SerializeField] private GameObject hudSelectedObjectsRef;

    [Header("Character Face PiP (guessing phase) — live-tunable in Play mode, see LateUpdate()")]
    [SerializeField] private float facePiPFieldOfView = 35f;
    [Tooltip("Fraction of the NPC's total bounds height treated as the \"head\" — works for a " +
             "human's head or a small animal's whole head alike, since it's relative to that " +
             "specific NPC's own size rather than a fixed world-unit distance.")]
    [SerializeField, Range(0.05f, 0.6f)] private float facePiPHeadHeightFraction = 0.2f;
    [Tooltip("How much of the camera's vertical view that head-height slice should fill (like " +
             "screenFillFraction for the main dialogue camera). Larger = tighter/closer crop.")]
    [SerializeField, Range(0.3f, 0.95f)] private float facePiPScreenFillFraction = 0.75f;
    [Tooltip("Shifts the aim point up (+) or down (-) from the head-slice centre (world units).")]
    [SerializeField] private float facePiPVerticalOffset = 0f;
    [SerializeField] private float facePiPMinDistance = 0.08f;
    [SerializeField] private float facePiPMaxDistance = 3f;

    [Header("NPC Staging Position")]
    [Tooltip("Optional. Place an empty Transform somewhere in the scene that won't block the " +
             "player's view, and assign it here. The chosen NPC is moved there for the duration " +
             "of the session (and back to its original spot when it ends) instead of being framed " +
             "wherever it happened to already be standing.")]
    [SerializeField] private Transform npcStagingPoint;
    private Vector3    _chosenAgentOriginalPosition;

    [Header("Main Scene Button")]
    [Tooltip("The floating \"Lumiere_Button\" that opens the task menu. Hidden for the duration of " +
             "a Find Object session (it has no use while the player is mid-task) and restored when " +
             "the session ends. Difficulty is now chosen BEFORE entering the game — see " +
             "Lumier_MainController.HandleTaskSelected(), which gates TaskType.Find behind " +
             "FindObjectDifficultyUI — so this button has no settings-related role during a " +
             "session anymore. Optional — leave unassigned if this scene doesn't have one.")]
    [SerializeField] private GameObject lumiereButtonRef;
    // Resolved once (preferring lumiereButtonRef, falling back to GameObject.Find) and cached.
    private GameObject _lumiereButton;

    [Header("Reveal Answer (after enough wrong tries)")]
    [Tooltip("Clicking the hint button makes the target item glow via its GlowEffect component and " +
             "gives the player one more try. If that next tap is also wrong, the item is shown " +
             "directly in the HUD slot instead.")]
    private bool       _revealArmed;
    private GlowEffect _targetGlow;
    // True if _targetGlow was added at runtime (the item had no authored GlowEffect) — destroy it
    // on cleanup rather than just deactivating, so items don't accumulate leftover components from
    // whichever ones happened to get picked as a reveal target across sessions.
    private bool       _targetGlowWasAdded;
    private Quaternion _chosenAgentOriginalRotation;
    private bool       _chosenAgentWasMoved;

    // ── Private state ──────────────────────────────────────────────────────────
    private CharacterAgent          _chosenAgent;
    private IReadOnlyList<DialogueLine> _lines;
    private int                     _lineIndex;
    private SpeechBubbleUI          _bubble;

    // ── Kitchen Find Game ──────────────────────────────────────────────────────
    private KitchenFindGame                  _kitchenGame;
    /// <summary>The item randomly chosen for the current session. Null between sessions.</summary>
    public  KitchenFindGame.KitchenGameItem  CurrentGameItem { get; private set; }
    /// <summary>The KitchenItems key of the target (e.g. "Chicken_Fridge"). Used for tap verification.</summary>
    public  string                           TargetItemKey   { get; private set; }
    /// <summary>The character profile resolved for the current session. Null when no registry is assigned.</summary>
    public  CharacterProfile                 CurrentProfile  { get; private set; }

    private struct FrozenAgent
    {
        public CharacterAgent agent;
        public Renderer[]     renderers;
        public bool[]         wasEnabled;
        public bool           hadController;
    }
    private readonly List<FrozenAgent> _frozenAgents = new List<FrozenAgent>();
    private DialogueNavigationUI    _navUI;
    private ARDialogueMode          _arMode;
    private bool                    _active;

    // ── Character face PiP ─────────────────────────────────────────────────────
    private Camera         _facePiPCamera;
    private RenderTexture  _facePiPRT;

    // ── Conversation / guessing state ─────────────────────────────────
    private List<Message>           _conversation;
    private string                  _speakerName;
    // Shown at the bottom of the bubble once guessing starts (EnterGuessingPhase) — see
    // SpeechBubbleUI.ShowKeywords().
    private List<string>            _storyKeywords;
    private int                     _wrongAttempts;
    private int                     _hintLevel;
    private bool                    _guessingActive;
    // True from the moment a tap/hint-button click is accepted until its whole dialogue sequence
    // (filler + the real follow-up response, played sequentially) finishes — blocks further item
    // taps in the meantime so rapid re-tapping can't stack up overlapping fillers/responses.
    // _guessingActive alone doesn't cover this: it only goes false on a CORRECT tap, so repeated
    // WRONG taps were never blocked by it.
    private bool                    _processingTap;
    // Separate from _guessingActive: a correct tap stops guessing (StopGuessing()) immediately,
    // but the HUD must stay up until the bubble's success line finishes and FinishSession() tears
    // everything down together — HUD and bubble disappear at the same moment, not HUD first.
    private bool                    _hudShouldBeVisible;
    private Coroutine               _sequentialLinesRoutine;

    // ── Unity ───────────────────────────────────────────────────

    private void Awake()
    {
        // Auto-create ARDialogueMode and DialogueNavigationUI on this GameObject
        // so the user doesn't need to wire them separately.
        _arMode      = GetComponent<ARDialogueMode>() ?? gameObject.AddComponent<ARDialogueMode>();
        _kitchenGame = new KitchenFindGame();
        EnsureNavUI();

        // Hide it here, in Awake() via a direct reference — not Start(), not GameObject.Find().
        // A serialized reference is already resolved before ANY script's Awake() runs (Unity
        // resolves object references during scene deserialization), so this is guaranteed to hide
        // it before the first frame ever renders — no race, no visible flash, regardless of what
        // order other scripts initialize in. GameObject.Find() can't offer that guarantee: it only
        // searches active objects, and whether the target exists yet when Find() runs is a timing
        // race against whatever else is instantiating it.
        if (hudSelectedObjectsRef != null)
        {
            _hudSelectedObjects = hudSelectedObjectsRef;
            _hudSelectedObjects.SetActive(false);
        }
    }

    private void Start()
    {
        // Builds the DialogueStack container and reparents HUD_Selected_Objects into it as early
        // as possible, so that's already done before Begin()/SpawnBubble() needs it. The actual
        // hide-with-no-visible-flash guarantee comes from Awake() (via the direct
        // hudSelectedObjectsRef Inspector reference, not GameObject.Find()); this retry loop is the
        // fallback path for when that reference isn't assigned (then GameObject.Find() is timing-
        // dependent on when HUD_Selected_Objects actually becomes active, hence the retries).
        StartCoroutine(EnsureDialogueStackParentRetrying());

        // If we arrived here via SceneTransitionManager carrying a Find task, begin immediately.
        // Peek first: another task (e.g. Word Naming) may own the pending task in this same scene.
        if (SceneTransitionManager.Instance != null &&
            SceneTransitionManager.Instance.PeekPendingTask(out TaskType task) &&
            task == TaskType.Find &&
            SceneTransitionManager.Instance.ConsumePendingTask(out _))
        {
            Begin();
        }
    }

    // ── Shared Focus Scene services (used by WordNamingTask) ───────────────────

    /// <summary>When true, another task owns HUD_Selected_Objects, so this task's self-heal must not hide it.</summary>
    public bool ExternalTaskOwnsHud { get; set; }

    public CharacterProfileSO CharacterRegistry => characterRegistry;
    public FillerPhraseBankSO FillerPhraseBank   => fillerPhraseBank;
    public Transform NpcStagingPoint => npcStagingPoint;

    /// <summary>The scene's HUD_Selected_Objects (card display), resolved and cached; null if absent.</summary>
    public GameObject HudSelectedObjects
    {
        get
        {
            EnsureDialogueStackParent();
            return _hudSelectedObjects;
        }
    }

    /// <summary>The shared "DialogueStack" parent (HUD + bubble), built on demand; null if the scene has no HUD.</summary>
    public Transform GetDialogueStackParent() => EnsureDialogueStackParent();

    /// <summary>Camera pose that frames <paramref name="agent"/> the same way a Find Object session does.</summary>
    public void ComputeFraming(CharacterAgent agent, out Vector3 camPos, out Quaternion camRot)
        => ComputeCameraPose(agent.gameObject, out camPos, out camRot, out _);

    public void HideOtherNPCs(CharacterAgent except) => FreezeOtherNPCs(except);
    public void RestoreHiddenNPCs() => RestoreOtherNPCs();

    private IEnumerator EnsureDialogueStackParentRetrying()
    {
        for (int attempt = 0; attempt < 60 && _dialogueStackParent == null; attempt++)
        {
            if (EnsureDialogueStackParent() != null) yield break;
            yield return null;
        }
    }

    // ── Public API ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Starts the Find Object sequence. Call from Lumier_MainController.
    /// Does nothing if a session is already active.
    /// Consumes a ready <see cref="FindObjectSessionPool"/> session (item, character, story lines,
    /// and pre-baked TTS audio already prepared in the background) so the sequence normally
    /// plays back instantly. Falls back to waiting for / cold-generating one only if the pool
    /// hasn't produced anything yet (e.g. right at a cold app start).
    /// </summary>
    public void Begin()
    {
        if (_active)
        {
            Debug.LogWarning("[FindObjectTask] Already active — ignoring Begin().");
            return;
        }

        // ── 1. Try to consume a ready pooled session right away ───────────────
        FindObjectPreparedSession session = FindObjectSessionPool.TryConsume();

        // Prefer the NPC whose characterID matches the session's character (when already known);
        // otherwise pick any eligible NPC now so we never block NPC selection on the pool.
        _chosenAgent = (session?.Profile != null
                ? FindNPCByCharacterID(session.Profile.characterID)
                : null)
            ?? PickRandomNPC();

        if (_chosenAgent == null)
        {
            Debug.LogWarning("[FindObjectTask] No eligible CharacterAgent found in the scene. " +
                             "Add CharacterAgent components to your NPC GameObjects.");
            return;
        }

        _active        = true;
        _wrongAttempts = 0;
        _hintLevel     = 0;
        _revealArmed   = false;
        _processingTap = false;

        if (_lumiereButton == null)
            _lumiereButton = lumiereButtonRef != null ? lumiereButtonRef : GameObject.Find("Lumiere_Button");
        if (_lumiereButton != null) _lumiereButton.SetActive(false);

        // Hide the floating task-eligibility icon above the chosen NPC's head for the duration of
        // the session — it otherwise renders through/behind the bubble since both occupy roughly
        // the same screen region while the NPC stands under it.
        _chosenAgent.HideIcon();

        // ── 2. Freeze & hide every other NPC ─────────────────────────────────
        FreezeOtherNPCs(_chosenAgent);

        // If the pool wasn't ready, wait for it (it's already generating) rather than
        // starting a fully redundant cold request. Resolves instantly when `session` is non-null.
        Task<FindObjectPreparedSession> sessionTask = session != null
            ? Task.FromResult(session)
            : FindObjectSessionPool.ConsumeWhenReadyAsync();

        // Prepare fallback dialogue lines, used only if the pool ultimately times out below.
        _lines     = dialogueData != null ? dialogueData.GetLines() : BuildLoadingLines();
        _lineIndex = 0;

        // 3. Pause NPC movement
        PauseNPC(_chosenAgent);

        // 3b. Move the chosen NPC to the designated staging spot, if one's assigned, BEFORE
        // framing the camera around it — so it never stands wherever it happened to already be
        // (potentially blocking the player's view) for the rest of the session.
        _chosenAgentWasMoved = npcStagingPoint != null;
        if (_chosenAgentWasMoved)
        {
            _chosenAgentOriginalPosition = _chosenAgent.transform.position;
            _chosenAgentOriginalRotation = _chosenAgent.transform.rotation;
            _chosenAgent.transform.SetPositionAndRotation(npcStagingPoint.position, npcStagingPoint.rotation);
        }

        // 4. Compute camera pose from collider bounds
        ComputeCameraPose(_chosenAgent.gameObject,
            out Vector3 camPos, out Quaternion camRot, out Vector3 bubbleAnchorPos);

        // 4b. Rotate NPC to face the camera (Y-axis only)
        Vector3 towardCam = camPos - _chosenAgent.transform.position;
        towardCam.y = 0f;
        if (towardCam.sqrMagnitude > 0.001f)
            _chosenAgent.transform.rotation = Quaternion.LookRotation(towardCam, Vector3.up);

        // 5. Enter AR dialogue mode (fade + snap + fade)
        // The callback is async so we can await the (normally already-resolved) session.
        _arMode.EnterDialogueMode(camPos, camRot, async () =>
        {
            FindObjectPreparedSession ready = null;
            try
            {
                ready = await sessionTask;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[FindObjectTask] Session pool wait failed: {e.Message}");
            }

            if (ready != null)
            {
                ApplyPreparedSession(ready);
                Debug.Log($"[FindObjectTask] Story received ({_lines.Count} lines). Target key: {TargetItemKey}");
            }
            // If the pool timed out entirely, _lines already holds the fallback set above and
            // CurrentGameItem/TargetItemKey/CurrentProfile remain unset for this degraded session.

            // 6. Create/activate speech bubble
            SpawnBubble(_chosenAgent, bubbleAnchorPos);

            if (_bubble != null)
            {
                _bubble.OnExitClicked = () => FinishSession();
                // So the whole session (story, wrong-guess/hint/success follow-ups, fillers) sounds
                // consistently like this character instead of a fixed default voice — see
                // CharacterVoiceMap. The pooled story's pre-baked audio was already synthesized with
                // this same mapping in FindObjectSessionPool, so this doesn't change how that
                // sounds, just everything spoken live from here on.
                VoiceCast.Initialize(characterRegistry);
                OpenAI.Voice liveVoice = CharacterVoiceMap.GetVoice(CurrentProfile);
                float        livePitch = CharacterVoiceMap.GetPitch(CurrentProfile);
                _bubble.SetVoice(liveVoice, livePitch);
                FillerVoiceCache.Prepare(fillerPhraseBank, liveVoice); // fillers in this character's on-device voice
                Debug.Log($"[FindObjectTask] Live bubble voice for '{CurrentProfile?.displayName ?? "(no profile)"}' " +
                          $"(age={CurrentProfile?.ageRange}, gender={CurrentProfile?.gender}, " +
                          $"creature={CurrentProfile?.creatureType}) -> voice '{liveVoice.Id}', pitch {livePitch}");
            }

            // 6b. Start talking animation
            SetTalking(_chosenAgent, true);

            // 7. Show nav arrows (paging through the story)
            EnsureNavUI();
            _navUI.OnPrevious   = OnPrev;
            _navUI.OnNext       = OnNext;
            _navUI.OnLookAround = OnLookAroundClicked;
            _navUI.OnHint       = OnHintRequested;
            _navUI.OnPlayAgain  = () => FinishSession(playAgain: true);
            _navUI.OnDone       = () => FinishSession();
            // _navUI persists across sessions (unlike _bubble, destroyed/recreated each time) — a
            // hint shown and never used in a previous session would otherwise still be showing now.
            _navUI.HideHintButton();
            _navUI.Show(_lineIndex, _lines.Count);

            // 8. Display first line
            ShowLine(_lineIndex);
        });
    }

    /// <summary>Ends the session externally (e.g. if the user cancels).</summary>
    public void End() => FinishSession();

    /// <summary>
    /// Applies a consumed <see cref="FindObjectPreparedSession"/> to this task's session state:
    /// item, character, running conversation (for wrong-guess/hint follow-ups), and the
    /// pre-baked dialogue lines (each carrying its pre-synthesized audio clip).
    /// </summary>
    private void ApplyPreparedSession(FindObjectPreparedSession session)
    {
        CurrentGameItem = session.Item;
        CurrentProfile  = session.Profile;
        TargetItemKey   = session.Item.Key;
        _conversation   = session.Conversation;
        _speakerName    = session.SpeakerName;
        _storyKeywords  = session.Keywords;

        if (characterRegistry != null && CurrentProfile != null && !string.IsNullOrEmpty(session.CharacterLastUpdate))
            characterRegistry.SetLastUpdate(CurrentProfile.characterID, session.CharacterLastUpdate);

        _lines = session.Lines
            .Select(l => new DialogueLine { speakerName = _speakerName, text = l.Text, clip = l.Clip })
            .ToList();
        _lineIndex = 0;
    }

    // ── Private — sequence steps ───────────────────────────────────────────────

    private void OnPrev()
    {
        if (_lineIndex <= 0) return;
        _lineIndex--;
        ShowLine(_lineIndex);
        _navUI.RefreshButtons(_lineIndex, _lines.Count);
    }

    private void OnNext()
    {
        if (_lineIndex >= _lines.Count - 1)
        {
            if (_guessingActive) return; // already past Look Around — ▶ simply has nowhere further to go
            // Last story line — show the "Look Around" prompt instead of silently starting
            // guessing. The player explicitly opts in to leaving the NPC close-up framing.
            _navUI?.ShowLookAround();
            return;
        }
        _lineIndex++;
        ShowLine(_lineIndex);
        _navUI.RefreshButtons(_lineIndex, _lines.Count);
    }

    private void ShowLine(int index)
    {
        if (_bubble == null) return;
        _bubble.Show(_lines[index]);
    }

    /// <summary>
    /// "Look Around" was tapped: reverses the NPC close-up camera framing back to a normal view
    /// of the room (bubble stays up, NPC stays frozen, no scene change), then enters guessing.
    /// </summary>
    private void OnLookAroundClicked()
    {
        if (_arMode != null && _arMode.IsInDialogueMode)
            _arMode.ExitDialogueMode(EnterGuessingPhase);
        else
            EnterGuessingPhase();
    }

    /// <summary>Starts listening for taps on scene objects via the ubiquitous Interactive click event.</summary>
    private void EnterGuessingPhase()
    {
        _guessingActive = true;
        Interactive.OnAnyInteractiveClicked += OnItemTapped;

        // Clear any leftover state from a previous session.
        _bubble?.HideHelper();
        CommandsCenter.Manager?.Card?.ForceHideImmediate(CARD_SLOT_INDEX);

        // Reveal HUD_Selected_Objects now, right when "Look Around" is tapped — not gated behind
        // the player's first actual tap. It shows empty (no card content yet) until that first tap
        // populates it; stays visible for the rest of guessing; FinishSession() hides it again.
        if (_hudSelectedObjects != null) _hudSelectedObjects.SetActive(true);
        _hudShouldBeVisible = true;
        RepositionBubbleInStack();

        // Swap the "Look Around" button back for the ◀ ▶ story arrows — the player can keep
        // re-reading the story at any point while guessing, not just before it.
        _navUI?.Show(_lineIndex, _lines.Count);

        SetupFacePiP(_chosenAgent);

        // Keywords from the AI's initial story response — a quick reminder of what/why while the
        // player is actively searching, not shown any earlier than this (confirmed timing).
        Debug.Log(_storyKeywords != null && _storyKeywords.Count > 0
            ? $"[FindObjectTask] Showing keywords: {string.Join(", ", _storyKeywords)}"
            : "[FindObjectTask] _storyKeywords is null/empty at EnterGuessingPhase() — nothing to show.");
        _bubble?.ShowKeywords(_storyKeywords);
    }

    // ── Private — tap handling (correct / wrong / hint) ────────────────────────

    /// <summary>Single HUD card slot (Object_2 / middle) used to show the currently-tapped item.</summary>
    private const int CARD_SLOT_INDEX = 1;

    private void OnItemTapped(Interactive tapped)
    {
        if (!_active || !_guessingActive || _processingTap || tapped == null) return;

        string key = tapped.gameObject.name;

        // Show the tapped object in the single HUD slot regardless of correct/wrong. HUD's active
        // state may change as part of this (existing Card code manages that) — reposition the
        // bubble relative to it afterward rather than guessing when exactly that toggle happens.
        if (CommandsCenter.Manager != null && CommandsCenter.Manager.Card != null)
            StartCoroutine(ShowTappedItemThenReposition(key));

        if (string.Equals(key, TargetItemKey, System.StringComparison.OrdinalIgnoreCase))
            HandleCorrectTap();
        else
            HandleWrongTap(key);
    }

    private IEnumerator ShowTappedItemThenReposition(string key)
    {
        // HUD_Selected_Objects is already visible by this point — EnterGuessingPhase() reveals it
        // as soon as "Look Around" is tapped, not gated behind the first actual tap.
        yield return StartCoroutine(CommandsCenter.Manager.put_single_object_in_card(key, CARD_SLOT_INDEX));
        RepositionBubbleInStack();
    }

    private void StopGuessing()
    {
        if (!_guessingActive) return;
        _guessingActive = false;
        Interactive.OnAnyInteractiveClicked -= OnItemTapped;
    }

    private void HandleCorrectTap()
    {
        _processingTap = true; // defensive — StopGuessing() already blocks further taps via _guessingActive
        StopGuessing();
        _navUI?.HideHintButton();
        _bubble?.HideHelper(); // drop the filler/hint panel and thinking indicator
        // Clear the picked item out of the HUD slot right away rather than waiting for
        // FinishSession() — that only runs once the success line below finishes playing, which
        // would leave the tapped item sitting in Object_2 for the whole congratulatory message.
        CommandsCenter.Manager?.Card?.ForceHideImmediate(CARD_SLOT_INDEX);
        // Correct guess: the character responds in the main bubble, not the helper panel.
        _ = RunFollowupAsync(_kitchenGame.BuildSuccessMessage(CurrentGameItem),
                              fallbackLines: new List<string> { "Great job — you found it!" },
                              onComplete: () =>
                              {
                                  _processingTap = false;
                                  // Offer another round instead of always ending the session.
                                  if (_navUI != null) _navUI.ShowPlayAgainChoice();
                                  else FinishSession();
                              },
                              useHelper: false);
    }

    private void HandleWrongTap(string wrongKey)
    {
        _wrongAttempts++;
        _processingTap = true; // cleared once this tap's whole dialogue sequence finishes playing

        // The one try granted after the glow reveal (OnHintRequested()) was also wrong — stop
        // nudging and show the item outright instead of giving more spatial hints.
        if (_revealArmed)
        {
            RevealItemInHud();
            return;
        }

        if (fillerPhraseBank != null)
            _bubble?.ShowHelperStitchedFiller(fillerPhraseBank.wrongGuessPhrases.PickRandomPhrases());
        else if (fillerBank != null)
            _bubble?.ShowHelperFiller(fillerBank.GetRandomWrongGuessFiller());
        else
            Debug.LogWarning("[FindObjectTask] Neither fillerPhraseBank nor fillerBank is assigned — " +
                              "no filler/thinking-indicator will play on a wrong tap.");

        if (_wrongAttempts >= FindObjectDifficultyManager.CurrentSettings.wrongAttemptsForHint)
            _navUI?.ShowHintButton();

        // Wrong guess: the nudge goes in the helper panel, never overwriting the story above.
        _ = RunFollowupAsync(_kitchenGame.BuildWrongGuessMessage(CurrentGameItem, wrongKey),
                              fallbackLines: new List<string> { "That's not quite it — want to try again?" },
                              onComplete: () => _processingTap = false,
                              useHelper: true);
    }

    /// <summary>
    /// Fires once, when the glowing hint button (shown after
    /// <see cref="FindObjectDifficultyManager.CurrentSettings"/>'s wrong-tap threshold) is
    /// clicked: makes the target item glow in the scene via its own
    /// <see cref="GlowEffect"/> component and gives the player one more try before
    /// <see cref="RevealItemInHud"/> shows it outright.
    /// </summary>
    private void OnHintRequested()
    {
        _hintLevel++;
        _revealArmed = true;
        _processingTap = true; // cleared once this hint's whole dialogue sequence finishes playing
        // One-shot: this is a single escalation to "it's glowing, try again", not a repeatable
        // button for ever-more-specific text hints.
        _navUI?.HideHintButton();

        // Attach GlowEffect to just this one item at runtime rather than requiring every
        // find-able item in the scene to have it pre-authored — it's only ever needed on
        // whichever single item happens to be the target for this session.
        Interactive target = CommandsCenter.Manager?.GetInteractive(TargetItemKey);
        if (target != null)
        {
            _targetGlow = target.GetComponent<GlowEffect>();
            _targetGlowWasAdded = _targetGlow == null;
            if (_targetGlowWasAdded) _targetGlow = target.gameObject.AddComponent<GlowEffect>();
            _targetGlow.Activate();
        }
        else
        {
            Debug.LogWarning($"[FindObjectTask] Could not find target Interactive '{TargetItemKey}' — " +
                              "reveal will skip the glow cue and go straight to the text prompt.");
        }

        if (fillerPhraseBank != null)
            _bubble?.ShowHelperStitchedFiller(fillerPhraseBank.hintPhrases.PickRandomPhrases());
        else if (fillerBank != null)
            _bubble?.ShowHelperFiller(fillerBank.GetRandomHintFiller());

        _ = RunFollowupAsync(_kitchenGame.BuildGlowRevealMessage(CurrentGameItem),
                              fallbackLines: new List<string> { "Look closely — it's glowing now! Give it one more try." },
                              onComplete: () => _processingTap = false,
                              useHelper: true);
    }

    /// <summary>
    /// Last resort after the post-glow try is also wrong: shows the target directly in the HUD
    /// slot (same slot a correct tap would have used) so the player can see and then tap it,
    /// rather than ending the session for them. The glow stays on until the real correct tap.
    /// </summary>
    private void RevealItemInHud()
    {
        _revealArmed = false;

        if (CommandsCenter.Manager != null && CommandsCenter.Manager.Card != null)
            StartCoroutine(ShowTappedItemThenReposition(TargetItemKey));

        // Important enough to say in the main bubble, not the helper panel.
        _ = RunFollowupAsync(_kitchenGame.BuildFullRevealMessage(CurrentGameItem),
                              fallbackLines: new List<string> { "Here it is — right there! Go ahead and tap it." },
                              onComplete: () => _processingTap = false,
                              useHelper: false);
    }

    /// <summary>
    /// Appends <paramref name="userTurn"/> to the running conversation, sends it, and plays the
    /// resulting lines back sequentially (each shown + spoken, auto-advancing once TTS finishes).
    /// Falls back to <paramref name="fallbackLines"/> if the API call fails.
    /// </summary>
    private async Task RunFollowupAsync(Message userTurn, List<string> fallbackLines, System.Action onComplete = null, bool useHelper = false)
    {
        _conversation.Add(userTurn);

        string json = null;
        try
        {
            // Fast/cheap model for these low-stakes follow-ups — the main story (which sets up
            // the whole session) is the one call still worth the better/slower model.
            json = await _kitchenGame.SendAsync(_conversation, useFastModel: true);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[FindObjectTask] Follow-up request failed: {e.Message}");
        }

        List<string> lines;
        if (!string.IsNullOrEmpty(json))
        {
            _conversation.Add(new Message(Role.Assistant, json));
            lines = KitchenFindGame.ParseLinesResponse(json).Lines;
        }
        else
        {
            lines = fallbackLines;
        }

        PlaySequentialLines(lines, onComplete, useHelper);
    }

    /// <summary>Shows each line one at a time (main bubble or helper panel), auto-advancing once TTS playback finishes.</summary>
    private void PlaySequentialLines(List<string> lines, System.Action onComplete, bool useHelper)
    {
        if (_sequentialLinesRoutine != null) StopCoroutine(_sequentialLinesRoutine);
        _sequentialLinesRoutine = StartCoroutine(SequentialLinesRoutine(lines, onComplete, useHelper));
    }

    private IEnumerator SequentialLinesRoutine(List<string> lines, System.Action onComplete, bool useHelper)
    {
        foreach (string line in lines)
        {
            if (_bubble == null) break;
            var dialogueLine = new DialogueLine { speakerName = _speakerName, text = line };
            if (useHelper) _bubble.ShowHelper(dialogueLine);
            else           _bubble.Show(dialogueLine);

            yield return null; // let TTS start
            yield return new WaitUntil(() => TTSManager.Manager == null || !TTSManager.Manager.IsPlaying);
            yield return new WaitForSeconds(0.4f);
        }

        _sequentialLinesRoutine = null;
        onComplete?.Invoke();
    }

    /// <param name="playAgain">
    /// When true, the normal teardown still runs but the player is NOT sent home — a fresh round
    /// (<see cref="Begin"/>) starts right after instead.
    /// </param>
    private void FinishSession(bool playAgain = false)
    {
        if (!_active) return;
        _active = false;

        if (_sequentialLinesRoutine != null)
        {
            StopCoroutine(_sequentialLinesRoutine);
            _sequentialLinesRoutine = null;
        }
        StopGuessing();
        // Synchronous, not the ResetImage coroutine — its 1-second delay before disabling the
        // camera can get cut off by the scene transition that follows shortly after this,
        // leaving the camera active and rendering its empty clear color indefinitely.
        CommandsCenter.Manager?.Card?.ForceHideImmediate(CARD_SLOT_INDEX);
        _hudShouldBeVisible = false;
        if (_hudSelectedObjects != null) _hudSelectedObjects.SetActive(false);

        // Stays hidden between rounds — Begin() would only hide it again straight away.
        if (_lumiereButton != null) _lumiereButton.SetActive(!playAgain);

        // The reveal glow lives on the world item itself, outside anything else this method
        // already tears down — clear it explicitly or it stays lit after the session ends.
        if (_targetGlow != null)
        {
            _targetGlow.Deactivate();
            // Only destroy it if we added it ourselves (the item had no authored GlowEffect) —
            // an author-placed one should survive for next time, just switched off.
            if (_targetGlowWasAdded) Destroy(_targetGlow);
            _targetGlow = null;
        }
        _targetGlowWasAdded = false;
        _revealArmed = false;

        // Captured before _chosenAgent is cleared below: the async fade paths (ExitDialogueMode/
        // FadeOutThen) don't invoke `teardown` until a later frame, by which point the field would
        // already be null if referenced directly inside the closure.
        CharacterAgent finishedAgent      = _chosenAgent;
        bool           wasMoved           = _chosenAgentWasMoved;
        Vector3        originalPosition   = _chosenAgentOriginalPosition;
        Quaternion     originalRotation   = _chosenAgentOriginalRotation;

        // Everything visible disappearing (bubble, nav, NPC reactions) plus the scene switch
        // itself all happen inside this callback, so they're masked by a fade rather than popping
        // instantly — avoids any one-frame overlap between the dying bubble and the incoming
        // scene's HUD.
        System.Action teardown = () =>
        {
            TeardownFacePiP();

            _bubble?.Hide();
            _navUI?.Hide();

            SetTalking(finishedAgent, false);
            finishedAgent?.ShowIcon(TaskType.Find); // restore the floating icon hidden at session start

            // Move it back to where it actually belongs in the world, now that guessing is over.
            if (wasMoved && finishedAgent != null)
                finishedAgent.transform.SetPositionAndRotation(originalPosition, originalRotation);

            if (finishedAgent != null) ResumeNPC(finishedAgent);
            RestoreOtherNPCs();

            if (_bubble != null)
            {
                Destroy(_bubble.gameObject);
                _bubble = null;
            }

            if (playAgain)
            {
                // Wait out FadeOutThen's own fade-back-in so the new round's fade starts clean.
                StartCoroutine(BeginNextRoundAfterFade());
                return;
            }

            if (SceneTransitionManager.Instance != null)
                SceneTransitionManager.Instance.ReturnHome();
        };

        // "Look Around" already exits dialogue framing before guessing starts, so by the time a
        // session finishes we're normally already out of it — ExitDialogueMode() would no-op (and
        // never fire its callback) in that case, so fall back to a plain fade-out instead of
        // cutting straight to teardown with no masking at all.
        if (_arMode != null && _arMode.IsInDialogueMode)
            _arMode.ExitDialogueMode(teardown);
        else if (_arMode != null)
            _arMode.FadeOutThen(teardown);
        else
            teardown();

        _chosenAgent         = null;
        _chosenAgentWasMoved = false;
        CurrentGameItem      = null;
        TargetItemKey        = null;
        CurrentProfile       = null;
        _conversation        = null;
        _storyKeywords       = null;
        _wrongAttempts       = 0;
        _hintLevel           = 0;
        _processingTap       = false;
    }

    private IEnumerator BeginNextRoundAfterFade()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        Begin();
    }

    // ── Private — fallback dialogue ────────────────────────────────────────────

    /// <summary>
    /// Returns a single placeholder line shown while the API call is in flight
    /// or if no <see cref="FindObjectDialogueData"/> asset is assigned.
    /// Replaced by the API clue in the <see cref="Begin"/> callback.
    /// </summary>
    private static IReadOnlyList<DialogueLine> BuildLoadingLines() =>
        new List<DialogueLine>
        {
            new DialogueLine { speakerName = "Lumiere", text = "Let me think of something for you…" }
        };

    // ── Private — NPC selection ────────────────────────────────────────────────

    /// <summary>
    /// Returns the first active <see cref="CharacterAgent"/> whose
    /// <c>characterID</c> matches <paramref name="id"/> (case-insensitive),
    /// or <c>null</c> if none is found in the scene.
    /// </summary>
    private static CharacterAgent FindNPCByCharacterID(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
#if UNITY_2023_1_OR_NEWER
        CharacterAgent[] all = Object.FindObjectsByType<CharacterAgent>(FindObjectsSortMode.None);
#else
        CharacterAgent[] all = Object.FindObjectsOfType<CharacterAgent>();
#endif
        foreach (var agent in all)
        {
            if (agent != null && agent.gameObject.activeInHierarchy &&
                string.Equals(agent.characterID, id, System.StringComparison.OrdinalIgnoreCase))
                return agent;
        }
        return null;
    }

    private static CharacterAgent PickRandomNPC()
    {
#if UNITY_2023_1_OR_NEWER
        CharacterAgent[] all = Object.FindObjectsByType<CharacterAgent>(FindObjectsSortMode.None);
#else
        CharacterAgent[] all = Object.FindObjectsOfType<CharacterAgent>();
#endif
        // Filter: accept all agents, or those explicitly allowing TaskType.Find
        var eligible = new System.Collections.Generic.List<CharacterAgent>();
        foreach (var agent in all)
        {
            if (agent == null || !agent.gameObject.activeInHierarchy) continue;
            if (agent.eligibleTaskTypes == null || agent.eligibleTaskTypes.Count == 0 ||
                agent.eligibleTaskTypes.Contains(TaskType.Find))
            {
                eligible.Add(agent);
            }
        }

        if (eligible.Count == 0) return null;
        return eligible[Random.Range(0, eligible.Count)];
    }

    // ── Private — camera framing ───────────────────────────────────────────────

    /// <summary>
    /// Computes the ideal camera position / rotation to frame the NPC,
    /// and the world position where the speech bubble should be anchored.
    ///
    /// Algorithm:
    ///   1. Get Collider.bounds (falls back to Renderer aggregate bounds).
    ///   2. Compute available screen area: subtract bubble panel (top) and edge margins.
    ///   3. Camera distance so the full character fits inside the available area.
    ///   4. Camera placed on the viewer's side, level with the character centre.
    ///   5. Aim point raised above the character centre so the character appears in
    ///      the lower clear zone (below the bubble panel) rather than at screen centre.
    /// </summary>
    private void ComputeCameraPose(
        GameObject npcGO,
        out Vector3 camPos,
        out Quaternion camRot,
        out Vector3 bubblePos)
    {
        Bounds bounds = GetNPCBounds(npcGO);

        // ── Commented out: new bubble-aware framing (caused floating illusion) ──
        // float frameHeight  = bounds.size.y;
        // float frameWidth   = Mathf.Max(bounds.size.x, bounds.size.z);
        // float frameCentreY = bounds.center.y;
        // Vector3 focusPt    = new Vector3(bounds.center.x, frameCentreY, bounds.center.z);
        // Camera cam  = Camera.main;
        // float fovY  = cam != null ? cam.fieldOfView : 60f;
        // float fovX  = cam != null ? Camera.VerticalToHorizontalFieldOfView(fovY, cam.aspect) : 80f;
        // float scrH  = Screen.height > 0 ? Screen.height : 1080f;
        // float topReservedFrac = Mathf.Clamp01(bubbleReservedPx / scrH);
        // float usableHalfFrac = Mathf.Max(0.5f - topReservedFrac - edgeMarginFrac, 0.05f);
        // float halfFrameH = frameHeight * 0.5f;
        // float halfFrameW = frameWidth  * 0.5f;
        // float distFromH  = halfFrameH / (usableHalfFrac * Mathf.Tan(fovY * 0.5f * Mathf.Deg2Rad));
        // float distFromW  = halfFrameW / ((0.5f - edgeMarginFrac) * Mathf.Tan(fovX * 0.5f * Mathf.Deg2Rad));
        // float distance   = Mathf.Clamp(Mathf.Max(distFromH, distFromW), minCameraDistance, maxCameraDistance);
        // camPos   = focusPt + toCamera * distance;
        // camPos.y = focusPt.y;
        // camRot = Quaternion.LookRotation(focusPt - camPos, Vector3.up);
        // ──────────────────────────────────────────────────────────────────────

        float totalHeight = bounds.size.y;
        float totalWidth  = Mathf.Max(bounds.size.x, bounds.size.z);

        // Humanoid: height/width > threshold → frame upper half (waist → head)
        bool isHumanoid = (totalHeight > 0.01f) && (totalHeight / Mathf.Max(totalWidth, 0.01f) > humanoidRatioThreshold);

        float frameYMin, frameYMax;
        if (isHumanoid)
        {
            float midY  = bounds.min.y + totalHeight * 0.5f;
            frameYMin   = midY;
            frameYMax   = bounds.max.y;
        }
        else
        {
            frameYMin   = bounds.min.y;
            frameYMax   = bounds.max.y;
        }

        float frameHeight  = frameYMax - frameYMin;
        float frameCentreY = (frameYMin + frameYMax) * 0.5f + framingVerticalBias;
        Vector3 focusPt    = new Vector3(bounds.center.x, frameCentreY, bounds.center.z);

        Camera cam = Camera.main;
        float fovY  = cam != null ? cam.fieldOfView : 60f;
        float fovX  = cam != null ? Camera.VerticalToHorizontalFieldOfView(fovY, cam.aspect) : 80f;

        float halfFrameH  = frameHeight * 0.5f;
        float halfFrameW  = totalWidth  * 0.5f;
        float distFromH   = halfFrameH  / (screenFillFraction * Mathf.Tan(fovY * 0.5f * Mathf.Deg2Rad));
        float distFromW   = halfFrameW  / (Mathf.Tan(fovX * 0.5f * Mathf.Deg2Rad) * 0.9f);
        float distance    = Mathf.Clamp(Mathf.Max(distFromH, distFromW), minCameraDistance, maxCameraDistance);

        Vector3 toCamera = Camera.main != null
            ? Camera.main.transform.position - focusPt
            : npcGO.transform.forward;
        toCamera.y = 0f;
        if (toCamera.sqrMagnitude < 0.001f) toCamera = npcGO.transform.forward;
        toCamera.Normalize();

        camPos   = focusPt + toCamera * distance;
        camPos.y = focusPt.y;

        // Tilt the camera upward so the character appears in the lower clear zone
        // (below the speech bubble panel) rather than at the screen centre.
        //
        // With a level camera, focusPt is at screen centre (NDC-y = 0).
        // We want focusPt to appear at the CENTRE of the area below the bubble:
        //   targetNDC = -(2 * targetCentreY_fromTop - 1)
        //   targetCentreY_fromTop = bubbleScreenFraction + (1 - bubbleScreenFraction) / 2
        // Raising the aim point by aimOffsetY makes focusPt project below centre:
        //   focusPt NDC-y ≈ -aimOffsetY / (distance * tan(fovY/2))
        float targetCentreY = bubbleScreenFraction + (1f - bubbleScreenFraction) * 0.5f;
        float targetNDC     = -(2f * targetCentreY - 1f);   // negative = below centre
        float aimOffsetY    = -targetNDC * distance * Mathf.Tan(fovY * 0.5f * Mathf.Deg2Rad);
        Vector3 aimPt       = new Vector3(focusPt.x, focusPt.y + aimOffsetY, focusPt.z);

        camRot = Quaternion.LookRotation(aimPt - camPos, Vector3.up);

        // Bubble anchor: just above the top of the collider
        bubblePos = new Vector3(bounds.center.x,
                                bounds.max.y + bubbleAboveHead,
                                bounds.center.z);
    }

    private static Bounds GetNPCBounds(GameObject go)
    {
        // 1. Prefer Renderer bounds — these match the actual visible mesh.
        //    CharacterController/Collider bounds represent the physics capsule which
        //    is often larger or misaligned with the mesh, causing the camera to frame
        //    empty space above the character's head.
        Renderer[] rends = go.GetComponentsInChildren<Renderer>();
        if (rends.Length > 0)
        {
            Bounds b = rends[0].bounds;
            for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
            return b;
        }

        // 2. Fall back to Collider bounds if no renderers found
        Collider col = go.GetComponentInChildren<Collider>();
        if (col != null) return col.bounds;

        // 3. Last resort: a 1×2×1 box at the NPC's feet
        return new Bounds(go.transform.position + Vector3.up, new Vector3(1f, 2f, 1f));
    }

    // ── Private — freeze / restore all other NPCs ──────────────────────────────

    private void FreezeOtherNPCs(CharacterAgent except)
    {
        _frozenAgents.Clear();
#if UNITY_2023_1_OR_NEWER
        CharacterAgent[] all = Object.FindObjectsByType<CharacterAgent>(FindObjectsSortMode.None);
#else
        CharacterAgent[] all = Object.FindObjectsOfType<CharacterAgent>();
#endif
        foreach (var agent in all)
        {
            if (agent == null || agent == except || !agent.gameObject.activeInHierarchy) continue;

            PauseNPC(agent);

            // The floating task-eligibility icon lives outside the renderer hierarchy below (a
            // separate object CharacterAgent controls, not a child of it), so disabling renderers
            // doesn't hide it — without this it keeps floating in place over a now-invisible NPC.
            agent.HideIcon();

            // Disable all renderers so the NPC is invisible
            Renderer[] rends = agent.GetComponentsInChildren<Renderer>(true);
            bool[] wasEnabled = new bool[rends.Length];
            for (int i = 0; i < rends.Length; i++)
            {
                wasEnabled[i] = rends[i].enabled;
                rends[i].enabled = false;
            }

            // Disable CharacterController so physics capsule cannot be hit
            var cc = agent.GetComponent<CharacterController>();
            bool hadCC = cc != null && cc.enabled;
            if (cc != null) cc.enabled = false;

            _frozenAgents.Add(new FrozenAgent
            {
                agent         = agent,
                renderers     = rends,
                wasEnabled    = wasEnabled,
                hadController = hadCC
            });
        }
    }

    private void RestoreOtherNPCs()
    {
        foreach (var frozen in _frozenAgents)
        {
            if (frozen.agent == null) continue;

            for (int i = 0; i < frozen.renderers.Length; i++)
                if (frozen.renderers[i] != null)
                    frozen.renderers[i].enabled = frozen.wasEnabled[i];

            var cc = frozen.agent.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = frozen.hadController;

            frozen.agent.ShowIcon(TaskType.Find);
            ResumeNPC(frozen.agent);
        }
        _frozenAgents.Clear();
    }

    // ── Private — talking animation ────────────────────────────────────────────

    internal static void SetTalking(CharacterAgent agent, bool talking)
    {
        if (agent == null) return;
        foreach (var anim in agent.GetComponentsInChildren<Animator>(true))
        {
            if (anim == null || !anim.isActiveAndEnabled || anim.runtimeAnimatorController == null) continue;
            foreach (var p in anim.parameters)
            {
                if (p.name == "IsTalking" && p.type == AnimatorControllerParameterType.Bool)
                {
                    anim.SetBool("IsTalking", talking);
                    break;
                }
            }
        }
    }

    // ── Private — NPC pause / resume ──────────────────────────────────────────

    internal static void PauseNPC(CharacterAgent agent)
    {
        GameObject go = agent.gameObject;
        go.GetComponent<NPCRouteWander>()?.Pause();
        go.GetComponent<NPCPatrol>()?.Pause();
        // NPCWander uses NavMeshAgent; disable the component to stop it
        var wander = go.GetComponent<NPCWander>();
        if (wander != null) wander.enabled = false;

        // CharacterMover is a separate component with its own Update() that keeps applying
        // whatever axis/target NPCWander last gave it via SetInput() — disabling NPCWander only
        // stops it from calling SetInput() again, it does NOT zero out the last input. Left alone,
        // the "paused" NPC keeps walking on that stale input every frame (nothing left to stop it),
        // so by the time Begin() sets its transform to the staging point, CharacterMover.Update()
        // immediately drags it away again on the next frame — looking like it lands at a random
        // spot. Zero the input before disabling the component outright so it can't move at all.
        var mover = go.GetComponent<Controller.CharacterMover>();
        if (mover != null)
        {
            mover.SetInput(Vector2.zero, go.transform.position + go.transform.forward, false, false);
            mover.enabled = false;
        }
    }

    internal static void ResumeNPC(CharacterAgent agent)
    {
        if (agent == null) return;
        GameObject go = agent.gameObject;
        go.GetComponent<NPCRouteWander>()?.Resume();
        go.GetComponent<NPCPatrol>()?.Resume();
        var mover = go.GetComponent<Controller.CharacterMover>();
        if (mover != null) mover.enabled = true;
        var wander = go.GetComponent<NPCWander>();
        if (wander != null) wander.enabled = true;
    }

    // ── Private — speech bubble ────────────────────────────────────────────────

    private void SpawnBubble(CharacterAgent agent, Vector3 worldPos)
    {
        if (_bubble != null) Destroy(_bubble.gameObject);

        if (speechBubblePrefab != null)
        {
            // Prefer iconAnchor for placement when available because some NPC colliders include
            // extra geometry and produce overly high bounds.max.y. Custom prefabs keep their own
            // designed placement/canvas — not re-parented into the shared dialogue stack below.
            Vector3 spawnPos = worldPos;
            if (agent != null && agent.iconAnchor != null)
                spawnPos = agent.iconAnchor.position + Vector3.up * bubbleAboveHead;

            GameObject prefabGO = Instantiate(speechBubblePrefab, spawnPos, Quaternion.identity);
            prefabGO.name = "SpeechBubble_" + agent.characterID;
            _bubble = prefabGO.GetComponent<SpeechBubbleUI>() ?? prefabGO.AddComponent<SpeechBubbleUI>();
            return;
        }

        // Explicit RectTransform from the start — this GameObject used to get one implicitly via
        // Canvas's own [RequireComponent(RectTransform)] when SpeechBubbleUI unconditionally added
        // a Canvas. Now that it conditionally reuses an ancestor Canvas instead, a plain GameObject
        // here would carry a plain Transform into a UI/Canvas hierarchy, which anchors incorrectly —
        // almost certainly why the bubble ended up positioned off-screen.
        GameObject bubbleGO = new GameObject("SpeechBubble_" + agent.characterID, typeof(RectTransform));

        // Parent into the shared HUD_Selected_Objects stack, if this scene has one. Must
        // SetParent() BEFORE AddComponent<SpeechBubbleUI>() — its Awake() checks for an ancestor
        // Canvas to decide whether to reuse it instead of creating its own, and Awake() fires
        // synchronously on AddComponent.
        Transform stackParent = EnsureDialogueStackParent();
        if (stackParent != null)
            bubbleGO.transform.SetParent(stackParent, false);
        // else: no shared stack in this scene — SpeechBubbleUI.Awake() finds no ancestor Canvas
        // and falls back to its old standalone-Canvas behavior.

        _bubble = bubbleGO.AddComponent<SpeechBubbleUI>();

        if (stackParent != null)
            RepositionBubbleInStack();
    }

    // ── Private — shared dialogue stack (HUD_Selected_Objects + bubble) ────────────
    //
    // Explicit, directly-computed positions — deliberately NOT a VerticalLayoutGroup. That was
    // tried first and produced positions neither of us could predict or debug without visual
    // access to the Editor. This is simpler to reason about: one parent ("DialogueStack"), and
    // every child's anchoredPosition is a plain number this code computes itself.

    private const string HudSelectedObjectsName = "HUD_Selected_Objects";
    private const string DialogueStackName      = "DialogueStack";
    private const float  DialogueStackSpacing   = 20f;
    private Transform _dialogueStackParent; // cached once found/built for this scene load

    // Cached the moment it's found — GameObject.Find() only searches ACTIVE objects, so once this
    // is deactivated (see below), re-finding it by name would silently fail every time. Every
    // show/hide/reposition call in this file must go through this cached reference, never
    // GameObject.Find(HudSelectedObjectsName) again.
    private GameObject _hudSelectedObjects;

    /// <summary>
    /// Locates "HUD_Selected_Objects" in the scene and ensures it (and the speech bubble) share a
    /// single "DialogueStack" parent, both explicitly anchored top-center within it. Built fresh at
    /// runtime rather than depending on a hand-authored scene container (the previous
    /// "Chat_Container" setup was legacy and has been removed). Returns null if
    /// HUD_Selected_Objects isn't present in this scene, so callers fall back to a standalone bubble.
    /// </summary>
    private Transform EnsureDialogueStackParent()
    {
        if (_dialogueStackParent != null) return _dialogueStackParent;

        GameObject hud = _hudSelectedObjects != null ? _hudSelectedObjects : GameObject.Find(HudSelectedObjectsName);
        if (hud == null) return null;
        _hudSelectedObjects = hud;

        // Already built (e.g. a previous Find Object session this scene load)?
        if (hud.transform.parent != null && hud.transform.parent.name == DialogueStackName)
        {
            _dialogueStackParent = hud.transform.parent;
            return _dialogueStackParent;
        }

        Canvas hostCanvas = hud.GetComponentInParent<Canvas>();
        if (hostCanvas == null) return null; // don't build a UI hierarchy with nothing to render it

        GameObject stackGO = new GameObject(DialogueStackName, typeof(RectTransform));
        stackGO.transform.SetParent(hostCanvas.transform, false);

        RectTransform stackRT = stackGO.GetComponent<RectTransform>();
        stackRT.anchorMin        = new Vector2(0.5f, 1f);
        stackRT.anchorMax        = new Vector2(0.5f, 1f);
        stackRT.pivot            = new Vector2(0.5f, 1f);
        stackRT.anchoredPosition = new Vector2(0f, -Screen.height * 0.035f);
        stackRT.sizeDelta        = Vector2.zero; // just an anchor point — children are positioned explicitly, not auto-laid-out

        hud.transform.SetParent(stackGO.transform, false);
        hud.transform.SetAsFirstSibling();

        RectTransform hudRT = hud.GetComponent<RectTransform>();
        if (hudRT != null)
        {
            // Pin HUD_Selected_Objects directly at the stack's anchor point (top-center, no offset).
            hudRT.anchorMin        = new Vector2(0.5f, 1f);
            hudRT.anchorMax        = new Vector2(0.5f, 1f);
            hudRT.pivot             = new Vector2(0.5f, 1f);
            hudRT.anchoredPosition = Vector2.zero;
            // Deliberately NOT resizing HUD_Selected_Objects (previously forced to a
            // screen-percentage size here) — its authored 1200x220 turns out to be load-bearing:
            // CardHandler's card-preview rendering (dedicated camera/layer compositing for
            // Object_1/2/3) depends on that size to fit its content correctly. Shrinking it broke
            // that rendering instead of fixing a real oversized-on-small-screens problem.
        }

        // Start hidden — it should only show once a tapped item is actually in it
        // (ShowTappedItemThenReposition() reveals it), not for the whole story phase before any
        // guessing has even started.
        hud.SetActive(false);

        _dialogueStackParent = stackGO.transform;
        return _dialogueStackParent;
    }

    /// <summary>
    /// Explicitly positions the bubble within the shared stack: directly below
    /// HUD_Selected_Objects's actual current height when it's active, or right at the stack's own
    /// anchor point (where HUD would be) when HUD is inactive/empty — so the two appear together
    /// dynamically without a layout component guessing at it. Call whenever HUD's active state
    /// might have just changed (session start, and after a tap populates/shows it).
    /// </summary>
    private void RepositionBubbleInStack()
    {
        if (_bubble == null || _dialogueStackParent == null) return;

        RectTransform bubbleRT = _bubble.GetComponent<RectTransform>();
        if (bubbleRT == null) return;

        bubbleRT.anchorMin = new Vector2(0.5f, 1f);
        bubbleRT.anchorMax = new Vector2(0.5f, 1f);
        bubbleRT.pivot     = new Vector2(0.5f, 1f);

        float yOffset = 0f;
        if (_hudSelectedObjects != null && _hudSelectedObjects.activeInHierarchy)
        {
            RectTransform hudRT = _hudSelectedObjects.GetComponent<RectTransform>();
            float hudHeight = hudRT != null ? hudRT.rect.height : 0f;
            yOffset = -(hudHeight + DialogueStackSpacing);
        }

        bubbleRT.anchoredPosition = new Vector2(0f, yOffset);
    }

    // ── Private — nav UI ──────────────────────────────────────────────────────

    private void EnsureNavUI()
    {
        if (_navUI != null) return;
        GameObject navGO = new GameObject("DialogueNavUI");
        // Keep it at scene root so it's not affected by NPC transforms
        _navUI = navGO.AddComponent<DialogueNavigationUI>();
    }

    // ── Private — character face PiP ────────────────────────────────────────────

    /// <summary>
    /// Shows a small live inset of the storyteller NPC's face, positioned beside the speech bubble
    /// (hosted by SpeechBubbleUI so it stays correctly placed relative to it), active for the rest
    /// of guessing. Renders the SAME live GameObject the bubble is speaking for (not a clone), so
    /// any animator-driven reaction (e.g. SetTalking() during a wrong-guess follow-up) shows up
    /// here automatically in real time — no extra wiring needed beyond keeping the camera framed on it.
    /// </summary>
    private void SetupFacePiP(CharacterAgent agent)
    {
        if (agent == null) return;

        if (_facePiPCamera == null)
        {
            GameObject camGO = new GameObject("FacePiPCamera");
            _facePiPCamera = camGO.AddComponent<Camera>();
            _facePiPCamera.fieldOfView = facePiPFieldOfView;
            // Render everything, independent of whatever Camera.main's current mask happens to be
            // (it can be mid-transition/pinned during AR dialogue mode) — this is a private closeup,
            // not composited with anything, so there's no reason to inherit the main camera's mask.
            _facePiPCamera.cullingMask = ~0;
            // Always a plain solid-color clear. Copying Camera.main's clearFlags is wrong here:
            // AR camera setups commonly use CameraClearFlags.Depth (skip clearing color, since the
            // AR background compositor clears it instead) — with no other camera ever writing into
            // this isolated RenderTexture, that would leave its color buffer uncleared/undefined,
            // i.e. the PiP would show garbage or nothing instead of the NPC.
            _facePiPCamera.clearFlags      = CameraClearFlags.SolidColor;
            _facePiPCamera.backgroundColor = new Color(0.05f, 0.05f, 0.08f, 1f);
            _facePiPCamera.nearClipPlane   = 0.05f;

            _facePiPRT = new RenderTexture(256, 256, 16) { name = "FacePiPRenderTexture" };
            _facePiPCamera.targetTexture = _facePiPRT;
        }

        PositionFacePiPCamera(agent);
        _facePiPCamera.enabled = true;
        _bubble?.ShowFacePiP(_facePiPRT);
    }

    /// <summary>
    /// Locks the focus point onto <see cref="CharacterAgent.iconAnchor"/> when assigned — already
    /// the trusted, per-character-calibrated "above the head" reference point used elsewhere in
    /// this codebase for the floating icon and speech bubble anchoring (works correctly for both
    /// humanoid and non-humanoid rigs, e.g. animals, since whoever set up each CharacterAgent placed
    /// it by hand). Reusing it here means the PiP locks onto the same reliable position instead of
    /// inferring "the head" from generic bounds, which can be thrown off by extra collider geometry
    /// or unusual proportions. Falls back to the humanoid head bone, then a bounds estimate, only
    /// when a character has no iconAnchor assigned.
    ///
    /// Camera DISTANCE still scales from the NPC's actual bounds height via FOV math (same approach
    /// as ComputeCameraPose(), used for the main dialogue framing) — a fixed distance would frame a
    /// small character (e.g. a cat) too distant to fill the shot, and a large one too close.
    /// </summary>
    private void PositionFacePiPCamera(CharacterAgent agent)
    {
        Bounds bounds = GetNPCBounds(agent.gameObject);

        Vector3 focusPt;
        if (agent.iconAnchor != null)
        {
            focusPt = agent.iconAnchor.position;
        }
        else
        {
            Animator anim = agent.GetComponentInChildren<Animator>();
            Transform head = anim != null && anim.isHuman ? anim.GetBoneTransform(HumanBodyBones.Head) : null;
            focusPt = head != null
                ? head.position
                : new Vector3(bounds.center.x, bounds.max.y - bounds.size.y * 0.1f, bounds.center.z);
        }
        focusPt += Vector3.up * facePiPVerticalOffset;

        _facePiPCamera.fieldOfView = facePiPFieldOfView; // live — re-applied every call

        float headFrameHeight = Mathf.Max(bounds.size.y * facePiPHeadHeightFraction, 0.02f);
        float halfFrameH = headFrameHeight * 0.5f;
        float distance   = halfFrameH / (facePiPScreenFillFraction * Mathf.Tan(facePiPFieldOfView * 0.5f * Mathf.Deg2Rad));
        distance         = Mathf.Clamp(distance, facePiPMinDistance, facePiPMaxDistance);

        // Stand where a viewer facing the NPC would be (agent.forward was already turned toward
        // the player back in Begin()), then look back at the focus point.
        Vector3 camPos = focusPt + agent.transform.forward * distance;
        _facePiPCamera.transform.SetPositionAndRotation(camPos, Quaternion.LookRotation(focusPt - camPos, Vector3.up));
    }

    private void TeardownFacePiP()
    {
        _bubble?.HideFacePiP();

        // Fully destroy rather than just disable — guarantees no stale camera/RenderTexture state
        // (or GameObject) can linger visibly across a session boundary or scene transition.
        // SetupFacePiP() rebuilds both fresh next session.
        if (_facePiPCamera != null)
        {
            Destroy(_facePiPCamera.gameObject);
            _facePiPCamera = null;
        }
        if (_facePiPRT != null)
        {
            _facePiPRT.Release();
            Destroy(_facePiPRT);
            _facePiPRT = null;
        }
    }

    // ── Unity ──────────────────────────────────────────────────────────────────

    /// <summary>
    /// Keeps the face PiP camera's framing live while guessing is active, re-reading
    /// facePiPDistance/facePiPFieldOfView/facePiPVerticalOffset every frame — so those Inspector
    /// fields can be dragged during Play mode to dial in the framing interactively, instead of
    /// needing a code change + re-test cycle each time.
    /// </summary>
    private void LateUpdate()
    {
        // Self-healing, every frame: HUD_Selected_Objects must only ever be visible while
        // _hudShouldBeVisible is true (set in EnterGuessingPhase(), cleared in FinishSession() —
        // deliberately NOT the same as _guessingActive, which a correct tap clears immediately via
        // StopGuessing() while the bubble still has its success line to play; HUD must stay up
        // until FinishSession() tears both down together). Rather than trust every possible
        // reparenting/activation path (reparenting into DialogueStack, a stray activation from
        // elsewhere, a timing race before Awake()'s direct reference takes effect) to never
        // transiently show it, force it closed any frame it shouldn't be open — catches it
        // regardless of the exact mechanism, within one frame.
        if (_hudSelectedObjects != null && !_hudShouldBeVisible && !ExternalTaskOwnsHud && _hudSelectedObjects.activeSelf)
            _hudSelectedObjects.SetActive(false);

        if (_guessingActive && _facePiPCamera != null && _chosenAgent != null)
            PositionFacePiPCamera(_chosenAgent);

        // Continuous, not event-triggered: HUD_Selected_Objects's active state can change from
        // places this script doesn't control (existing Card code, or just toggling it by hand in
        // the Inspector to test) — if the bubble only recomputed its position at specific trigger
        // points (spawn, enter-guessing, after-tap), any OTHER change to HUD's active state left
        // the bubble stuck at its old position while HUD jumped to its own fixed spot, landing the
        // two exactly on top of each other. Checking every frame means the bubble always reflects
        // HUD's actual current state, regardless of what changed it or when.
        if (_bubble != null && _dialogueStackParent != null)
            RepositionBubbleInStack();
    }

    /// <summary>Safety net: make sure we never leave a dangling subscription to the ubiquitous click event.</summary>
    private void OnDestroy()
    {
        StopGuessing();
        // Scene unload destroys _facePiPCamera's GameObject automatically, but the RenderTexture
        // is a plain asset-like object, not scene content — release it explicitly so it doesn't leak.
        if (_facePiPRT != null)
        {
            _facePiPRT.Release();
            Destroy(_facePiPRT);
            _facePiPRT = null;
        }
    }
}
