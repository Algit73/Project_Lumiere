using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// General display-settings panel: font size (-/+ stepper), dialogue text color and dialogue
/// panel background color (preset swatches — deliberately not a full HSV picker, this is meant to
/// be simple). Writes to <see cref="AccessibilitySettings"/>, which every SpeechBubbleUI reads
/// from and reacts to live.
///
/// Rebinds the scene's existing gear-icon "Settings" button at runtime (previously wired to
/// UIManager.BackToMenu()) to open this panel instead — see <see cref="settingsButtonRef"/>.
/// Auto-built hierarchy, no prefab, matching every other UI class added in this project.
/// </summary>
public class AccessibilitySettingsUI : MonoBehaviour
{
    [Tooltip("The scene's existing gear-icon Settings button. Its onClick is rebound here (at " +
             "runtime, replacing whatever it currently does, e.g. UIManager.BackToMenu()) to open " +
             "this panel instead. Falls back to GameObject.Find(\"Settings Button\") if left empty " +
             "— rename the field's fallback target below to match your actual button name if different.")]
    [SerializeField] private Button settingsButtonRef;

    /// <summary>
    /// Set this (e.g. from Lumier_MainController.Awake(), right after AddComponent'ing this class)
    /// when settingsButtonRef can't be assigned directly in the Inspector because this component
    /// itself only exists once auto-added at runtime. Overrides settingsButtonRef if both are set.
    /// </summary>
    public Button SettingsButtonOverride { get; set; }

    private static readonly Color[] TextColorSwatches =
    {
        Color.white, new Color(1f, 0.92f, 0.6f), new Color(0.6f, 1f, 0.7f), new Color(0.7f, 0.85f, 1f), Color.black
    };

    private static readonly Color[] BackgroundSwatches =
    {
        new Color(0.08f, 0.08f, 0.14f, 0.93f), // default dark blue-black
        new Color(0.05f, 0.05f, 0.05f, 0.93f), // near-black
        new Color(1f, 1f, 1f, 0.93f),          // white
        new Color(0.1f, 0.2f, 0.1f, 0.93f),    // dark green
        new Color(0.2f, 0.1f, 0.25f, 0.93f),   // dark purple
    };

    private GameObject _panel;
    private TextMeshProUGUI _fontSizeLabel;

    private void Awake()
    {
        BuildPanel();
        gameObject.SetActive(true); // the launcher stays active; _panel itself starts hidden
        _panel.SetActive(false);
    }

