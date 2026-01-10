using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class UITest : MonoBehaviour
{
    public static UITest Instance { get; private set; }

    [Header("Singleton")]
    [SerializeField] private bool dontDestroyOnLoad = false;

    [Header("Data")]
    [SerializeField] private PlayerInventory inventory;

    [Header("Layout")]
    [SerializeField] private float cellSize = 48f;
    [SerializeField] private float gap = 2f;
    [SerializeField] private float padding = 2f;

    private UIDocument _doc;

    // --- Right (Backpack) ---
    private VisualElement _rightLayer;
    private VisualElement _backpackWindow;
    private VisualElement _grid;
    private VisualElement _cellsLayer;
    private VisualElement _itemsLayer;

    // --- Left panels ---
    private VisualElement _leftWorld;
    private VisualElement _leftInQuota;

    private bool _uiReady;
    private bool _invBound;

    // желания видимости (можно дергать API хоть до готовности UI)
    private bool _wantBackpack = true;
    private bool _wantLeftWorld = true;
    private bool _wantLeftInQuota = false;

    private const string HiddenClass = "hidden";

    private readonly List<Backpack.ItemView> _items = new(64);

    private float _cellPx;
    private float _originX;
    private float _originY;

    private void Awake()
    {
        // --- Singleton ---
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (dontDestroyOnLoad)
            DontDestroyOnLoad(gameObject);

        _doc = GetComponent<UIDocument>();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void OnEnable()
    {
        // UIDocument может пересоздать visual tree при enable/disable :contentReference[oaicite:2]{index=2}
        _uiReady = false;

        TryInitUI();
        BindInventory();

        ApplyVisibility();
        RedrawBackpack();
    }

    private void Start()
    {
        // на всякий случай (если дерево не было готово в OnEnable)
        TryInitUI();
        BindInventory();
        ApplyVisibility();
        RedrawBackpack();
    }

    private void OnDisable()
    {
        if (_invBound && inventory != null)
            inventory.OnChanged -= OnInventoryChanged;

        _invBound = false;
    }

    // =========================
    // Public API (вызывай извне)
    // =========================

    public void ShowBackpack(bool show)
    {
        _wantBackpack = show;
        TryInitUI();
        ApplyVisibility();
        if (show) RedrawBackpack();
    }

    public void ShowLeftWorld(bool show)
    {
        _wantLeftWorld = show;
        TryInitUI();
        ApplyVisibility();
    }

    public void ShowLeftInQuota(bool show)
    {
        _wantLeftInQuota = show;
        TryInitUI();
        ApplyVisibility();
    }

    public void SetModeWorld()
    {
        ShowBackpack(true);
        ShowLeftWorld(true);
        ShowLeftInQuota(false);
    }

    public void SetModeInQuota()
    {
        ShowBackpack(true);
        ShowLeftWorld(false);
        ShowLeftInQuota(true);
    }

    // =========================
    // Init / binding
    // =========================

    private void TryInitUI()
    {
        if (_uiReady) return;

        var root = _doc.rootVisualElement;
        if (root == null) return; // root может быть null до OnEnable у UIDocument :contentReference[oaicite:3]{index=3}

        // LEFT
        _leftWorld   = root.Q<VisualElement>("left-world");
        _leftInQuota = root.Q<VisualElement>("left-inquota");

        // RIGHT
        _rightLayer = root.Q<VisualElement>("right-layer");
        if (_rightLayer == null) return;

        _backpackWindow = _rightLayer.Q<VisualElement>("window");
        if (_backpackWindow == null) return;

        _grid = _rightLayer.Q<VisualElement>("grid");
        if (_grid == null) return;

        _cellsLayer = _grid.Q<VisualElement>("cells-layer");
        _itemsLayer = _grid.Q<VisualElement>("items-layer");
        if (_cellsLayer == null || _itemsLayer == null) return;

        _cellsLayer.pickingMode = PickingMode.Ignore;

        _grid.RegisterCallback<GeometryChangedEvent>(_ => RedrawBackpack());

        _uiReady = true;
    }

    private void BindInventory()
    {
        if (_invBound) return;

        if (!inventory)
            inventory = PlayerInventory.Instance;

        if (inventory == null) return;

        inventory.OnChanged -= OnInventoryChanged;
        inventory.OnChanged += OnInventoryChanged;

        _invBound = true;
    }

    private void OnInventoryChanged()
    {
        if (_wantBackpack) RedrawBackpack();
    }

    private void ApplyVisibility()
    {
        if (!_uiReady) return;

        SetShown(_backpackWindow, _wantBackpack);
        SetShown(_leftWorld, _wantLeftWorld);
        SetShown(_leftInQuota, _wantLeftInQuota);
    }

    private static void SetShown(VisualElement ve, bool show)
    {
        if (ve == null) return;
        ve.EnableInClassList(HiddenClass, !show);
    }

    // =========================
    // Drawing (Backpack only)
    // =========================

    private void RedrawBackpack()
    {
        if (!_uiReady) return;
        if (!_wantBackpack) return;

        if (!inventory) inventory = PlayerInventory.Instance;
        if (inventory == null) return;

        var bp = inventory.Backpack;
        if (bp == null) return;

        int cols = bp.Width;
        int rows = bp.Height;

        float w = _grid.contentRect.width;
        float h = _grid.contentRect.height;
        if (w <= 1f || h <= 1f) return;

        float maxCellW = (w - 2f * padding - (cols - 1) * gap) / cols;
        float maxCellH = (h - 2f * padding - (rows - 1) * gap) / rows;

        _cellPx = Mathf.Floor(Mathf.Max(1f, Mathf.Min(cellSize, maxCellW, maxCellH)));
        _originX = padding;
        _originY = padding;

        DrawCells(cols, rows);
        DrawItems(bp);
    }

    private void DrawCells(int cols, int rows)
    {
        _cellsLayer.Clear();

        for (int r = 0; r < rows; r++)
        for (int c = 0; c < cols; c++)
        {
            var cell = new VisualElement();
            cell.style.position = Position.Absolute;

            cell.style.left = _originX + c * (_cellPx + gap);
            cell.style.top  = _originY + r * (_cellPx + gap);
            cell.style.width  = _cellPx;
            cell.style.height = _cellPx;

            cell.style.backgroundColor = new Color(1, 1, 1, 0.05f);
            _cellsLayer.Add(cell);
        }
    }

    private void DrawItems(Backpack bp)
    {
        _itemsLayer.Clear();
        bp.FillItemViews(_items);

        for (int i = 0; i < _items.Count; i++)
        {
            var it = _items[i];

            var root = new VisualElement();
            root.style.position = Position.Absolute;

            SetRect(root, it.col, it.row, it.w, it.h);

            root.style.backgroundColor = new Color(0f, 0.9f, 1f, 0.18f);
            root.style.borderTopLeftRadius = 6;
            root.style.borderTopRightRadius = 6;
            root.style.borderBottomLeftRadius = 6;
            root.style.borderBottomRightRadius = 6;

            var img = new Image();
            img.scaleMode = ScaleMode.ScaleToFit;
            img.tintColor = Color.white;

            if (it.def != null)
                img.sprite = it.def.icon;

            img.style.width = Length.Percent(100);
            img.style.height = Length.Percent(100);
            img.style.paddingLeft = 6;
            img.style.paddingRight = 6;
            img.style.paddingTop = 6;
            img.style.paddingBottom = 6;

            root.Add(img);
            _itemsLayer.Add(root);
        }
    }

    private void SetRect(VisualElement ve, int col, int row, int w, int h)
    {
        float x = _originX + col * (_cellPx + gap);
        float y = _originY + row * (_cellPx + gap);

        float ww = w * _cellPx + (w - 1) * gap;
        float hh = h * _cellPx + (h - 1) * gap;

        ve.style.left = x;
        ve.style.top = y;
        ve.style.width = ww;
        ve.style.height = hh;
    }
}
