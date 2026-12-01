using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Find Object's difficulty picker: Easy/Medium/Hard, plus a readout of what that level actually
/// changes (wrong-attempts-before-hint, target story length) — deliberately shown in plain sight
/// rather than tucked away in the Inspector, since the whole point is a presenter being able to
/// show and change it live.
///
/// Acts as a pre-game GATE, not an in-session settings panel: owned by Lumier_MainController,
/// opened right after "Find" is picked from the task menu (in the Main Scene, before any scene
/// transition) — see Lumier_MainController.HandleTaskSelected(). <see cref="OnDifficultyChosen"/>
/// fires once a level is tapped; the caller is responsible for closing the panel and actually
/// starting the game from that callback. Auto-built hierarchy, no prefab, matching every other UI
/// class in this project.
/// </summary>
public class FindObjectDifficultyUI : MonoBehaviour
{
    /// <summary>Fired after a difficulty button is tapped (FindObjectDifficultyManager.Current is
    /// already updated by the time this fires). The panel does NOT close itself or start the game
    /// — that's the caller's job, so this stays reusable as a plain settings panel too if needed.</summary>
    public System.Action OnDifficultyChosen;

    private GameObject _panel;
    private TextMeshProUGUI _detailsLabel;
    private Button _easyBtn, _mediumBtn, _hardBtn;
    private Image _easyImg, _mediumImg, _hardImg;

    private static readonly Color SelectedColor   = new Color(0.25f, 0.55f, 0.35f, 1f);
    private static readonly Color UnselectedColor = new Color(0.22f, 0.22f, 0.3f, 1f);

    private void Awake()
    {
        BuildPanel();
        gameObject.SetActive(true);
        _panel.SetActive(false);
    }

    private void OnEnable()  => FindObjectDifficultyManager.OnDifficultyChanged += RefreshSelection;
    private void OnDisable() => FindObjectDifficultyManager.OnDifficultyChanged -= RefreshSelection;

    public void Toggle()
    {
        bool opening = !_panel.activeSelf;
        _panel.SetActive(opening);
        if (opening) RefreshSelection();
    }

    public void Open()
    {
        _panel.SetActive(true);
        RefreshSelection();
    }

    public void Close() => _panel.SetActive(false);

    // ── UI construction ─────────────────────────────────────────────────────

    private void BuildPanel()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode   = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;
        UIScaling.ConfigureScaler(gameObject);
        gameObject.AddComponent<GraphicRaycaster>();

        GameObject backdropGO = MakeChild("Backdrop", transform);
        RectTransform backdropRT = backdropGO.GetComponent<RectTransform>();
        backdropRT.anchorMin = Vector2.zero;
        backdropRT.anchorMax = Vector2.one;
        backdropRT.offsetMin = backdropRT.offsetMax = Vector2.zero;
        Image backdropImg = backdropGO.AddComponent<Image>();
        backdropImg.color = new Color(0f, 0f, 0f, 0.55f);
        backdropGO.AddComponent<Button>().onClick.AddListener(Close);

        _panel = backdropGO;

        GameObject cardGO = MakeChild("Card", backdropGO.transform);
        RectTransform cardRT = cardGO.GetComponent<RectTransform>();
        cardRT.anchorMin = cardRT.anchorMax = new Vector2(0.5f, 0.5f);
        cardRT.pivot = new Vector2(0.5f, 0.5f);
        cardRT.sizeDelta = new Vector2(420f, 320f);
        Image cardImg = cardGO.AddComponent<Image>();
        cardImg.color = new Color(0.12f, 0.12f, 0.16f, 0.98f);
        cardGO.AddComponent<Button>().interactable = false; // swallow clicks, don't close via Card

        AddTitle(cardGO.transform, "Find Object Settings");
        AddCloseButton(cardGO.transform);
        AddDifficultyRow(cardGO.transform);
        AddDetailsLabel(cardGO.transform);

