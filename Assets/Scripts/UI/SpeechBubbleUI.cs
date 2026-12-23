using System.Collections;
using System.Collections.Generic;
using OpenAI;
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

    [Header("Story Keywords (\"Keywords\" label + pill chips along the very bottom of the bubble)")]
    [Tooltip("Gap between ControlsRow (speed slider) and the keywords block below it, as a " +
             "fraction of screen height.")]
    [SerializeField, Range(0f, 0.05f)] private float keywordsTopGapFrac = 0.018f;
    private float keywordsTopGap;
    [Tooltip("Height reserved for the \"Keywords\" label, as a fraction of screen height.")]
    [SerializeField, Range(0f, 0.05f)] private float keywordsLabelHeightFrac = 0.024f;
    private float keywordsLabelHeight;
    [Tooltip("Height reserved for the chip row itself, as a fraction of screen height — added on " +
             "top of panelHeightFrac, not taken out of it, so existing layout proportions don't " +
             "shift. Sized for comfortably-sized chip text + padding, not a thin caption strip.")]
    [SerializeField, Range(0f, 0.1f)] private float keywordsRowHeightFrac = 0.055f;
    private float keywordsRowHeight;
    // Total vertical space the whole keywords block (gap + label + chip row) reserves at the
    // bottom of the panel — computed once in Awake(), read again in BuildHierarchy().
    private float keywordsBlockHeight;
    [SerializeField] private TextMeshProUGUI _keywordsLabel;
    // The row is just a HorizontalLayoutGroup container — one "Chip" child (rounded-rect Image +
    // TMP text) per keyword, built fresh each time ShowKeywords() runs, since the keyword count/
    // text is only known at runtime. See BuildKeywordChip()/GetOrCreateChipSprite().
    [SerializeField] private GameObject _keywordsRowContainer;
    private static Sprite _chipSprite;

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

    // "Thinking…" indicator — a small glowing icon + label, matching the same glow style used on
    // the Lumiere button/hint button (SinusoidalGlowEffect) — shown ONLY while waiting: once a
    // stitched filler finishes playing but the real API response still hasn't arrived, so there's
    // never a silent dead gap with nothing on screen. Hidden the rest of the time.
    private GameObject          _thinkingIndicatorGO;
    private SinusoidalGlowEffect _thinkingGlow;
    private Coroutine           _fillerCoroutine;

    /// <summary>True while a stitched filler is still playing.</summary>
    public bool IsFillerPlaying => _fillerCoroutine != null;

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

    // Set once via SetVoice() right after spawn (FindObjectTask.SpawnBubble()), from the current
    // session's CharacterProfile (CharacterVoiceMap) — carried through every Speak()/PlayClip()
    // call this bubble makes so the whole session (story, wrong-guess/hint/success follow-ups,
    // fillers) consistently sounds like the same character instead of a fixed default voice.
    private Voice _voice;
    private float _pitch = 1f;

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
        keywordsTopGap     = Screen.height * keywordsTopGapFrac;
        keywordsLabelHeight = Screen.height * keywordsLabelHeightFrac;
        keywordsRowHeight  = Screen.height * keywordsRowHeightFrac;
        keywordsBlockHeight = keywordsTopGap + keywordsLabelHeight + keywordsRowHeight;
        // The keywords block (gap + label + chip row) extends the panel's total height rather than
        // eating into existing content space — everything downstream (helper panel position, etc.)
        // reads panelHeight, so it picks up the extra room automatically.
        panelHeight = Screen.height * panelHeightFrac + keywordsBlockHeight;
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

        // Built unconditionally here, not inside BuildHierarchy() — that method only runs on the
        // code-built path, which would silently leave the prefab path with no thinking indicator
        // at all (ShowThinkingIndicator() no-ops when _thinkingIndicatorGO is null).
        if (_thinkingIndicatorGO == null && _helperPanel != null)
            BuildThinkingIndicator(_helperPanel.transform);

        WireListeners();
        ApplyAccessibilitySettings();
        gameObject.SetActive(false);
    }

    private void OnEnable()  => AccessibilitySettings.OnChanged += ApplyAccessibilitySettings;
    private void OnDisable() => AccessibilitySettings.OnChanged -= ApplyAccessibilitySettings;

    /// <summary>
    /// Applies the player's general display preferences (font size, dialogue text color, panel
    /// background color — see AccessibilitySettingsUI) to this bubble. Called once at build time
    /// and again live whenever a setting changes while this bubble is on screen.
    /// </summary>
    private void ApplyAccessibilitySettings()
    {
        float baseSize = AccessibilitySettings.FontSize;
        if (_bodyText != null)
        {
            _bodyText.fontSize = baseSize;
            _bodyText.color    = AccessibilitySettings.TextColor;
        }
        if (_helperText != null)
        {
            _helperText.fontSize = Mathf.Max(AccessibilitySettings.MinFontSize, baseSize - 1f);
            _helperText.color    = AccessibilitySettings.TextColor;
        }
        if (_speakerLabel != null)
            _speakerLabel.fontSize = baseSize + 2f;
        if (_keywordsLabel != null)
            _keywordsLabel.color = AccessibilitySettings.TextColor;
        // Keyword chips are rebuilt fresh each ShowKeywords() call (count/text only known at
        // runtime), so there's nothing to restyle here if none exist yet — ShowKeywords() applies
        // the same sizing when it (re)builds them. If chips already exist (settings changed while
        // the bubble is up), restyle their text in place so it updates live.
        if (_keywordsRowContainer != null)
        {
            foreach (TextMeshProUGUI chipText in _keywordsRowContainer.GetComponentsInChildren<TextMeshProUGUI>())
                chipText.fontSize = baseSize;
        }

        Color bg = AccessibilitySettings.BackgroundColor;
        Transform panel = transform.Find("BubblePanel");
        if (panel != null)
        {
            Image img = panel.GetComponent<Image>();
            if (img != null) img.color = bg;
        }
        if (_helperPanel != null)
        {
            Image img = _helperPanel.GetComponent<Image>();
            if (img != null) img.color = bg;
        }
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
            _fillerAudioSource.pitch = _pitch;
            _fillerAudioSource.clip = filler.clip;
            _fillerAudioSource.Play();
        }
    }

    /// <summary>
    /// Shows the story's keywords as individual rounded pill/chip tags along the very bottom of
    /// the bubble panel — a quick reminder of what/why while the player searches, without needing
    /// to re-read the whole story. Called once by FindObjectTask.EnterGuessingPhase() ("Look
    /// Around" tapped), not any earlier. No-ops if there's nothing to show (e.g. the pool's
    /// fallback story has none). Rebuilds the chips from scratch each call.
    /// </summary>
    public void ShowKeywords(List<string> keywords)
    {
        if (_keywordsRowContainer == null)
        {
            Debug.LogWarning("[SpeechBubbleUI] ShowKeywords() called but _keywordsRowContainer is " +
                              "null — KeywordsRow was never built/wired (likely using a hand-" +
                              "authored speechBubblePrefab that predates this feature).");
            return;
        }

        // Clear any chips from a previous call (shouldn't normally happen within one session, but
        // safe either way).
        foreach (Transform child in _keywordsRowContainer.transform)
            Destroy(child.gameObject);

        bool hasKeywords = keywords != null && keywords.Count > 0;
        if (_keywordsLabel != null) _keywordsLabel.gameObject.SetActive(hasKeywords);
        if (!hasKeywords) return;

        foreach (string keyword in keywords)
            BuildKeywordChip(keyword);

        // Each chip's own size is already set synchronously in BuildKeywordChip() (measured
        // directly, not via ContentSizeFitter), but the row's HorizontalLayoutGroup still needs an
        // explicit forced pass to actually POSITION them using those sizes — like ContentSizeFitter,
        // it normally resolves via Unity's layout rebuild pass, which doesn't run mid-frame on its
        // own for content built purely in script. Without this, children stay stacked at their
        // default position until the automatic pass eventually catches up.
        LayoutRebuilder.ForceRebuildLayoutImmediate(_keywordsRowContainer.GetComponent<RectTransform>());
    }

    /// <summary>One rounded pill: a sliced-sprite Image sized to its own text — measured directly
    /// via TMP_Text.GetPreferredValues() and applied to sizeDelta immediately, rather than via
    /// ContentSizeFitter. ContentSizeFitter reads the text's preferred size through TMP's own
    /// internal mesh/geometry, which (like the layout rebuild pass itself) doesn't reliably
    /// recalculate synchronously for text set purely in script within one frame — confirmed: chips
    /// stayed collapsed near-zero (just the sprite's corner radius) even after forcing a layout
    /// rebuild. GetPreferredValues() measures the given string directly, with no such dependency.</summary>
    private void BuildKeywordChip(string text)
    {
        GameObject chipGO = new GameObject("Chip", typeof(RectTransform));
        RectTransform chipRT = (RectTransform)chipGO.transform;
        chipRT.SetParent(_keywordsRowContainer.transform, false);

        Image chipImg = chipGO.AddComponent<Image>();
        chipImg.sprite = GetOrCreateChipSprite();
        chipImg.type   = Image.Type.Sliced;
        // Fixed accent, not tied to AccessibilitySettings — chips read as self-contained "tags"
        // regardless of whatever panel/text colors the player has picked, same reasoning a badge/
        // tag component in any UI kit uses a color independent of the surrounding theme.
        chipImg.color  = new Color(0.25f, 0.35f, 0.5f, 0.88f);

        GameObject textGO = MakeChild("Text", chipGO.transform);
        RectTransform textRT = textGO.GetComponent<RectTransform>();
        textRT.anchorMin = Vector2.zero;
        textRT.anchorMax = Vector2.one;
        Vector2 padding = new Vector2(12f, 5f); // the chip's "pill" margin around the text
        textRT.offsetMin = padding;
        textRT.offsetMax = -padding;

        TextMeshProUGUI tmp = textGO.AddComponent<TextMeshProUGUI>();
        tmp.fontSize            = AccessibilitySettings.FontSize;
        tmp.fontStyle           = FontStyles.Normal;
        tmp.color               = Color.white;
        tmp.alignment           = TextAlignmentOptions.Center;
        tmp.enableWordWrapping  = false;
        tmp.overflowMode        = TextOverflowModes.Overflow;
        tmp.text                = text;

        Vector2 textSize = tmp.GetPreferredValues(text, 0f, 0f);
        chipRT.sizeDelta = textSize + padding * 2f;
    }

    /// <summary>
    /// A small procedurally-generated rounded-rect sprite, 9-sliced so it stays a consistent
    /// corner radius at any size — used as every keyword chip's background. Generated once and
    /// cached (static — shared across every SpeechBubbleUI instance/session) rather than relying
    /// on a hand-authored sprite asset or the Custom/RoundedUI shader (deliberately avoided
    /// elsewhere in this file — see the BubblePanel/HelperPanel comments on why).
    /// </summary>
    internal static Sprite GetOrCreateChipSprite()
    {
        if (_chipSprite != null) return _chipSprite;

        const int size = 32;
        const int radius = 12;
        var tex = new Texture2D(size, size, TextureFormat.ARGB32, false) { filterMode = FilterMode.Bilinear };

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float px = x + 0.5f, py = y + 0.5f;
                float dx = Mathf.Max(radius - px, 0f, px - (size - radius));
                float dy = Mathf.Max(radius - py, 0f, py - (size - radius));
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01(radius - dist + 0.5f); // ~1px soft anti-aliased edge
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();

        _chipSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f,
            0, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
        return _chipSprite;
    }

    /// <summary>
    /// Shows a line in the secondary helper panel below the main bubble — used for wrong-guess
    /// nudges and hints, so they never overwrite the main story text still visible above.
    /// Speaks via live TTS unless the line carries a pre-synthesized clip.
    /// </summary>
    public void ShowHelper(DialogueLine line)
    {
        if (_helperPanel == null || _helperText == null) return;

        // The real response has arrived — stop any still-playing/still-waiting filler state so it
        // can't talk over or get overwritten mid-sentence by this.
        StopFillerAndThinking();

        _helperPanel.SetActive(true);
        _helperText.text = line.text;

        if (line.clip != null)
            TTSManager.Manager.PlayClip(line.clip, _pitch);
        else if (!string.IsNullOrWhiteSpace(line.text))
            TTSManager.Manager.Speak(line.text, _voice, _pitch);
    }

    /// <summary>Shows a hardcoded filler line instantly in the helper panel, playing its pre-recorded <see cref="AudioClip"/> (no live TTS wait).</summary>
    public void ShowHelperFiller(FillerEntry filler)
    {
        if (filler == null || _helperPanel == null || _helperText == null) return;

        StopFillerAndThinking();

        _helperPanel.SetActive(true);
        _helperText.text = filler.text;

        if (filler.clip != null)
        {
            EnsureHelperAudioSource();
            _helperAudioSource.Stop();
            _helperAudioSource.pitch = _pitch;
            _helperAudioSource.clip = filler.clip;
            _helperAudioSource.Play();
        }
    }

    /// <summary>
    /// Plays <paramref name="phrases"/> (one per FillerPhraseSet part — see FillerPhraseBankSO)
    /// back-to-back in this bubble's own voice, showing the combined text immediately. Once all
    /// clips finish, if nothing else has taken over the helper panel by then, shows a "Thinking…"
    /// indicator so there's never a silent gap between the filler ending and the real API response
    /// arriving — unlike a single short filler line, which can finish well before that response
    /// does and leave the screen looking stuck/broken.
    /// </summary>
    public void ShowHelperStitchedFiller(List<FillerPhrase> phrases)
    {
        if (phrases == null || phrases.Count == 0 || _helperPanel == null || _helperText == null) return;

        StopFillerAndThinking();

        _helperPanel.SetActive(true);
        _helperText.text = string.Join("  ", phrases.ConvertAll(p => p.text));

        EnsureHelperAudioSource();
        _fillerCoroutine = StartCoroutine(PlayStitchedFillerRoutine(phrases));
    }

    private IEnumerator PlayStitchedFillerRoutine(List<FillerPhrase> phrases)
    {
        string voiceId = _voice?.Id;

        foreach (FillerPhrase phrase in phrases)
        {
            // On-device voice: only clips made in that voice. The recorded ones are OpenAI voices and would not
            // match, so a phrase that is not ready yet is skipped.
            AudioClip clip = TTSManager.Manager.UsesOnDeviceVoice
                ? FillerVoiceCache.TryGet(_voice, phrase.text)
                : phrase.GetClip(voiceId);
            if (clip == null) continue;

            _helperAudioSource.Stop();
            _helperAudioSource.pitch = _pitch;
            _helperAudioSource.clip = clip;
            _helperAudioSource.Play();

            // Wait out the clip's actual playback length rather than isPlaying — pitch > 1 shortens
            // real playback time below clip.length, but isPlaying still reads true/false correctly
            // either way, so this is just the simplest accurate wait.
            yield return new WaitWhile(() => _helperAudioSource != null && _helperAudioSource.isPlaying);
        }

        _fillerCoroutine = null;
        ShowThinkingIndicator();
    }

    /// <summary>Shows the glowing "Thinking…" indicator — called once the stitched filler finishes
    /// playing but the real response hasn't arrived yet.</summary>
    private void ShowThinkingIndicator()
    {
        if (_thinkingIndicatorGO == null) return;
        _thinkingIndicatorGO.SetActive(true);
        _thinkingGlow?.StartGlow();
    }

    /// <summary>Stops any in-progress stitched filler playback and/or the "Thinking…" indicator —
    /// called whenever something else is about to take over the helper panel.</summary>
    private void StopFillerAndThinking()
    {
        if (_fillerCoroutine != null) { StopCoroutine(_fillerCoroutine); _fillerCoroutine = null; }
        _thinkingGlow?.StopGlow();
        if (_thinkingIndicatorGO != null) _thinkingIndicatorGO.SetActive(false);
    }

    /// <summary>Hides the helper panel and clears its text.</summary>
    public void HideHelper()
    {
        StopFillerAndThinking();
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

    /// <summary>
    /// Sets the voice/pitch this bubble speaks with for the rest of its lifetime — call once right
    /// after spawning, before the first <see cref="Show"/>. See <see cref="CharacterVoiceMap"/>.
    /// </summary>
    public void SetVoice(Voice voice, float pitch)
    {
        _voice = voice;
        _pitch = pitch;
    }

    // ── Private helpers ────────────────────────────────────────────────────────

    private void SpeakCurrentLine()
    {
        if (_skipTtsForCurrentLine) return;

        if (_currentLine.clip != null)
        {
            // Pre-synthesized by FindObjectSessionPool — play instantly, no live TTS call.
            TTSManager.Manager.PlayClip(_currentLine.clip, _pitch);
            return;
        }

        if (!string.IsNullOrWhiteSpace(_currentLine.text))
            TTSManager.Manager.Speak(_currentLine.text, _voice, _pitch);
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
        if (_keywordsRowContainer == null)
        {
            var t = panel.Find("KeywordsRow");
            if (t != null) _keywordsRowContainer = t.gameObject;
        }
        if (_keywordsLabel == null)
        {
            var t = panel.Find("KeywordsLabel");
            if (t != null) _keywordsLabel = t.GetComponent<TextMeshProUGUI>();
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
        // +keywordsBlockHeight: leaves room for the keywords label+chip row below ControlsRow
        // without overlapping it.
        bodyRT.offsetMin = new Vector2(14f, 54f + keywordsBlockHeight);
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
        // Shifted up by keywordsBlockHeight to make room for the keywords label+chip row below it
        // (built further down, once panelGO's children are all in place).
        GameObject rowGO = MakeChild("ControlsRow", panelGO.transform);
        RectTransform rowRT = rowGO.GetComponent<RectTransform>();
        rowRT.anchorMin        = new Vector2(0f, 0f);
        rowRT.anchorMax        = new Vector2(1f, 0f);
        rowRT.pivot            = new Vector2(0.5f, 0f);
        rowRT.anchoredPosition = new Vector2(0f, 10f + keywordsBlockHeight);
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

        // ── Keywords block (very bottom of the panel, below ControlsRow) ────────
        // "Keywords" label, then the chip row beneath it. Both empty/inactive-looking until
        // ShowKeywords() builds chips (BuildKeywordChip()) and shows the label — nothing to show
        // = no chips + hidden label, so no separate container-level show/hide toggle is needed
        // beyond that.
        GameObject keywordsLabelGO = MakeChild("KeywordsLabel", panelGO.transform);
        RectTransform keywordsLabelRT = keywordsLabelGO.GetComponent<RectTransform>();
        keywordsLabelRT.anchorMin        = new Vector2(0f, 0f);
        keywordsLabelRT.anchorMax        = new Vector2(1f, 0f);
        keywordsLabelRT.pivot            = new Vector2(0.5f, 0f);
        keywordsLabelRT.anchoredPosition = new Vector2(0f, 4f + keywordsRowHeight);
        keywordsLabelRT.sizeDelta        = new Vector2(-20f, Mathf.Max(12f, keywordsLabelHeight));

        _keywordsLabel              = keywordsLabelGO.AddComponent<TextMeshProUGUI>();
        _keywordsLabel.text         = "Keywords";
        _keywordsLabel.fontStyle    = FontStyles.Bold;
        _keywordsLabel.alignment    = TextAlignmentOptions.Left;
        _keywordsLabel.enableAutoSizing = true; // same reasoning as the old single-line approach — never silently vanish if the player's font size setting is large
        _keywordsLabel.fontSizeMin  = 8f;
        _keywordsLabel.fontSizeMax  = 16f;
        keywordsLabelGO.SetActive(false); // shown by ShowKeywords(), alongside the chips

        GameObject keywordsGO = MakeChild("KeywordsRow", panelGO.transform);
        RectTransform keywordsRT = keywordsGO.GetComponent<RectTransform>();
        keywordsRT.anchorMin        = new Vector2(0f, 0f);
        keywordsRT.anchorMax        = new Vector2(1f, 0f);
        keywordsRT.pivot            = new Vector2(0.5f, 0f);
        keywordsRT.anchoredPosition = new Vector2(0f, 4f);
        keywordsRT.sizeDelta        = new Vector2(-20f, Mathf.Max(14f, keywordsRowHeight - 4f));

        HorizontalLayoutGroup keywordsHlg = keywordsGO.AddComponent<HorizontalLayoutGroup>();
        keywordsHlg.childForceExpandWidth  = false;
        keywordsHlg.childForceExpandHeight = false;
        keywordsHlg.childControlWidth      = false; // each chip sizes itself directly — see BuildKeywordChip()
        keywordsHlg.childControlHeight     = false;
        keywordsHlg.spacing                = 8f;
        keywordsHlg.childAlignment         = TextAnchor.MiddleLeft;

        _keywordsRowContainer = keywordsGO;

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

        BuildThinkingIndicator(helperGO.transform);
    }

    /// <summary>
    /// Small glowing icon + "Thinking" label, bottom-right corner of the helper panel — same glow
    /// style (SinusoidalGlowEffect) already used elsewhere (Lumiere button, hint button), shown
    /// ONLY while actually waiting on a response, hidden the rest of the time. A self-contained
    /// element here (not the real Lumiere button, which stays fully hidden all session) so this
    /// doesn't depend on that button's own, separately-managed visibility/scene lifecycle.
    /// </summary>
    private void BuildThinkingIndicator(Transform parent)
    {
        _thinkingIndicatorGO = MakeChild("ThinkingIndicator", parent);
        RectTransform rt = _thinkingIndicatorGO.GetComponent<RectTransform>();
        rt.anchorMin        = new Vector2(1f, 0f);
        rt.anchorMax        = new Vector2(1f, 0f);
        rt.pivot            = new Vector2(1f, 0f);
        rt.anchoredPosition = new Vector2(-10f, 6f);
        rt.sizeDelta        = new Vector2(96f, 28f);

        Image iconImg = _thinkingIndicatorGO.AddComponent<Image>();
        iconImg.color = new Color(0.2f, 0.35f, 0.25f, 0.95f);
        Button iconBtn = _thinkingIndicatorGO.AddComponent<Button>();
        iconBtn.interactable = false; // purely a visual indicator, never clickable

        GameObject lblGO = MakeChild("Label", _thinkingIndicatorGO.transform);
        RectTransform lblRT = lblGO.GetComponent<RectTransform>();
        lblRT.anchorMin = Vector2.zero; lblRT.anchorMax = Vector2.one;
        lblRT.offsetMin = lblRT.offsetMax = Vector2.zero;
        TextMeshProUGUI lblTmp = lblGO.AddComponent<TextMeshProUGUI>();
        lblTmp.text      = "Thinking";
        lblTmp.fontSize  = 12f;
        lblTmp.fontStyle = FontStyles.Bold;
        lblTmp.color     = Color.white;
        lblTmp.alignment = TextAlignmentOptions.Center;

        _thinkingGlow = _thinkingIndicatorGO.AddComponent<SinusoidalGlowEffect>();
        _thinkingGlow.Initialize(iconBtn);

        _thinkingIndicatorGO.SetActive(false);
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
