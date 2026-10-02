using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Screen-space speech bubble shown at the top of the screen during NPC dialogue.
///
/// DESIGN DECISION — Screen Space Overlay (not World Space):
///   World Space canvases inherit the NPC's world scale and rely on collider
///   bounds for position, both of which vary wildly between characters.
///   Screen Space Overlay is immune to all of that:
///     • Size is in real screen pixels — identical on every device.
///     • Position is anchored to the screen top — never affected by NPC data.
///
/// FEATURES:
///   • Auto-builds its own UI hierarchy — no prefab required.
///   • When a prefab exists (Tools > Create Speech Bubble Prefab), it is adopted.
///   • Displays DialogueLine speaker name and text.
///   • 🔊 button replays TTS.  Speed slider (0.5–2.0) adjusts rate in real time.
///
/// HIERARCHY (auto-created):
///   SpeechBubble [this]
///     └── BubblePanel   [Image, anchored top-center]
///           ├── SpeakerLabel  [TMP]
///           ├── BodyText      [TMP]
///           └── ControlsRow
///                 ├── ReplayButton  [Button "🔊"]
///                 ├── SpeedSlider   [Slider 0.5–2.0]
///                 └── SpeedLabel    [TMP]
///
/// CANVAS OWNERSHIP: does NOT unconditionally own a Canvas. If spawned as a child inside an
/// existing Canvas hierarchy (e.g. alongside HUD_Selected_Objects, so a shared VerticalLayoutGroup
/// can stack them together — see FindObjectTask.EnsureDialogueStackParent()), it reuses that
/// ancestor Canvas. Only when spawned standalone (no Canvas found up the hierarchy) does it create
/// its own ScreenSpaceOverlay Canvas, as a fallback for scenes without that shared hierarchy.
///
/// NOTE: the hint/"reveal answer" button used to live here as a tiny 36x36 corner badge. It now
/// lives in DialogueNavigationUI's bottom bar, centered between the ◀ ▶ story arrows, where it's
/// large enough to actually tap — see DialogueNavigationUI.ShowHintButton()/HideHintButton().
/// </summary>
public class SpeechBubbleUI : MonoBehaviour
{
    // ── Inspector ─────────────────────────────────────────────────────────────
    // Sized as PERCENTAGES of the actual current Screen.width/Screen.height, computed once in
    // Awake() into the plain-pixel fields below (panelWidth etc.) that the rest of this file uses.
    // This deliberately does NOT use CanvasScaler reference-resolution scaling — see UIScaling.cs
    // for why that approach was reverted (it produced wildly different, both-directions-wrong
    // results depending on how far the runtime aspect ratio was from the reference).
    [Header("Panel Size (fraction of screen size, 0-1)")]
    [Tooltip("Width of the bubble panel as a fraction of the current screen width.")]
    [SerializeField, Range(0.1f, 1f)] private float panelWidthFrac  = 0.6f;
    [Tooltip("Height of the bubble panel as a fraction of the current screen height.")]
    [SerializeField, Range(0.05f, 0.6f)] private float panelHeightFrac = 0.22f;
    [Tooltip("Gap from the top edge of the screen as a fraction of screen height.")]
    [SerializeField, Range(0f, 0.2f)] private float topMarginFrac   = 0.035f;

    // Computed from the *Frac fields above at the top of Awake(), in actual screen pixels —
    // everything else in this file reads these, unchanged from before.
    private float panelWidth;
    private float panelHeight;
    private float topMargin;

    [Header("Appearance")]
    [SerializeField] private Color panelColor   = new Color(0.08f, 0.08f, 0.14f, 0.93f);

    // ── Wired references — auto-found from prefab or assigned in Inspector ────
    [Header("Wired References (auto-found; or assign manually for prefab use)")]
    [SerializeField] private TextMeshProUGUI _speakerLabel;
    [SerializeField] private TextMeshProUGUI _bodyText;
    [SerializeField] private Button          _replayButton;
    [SerializeField] private Slider          _speedSlider;
    [SerializeField] private Button          _exitButton;