    private void Start()
    {
        // Deferred to Start(), not Awake(): when this component is auto-added at runtime (see
        // Lumier_MainController.Awake()), SettingsButtonOverride is set right after AddComponent()
        // — after this component's own Awake() already ran, but reliably before Start().
        Button btn = SettingsButtonOverride != null ? SettingsButtonOverride
                   : settingsButtonRef != null ? settingsButtonRef
                   : FindSettingsButton();
        if (btn != null)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(Toggle);
        }
        else
        {
            Debug.LogWarning("[AccessibilitySettingsUI] No Settings button found/assigned — " +
                              "assign settingsButtonRef in the Inspector.");
        }
    }

    private static Button FindSettingsButton()
    {
        GameObject go = GameObject.Find("Settings Button") ?? GameObject.Find("SettingsButton");
        return go != null ? go.GetComponent<Button>() : null;
    }

    public void Toggle() => _panel.SetActive(!_panel.activeSelf);
    public void Open()   => _panel.SetActive(true);
    public void Close()  => _panel.SetActive(false);

    // ── UI construction ─────────────────────────────────────────────────────

    private void BuildPanel()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode   = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200; // above gameplay UI, below the AR dialogue fader
        UIScaling.ConfigureScaler(gameObject);
        gameObject.AddComponent<GraphicRaycaster>();

        // Dim backdrop, also closes the panel when tapped
        GameObject backdropGO = MakeChild("Backdrop", transform);
        RectTransform backdropRT = backdropGO.GetComponent<RectTransform>();
        backdropRT.anchorMin = Vector2.zero;
        backdropRT.anchorMax = Vector2.one;
        backdropRT.offsetMin = backdropRT.offsetMax = Vector2.zero;
        Image backdropImg = backdropGO.AddComponent<Image>();
        backdropImg.color = new Color(0f, 0f, 0f, 0.55f);
        Button backdropBtn = backdropGO.AddComponent<Button>();
        backdropBtn.onClick.AddListener(Close);

        _panel = backdropGO; // the whole backdrop+card toggles together

        GameObject cardGO = MakeChild("Card", backdropGO.transform);
        RectTransform cardRT = cardGO.GetComponent<RectTransform>();
        cardRT.anchorMin = cardRT.anchorMax = new Vector2(0.5f, 0.5f);
        cardRT.pivot = new Vector2(0.5f, 0.5f);
        cardRT.sizeDelta = new Vector2(420f, 450f);
        Image cardImg = cardGO.AddComponent<Image>();
        cardImg.color = new Color(0.12f, 0.12f, 0.16f, 0.98f);
        // Swallow clicks so tapping inside the card doesn't fall through to the backdrop's Close()
        cardGO.AddComponent<Button>().interactable = false;

        float y = -24f;
        y = AddTitle(cardGO.transform, "Settings", y);
        y = AddCloseButton(cardGO.transform);

        y = AddSectionLabel(cardGO.transform, "Font Size", y);
        y = AddFontSizeStepper(cardGO.transform, y);

        y = AddSectionLabel(cardGO.transform, "Text Color", y);
        y = AddSwatchRow(cardGO.transform, y, TextColorSwatches, AccessibilitySettings.SetTextColor);

        y = AddSectionLabel(cardGO.transform, "Background Color", y);
        y = AddSwatchRow(cardGO.transform, y, BackgroundSwatches, AccessibilitySettings.SetBackgroundColor);

        y = AddSectionLabel(cardGO.transform, "Voice", y);
        AddVoiceToggle(cardGO.transform, y);
    }

    private void AddVoiceToggle(Transform parent, float y)
    {
        GameObject go = MakeChild("VoiceToggle", parent);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, y);
        rt.sizeDelta = new Vector2(-40f, 40f);

        go.AddComponent<Image>().color = new Color(0.25f, 0.25f, 0.35f, 1f);
        Button btn = go.AddComponent<Button>();

        GameObject lblGO = MakeChild("Label", go.transform);
        RectTransform lblRT = lblGO.GetComponent<RectTransform>();
        lblRT.anchorMin = Vector2.zero; lblRT.anchorMax = Vector2.one;
        lblRT.offsetMin = lblRT.offsetMax = Vector2.zero;
        TextMeshProUGUI tmp = lblGO.AddComponent<TextMeshProUGUI>();
        tmp.fontSize = 16f;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;

        void Refresh() => tmp.text = TTSManager.DisplayNameOf(AccessibilitySettings.VoiceEngine);
        Refresh();
        btn.onClick.AddListener(() =>
        {
            // Each press selects the next speech engine in the list.
            var names = TTSManager.EngineNames;
            int next = (names.ToList().IndexOf(AccessibilitySettings.VoiceEngine) + 1) % names.Count;
            AccessibilitySettings.SetVoiceEngine(names[next]);
            Refresh();
        });
    }

    private float AddTitle(Transform parent, string text, float y)
    {
        GameObject go = MakeChild("Title", parent);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, y);
        rt.sizeDelta = new Vector2(-20f, 32f);

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 22f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;

        return y - 44f;
    }

    private float AddCloseButton(Transform parent)
    {
        GameObject go = MakeChild("CloseButton", parent);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-8f, -8f);
        rt.sizeDelta = new Vector2(32f, 32f);

        Image img = go.AddComponent<Image>();
        img.color = new Color(0.6f, 0.15f, 0.15f, 0.9f);
        Button btn = go.AddComponent<Button>();
        btn.onClick.AddListener(Close);

        GameObject lblGO = MakeChild("Label", go.transform);
        RectTransform lblRT = lblGO.GetComponent<RectTransform>();
        lblRT.anchorMin = Vector2.zero; lblRT.anchorMax = Vector2.one;
        lblRT.offsetMin = lblRT.offsetMax = Vector2.zero;
        TextMeshProUGUI tmp = lblGO.AddComponent<TextMeshProUGUI>();
        tmp.text = "X";
        tmp.fontSize = 16f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;

        return 0f; // doesn't consume vertical layout space — floats in the title row
    }

    private float AddSectionLabel(Transform parent, string text, float y)
    {
        GameObject go = MakeChild("SectionLabel_" + text, parent);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, y);
        rt.sizeDelta = new Vector2(-40f, 24f);

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 14f;
        tmp.color = new Color(0.8f, 0.8f, 0.85f);
        tmp.alignment = TextAlignmentOptions.Left;

        return y - 30f;
    }

    private float AddFontSizeStepper(Transform parent, float y)
    {
        GameObject rowGO = MakeChild("FontSizeRow", parent);
        RectTransform rowRT = rowGO.GetComponent<RectTransform>();
        rowRT.anchorMin = new Vector2(0f, 1f);
        rowRT.anchorMax = new Vector2(1f, 1f);
        rowRT.pivot = new Vector2(0.5f, 1f);
        rowRT.anchoredPosition = new Vector2(0f, y);
        rowRT.sizeDelta = new Vector2(-40f, 40f);

        HorizontalLayoutGroup hlg = rowGO.AddComponent<HorizontalLayoutGroup>();
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;
        hlg.childControlWidth = false;
        hlg.childControlHeight = false;
        hlg.spacing = 14f;
        hlg.childAlignment = TextAnchor.MiddleLeft;

        Button minusBtn = AddStepperButton(rowGO.transform, "-", () =>
            AccessibilitySettings.SetFontSize(AccessibilitySettings.FontSize - 2f));

        GameObject lblGO = MakeChild("Value", rowGO.transform);
        lblGO.GetComponent<RectTransform>().sizeDelta = new Vector2(50f, 36f);
        _fontSizeLabel = lblGO.AddComponent<TextMeshProUGUI>();
        _fontSizeLabel.fontSize = 16f;
        _fontSizeLabel.color = Color.white;
        _fontSizeLabel.alignment = TextAlignmentOptions.Center;
        _fontSizeLabel.text = Mathf.RoundToInt(AccessibilitySettings.FontSize).ToString();

        Button plusBtn = AddStepperButton(rowGO.transform, "+", () =>
            AccessibilitySettings.SetFontSize(AccessibilitySettings.FontSize + 2f));

        // Keep the label in sync regardless of which button (or a future slider) changed it.
        AccessibilitySettings.OnChanged += () =>
        {
            if (_fontSizeLabel != null)
                _fontSizeLabel.text = Mathf.RoundToInt(AccessibilitySettings.FontSize).ToString();
        };

        return y - 54f;
    }

    private Button AddStepperButton(Transform parent, string label, System.Action onClick)
    {
        GameObject go = MakeChild(label + "Button", parent);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(36f, 36f);
        Image img = go.AddComponent<Image>();
        img.color = new Color(0.25f, 0.25f, 0.35f, 1f);
        Button btn = go.AddComponent<Button>();
        btn.onClick.AddListener(() => onClick());

        GameObject lblGO = MakeChild("Label", go.transform);
        RectTransform lblRT = lblGO.GetComponent<RectTransform>();
        lblRT.anchorMin = Vector2.zero; lblRT.anchorMax = Vector2.one;
        lblRT.offsetMin = lblRT.offsetMax = Vector2.zero;
        TextMeshProUGUI tmp = lblGO.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 20f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;

        return btn;
    }

    private float AddSwatchRow(Transform parent, float y, Color[] swatches, System.Action<Color> onPick)
    {
        GameObject rowGO = MakeChild("SwatchRow", parent);
        RectTransform rowRT = rowGO.GetComponent<RectTransform>();
        rowRT.anchorMin = new Vector2(0f, 1f);
        rowRT.anchorMax = new Vector2(1f, 1f);
        rowRT.pivot = new Vector2(0.5f, 1f);
        rowRT.anchoredPosition = new Vector2(0f, y);
        rowRT.sizeDelta = new Vector2(-40f, 40f);

        HorizontalLayoutGroup hlg = rowGO.AddComponent<HorizontalLayoutGroup>();
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;
        hlg.childControlWidth = false;
        hlg.childControlHeight = false;
        hlg.spacing = 10f;
        hlg.childAlignment = TextAnchor.MiddleLeft;

        foreach (Color c in swatches)
        {
            GameObject swGO = MakeChild("Swatch", rowGO.transform);
            swGO.GetComponent<RectTransform>().sizeDelta = new Vector2(34f, 34f);
            Image img = swGO.AddComponent<Image>();
            img.color = c;
            Button btn = swGO.AddComponent<Button>();
            Color captured = c;
            btn.onClick.AddListener(() => onPick(captured));
        }

        return y - 54f;
    }

    private static GameObject MakeChild(string name, Transform parent)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>();
        return go;
    }
}
