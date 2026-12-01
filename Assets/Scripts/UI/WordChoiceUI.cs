using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The answer panel for Word Naming: large rounded boxes (one per candidate word) plus a Submit
/// button, hosted directly under the speech bubble. Tapping a box only SELECTS it (and fires
/// <see cref="OnOptionTapped"/> so the task can speak the word); <see cref="OnSubmit"/> fires only
/// when Submit is pressed. Two versions, chosen per round via <c>showTextOnTap</c>:
///   • audio only — boxes show just a letter; the word is only ever heard.
///   • audio + text — tapping a box also reveals the word in it.
/// Sizes are explicit percentages of the screen (no layout groups), matching SpeechBubbleUI.
/// </summary>
public class WordChoiceUI : MonoBehaviour
{
    public System.Action<int> OnOptionTapped;
    public System.Action<int> OnSubmit;
    /// <summary>Letters mode: fired with the assembled word (upper case) when Submit is pressed.</summary>
    public System.Action<string> OnLettersSubmit;
    public System.Action      OnNextRound;
    public System.Action      OnDone;

    private class Box
    {
        public Button          button;
        public Image           image;
        public TextMeshProUGUI label;
        public string          word;
        public string          letter;
        public bool            revealed;
        public bool            disabled;
        public bool            correct;
    }

    private static readonly Color BoxColor      = new Color(0.20f, 0.28f, 0.45f, 0.96f);
    private static readonly Color SelectedColor = new Color(0.95f, 0.70f, 0.15f, 1f);
    private static readonly Color CorrectColor  = new Color(0.20f, 0.60f, 0.35f, 1f);
    private static readonly Color DisabledColor = new Color(0.30f, 0.30f, 0.34f, 0.55f);
    private static readonly Color SubmitColor   = new Color(0.20f, 0.55f, 0.35f, 1f);

    private class Tile
    {
        public Button          button;
        public Image           image;
        public TextMeshProUGUI label;
        public char            ch;
        public int             slot = -1;
    }

    private static readonly Color EmptySlotColor = new Color(0.14f, 0.20f, 0.32f, 0.9f);

    private readonly List<Box>  _boxes = new List<Box>();
    private readonly List<Tile> _tiles = new List<Tile>();
    private readonly List<Image> _slotImages = new List<Image>();
    private readonly List<TextMeshProUGUI> _slotLabels = new List<TextMeshProUGUI>();
    private int[] _slotTile = new int[0];
    private bool  _letterMode;
    private bool  _lettersCorrect;
    private RectTransform _rt;
    private Image         _bg;
    private Button        _submit;
    private Image         _submitImage;
    private GameObject    _contentRoot;
    private float         _width;
    private int           _selected = -1;
    private bool          _showText;
    private bool          _interactable;

    /// <summary>Builds the panel as a child of <paramref name="bubbleRoot"/>, directly under <paramref name="bubblePanel"/>.</summary>
    public static WordChoiceUI Create(Transform bubbleRoot, RectTransform bubblePanel)
    {
        var go = new GameObject("WordChoicePanel", typeof(RectTransform));
        go.transform.SetParent(bubbleRoot, false);
        var ui = go.AddComponent<WordChoiceUI>();
        ui.Init(bubblePanel);
        return ui;
    }

    private void Init(RectTransform bubblePanel)
    {
        _rt = (RectTransform)transform;
        _width = bubblePanel != null ? bubblePanel.sizeDelta.x : Screen.width * 0.9f;
        float top = bubblePanel != null ? bubblePanel.anchoredPosition.y - bubblePanel.sizeDelta.y : 0f;

        _rt.anchorMin        = new Vector2(0.5f, 1f);
        _rt.anchorMax        = new Vector2(0.5f, 1f);
        _rt.pivot            = new Vector2(0.5f, 1f);
        _rt.anchoredPosition = new Vector2(0f, top - Screen.height * 0.008f);

        _bg = gameObject.AddComponent<Image>();
        _bg.sprite = SpeechBubbleUI.GetOrCreateChipSprite();
        _bg.type   = Image.Type.Sliced;
        Image bubbleImg = bubblePanel != null ? bubblePanel.GetComponent<Image>() : null;
        _bg.color  = bubbleImg != null ? bubbleImg.color : AccessibilitySettings.BackgroundColor;

        _contentRoot = new GameObject("Content", typeof(RectTransform));
        _contentRoot.transform.SetParent(transform, false);
        Stretch((RectTransform)_contentRoot.transform);

        gameObject.SetActive(false);
    }