    [Header("Helper Panel (below the main bubble, fraction of screen size)")]
    [Tooltip("Gap between the bottom of the main bubble panel and the top of the helper panel, as a fraction of screen height.")]
    [SerializeField, Range(0f, 0.1f)] private float helperPanelGapFrac    = 0.015f;
    [Tooltip("Height of the helper panel as a fraction of screen height.")]
    [SerializeField, Range(0.05f, 0.4f)] private float helperPanelHeightFrac = 0.14f;
    [SerializeField] private Color helperPanelColor  = new Color(0.10f, 0.14f, 0.10f, 0.93f);
    [SerializeField] private GameObject             _helperPanel;
    [SerializeField] private TextMeshProUGUI        _helperText;
    private AudioSource                             _helperAudioSource;
    private float helperPanelGap;
    private float helperPanelHeight;

    [Header("Character Face PiP (hosted here so it positions relative to the bubble, fraction of screen size)")]
    [Tooltip("Gap between the bubble panel's left edge and the face PiP, as a fraction of screen width.")]
    [SerializeField, Range(0f, 0.1f)] private float facePiPGapFrac = 0.012f;
    [Tooltip("Size of the (square) face PiP as a fraction of the screen's shorter dimension.")]
    [SerializeField, Range(0.05f, 0.4f)] private float facePiPSizeFrac = 0.17f;
    private float facePiPGap;
    private Vector2 facePiPSize;
    private RawImage _facePiPImage;
    private GameObject _facePiPGO;

    // ── Events ─────────────────────────────────────────────────────────
    /// <summary>Fired when the user taps the ✕ exit button. Wire this to cancel/end the task.</summary>
    public System.Action OnExitClicked;

    // ── Internal ───────────────────────────────────────────────────
    private Canvas       _canvas;
    private DialogueLine _currentLine;
    private AudioSource  _fillerAudioSource;
    private bool         _skipTtsForCurrentLine;

    // ── Unity ──────────────────────────────────────────────────────────────────

    private void Awake()
    {
        // Reuse an ancestor Canvas when we've been parented inside one (e.g. alongside
        // HUD_Selected_Objects so a shared VerticalLayoutGroup can stack them together — see
        // FindObjectTask.EnsureDialogueStackParent()). Requires the caller to SetParent() us
        // BEFORE adding this component, since Awake() fires immediately on AddComponent.
        // A nested Canvas of our own would ignore that parent's layout and just re-cover the
        // full screen, so only create one when spawned standalone (no ancestor Canvas found) —
        // the fallback for scenes without that shared hierarchy.
        Canvas existingCanvas = GetComponentInParent<Canvas>();
        if (existingCanvas != null)
        {
            _canvas = existingCanvas;
        }
        else
        {
            _canvas              = gameObject.AddComponent<Canvas>();
            _canvas.renderMode   = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 10;   // appear above other UI
            UIScaling.ConfigureScaler(gameObject);

            if (GetComponent<GraphicRaycaster>() == null)
                gameObject.AddComponent<GraphicRaycaster>();
        }

        panelWidth  = Screen.width  * panelWidthFrac;
        panelHeight = Screen.height * panelHeightFrac;
        // When hosted inside the shared stack, the stack container itself already provides the
        // gap from the screen edge (it's anchored near the top) — applying topMargin again here
        // on top of that would just add redundant extra space above the bubble.
        topMargin         = existingCanvas != null ? 0f : Screen.height * topMarginFrac;
        helperPanelGap    = Screen.height * helperPanelGapFrac;
        helperPanelHeight = Screen.height * helperPanelHeightFrac;
        facePiPGap        = Screen.width  * facePiPGapFrac;
        float facePiPEdge = Mathf.Min(Screen.width, Screen.height) * facePiPSizeFrac;
        facePiPSize       = new Vector2(facePiPEdge, facePiPEdge);

        // Try to find refs inside a prefab hierarchy before falling back to code-build
        AutoWireExistingHierarchy();

        bool hasPrefab = _speakerLabel != null && _bodyText != null;
        if (!hasPrefab)
        {
            BuildHierarchy();
            Debug.Log("[SpeechBubbleUI] No prefab wiring found — built hierarchy in code. " +
                      "Run Tools > Create Speech Bubble Prefab to design your own bubble.");
        }
        else
        {
            Debug.Log("[SpeechBubbleUI] Using wired/prefab hierarchy.");
        }

        WireListeners();
        gameObject.SetActive(false);
    }

