using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Small corner label that shows Find-Object background prep progress
/// (<see cref="FindObjectSessionPool"/>): visible while fewer than
/// <see cref="FindObjectSessionPool.TargetPoolSize"/> sessions are ready, hidden once the
/// pool is fully stocked. Code-built, no prefab required — matches the rest of the project's
/// runtime UI convention.
///
/// SETUP: add to the same GameObject as Lumier_MainController (or any persistent scene object)
/// in XR_Home. Auto-builds its own screen-space Canvas.
/// </summary>
public class FindObjectPoolIndicatorUI : MonoBehaviour
{
    [Header("Placement (screen pixels)")]
    [SerializeField] private float topMargin  = 20f;
    [SerializeField] private float leftMargin = 20f;

    [Header("Appearance")]
    [SerializeField] private Color panelColor = new Color(0.08f, 0.08f, 0.14f, 0.85f);
    [SerializeField] private Color textColor  = new Color(0.9f, 0.9f, 0.95f);

    private TextMeshProUGUI _label;
    private GameObject      _panel;

    private void Awake()
    {
        BuildHierarchy();
        Refresh();
    }

    private void OnEnable()  => FindObjectSessionPool.OnPoolChanged += Refresh;
    private void OnDisable() => FindObjectSessionPool.OnPoolChanged -= Refresh;

    private void Refresh()
    {
        int ready = FindObjectSessionPool.ReadyCount;
        int total = FindObjectSessionPool.TargetPoolSize;

        bool fullyStocked = ready >= total;
        _panel.SetActive(!fullyStocked);
        if (fullyStocked) return;

        _label.text = $"Preparing stories… {ready}/{total} ready";
    }

    private void BuildHierarchy()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode   = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5;
        UIScaling.ConfigureScaler(gameObject);

        _panel = new GameObject("PoolIndicatorPanel", typeof(RectTransform), typeof(Image));
        _panel.transform.SetParent(transform, false);

        var panelRT = _panel.GetComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0f, 1f);
        panelRT.anchorMax = new Vector2(0f, 1f);
        panelRT.pivot     = new Vector2(0f, 1f);
        panelRT.anchoredPosition = new Vector2(leftMargin, -topMargin);
        panelRT.sizeDelta = new Vector2(320f, 40f);

        var panelImg = _panel.GetComponent<Image>();
        panelImg.color = panelColor;

        var labelGO = new GameObject("Label", typeof(RectTransform));
        labelGO.transform.SetParent(_panel.transform, false);
        var labelRT = labelGO.GetComponent<RectTransform>();
        labelRT.anchorMin = Vector2.zero;
        labelRT.anchorMax = Vector2.one;
        labelRT.offsetMin = new Vector2(12f, 0f);
        labelRT.offsetMax = new Vector2(-12f, 0f);

        _label = labelGO.AddComponent<TextMeshProUGUI>();
        _label.fontSize = 18f;
        _label.color    = textColor;
        _label.alignment = TextAlignmentOptions.Left;
        _label.text = "Preparing stories…";
    }
}
