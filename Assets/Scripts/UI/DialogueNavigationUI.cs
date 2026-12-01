using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Screen-space navigation HUD that shows ◀ / ▶ arrows for paging through
/// dialogue lines during a character interaction.
///
/// FEATURES:
///   • Auto-builds its own Canvas + two arrow buttons — no prefab needed.
///   • Anchored near the bottom of the screen, above the Lumiere button.
///   • ◀ and ▶ buttons fire OnPrevious / OnNext events (wired by FindObjectTask).
///   • First/last line: corresponding button is automatically disabled.
///   • Entire panel hides via Hide() when the dialogue session ends.
///   • Hint/"reveal answer" button, centered between ◀ ▶, shown only via
///     ShowHintButton()/HideHintButton() after enough wrong guesses — not part of the normal
///     show/hide cycle the arrows go through. Used to live as a tiny 36x36 corner badge on the
///     speech bubble; moved here so it's actually tappable.
///
/// SETUP:
///   FindObjectTask.cs instantiates and wires this automatically.
///   You can also drop it on any GameObject and call Show() / Hide() manually.
///
/// HIERARCHY (auto-created on Awake):
///   DialogueNavCanvas [Canvas — ScreenSpaceOverlay]
///     └── NavRow [HorizontalLayoutGroup]
///           ├── PrevButton   "◀"
///           └── NextButton   "▶"
/// </summary>
public class DialogueNavigationUI : MonoBehaviour
{
    // ── Events ────────────────────────────────────────────────────────────────
    public System.Action OnPrevious;
    public System.Action OnNext;

    /// <summary>Fired when the "Look Around" button (shown on the last story line, in place of ▶) is tapped.</summary>
    public System.Action OnLookAround;

    /// <summary>Fired when the hint/"reveal answer" button (centered between ◀ ▶) is tapped.</summary>
    public System.Action OnHint;

    /// <summary>Fired when "Find another" (shown after a correct guess) is tapped.</summary>
    public System.Action OnPlayAgain;

    /// <summary>Fired when "I'm done" (shown after a correct guess) is tapped.</summary>
    public System.Action OnDone;

    // ── Inspector ──────────────────────────────────────────────────────────────
    [Header("Appearance")]
    [SerializeField] private Color buttonColor     = new Color(0.18f, 0.18f, 0.28f, 0.92f);
    [SerializeField] private Color disabledColor   = new Color(0.18f, 0.18f, 0.28f, 0.35f);
    [SerializeField] private Vector2 buttonSize    = new Vector2(72f, 72f);
    [Tooltip("Distance from the bottom edge of the screen (pixels).")]
    [SerializeField] private float bottomOffset    = 120f;
    [Tooltip("Horizontal distance from screen centre to each button (pixels).")]
    [SerializeField] private float sideOffset      = 220f;

    [Header("Look Around Button")]
    [SerializeField] private Color lookAroundColor = new Color(0.2f, 0.45f, 0.3f, 0.95f);
    [SerializeField] private Vector2 lookAroundSize = new Vector2(220f, 64f);

    [Header("Hint Button (centered between ◀ ▶, hidden until ShowHintButton())")]
    [SerializeField] private Color hintColor       = new Color(0.95f, 0.75f, 0.15f, 0.95f);
    [SerializeField] private Vector2 hintSize      = new Vector2(72f, 72f);
    private SinusoidalGlowEffect _hintGlow;

    // ── Cached refs ────────────────────────────────────────────────────────────
    private Canvas  _canvas;
    private Button  _prevButton;
    private Button  _nextButton;
    private Image   _prevImage;
    private Image   _nextImage;
    private Button  _lookAroundButton;
    private Button  _hintButton;
    private Button  _playAgainButton;
    private Button  _doneButton;

    // ── Unity ──────────────────────────────────────────────────────────────────

    private void Awake()
    {
        BuildCanvas();
        gameObject.SetActive(false);   // hidden until Show() is called
    }

    // ── Public API ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Shows the navigation, refreshing enabled state based on current position.
    /// </summary>
    /// <param name="currentIndex">0-based index of the current dialogue line.</param>
    /// <param name="totalCount">Total number of dialogue lines.</param>
    public void Show(int currentIndex, int totalCount)
    {
        gameObject.SetActive(true);
        RefreshButtons(currentIndex, totalCount);
    }