    // ── Public API ─────────────────────────────────────────────────────────────

    public void Show(DialogueLine line)
    {
        _currentLine = line;
        _skipTtsForCurrentLine = false;
        gameObject.SetActive(true);

        if (_speakerLabel != null) _speakerLabel.text = line.speakerName;
        if (_bodyText     != null) _bodyText.text     = line.text;

        SpeakCurrentLine();
    }

    /// <summary>
    /// Shows a hardcoded filler line instantly, playing its pre-recorded <see cref="AudioClip"/>
    /// instead of going through the (slower) live TTS pipeline. Used to mask OpenAI API latency
    /// on a wrong tap or hint request.
    /// </summary>
    public void ShowFiller(FillerEntry filler)
    {
        if (filler == null) return;

        _currentLine = new DialogueLine { speakerName = _speakerLabel != null ? _speakerLabel.text : "", text = filler.text };
        _skipTtsForCurrentLine = true;
        gameObject.SetActive(true);

        if (_bodyText != null) _bodyText.text = filler.text;

        if (filler.clip != null)
        {
            EnsureFillerAudioSource();
            _fillerAudioSource.Stop();
            _fillerAudioSource.clip = filler.clip;
            _fillerAudioSource.Play();
        }
    }

    /// <summary>
    /// Shows a line in the secondary helper panel below the main bubble — used for wrong-guess
    /// nudges and hints, so they never overwrite the main story text still visible above.
    /// Speaks via live TTS unless the line carries a pre-synthesized clip.
    /// </summary>
    public void ShowHelper(DialogueLine line)
    {
        if (_helperPanel == null || _helperText == null) return;

        _helperPanel.SetActive(true);
        _helperText.text = line.text;

        if (line.clip != null)
            TTSManager.Manager.PlayClip(line.clip);
        else if (!string.IsNullOrWhiteSpace(line.text))
            TTSManager.Manager.Speak(line.text);
    }

    /// <summary>Shows a hardcoded filler line instantly in the helper panel, playing its pre-recorded <see cref="AudioClip"/> (no live TTS wait).</summary>
    public void ShowHelperFiller(FillerEntry filler)
    {
        if (filler == null || _helperPanel == null || _helperText == null) return;

        _helperPanel.SetActive(true);
        _helperText.text = filler.text;

        if (filler.clip != null)
        {
            EnsureHelperAudioSource();
            _helperAudioSource.Stop();
            _helperAudioSource.clip = filler.clip;
            _helperAudioSource.Play();
        }
    }

    /// <summary>Hides the helper panel and clears its text.</summary>
    public void HideHelper()
    {
        if (_helperText != null) _helperText.text = "";
        if (_helperPanel != null) _helperPanel.SetActive(false);
    }

    /// <summary>
    /// Shows the character face PiP immediately to the left of the main bubble panel, displaying
    /// <paramref name="rt"/> (a live camera RenderTexture owned/updated by the caller — this only
    /// hosts the display). Hosted here rather than in its own separate Canvas so it can be
    /// positioned relative to the bubble using ordinary RectTransform anchoring, instead of trying
    /// to coordinate two independent Screen Space Overlay canvases.
    /// </summary>
    public void ShowFacePiP(RenderTexture rt)
    {
        if (rt == null) return;
        EnsureFacePiP();
        _facePiPImage.texture = rt;
        _facePiPGO.SetActive(true);
    }

    public void HideFacePiP()
    {
        if (_facePiPGO != null) _facePiPGO.SetActive(false);
    }

    public void Hide() => gameObject.SetActive(false);

    // ── Private helpers ────────────────────────────────────────────────────────

    private void SpeakCurrentLine()
    {
        if (_skipTtsForCurrentLine) return;

        if (_currentLine.clip != null)
        {
            // Pre-synthesized by FindObjectSessionPool — play instantly, no live TTS call.
            TTSManager.Manager.PlayClip(_currentLine.clip);
            return;
        }

        if (!string.IsNullOrWhiteSpace(_currentLine.text))
            TTSManager.Manager.Speak(_currentLine.text);
    }

