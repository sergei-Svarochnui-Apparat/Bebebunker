using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class UIInventoryPresenter : MonoBehaviour
{
    public static UIInventoryPresenter Instance { get; private set; }

    [Header("Singleton")]
    [SerializeField] private bool dontDestroyOnLoad = false;

    [Header("Data")]
    [SerializeField] private PlayerInventory inventory;

    [Header("Layout")]
    [SerializeField] private float cellSize = 48f;
    [SerializeField] private float gap = 2f;
    [SerializeField] private float padding = 2f;

    private const string HiddenClass = "hidden";

    private UIDocument _doc;

    private readonly UIRefs _ui = new();
    private readonly InventoryBinder _binder = new();
    private BackpackRenderer _renderer;
    private GridLayoutCalculator _layout;

    private bool _gridCallbackRegistered;
    private bool _pointerCallbacksRegistered;

    // ===== Visibility state (вместо PanelVisibilityController) =====
    private bool _wantBackpack = true;
    private bool _wantLeftWorld = true;
    private bool _wantLeftInQuota = false;

    // ===== Drag state =====
    private bool _dragging;
    private int _dragPointerId = -1;

    private ItemInstance _dragItem;
    private Backpack.ItemView _dragView; // size + old placement
    private Vector2Int _dragFrom;
    private Vector2Int _pendingDrop;

    private VisualElement _dragGhost;
    private VisualElement _dropPreview;

    // cached layout for pointer->cell conversion
    private GridLayout _lastLayout;
    private int _lastCols, _lastRows;

    private void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (dontDestroyOnLoad)
            DontDestroyOnLoad(gameObject);

        _doc = GetComponent<UIDocument>();
        _renderer = new BackpackRenderer();
        _layout = new GridLayoutCalculator(cellSize, gap, padding);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void OnEnable()
    {
        _ui.TryInit(_doc);
        _binder.TryBind(inventory, OnInventoryChanged);

        if (_ui.IsReady && !_gridCallbackRegistered)
        {
            _ui.Grid.RegisterCallback<GeometryChangedEvent>(_ => Redraw());
            _gridCallbackRegistered = true;
        }

        if (_ui.IsReady && !_pointerCallbacksRegistered)
        {
            _ui.Grid.RegisterCallback<PointerMoveEvent>(OnPointerMove);
            _ui.Grid.RegisterCallback<PointerUpEvent>(OnPointerUp);
            _pointerCallbacksRegistered = true;
        }

        ApplyVisibility();
        Redraw();
    }

    private void OnDisable()
    {
        _binder.Unbind(OnInventoryChanged);
        EndDrag(); // если выключили UI во время драга
    }

    // ===== Public API =====

    public void ShowBackpack(bool show)
    {
        _wantBackpack = show;
        ApplyVisibility();
        if (show) Redraw();
    }

    public void ShowLeftWorld(bool show)
    {
        _wantLeftWorld = show;
        ApplyVisibility();
    }

    public void ShowLeftInQuota(bool show)
    {
        _wantLeftInQuota = show;
        ApplyVisibility();
    }

    public void SetModeWorld()
    {
        _wantBackpack = true;
        _wantLeftWorld = true;
        _wantLeftInQuota = false;
        ApplyVisibility();
        Redraw();
    }

    public void SetModeInQuota()
    {
        _wantBackpack = true;
        _wantLeftWorld = false;
        _wantLeftInQuota = true;
        ApplyVisibility();
        Redraw();
    }

    private void ApplyVisibility()
    {
        if (!_ui.IsReady) return;

        SetShown(_ui.BackpackWindow, _wantBackpack);
        SetShown(_ui.LeftWorld, _wantLeftWorld);
        SetShown(_ui.LeftInQuota, _wantLeftInQuota);
    }

    private static void SetShown(VisualElement ve, bool show)
    {
        if (ve == null) return;
        ve.EnableInClassList(HiddenClass, !show);
    }

    private void OnInventoryChanged()
    {
        if (_wantBackpack) Redraw();
    }

    private void Redraw()
    {
        if (!_ui.IsReady) return;
        if (!_wantBackpack) return;

        var inv = _binder.Inventory ? _binder.Inventory : PlayerInventory.Instance;
        if (inv == null) return;

        var bp = inv.Backpack;
        if (bp == null) return;

        int cols = bp.Width;
        int rows = bp.Height;

        if (!_layout.TryCompute(_ui.Grid, cols, rows, out var layout))
            return;

        _lastLayout = layout;
        _lastCols = cols;
        _lastRows = rows;

        _renderer.DrawCells(_ui.CellsLayer, cols, rows, layout);
        _renderer.DrawItems(_ui.ItemsLayer, bp, layout);

        HookItemPointerDown();
    }

    private void HookItemPointerDown()
    {
        foreach (var child in _ui.ItemsLayer.Children())
            child.RegisterCallback<PointerDownEvent>(OnItemPointerDown);
    }

    // ===== Drag Handlers =====

    private void OnItemPointerDown(PointerDownEvent evt)
    {
        if (evt.button != 0) return;
        if (_dragging) return;

        if (evt.currentTarget is not VisualElement ve) return;
        if (ve.userData is not int itemId) return;

        var inv = _binder.Inventory ? _binder.Inventory : PlayerInventory.Instance;
        if (inv == null) return;

        if (!inv.TryPickUp(itemId, out _dragItem, out _dragView))
            return;

        _dragFrom = new Vector2Int(_dragView.col, _dragView.row);
        _pendingDrop = _dragFrom;

        _dragging = true;
        _dragPointerId = evt.pointerId;

        EnsureDropPreview();
        EnsureGhost();

        _ui.Grid.CapturePointer(_dragPointerId);
        UpdateDragVisuals(evt.position);

        evt.StopPropagation();
    }

    private void OnPointerMove(PointerMoveEvent evt)
    {
        if (!_dragging || evt.pointerId != _dragPointerId) return;
        UpdateDragVisuals(evt.position);
    }

    private void OnPointerUp(PointerUpEvent evt)
    {
        if (!_dragging || evt.pointerId != _dragPointerId) return;

        var inv = _binder.Inventory ? _binder.Inventory : PlayerInventory.Instance;
        if (inv != null && _dragItem != null)
        {
            if (!inv.TryPlace(_dragItem, _pendingDrop.x, _pendingDrop.y, out _))
            {
                inv.TryPlace(_dragItem, _dragFrom.x, _dragFrom.y, out _);
            }
        }

        EndDrag();
        evt.StopPropagation();
    }

    private void EndDrag()
    {
        if (!_dragging) return;

        if (_ui.IsReady && _dragPointerId != -1)
            _ui.Grid.ReleasePointer(_dragPointerId);

        _dragPointerId = -1;
        _dragging = false;

        _dragItem = null;
        _dragView = default;

        _dragGhost?.RemoveFromHierarchy();
        _dragGhost = null;

        _dropPreview?.RemoveFromHierarchy();
        _dropPreview = null;
    }

    private void UpdateDragVisuals(Vector2 worldPos)
    {
        if (!_ui.IsReady) return;

        if (!TryWorldToCell(worldPos, out int col, out int row))
            return;

        col = Mathf.Clamp(col, 0, Mathf.Max(0, _lastCols - _dragView.w));
        row = Mathf.Clamp(row, 0, Mathf.Max(0, _lastRows - _dragView.h));

        _pendingDrop = new Vector2Int(col, row);

        SetRect(_dropPreview, col, row, _dragView.w, _dragView.h, _lastLayout);
        SetRect(_dragGhost, col, row, _dragView.w, _dragView.h, _lastLayout);

        var inv = _binder.Inventory ? _binder.Inventory : PlayerInventory.Instance;
        var bp = inv?.Backpack;
        bool ok = bp != null && bp.CanPlaceAt(col, row, _dragView.w, _dragView.h);

        _dropPreview.style.backgroundColor = ok
            ? new Color(0f, 1f, 0f, 0.08f)
            : new Color(1f, 0f, 0f, 0.08f);
    }

    private bool TryWorldToCell(Vector2 worldPos, out int col, out int row)
    {
        col = row = 0;
        if (_lastLayout.cellPx <= 0f) return false;

        Vector2 local = _ui.Grid.WorldToLocal(worldPos);
        float step = _lastLayout.cellPx + _lastLayout.gap;

        col = Mathf.FloorToInt((local.x - _lastLayout.originX) / step);
        row = Mathf.FloorToInt((local.y - _lastLayout.originY) / step);

        return true;
    }

    private void EnsureGhost()
    {
        _dragGhost?.RemoveFromHierarchy();

        _dragGhost = new VisualElement();
        _dragGhost.style.position = Position.Absolute;
        _dragGhost.style.opacity = 0.85f;
        _dragGhost.style.backgroundColor = new Color(0f, 0.9f, 1f, 0.12f);
        _dragGhost.pickingMode = PickingMode.Ignore;

        var img = new Image
        {
            scaleMode = ScaleMode.ScaleToFit,
            tintColor = Color.white,
            sprite = _dragItem?.Def != null ? _dragItem.Def.icon : null
        };

        img.style.width = Length.Percent(100);
        img.style.height = Length.Percent(100);
        img.style.paddingLeft = 6;
        img.style.paddingRight = 6;
        img.style.paddingTop = 6;
        img.style.paddingBottom = 6;

        _dragGhost.Add(img);

        _ui.Grid.Add(_dragGhost);
    }

    private void EnsureDropPreview()
    {
        _dropPreview?.RemoveFromHierarchy();

        _dropPreview = new VisualElement();
        _dropPreview.style.position = Position.Absolute;
        _dropPreview.style.borderTopLeftRadius = 6;
        _dropPreview.style.borderTopRightRadius = 6;
        _dropPreview.style.borderBottomLeftRadius = 6;
        _dropPreview.style.borderBottomRightRadius = 6;
        _dropPreview.pickingMode = PickingMode.Ignore;

        _ui.Grid.Add(_dropPreview);
    }

    private static void SetRect(VisualElement ve, int col, int row, int w, int h, GridLayout layout)
    {
        if (ve == null) return;

        float x = layout.originX + col * (layout.cellPx + layout.gap);
        float y = layout.originY + row * (layout.cellPx + layout.gap);

        float ww = w * layout.cellPx + (w - 1) * layout.gap;
        float hh = h * layout.cellPx + (h - 1) * layout.gap;

        ve.style.left = x;
        ve.style.top = y;
        ve.style.width = ww;
        ve.style.height = hh;
    }
}