    /// <summary>Updates which arrow buttons are enabled without toggling visibility.</summary>
    public void RefreshButtons(int currentIndex, int totalCount)
    {
        _prevButton.gameObject.SetActive(true);
        _nextButton.gameObject.SetActive(true);
        _lookAroundButton.gameObject.SetActive(false);
        _playAgainButton.gameObject.SetActive(false);
        _doneButton.gameObject.SetActive(false);
        // Deliberately NOT touching _hintButton here — its visibility is controlled solely by
        // ShowHintButton()/HideHintButton() (called after enough wrong guesses), not tied to
        // paging through the arrows.

        SetButtonEnabled(_prevButton, _prevImage, currentIndex > 0);
        // ▶ stays enabled even on the last line — that press is what reveals the "Look Around"
        // button (OnNext() checks the same boundary and swaps the UI instead of advancing).
        // Disabling it here would make that final press unclickable.
        SetButtonEnabled(_nextButton, _nextImage, true);
    }

    /// <summary>
    /// Swaps the ◀ ▶ arrows out for a single "Look Around" button — shown once the player has
    /// reached the last story line, so they explicitly opt in to leaving the NPC close-up framing
    /// and start looking for the item, rather than guessing being triggered by one more ▶ press.
    /// </summary>
    public void ShowLookAround()
    {
        gameObject.SetActive(true);
        _prevButton.gameObject.SetActive(false);
        _nextButton.gameObject.SetActive(false);
        // No wrong guesses can have happened yet at this point in the flow (guessing hasn't
        // started), but hide it defensively anyway so it can never visually collide with the
        // Look Around button, which occupies the same centered spot.
        _hintButton.gameObject.SetActive(false);
        _lookAroundButton.gameObject.SetActive(true);
        _playAgainButton.gameObject.SetActive(false);
        _doneButton.gameObject.SetActive(false);
    }

    /// <summary>
    /// Replaces everything else with two buttons — "Find another" and "I'm done" — shown after a
    /// correct guess once the success line has finished playing.
    /// </summary>
    public void ShowPlayAgainChoice()
    {
        gameObject.SetActive(true);
        _prevButton.gameObject.SetActive(false);
        _nextButton.gameObject.SetActive(false);
        _lookAroundButton.gameObject.SetActive(false);
        HideHintButton();
        _playAgainButton.gameObject.SetActive(true);
        _doneButton.gameObject.SetActive(true);
    }

    /// <summary>Changes the text on the last-line button (default "Look Around").</summary>
    public void SetLookAroundLabel(string text)
    {
        TMP_Text label = _lookAroundButton != null ? _lookAroundButton.GetComponentInChildren<TMP_Text>(true) : null;
        if (label != null) label.text = text;
    }

    /// <summary>Hides the navigation HUD.</summary>
    public void Hide() => gameObject.SetActive(false);

    /// <summary>Shows the glowing hint/"reveal answer" button. Call after enough wrong attempts.</summary>
    public void ShowHintButton()
    {
        _hintButton.gameObject.SetActive(true);
        EnsureHintGlow();
        _hintGlow?.StartGlow();
    }

    /// <summary>Hides the hint button (e.g. once used, or the session ends).</summary>
    public void HideHintButton()
    {
        _hintGlow?.StopGlow();
        _hintButton.gameObject.SetActive(false);
    }

    // ── Private helpers ────────────────────────────────────────────────────────

    private void SetButtonEnabled(Button btn, Image img, bool enable)
    {
        btn.interactable = enable;
        img.color = enable ? buttonColor : disabledColor;
    }

    private void EnsureHintGlow()
    {
        if (_hintGlow != null) return;
        _hintGlow = _hintButton.GetComponent<SinusoidalGlowEffect>()
                 ?? _hintButton.gameObject.AddComponent<SinusoidalGlowEffect>();
        _hintGlow.Initialize(_hintButton);
    }