    private void EnsureFillerAudioSource()
    {
        if (_fillerAudioSource != null) return;
        _fillerAudioSource = gameObject.AddComponent<AudioSource>();
        _fillerAudioSource.playOnAwake = false;
        _fillerAudioSource.spatialBlend = 0f; // 2D — screen-space bubble, not positional
    }

    private void EnsureHelperAudioSource()
    {
        if (_helperAudioSource != null) return;
        _helperAudioSource = _helperPanel.AddComponent<AudioSource>();
        _helperAudioSource.playOnAwake = false;
        _helperAudioSource.spatialBlend = 0f;
    }

    private void EnsureFacePiP()
    {
        if (_facePiPGO != null) return;

        _facePiPGO = MakeChild("FacePiP", transform);
        RectTransform rt = _facePiPGO.GetComponent<RectTransform>();
        // Same top-center reference frame as BubblePanel, offset left by half the bubble's width
        // plus a gap — stays correctly positioned beside the bubble at any CanvasScaler factor,
        // since both live under the same Canvas/scale.
        rt.anchorMin        = new Vector2(0.5f, 1f);
        rt.anchorMax        = new Vector2(0.5f, 1f);
        rt.pivot            = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-(panelWidth * 0.5f + facePiPGap), -topMargin);
        rt.sizeDelta        = facePiPSize;