    // ── Public API ─────────────────────────────────────────────────────────────

    /// <summary>Shows the answer boxes for one round. Not interactable until <see cref="SetInteractable"/>.</summary>
    public void Present(IList<string> words, bool showTextOnTap)
    {
        ClearContent();
        _showText     = showTextOnTap;
        _selected     = -1;
        _interactable = false;
        gameObject.SetActive(true);

        const float pad = 14f;
        const int   cols = 2;
        int   rows  = Mathf.CeilToInt(words.Count / (float)cols);
        float boxW  = (_width - pad * (cols + 1)) / cols;
        float boxH  = Mathf.Max(110f, Screen.height * 0.075f);
        float subH  = boxH * 0.8f;
        float total = pad + rows * (boxH + pad) + subH + pad;
        _rt.sizeDelta = new Vector2(_width, total);

        for (int i = 0; i < words.Count; i++)
        {
            int idx = i;
            var box = new Box { word = words[i], letter = ((char)('A' + i)).ToString() };
            box.button = MakeButton("Option" + box.letter, _contentRoot.transform, BoxColor,
                                    new Vector2(boxW, boxH),
                                    new Vector2(pad + (i % cols) * (boxW + pad), -(pad + (i / cols) * (boxH + pad))),
                                    out box.image, out box.label);
            box.label.enableWordWrapping = true;
            box.label.enableAutoSizing   = true;
            box.label.fontSizeMin        = 20f;
            box.label.fontSizeMax        = BigFont();
            box.label.margin             = new Vector4(10f, 6f, 10f, 6f);
            box.button.onClick.AddListener(() => OnBoxClicked(idx));
            _boxes.Add(box);
        }

        float subY = -(pad + rows * (boxH + pad));
        _submit = MakeButton("Submit", _contentRoot.transform, SubmitColor,
                             new Vector2(_width - pad * 2f, subH), new Vector2(pad, subY),
                             out _submitImage, out TextMeshProUGUI subLabel);
        subLabel.text = "Submit";
        subLabel.fontSize = BigFont() * 0.85f;
        _submit.onClick.AddListener(() => { if (_interactable && _selected >= 0) OnSubmit?.Invoke(_selected); });

        Refresh();
    }

    /// <summary>
    /// Letters version: the word's letters are scattered as tiles; tapping a tile moves it into the
    /// next empty slot of the answer row so the word builds up left to right. Tapping a filled slot
    /// returns its tile. Submit enables once every slot is filled.
    /// </summary>
    public void PresentLetters(string word)
    {
        ClearContent();
        _letterMode     = true;
        _lettersCorrect = false;
        _interactable   = false;
        gameObject.SetActive(true);

        string letters = new string(word.Where(char.IsLetter).ToArray()).ToUpperInvariant();
        int n = letters.Length;
        const float pad = 12f;
        float maxSize = Mathf.Max(90f, Screen.height * 0.065f);
        float size    = Mathf.Clamp((_width - pad * (n + 1)) / n, 56f, maxSize);
        float rowW    = n * size + (n - 1) * pad;
        float startX  = Mathf.Max(pad, (_width - rowW) * 0.5f);
        float subH    = Mathf.Max(110f, Screen.height * 0.075f) * 0.8f;

        float slotsY = pad;
        float tilesY = slotsY + size + pad * 1.5f;
        float subY   = tilesY + size + pad * 1.5f;
        _rt.sizeDelta = new Vector2(_width, subY + subH + pad);

        _slotTile = new int[n];
        for (int i = 0; i < n; i++)
        {
            _slotTile[i] = -1;
            int slotIdx = i;
            Button slot = MakeButton("Slot" + i, _contentRoot.transform, EmptySlotColor, new Vector2(size, size),
                                     new Vector2(startX + i * (size + pad), -slotsY),
                                     out Image slotImg, out TextMeshProUGUI slotLabel);
            slotLabel.fontSize = size * 0.6f;
            slot.onClick.AddListener(() => OnSlotClicked(slotIdx));
            _slotImages.Add(slotImg);
            _slotLabels.Add(slotLabel);
        }

        var order = Enumerable.Range(0, n).ToList();
        for (int attempt = 0; attempt < 10; attempt++)
        {
            order = order.OrderBy(_ => Random.value).ToList();
            if (n < 2 || new string(order.Select(k => letters[k]).ToArray()) != letters) break;
        }
        for (int i = 0; i < n; i++)
        {
            int tileIdx = i;
            var tile = new Tile { ch = letters[order[i]] };
            tile.button = MakeButton("Tile" + i, _contentRoot.transform, BoxColor, new Vector2(size, size),
                                     new Vector2(startX + i * (size + pad), -tilesY),
                                     out tile.image, out tile.label);
            tile.label.fontSize = size * 0.6f;
            tile.label.text = tile.ch.ToString();
            tile.button.onClick.AddListener(() => OnTileClicked(tileIdx));
            _tiles.Add(tile);
        }

        _submit = MakeButton("Submit", _contentRoot.transform, SubmitColor,
                             new Vector2(_width - pad * 2f, subH), new Vector2(pad, -subY),
                             out _submitImage, out TextMeshProUGUI subLabel);
        subLabel.text = "Submit";
        subLabel.fontSize = BigFont() * 0.85f;
        _submit.onClick.AddListener(() =>
        {
            if (_interactable && AllSlotsFilled()) OnLettersSubmit?.Invoke(CurrentLetters());
        });

        Refresh();
    }