    private void BuildCanvas()
    {
        // Canvas
        _canvas = gameObject.AddComponent<Canvas>();
        _canvas.renderMode   = RenderMode.ScreenSpaceOverlay;
        _canvas.sortingOrder = 100;    // above most UI but below the fader
        UIScaling.ConfigureScaler(gameObject);
        gameObject.AddComponent<GraphicRaycaster>();

        // ◀ button
        // Plain ASCII arrows, not the triangle glyphs (U+25C0/U+25B6) — not guaranteed present in
        // TMP's default font asset either, same "tofu" box risk as the emoji SpeechBubbleUI used.
        _prevButton = BuildArrowButton("PrevButton", "<", -sideOffset, out _prevImage);
        _prevButton.onClick.AddListener(() => OnPrevious?.Invoke());

        // ▶ button
        _nextButton = BuildArrowButton("NextButton", ">", sideOffset, out _nextImage);
        _nextButton.onClick.AddListener(() => OnNext?.Invoke());

        // Hint/"reveal answer" button — centered between ◀ ▶, full-size (not the old cramped
        // 36x36 corner badge that used to live on the speech bubble). Hidden until
        // ShowHintButton() is called.
        _hintButton = BuildHintButton();
        _hintButton.onClick.AddListener(() => OnHint?.Invoke());
        _hintButton.gameObject.SetActive(false);

        // "Look Around" button (replaces the arrows on the last story line)
        _lookAroundButton = BuildLookAroundButton();
        _lookAroundButton.onClick.AddListener(() => OnLookAround?.Invoke());
        _lookAroundButton.gameObject.SetActive(false);

        // Post-guess choice: two side-by-side wide buttons in the same bottom band.
        float choiceOffset = lookAroundSize.x * 0.5f + 12f;
        _playAgainButton = BuildTextButton("PlayAgainButton", "Find another", lookAroundColor,
                                           lookAroundSize, new Vector2(-choiceOffset, bottomOffset));
        _playAgainButton.onClick.AddListener(() => OnPlayAgain?.Invoke());
        _playAgainButton.gameObject.SetActive(false);

        _doneButton = BuildTextButton("DoneButton", "I'm done", buttonColor,
                                      lookAroundSize, new Vector2(choiceOffset, bottomOffset));
        _doneButton.onClick.AddListener(() => OnDone?.Invoke());
        _doneButton.gameObject.SetActive(false);
    }

    private Button BuildLookAroundButton()
        => BuildTextButton("LookAroundButton", "Look Around", lookAroundColor,
                           lookAroundSize, new Vector2(0f, bottomOffset));

    private Button BuildTextButton(string goName, string label, Color color, Vector2 size, Vector2 position)
    {
        GameObject go = new GameObject(goName);
        go.transform.SetParent(transform, false);

        RectTransform rt    = go.AddComponent<RectTransform>();
        rt.anchorMin        = new Vector2(0.5f, 0f);
        rt.anchorMax        = new Vector2(0.5f, 0f);
        rt.pivot            = new Vector2(0.5f, 0f);
        rt.sizeDelta        = size;
        rt.anchoredPosition = position;

        Image img = go.AddComponent<Image>();
        img.color = color;

        Button btn = go.AddComponent<Button>();
        ColorBlock cb       = btn.colors;
        cb.normalColor      = color;
        cb.highlightedColor = new Color(color.r + 0.1f, color.g + 0.1f, color.b + 0.1f, color.a);
        cb.pressedColor     = new Color(color.r - 0.05f, color.g - 0.05f, color.b - 0.05f, color.a);
        btn.colors          = cb;

        GameObject lblGO    = new GameObject("Label");
        lblGO.transform.SetParent(go.transform, false);
        RectTransform lblRT = lblGO.AddComponent<RectTransform>();
        lblRT.anchorMin     = Vector2.zero;
        lblRT.anchorMax     = Vector2.one;
        lblRT.offsetMin     = Vector2.zero;
        lblRT.offsetMax     = Vector2.zero;

        TextMeshProUGUI tmp = lblGO.AddComponent<TextMeshProUGUI>();
        tmp.text            = label;
        tmp.fontSize        = 20f;
        tmp.fontStyle       = FontStyles.Bold;
        tmp.color           = Color.white;
        tmp.alignment       = TextAlignmentOptions.Center;

        return btn;
    }