        Image bg = _facePiPGO.AddComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.4f); // faint backing so a transparent RT edge doesn't look like a UI glitch

        GameObject imgGO = MakeChild("Texture", _facePiPGO.transform);
        RectTransform imgRT = imgGO.GetComponent<RectTransform>();
        imgRT.anchorMin = Vector2.zero;
        imgRT.anchorMax = Vector2.one;
        imgRT.offsetMin = imgRT.offsetMax = Vector2.zero;
        _facePiPImage = imgGO.AddComponent<RawImage>();

        _facePiPGO.SetActive(false);
    }

    private void OnReplayClicked() => SpeakCurrentLine();

    private void OnSpeedChanged(float value) => TTSManager.Manager.SetSpeechSpeed(value);

    private void WireListeners()
    {
        if (_replayButton != null)
            _replayButton.onClick.AddListener(OnReplayClicked);

        if (_speedSlider != null)
        {
            _speedSlider.minValue = 0.5f;
            _speedSlider.maxValue = 2.0f;
            if (_speedSlider.value < 0.5f) _speedSlider.value = 1.0f;
            _speedSlider.onValueChanged.AddListener(OnSpeedChanged);
        }

        if (_exitButton != null)
            _exitButton.onClick.AddListener(() => OnExitClicked?.Invoke());

        if (_helperPanel != null)
            _helperPanel.SetActive(false); // hidden until ShowHelper()/ShowHelperFiller()
    }

    private void AutoWireExistingHierarchy()
    {
        if (_speakerLabel != null && _bodyText != null && _replayButton != null && _speedSlider != null)
            return;

        Transform panel = transform.Find("BubblePanel");
        if (panel == null) return;

        if (_speakerLabel == null)
        {
            var t = panel.Find("SpeakerLabel");
            if (t != null) _speakerLabel = t.GetComponent<TextMeshProUGUI>();
        }
        if (_bodyText == null)
        {
            var t = panel.Find("BodyText");
            if (t != null) _bodyText = t.GetComponent<TextMeshProUGUI>();
        }
        if (_replayButton == null)
        {
            var t = panel.Find("ControlsRow/ReplayButton");
            if (t != null) _replayButton = t.GetComponent<Button>();
        }
        if (_speedSlider == null)
        {
            var t = panel.Find("ControlsRow/SpeedSlider");
            if (t != null) _speedSlider = t.GetComponent<Slider>();
        }
        if (_exitButton == null)
        {
            var t = panel.Find("ExitButton");
            if (t != null) _exitButton = t.GetComponent<Button>();
        }

        if (_helperPanel == null)
        {
            var t = transform.Find("HelperPanel");
            if (t != null)
            {
                _helperPanel = t.gameObject;
                var txt = t.Find("HelperText");
                if (txt != null) _helperText = txt.GetComponent<TextMeshProUGUI>();
            }
        }
    }

    // ── Code-built hierarchy (used when no prefab is assigned) ─────────────────

    private void BuildHierarchy()
    {
        // ── Panel ──────────────────────────────────────────────────────────────
        GameObject panelGO = MakeChild("BubblePanel", transform);
        RectTransform panelRT = panelGO.GetComponent<RectTransform>();

        // Anchor to top-center; grows downward
        panelRT.anchorMin        = new Vector2(0.5f, 1f);
        panelRT.anchorMax        = new Vector2(0.5f, 1f);
        panelRT.pivot            = new Vector2(0.5f, 1f);
        panelRT.anchoredPosition = new Vector2(0f, -topMargin);
        panelRT.sizeDelta        = new Vector2(panelWidth, panelHeight);

        Image panelImg = panelGO.AddComponent<Image>();
        panelImg.color = panelColor;
        // Deliberately NOT using the Custom/RoundedUI shader/RoundedCorners here — it was producing
        // a large white glow/halo extending well beyond the panel once this canvas started using a
        // CanvasScaler. Root cause not yet confirmed; plain square corners render correctly, so
        // that's the safe default for now. Revisit once the shader issue is isolated.

        // ── Speaker label ──────────────────────────────────────────────────────
        GameObject speakerGO = MakeChild("SpeakerLabel", panelGO.transform);
        RectTransform speakerRT = speakerGO.GetComponent<RectTransform>();
        speakerRT.anchorMin        = new Vector2(0f, 1f);
        speakerRT.anchorMax        = new Vector2(1f, 1f);
        speakerRT.pivot            = new Vector2(0.5f, 1f);
        speakerRT.anchoredPosition = new Vector2(0f, -10f);
        speakerRT.sizeDelta        = new Vector2(-20f, 34f);

        _speakerLabel           = speakerGO.AddComponent<TextMeshProUGUI>();
        _speakerLabel.fontSize  = 18f;
        _speakerLabel.fontStyle = FontStyles.Bold;
        _speakerLabel.color     = new Color(0.85f, 0.85f, 1f);
        _speakerLabel.alignment = TextAlignmentOptions.Left;
        _speakerLabel.text      = "";

        // ── Body text ──────────────────────────────────────────────────────────
        GameObject bodyGO = MakeChild("BodyText", panelGO.transform);
        RectTransform bodyRT = bodyGO.GetComponent<RectTransform>();
        bodyRT.anchorMin = new Vector2(0f, 0f);
        bodyRT.anchorMax = new Vector2(1f, 1f);
        bodyRT.offsetMin = new Vector2(14f, 54f);
        bodyRT.offsetMax = new Vector2(-14f, -48f);

        _bodyText                    = bodyGO.AddComponent<TextMeshProUGUI>();
        _bodyText.fontSize           = 16f;
        _bodyText.color              = Color.white;
        _bodyText.alignment          = TextAlignmentOptions.TopLeft;
        _bodyText.enableWordWrapping = true;
        _bodyText.text               = "";

        // ── Exit button (top-right corner of panel) ────────────────────────────
        GameObject exitGO = MakeChild("ExitButton", panelGO.transform);
        RectTransform exitRT = exitGO.GetComponent<RectTransform>();
        exitRT.anchorMin        = new Vector2(1f, 1f);
        exitRT.anchorMax        = new Vector2(1f, 1f);
        exitRT.pivot            = new Vector2(1f, 1f);
        exitRT.anchoredPosition = new Vector2(-8f, -8f);
        exitRT.sizeDelta        = new Vector2(36f, 36f);

        Image exitImg = exitGO.AddComponent<Image>();
        exitImg.color = new Color(0.6f, 0.15f, 0.15f, 0.90f);
        _exitButton = exitGO.AddComponent<Button>();

        GameObject exitLblGO = MakeChild("Label", exitGO.transform);
        RectTransform exitLblRT = exitLblGO.GetComponent<RectTransform>();
        exitLblRT.anchorMin = Vector2.zero;
        exitLblRT.anchorMax = Vector2.one;
        exitLblRT.offsetMin = exitLblRT.offsetMax = Vector2.zero;
        TextMeshProUGUI exitTMP = exitLblGO.AddComponent<TextMeshProUGUI>();
        // Plain ASCII "X" — TMP's default font asset commonly lacks a glyph for U+2715 or the
        // emoji below, which renders as an empty "tofu" box instead.
        exitTMP.text      = "X";    // ✕
        exitTMP.fontSize  = 18f;
        exitTMP.fontStyle = FontStyles.Bold;
        exitTMP.color     = Color.white;
        exitTMP.alignment = TextAlignmentOptions.Center;

        // Hint/"reveal answer" button deliberately NOT built here anymore — it used to be a tiny
        // 36x36 corner badge, easy to miss and hard to tap. It now lives as a full-size button in
        // DialogueNavigationUI's bottom bar, centered between the ◀ ▶ story arrows.

        // ── Controls row ───────────────────────────────────────────────────────
        GameObject rowGO = MakeChild("ControlsRow", panelGO.transform);
        RectTransform rowRT = rowGO.GetComponent<RectTransform>();
        rowRT.anchorMin        = new Vector2(0f, 0f);
        rowRT.anchorMax        = new Vector2(1f, 0f);
        rowRT.pivot            = new Vector2(0.5f, 0f);
        rowRT.anchoredPosition = new Vector2(0f, 10f);
        rowRT.sizeDelta        = new Vector2(-20f, 42f);

        HorizontalLayoutGroup hlg = rowGO.AddComponent<HorizontalLayoutGroup>();
        hlg.childForceExpandWidth  = false;
        hlg.childForceExpandHeight = false;
        hlg.childControlWidth      = false;
        hlg.childControlHeight     = false;
        hlg.spacing                = 12f;
        hlg.childAlignment         = TextAnchor.MiddleLeft;

        // Replay button
        GameObject replayGO = MakeChild("ReplayButton", rowGO.transform);
        replayGO.GetComponent<RectTransform>().sizeDelta = new Vector2(42f, 42f);
        Image replayImg = replayGO.AddComponent<Image>();
        replayImg.color = new Color(0.3f, 0.3f, 0.5f, 1f);
        _replayButton = replayGO.AddComponent<Button>();

        GameObject iconGO = MakeChild("Icon", replayGO.transform);
        RectTransform iconRT = iconGO.GetComponent<RectTransform>();
        iconRT.anchorMin = Vector2.zero;
        iconRT.anchorMax = Vector2.one;
        iconRT.offsetMin = iconRT.offsetMax = Vector2.zero;
        TextMeshProUGUI iconTMP = iconGO.AddComponent<TextMeshProUGUI>();
        // Plain ASCII ">" instead of the speaker emoji (U+1F50A), same tofu-glyph risk as above.
        iconTMP.text      = ">";
        iconTMP.fontSize  = 20f;
        iconTMP.alignment = TextAlignmentOptions.Center;

        // Speed slider
        GameObject sliderGO = MakeChild("SpeedSlider", rowGO.transform);
        sliderGO.GetComponent<RectTransform>().sizeDelta = new Vector2(180f, 26f);
        _speedSlider = BuildSlider(sliderGO);

        // Speed label
        GameObject spdLblGO = MakeChild("SpeedLabel", rowGO.transform);
        spdLblGO.GetComponent<RectTransform>().sizeDelta = new Vector2(70f, 26f);
        TextMeshProUGUI spdTMP = spdLblGO.AddComponent<TextMeshProUGUI>();
        spdTMP.text      = "Speed";
        spdTMP.fontSize  = 13f;
        spdTMP.color     = new Color(0.7f, 0.7f, 0.7f);
        spdTMP.alignment = TextAlignmentOptions.MidlineLeft;

        // ── Helper panel (sibling of BubblePanel, anchored directly below it) ───
        // Used for wrong-guess/hint text so it never overwrites the story still shown above.
        GameObject helperGO = MakeChild("HelperPanel", transform);
        RectTransform helperRT = helperGO.GetComponent<RectTransform>();
        helperRT.anchorMin        = new Vector2(0.5f, 1f);
        helperRT.anchorMax        = new Vector2(0.5f, 1f);
        helperRT.pivot            = new Vector2(0.5f, 1f);
        helperRT.anchoredPosition = new Vector2(0f, -(topMargin + panelHeight + helperPanelGap));
        helperRT.sizeDelta        = new Vector2(panelWidth, helperPanelHeight);

        Image helperImg = helperGO.AddComponent<Image>();
        helperImg.color = helperPanelColor;
        // See BubblePanel above — RoundedCorners/Custom-RoundedUI deliberately not used here either.

        GameObject helperTextGO = MakeChild("HelperText", helperGO.transform);
        RectTransform helperTextRT = helperTextGO.GetComponent<RectTransform>();
        helperTextRT.anchorMin = Vector2.zero;
        helperTextRT.anchorMax = Vector2.one;
        helperTextRT.offsetMin = new Vector2(14f, 10f);
        helperTextRT.offsetMax = new Vector2(-14f, -10f);

        _helperPanel                       = helperGO;
        _helperText                        = helperTextGO.AddComponent<TextMeshProUGUI>();
        _helperText.fontSize               = 15f;
        _helperText.color                  = new Color(0.85f, 1f, 0.85f);
        _helperText.alignment              = TextAlignmentOptions.TopLeft;
        _helperText.enableWordWrapping     = true;
        _helperText.text                   = "";
    }

    private static Slider BuildSlider(GameObject parent)
    {
        Slider slider = parent.AddComponent<Slider>();

        // Background
        GameObject bgGO = MakeChild("Background", parent.transform);
        RectTransform bgRT = bgGO.GetComponent<RectTransform>();
        bgRT.anchorMin = new Vector2(0f, 0.25f);
        bgRT.anchorMax = new Vector2(1f, 0.75f);
        bgRT.offsetMin = bgRT.offsetMax = Vector2.zero;
        bgGO.AddComponent<Image>().color = new Color(0.2f, 0.2f, 0.3f);

        // Fill area
        GameObject fillAreaGO = MakeChild("FillArea", parent.transform);
        RectTransform fillAreaRT = fillAreaGO.GetComponent<RectTransform>();
        fillAreaRT.anchorMin = new Vector2(0f, 0.25f);
        fillAreaRT.anchorMax = new Vector2(1f, 0.75f);
        fillAreaRT.offsetMin = new Vector2(5f, 0f);
        fillAreaRT.offsetMax = new Vector2(-15f, 0f);

        GameObject fillGO = MakeChild("Fill", fillAreaGO.transform);
        RectTransform fillRT = fillGO.GetComponent<RectTransform>();
        fillRT.anchorMin = Vector2.zero;
        fillRT.anchorMax = Vector2.up;
        fillRT.offsetMin = fillRT.offsetMax = Vector2.zero;
        fillGO.AddComponent<Image>().color = new Color(0.35f, 0.6f, 1f);

        // Handle area
        GameObject handleAreaGO = MakeChild("HandleSlideArea", parent.transform);
        RectTransform handleAreaRT = handleAreaGO.GetComponent<RectTransform>();
        handleAreaRT.anchorMin = Vector2.zero;
        handleAreaRT.anchorMax = Vector2.one;
        handleAreaRT.offsetMin = new Vector2(10f, 0f);
        handleAreaRT.offsetMax = new Vector2(-10f, 0f);

        GameObject handleGO = MakeChild("Handle", handleAreaGO.transform);
        RectTransform handleRT = handleGO.GetComponent<RectTransform>();
        handleRT.sizeDelta = new Vector2(18f, 18f);
        Image handleImg = handleGO.AddComponent<Image>();
        handleImg.color = Color.white;

        slider.fillRect      = fillRT;
        slider.handleRect    = handleRT;
        slider.targetGraphic = handleImg;
        slider.direction     = Slider.Direction.LeftToRight;
        slider.minValue      = 0.5f;
        slider.maxValue      = 2.0f;
        slider.value         = 1.0f;

        return slider;
    }

    private static GameObject MakeChild(string name, Transform parent)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>();
        return go;
    }

}
