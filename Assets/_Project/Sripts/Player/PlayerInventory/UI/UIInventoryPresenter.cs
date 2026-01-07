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

    [Header("Cursor icon")]
    [SerializeField] private Vector2 cursorIconOffset = Vector2.zero;
    [SerializeField, Range(0.05f, 1f)] private float cursorIconOpacity = 0.65f;

    private const string HiddenClass = "hidden";
    private const string AcceptClass = "accept";
    private const string RejectClass = "reject";

    private UIDocument _doc;

    private readonly UIRefs _ui = new();
    private BackpackRenderer _renderer;
    private GridLayoutCalculator _layout;

    // visibility
    private bool _wantBackpack = true;
    private bool _wantLeftWorld = true;
    private bool _wantLeftInQuota = false;

    // drag state
    private enum DragSource { None, Backpack, WeaponSlot }

    private bool _dragging;
    private int _dragPointerId = -1;
    private DragSource _dragSource = DragSource.None;

    private ItemInstance _dragItem;
    private Backpack.ItemView _dragView;
    private Vector2Int _dragFrom; // valid only if dragged from backpack
    private Vector2Int _pendingDrop;

    // preview + cursor icon
    private VisualElement _dropPreview;
    private VisualElement _cursorIcon;
    private Image _cursorIconImage;

    private float _cursorIconW;
    private float _cursorIconH;

    // cached grid layout
    private GridLayout _lastLayout;
    private int _lastCols, _lastRows;

    // weapon slot image
    private Image _weaponSlotImage;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        if (dontDestroyOnLoad) DontDestroyOnLoad(gameObject);

        _doc = GetComponent<UIDocument>();
        _renderer = new BackpackRenderer();
        _layout = new GridLayoutCalculator(cellSize, gap, padding);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void OnEnable()
    {
        _ui.TryInit(_doc);

        if (!inventory) inventory = PlayerInventory.Instance;
        if (inventory != null) inventory.OnChanged += OnInventoryChanged;

        if (_ui.IsReady)
        {
            _ui.Grid.RegisterCallback<GeometryChangedEvent>(_ => Redraw());
            _ui.Grid.RegisterCallback<PointerMoveEvent>(OnPointerMove);
            _ui.Grid.RegisterCallback<PointerUpEvent>(OnPointerUp);
        }

        EnsureWeaponSlotImage();
        HookWeaponSlotPointerDown();

        ApplyVisibility();
        Redraw();
    }

    private void OnDisable()
    {
        if (inventory != null) inventory.OnChanged -= OnInventoryChanged;

        if (_ui.IsReady)
        {
            _ui.Grid.UnregisterCallback<PointerMoveEvent>(OnPointerMove);
            _ui.Grid.UnregisterCallback<PointerUpEvent>(OnPointerUp);
        }

        UnhookWeaponSlotPointerDown();
        EndDrag();
    }

    // ===== Public API =====
    public void ShowBackpack(bool show) { _wantBackpack = show; ApplyVisibility(); if (show) Redraw(); }
    public void ShowLeftWorld(bool show) { _wantLeftWorld = show; ApplyVisibility(); }
    public void ShowLeftInQuota(bool show) { _wantLeftInQuota = show; ApplyVisibility(); }

    public void SetModeWorld()
    {
        _wantBackpack = true; _wantLeftWorld = true; _wantLeftInQuota = false;
        ApplyVisibility(); Redraw();
    }

    public void SetModeInQuota()
    {
        _wantBackpack = true; _wantLeftWorld = false; _wantLeftInQuota = true;
        ApplyVisibility(); Redraw();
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
        UpdateWeaponSlotIcon();
    }

    private void Redraw()
    {
        if (!_ui.IsReady || !_wantBackpack) return;

        if (!inventory) inventory = PlayerInventory.Instance;
        if (inventory == null) return;

        var bp = inventory.Backpack;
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
        UpdateWeaponSlotIcon();
    }

    private void HookItemPointerDown()
    {
        foreach (var child in _ui.ItemsLayer.Children())
        {
            child.UnregisterCallback<PointerDownEvent>(OnItemPointerDown);
            child.RegisterCallback<PointerDownEvent>(OnItemPointerDown);
        }
    }

    // ===== Weapon slot UI =====
    private void EnsureWeaponSlotImage()
    {
        if (_ui.WeaponSlot == null) return;
        if (_weaponSlotImage != null) return;

        _weaponSlotImage = new Image
        {
            scaleMode = ScaleMode.ScaleToFit,
            tintColor = Color.white
        };

        _weaponSlotImage.style.width = Length.Percent(100);
        _weaponSlotImage.style.height = Length.Percent(100);
        _weaponSlotImage.style.paddingLeft = 6;
        _weaponSlotImage.style.paddingRight = 6;
        _weaponSlotImage.style.paddingTop = 6;
        _weaponSlotImage.style.paddingBottom = 6;

        _ui.WeaponSlot.Add(_weaponSlotImage);
    }

    private void UpdateWeaponSlotIcon()
    {
        if (_weaponSlotImage == null || inventory == null || inventory.WeaponSlot == null) return;

        var it = inventory.WeaponSlot.Item;
        _weaponSlotImage.sprite = it != null && it.Def != null ? it.Def.icon : null;
    }

    private void HookWeaponSlotPointerDown()
    {
        if (_ui.WeaponSlot == null) return;
        _ui.WeaponSlot.UnregisterCallback<PointerDownEvent>(OnWeaponSlotPointerDown);
        _ui.WeaponSlot.RegisterCallback<PointerDownEvent>(OnWeaponSlotPointerDown);
    }

    private void UnhookWeaponSlotPointerDown()
    {
        if (_ui.WeaponSlot == null) return;
        _ui.WeaponSlot.UnregisterCallback<PointerDownEvent>(OnWeaponSlotPointerDown);
    }

    // ===== Drag from backpack =====
    private void OnItemPointerDown(PointerDownEvent evt)
    {
        if (evt.button != 0) return;
        if (_dragging) return;

        if (evt.currentTarget is not VisualElement ve) return;
        if (ve.userData is not int itemId) return;

        if (!inventory) inventory = PlayerInventory.Instance;
        if (inventory == null) return;

        if (!inventory.TryPickUp(itemId, out _dragItem, out _dragView))
            return;

        _dragSource = DragSource.Backpack;
        _dragFrom = new Vector2Int(_dragView.col, _dragView.row);
        _pendingDrop = _dragFrom;

        StartDragCommon(evt.pointerId, evt.position, _dragView.w, _dragView.h, _dragItem.Def != null ? _dragItem.Def.icon : null);
        evt.StopPropagation();
    }

    // ===== Drag from weapon slot =====
    private void OnWeaponSlotPointerDown(PointerDownEvent evt)
    {
        if (evt.button != 0) return;
        if (_dragging) return;

        if (!inventory) inventory = PlayerInventory.Instance;
        if (inventory == null) return;
        if (!inventory.TryTakeFromWeaponSlot(out _dragItem)) return;

        // размеры в клетках берём из дефинишна
        int w = Mathf.Max(1, _dragItem.Def != null ? _dragItem.Def.width : 1);
        int h = Mathf.Max(1, _dragItem.Def != null ? _dragItem.Def.height : 1);

        _dragView = new Backpack.ItemView(_dragItem.Id, _dragItem.Def, 0, 0, w, h);

        _dragSource = DragSource.WeaponSlot;
        _pendingDrop = Vector2Int.zero;

        StartDragCommon(evt.pointerId, evt.position, w, h, _dragItem.Def != null ? _dragItem.Def.icon : null);
        evt.StopPropagation();
    }

    private void StartDragCommon(int pointerId, Vector2 panelPos, int wCells, int hCells, Sprite sprite)
    {
        _dragging = true;
        _dragPointerId = pointerId;

        EnsureDropPreview();
        EnsureCursorIcon(sprite, wCells, hCells);

        // захватываем на GRID, чтобы move/up стабильно приходили
        _ui.Grid.CapturePointer(_dragPointerId);

        UpdateDragVisuals(panelPos);
    }

    private void OnPointerMove(PointerMoveEvent evt)
    {
        if (!_dragging || evt.pointerId != _dragPointerId) return;
        UpdateDragVisuals(evt.position);
    }

    private void OnPointerUp(PointerUpEvent evt)
    {
        if (!_dragging || evt.pointerId != _dragPointerId) return;

        if (inventory == null || _dragItem == null)
        {
            EndDrag();
            return;
        }

        // 1) если отпустили над weapon-slot -> пытаемся положить туда
        if (_ui.WeaponSlot != null && _ui.WeaponSlot.worldBound.Contains(evt.position))
        {
            bool ok = inventory.TryPutToWeaponSlot(_dragItem, out var swappedOut);

            if (ok)
            {
                // если был свап — старое пытаемся вернуть в рюкзак
                if (swappedOut != null)
                {
                    if (!inventory.TryPlace(swappedOut, _pendingDrop.x, _pendingDrop.y, out _))
                        inventory.Backpack.TryAdd(swappedOut, out _, out _);
                }

                EndDrag();
                evt.StopPropagation();
                return;
            }

            // не приняли слот -> вернуть источнику
            ReturnDraggedItemToSource();
            EndDrag();
            evt.StopPropagation();
            return;
        }

        // 2) иначе — кладём в рюкзак (если можно), иначе возвращаем источнику
        if (TryDropToBackpackOrFail())
        {
            EndDrag();
            evt.StopPropagation();
            return;
        }

        ReturnDraggedItemToSource();
        EndDrag();
        evt.StopPropagation();
    }

    private bool TryDropToBackpackOrFail()
    {
        if (!TryWorldToCell(_lastPointerPos, out int col, out int row))
            return false;

        col = Mathf.Clamp(col, 0, Mathf.Max(0, _lastCols - _dragView.w));
        row = Mathf.Clamp(row, 0, Mathf.Max(0, _lastRows - _dragView.h));

        _pendingDrop = new Vector2Int(col, row);

        // пробуем поставить
        if (inventory.TryPlace(_dragItem, col, row, out _))
            return true;

        return false;
    }

    private void ReturnDraggedItemToSource()
    {
        if (inventory == null || _dragItem == null) return;

        if (_dragSource == DragSource.Backpack)
        {
            // вернуть в исходную клетку
            inventory.TryPlace(_dragItem, _dragFrom.x, _dragFrom.y, out _);
        }
        else if (_dragSource == DragSource.WeaponSlot)
        {
            // вернуть в слот (если вдруг не влезло — fallback в рюкзак)
            if (!inventory.TryPutToWeaponSlot(_dragItem, out _))
                inventory.Backpack.TryAdd(_dragItem, out _, out _);
        }
    }

    private void EndDrag()
    {
        if (!_dragging) return;

        if (_ui.IsReady && _dragPointerId != -1)
            _ui.Grid.ReleasePointer(_dragPointerId);

        _dragPointerId = -1;
        _dragging = false;

        _dragSource = DragSource.None;

        _dragItem = null;
        _dragView = default;

        _dropPreview?.RemoveFromHierarchy();
        _dropPreview = null;

        RemoveCursorIcon();
        ClearSlotClasses();
    }

    private Vector2 _lastPointerPos;

    private void UpdateDragVisuals(Vector2 panelPos)
    {
        _lastPointerPos = panelPos;

        UpdateCursorIcon(panelPos);

        if (TryWorldToCell(panelPos, out int col, out int row))
        {
            col = Mathf.Clamp(col, 0, Mathf.Max(0, _lastCols - _dragView.w));
            row = Mathf.Clamp(row, 0, Mathf.Max(0, _lastRows - _dragView.h));

            _pendingDrop = new Vector2Int(col, row);

            BackpackRenderer.SetRect(_dropPreview, col, row, _dragView.w, _dragView.h, _lastLayout);

            bool ok = inventory != null && inventory.Backpack != null &&
                      inventory.Backpack.CanPlaceAt(col, row, _dragView.w, _dragView.h);

            _dropPreview.style.backgroundColor = ok
                ? new Color(0f, 1f, 0f, 0.08f)
                : new Color(1f, 0f, 0f, 0.08f);
        }

        UpdateWeaponSlotHighlight(panelPos);
    }

    private bool TryWorldToCell(Vector2 panelPos, out int col, out int row)
    {
        col = row = 0;
        if (_lastLayout.cellPx <= 0f) return false;

        Vector2 local = _ui.Grid.WorldToLocal(panelPos);
        float step = _lastLayout.cellPx + _lastLayout.gap;

        col = Mathf.FloorToInt((local.x - _lastLayout.originX) / step);
        row = Mathf.FloorToInt((local.y - _lastLayout.originY) / step);

        return true;
    }

    // ===== preview =====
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
        _dropPreview.BringToFront();
    }

    // ===== weapon slot highlight =====
    private void UpdateWeaponSlotHighlight(Vector2 panelPos)
    {
        if (_ui.WeaponSlot == null) return;

        bool hovering = _ui.WeaponSlot.worldBound.Contains(panelPos);
        bool can = hovering && inventory != null && inventory.CanPutToWeaponSlot(_dragItem);

        _ui.WeaponSlot.EnableInClassList(AcceptClass, hovering && can);
        _ui.WeaponSlot.EnableInClassList(RejectClass, hovering && !can);
    }

    private void ClearSlotClasses()
    {
        if (_ui.WeaponSlot == null) return;
        _ui.WeaponSlot.EnableInClassList(AcceptClass, false);
        _ui.WeaponSlot.EnableInClassList(RejectClass, false);
    }

    // ===== cursor icon =====
    private void EnsureCursorIcon(Sprite sprite, int wCells, int hCells)
    {
        if (_cursorIcon != null) return;

        var root = _doc.rootVisualElement;
        if (root == null) return;

        float cell = Mathf.Max(1f, _lastLayout.cellPx);
        float g = _lastLayout.gap;

        _cursorIconW = wCells * cell + (wCells - 1) * g;
        _cursorIconH = hCells * cell + (hCells - 1) * g;

        _cursorIcon = new VisualElement();
        _cursorIcon.style.position = Position.Absolute;
        _cursorIcon.style.width = _cursorIconW;
        _cursorIcon.style.height = _cursorIconH;
        _cursorIcon.style.opacity = cursorIconOpacity;
        _cursorIcon.pickingMode = PickingMode.Ignore;

        _cursorIconImage = new Image
        {
            scaleMode = ScaleMode.ScaleToFit,
            tintColor = Color.white,
            sprite = sprite
        };

        _cursorIconImage.style.width = Length.Percent(100);
        _cursorIconImage.style.height = Length.Percent(100);
        _cursorIconImage.style.paddingLeft = 6;
        _cursorIconImage.style.paddingRight = 6;
        _cursorIconImage.style.paddingTop = 6;
        _cursorIconImage.style.paddingBottom = 6;

        _cursorIcon.Add(_cursorIconImage);
        root.Add(_cursorIcon);
        _cursorIcon.BringToFront();
    }

    private void UpdateCursorIcon(Vector2 panelPos)
    {
        if (_cursorIcon == null) return;

        float halfW = _cursorIconW * 0.5f;
        float halfH = _cursorIconH * 0.5f;

        _cursorIcon.style.left = panelPos.x - halfW + cursorIconOffset.x;
        _cursorIcon.style.top  = panelPos.y - halfH + cursorIconOffset.y;

        _cursorIcon.BringToFront();
    }

    private void RemoveCursorIcon()
    {
        _cursorIcon?.RemoveFromHierarchy();
        _cursorIcon = null;
        _cursorIconImage = null;
        _cursorIconW = _cursorIconH = 0f;
    }
}