    /// <summary>Letters mode: returns every tile to the pool after a wrong attempt.</summary>
    public void ResetLetters()
    {
        for (int i = 0; i < _slotTile.Length; i++) _slotTile[i] = -1;
        foreach (Tile t in _tiles) t.slot = -1;
        Refresh();
    }

    public void MarkLettersCorrect()
    {
        _lettersCorrect = true;
        Refresh();
    }

    private void OnTileClicked(int tileIdx)
    {
        if (!_interactable || _lettersCorrect || tileIdx < 0 || tileIdx >= _tiles.Count) return;
        Tile tile = _tiles[tileIdx];
        if (tile.slot >= 0) return;
        int free = System.Array.IndexOf(_slotTile, -1);
        if (free < 0) return;
        _slotTile[free] = tileIdx;
        tile.slot = free;
        Refresh();
    }

    private void OnSlotClicked(int slotIdx)
    {
        if (!_interactable || _lettersCorrect || slotIdx < 0 || slotIdx >= _slotTile.Length) return;
        int tileIdx = _slotTile[slotIdx];
        if (tileIdx < 0) return;
        _tiles[tileIdx].slot = -1;
        _slotTile[slotIdx] = -1;
        Refresh();
    }

    private bool AllSlotsFilled() => _slotTile.Length > 0 && !_slotTile.Contains(-1);

    private string CurrentLetters()
        => new string(_slotTile.Select(t => t >= 0 ? _tiles[t].ch : '?').ToArray());

    private void RefreshLetters()
    {
        for (int i = 0; i < _slotTile.Length; i++)
        {
            bool filled = _slotTile[i] >= 0;
            _slotLabels[i].text  = filled ? _tiles[_slotTile[i]].ch.ToString() : "";
            _slotLabels[i].color = filled && !_lettersCorrect ? new Color(0.1f, 0.1f, 0.12f) : Color.white;
            _slotImages[i].color = _lettersCorrect ? CorrectColor : filled ? SelectedColor : EmptySlotColor;
        }
        foreach (Tile t in _tiles)
        {
            bool used = t.slot >= 0;
            t.image.color = used ? DisabledColor : BoxColor;
            t.button.interactable = _interactable && !used && !_lettersCorrect;
        }
        if (_submit != null)
        {
            bool ready = _interactable && !_lettersCorrect && AllSlotsFilled();
            _submit.interactable = ready;
            _submitImage.color = ready ? SubmitColor : DisabledColor;
        }
    }

    public void SetInteractable(bool value)
    {
        _interactable = value;
        Refresh();
    }

    public void MarkWrong(int index)
    {
        if (index < 0 || index >= _boxes.Count) return;
        _boxes[index].disabled = true;
        if (_selected == index) _selected = -1;
        Refresh();
    }

    public void MarkCorrect(int index)
    {
        if (index < 0 || index >= _boxes.Count) return;
        _boxes[index].correct  = true;
        _boxes[index].revealed = true;
        Refresh();
    }