        RefreshSelection();
    }

    private void AddTitle(Transform parent, string text)
    {
        GameObject go = MakeChild("Title", parent);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -24f);
        rt.sizeDelta = new Vector2(-20f, 32f);

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 22f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
    }

    private void AddCloseButton(Transform parent)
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
        go.AddComponent<Button>().onClick.AddListener(Close);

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
    }

    private void AddDifficultyRow(Transform parent)
    {
        GameObject rowGO = MakeChild("DifficultyRow", parent);
        RectTransform rowRT = rowGO.GetComponent<RectTransform>();
        rowRT.anchorMin = new Vector2(0f, 1f);
        rowRT.anchorMax = new Vector2(1f, 1f);
        rowRT.pivot = new Vector2(0.5f, 1f);
        rowRT.anchoredPosition = new Vector2(0f, -90f);
        rowRT.sizeDelta = new Vector2(-40f, 56f);

        HorizontalLayoutGroup hlg = rowGO.AddComponent<HorizontalLayoutGroup>();
        hlg.childForceExpandWidth  = true;
        hlg.childForceExpandHeight = true;
        hlg.childControlWidth      = true;
        hlg.childControlHeight     = true;
        hlg.spacing = 10f;

        _easyBtn   = AddDifficultyButton(rowGO.transform, "Easy",   FindObjectDifficulty.Easy,   out _easyImg);
        _mediumBtn = AddDifficultyButton(rowGO.transform, "Medium", FindObjectDifficulty.Medium, out _mediumImg);
        _hardBtn   = AddDifficultyButton(rowGO.transform, "Hard",   FindObjectDifficulty.Hard,   out _hardImg);
    }

    private Button AddDifficultyButton(Transform parent, string label, FindObjectDifficulty level, out Image img)
    {
        GameObject go = MakeChild(label + "Button", parent);
        img = go.AddComponent<Image>();
        img.color = UnselectedColor;
        Button btn = go.AddComponent<Button>();
        btn.onClick.AddListener(() =>
        {
            FindObjectDifficultyManager.SetDifficulty(level);
            OnDifficultyChosen?.Invoke();
        });

        GameObject lblGO = MakeChild("Label", go.transform);
        RectTransform lblRT = lblGO.GetComponent<RectTransform>();
        lblRT.anchorMin = Vector2.zero; lblRT.anchorMax = Vector2.one;
        lblRT.offsetMin = lblRT.offsetMax = Vector2.zero;
        TextMeshProUGUI tmp = lblGO.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 16f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;

        return btn;
    }

    private void AddDetailsLabel(Transform parent)
    {
        GameObject go = MakeChild("DetailsLabel", parent);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -156f);
        rt.sizeDelta = new Vector2(-40f, 120f);

        _detailsLabel = go.AddComponent<TextMeshProUGUI>();
        _detailsLabel.fontSize = 14f;
        _detailsLabel.color = new Color(0.8f, 0.8f, 0.85f);
        _detailsLabel.alignment = TextAlignmentOptions.TopLeft;
        _detailsLabel.enableWordWrapping = true;
    }

    private void RefreshSelection()
    {
        FindObjectDifficulty current = FindObjectDifficultyManager.Current;
        if (_easyImg   != null) _easyImg.color   = current == FindObjectDifficulty.Easy   ? SelectedColor : UnselectedColor;
        if (_mediumImg != null) _mediumImg.color = current == FindObjectDifficulty.Medium ? SelectedColor : UnselectedColor;
        if (_hardImg   != null) _hardImg.color   = current == FindObjectDifficulty.Hard   ? SelectedColor : UnselectedColor;

        if (_detailsLabel != null)
        {
            FindObjectDifficultySettings s = FindObjectDifficultyManager.CurrentSettings;
            _detailsLabel.text =
                $"Current: {current}\n" +
                $"Wrong taps before hint glows: {s.wrongAttemptsForHint}\n" +
                $"Target story length: {s.maxStoryLines} lines\n" +
                $"Vocabulary: {s.vocabularyGuidance}";
        }
    }

    private static GameObject MakeChild(string name, Transform parent)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>();
        return go;
    }
}