    private Button BuildHintButton()
    {
        GameObject go = new GameObject("HintButton");
        go.transform.SetParent(transform, false);

        RectTransform rt    = go.AddComponent<RectTransform>();
        rt.anchorMin        = new Vector2(0.5f, 0f);
        rt.anchorMax        = new Vector2(0.5f, 0f);
        rt.pivot            = new Vector2(0.5f, 0f);
        rt.sizeDelta        = hintSize;
        rt.anchoredPosition = new Vector2(0f, bottomOffset);

        Image img = go.AddComponent<Image>();
        img.color = hintColor;

        Button btn = go.AddComponent<Button>();
        ColorBlock cb       = btn.colors;
        cb.normalColor      = hintColor;
        cb.highlightedColor = new Color(hintColor.r + 0.1f, hintColor.g + 0.1f, hintColor.b + 0.15f, hintColor.a);
        cb.pressedColor     = new Color(hintColor.r - 0.05f, hintColor.g - 0.05f, hintColor.b, hintColor.a);
        btn.colors          = cb;

        GameObject lblGO    = new GameObject("Label");
        lblGO.transform.SetParent(go.transform, false);
        RectTransform lblRT = lblGO.AddComponent<RectTransform>();
        lblRT.anchorMin     = Vector2.zero;
        lblRT.anchorMax     = Vector2.one;
        lblRT.offsetMin     = Vector2.zero;
        lblRT.offsetMax     = Vector2.zero;

        TextMeshProUGUI tmp = lblGO.AddComponent<TextMeshProUGUI>();
        // Plain ASCII "!" instead of the light-bulb emoji (U+1F4A1) — an astral-plane codepoint
        // essentially guaranteed absent from TMP's default font asset (empty "tofu" box
        // otherwise). The gold background + glow already carries the "hint" meaning.
        tmp.text            = "!";
        tmp.fontSize        = 28f;
        tmp.fontStyle       = FontStyles.Bold;
        tmp.color           = Color.white;
        tmp.alignment       = TextAlignmentOptions.Center;

        return btn;
    }

    private Button BuildArrowButton(string goName, string arrow, float xOffset, out Image imgOut)
    {
        GameObject go     = new GameObject(goName);
        go.transform.SetParent(transform, false);

        RectTransform rt  = go.AddComponent<RectTransform>();
        rt.anchorMin      = new Vector2(0.5f, 0f);
        rt.anchorMax      = new Vector2(0.5f, 0f);
        rt.pivot          = new Vector2(0.5f, 0f);
        rt.sizeDelta      = buttonSize;
        rt.anchoredPosition = new Vector2(xOffset, bottomOffset);

        Image img    = go.AddComponent<Image>();
        img.color    = buttonColor;
        imgOut       = img;

        Button btn   = go.AddComponent<Button>();

        // Apply rounded-ish appearance via ColorBlock
        ColorBlock cb       = btn.colors;
        cb.normalColor      = buttonColor;
        cb.highlightedColor = new Color(buttonColor.r + 0.1f, buttonColor.g + 0.1f, buttonColor.b + 0.15f, buttonColor.a);
        cb.pressedColor     = new Color(buttonColor.r - 0.05f, buttonColor.g - 0.05f, buttonColor.b, buttonColor.a);
        cb.disabledColor    = disabledColor;
        btn.colors          = cb;

        // Arrow label
        GameObject lblGO     = new GameObject("Label");
        lblGO.transform.SetParent(go.transform, false);
        RectTransform lblRT  = lblGO.AddComponent<RectTransform>();
        lblRT.anchorMin      = Vector2.zero;
        lblRT.anchorMax      = Vector2.one;
        lblRT.offsetMin      = Vector2.zero;
        lblRT.offsetMax      = Vector2.zero;

        TextMeshProUGUI tmp  = lblGO.AddComponent<TextMeshProUGUI>();
        tmp.text             = arrow;
        tmp.fontSize         = 28f;
        tmp.fontStyle        = FontStyles.Bold;
        tmp.color            = Color.white;
        tmp.alignment        = TextAlignmentOptions.Center;

        return btn;
    }
}