    /// <summary>Replaces the boxes with "Next word" / "I'm done" after a correct answer.</summary>
    public void ShowEndChoice()
    {
        ClearContent();
        const float pad = 14f;
        float h = Mathf.Max(110f, Screen.height * 0.075f);
        float w = (_width - pad * 3f) * 0.5f;
        _rt.sizeDelta = new Vector2(_width, h + pad * 2f);

        Button next = MakeButton("NextWord", _contentRoot.transform, SubmitColor, new Vector2(w, h),
                                 new Vector2(pad, -pad), out _, out TextMeshProUGUI nextLabel);
        nextLabel.text = "Next word";
        nextLabel.fontSize = BigFont() * 0.85f;
        next.onClick.AddListener(() => OnNextRound?.Invoke());

        Button done = MakeButton("Done", _contentRoot.transform, BoxColor, new Vector2(w, h),
                                 new Vector2(pad * 2f + w, -pad), out _, out TextMeshProUGUI doneLabel);
        doneLabel.text = "I'm done";
        doneLabel.fontSize = BigFont() * 0.85f;
        done.onClick.AddListener(() => OnDone?.Invoke());
    }

    public void Hide()
    {
        ClearContent();
        gameObject.SetActive(false);
    }

    // ── Internals ──────────────────────────────────────────────────────────────

    private void OnBoxClicked(int index)
    {
        if (!_interactable || index < 0 || index >= _boxes.Count) return;
        Box box = _boxes[index];
        if (box.disabled || box.correct) return;

        _selected = index;
        if (_showText) box.revealed = true;
        Refresh();
        OnOptionTapped?.Invoke(index);
    }

    private void Refresh()
    {
        if (_letterMode) { RefreshLetters(); return; }
        for (int i = 0; i < _boxes.Count; i++)
        {
            Box b = _boxes[i];
            b.image.color = b.correct ? CorrectColor
                          : b.disabled ? DisabledColor
                          : i == _selected ? SelectedColor
                          : BoxColor;
            b.button.interactable = _interactable && !b.disabled && !b.correct;
            b.label.color = (i == _selected && !b.correct) ? new Color(0.1f, 0.1f, 0.12f) : Color.white;
            b.label.fontStyle = FontStyles.Bold;
            b.label.text = b.revealed
                ? b.word
                : $"{b.letter}\n<size=40%>tap to listen</size>";
        }

        if (_submit != null)
        {
            bool ready = _interactable && _selected >= 0;
            _submit.interactable = ready;
            _submitImage.color = ready ? SubmitColor : DisabledColor;
        }
    }

    private void ClearContent()
    {
        _boxes.Clear();
        _tiles.Clear();
        _slotImages.Clear();
        _slotLabels.Clear();
        _slotTile = new int[0];
        _letterMode = false;
        _submit = null;
        if (_contentRoot == null) return;
        foreach (Transform child in _contentRoot.transform)
            Destroy(child.gameObject);
    }

    private static float BigFont() => Mathf.Clamp(Screen.height * 0.034f, 30f, 60f);

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static Button MakeButton(string name, Transform parent, Color color, Vector2 size, Vector2 topLeft,
                                     out Image image, out TextMeshProUGUI label)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot     = new Vector2(0f, 1f);
        rt.sizeDelta = size;
        rt.anchoredPosition = topLeft;

        image = go.AddComponent<Image>();
        image.sprite = SpeechBubbleUI.GetOrCreateChipSprite();
        image.type   = Image.Type.Sliced;
        image.color  = color;

        var button = go.AddComponent<Button>();
        button.targetGraphic = image;
        // Colors are driven by Refresh(); neutralise the Button tint so it doesn't fight them.
        var cb = button.colors;
        cb.normalColor = cb.highlightedColor = cb.pressedColor = cb.selectedColor = cb.disabledColor = Color.white;
        button.colors = cb;

        var labelGO = new GameObject("Label", typeof(RectTransform));
        labelGO.transform.SetParent(go.transform, false);
        Stretch((RectTransform)labelGO.transform);
        label = labelGO.AddComponent<TextMeshProUGUI>();
        label.alignment = TextAlignmentOptions.Center;
        label.fontStyle = FontStyles.Bold;
        label.color     = Color.white;
        label.raycastTarget = false;
        return button;
    }
}
