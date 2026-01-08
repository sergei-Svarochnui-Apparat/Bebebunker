using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public sealed class UIInventoryPresenter : MonoBehaviour
{
    public static UIInventoryPresenter Instance { get; private set; }

    [Header("Singleton")]
    [SerializeField] private bool dontDestroyOnLoad;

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
    private GridLayoutCalculator _layoutCalc;

    // visibility
    private bool _wantBackpack = true;
    private bool _wantLeftWorld = true;
    private bool _wantLeftInQuota;

    // cached layout
    private GridLayout _layout;
    private int _cols, _rows;
    private bool _layoutValid;
    private bool _staticDirty = true;

    // ===== Slots UI =====
    private struct SlotUI
    {
        public string id;
        public VisualElement ve;
        public Image img;
    }
    private readonly List<SlotUI> _slots = new(8);

    // ===== Drag state =====
    private enum DragSourceType { None, Backpack, Slot }

    private bool _dragging;
    private int _pointerId = -1;
    private DragSourceType _sourceType;

    private string _sourceSlotId;
    private Vector2Int _sourceCell;

    private ItemInstance _dragItem;
    private int _dragW, _dragH;

    private VisualElement _dropPreview;

    private VisualElement _cursorIcon;
    private Image _cursorIconImage;
    private float _cursorW, _cursorH;

    private int _hoverSlotIndex = -1;
    private bool _hoverSlotCan;

    private PlayerInventory Inv => inventory ? inventory : PlayerInventory.Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        if (dontDestroyOnLoad) DontDestroyOnLoad(gameObject);

        _doc = GetComponent<UIDocument>();
        _renderer = new BackpackRenderer();
        _layoutCalc = new GridLayoutCalculator(cellSize, gap, padding);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void OnEnable()
    {
        _ui.TryInit(_doc);
        if (!_ui.IsReady) return;

        var inv = Inv;
        if (inv != null) inv.OnChanged += OnInventoryChanged;

        _ui.Grid.RegisterCallback<GeometryChangedEvent>(OnGridGeometryChanged);

        // move/up на Root -> стабильно работает и вне grid
        _ui.Root.RegisterCallback<PointerMoveEvent>(OnPointerMove);
        _ui.Root.RegisterCallback<PointerUpEvent>(OnPointerUp);

        // один callback на items-layer (не вешаем на каждый item)
        _ui.ItemsLayer.RegisterCallback<PointerDownEvent>(OnItemsLayerPointerDown);

        BuildSlotsUI();

        ApplyVisibility();
        RepaintAll();
    }

    private void OnDisable()
    {
        var inv = Inv;
        if (inv != null) inv.OnChanged -= OnInventoryChanged;

        if (_ui.IsReady)
        {
            _ui.Grid.UnregisterCallback<GeometryChangedEvent>(OnGridGeometryChanged);
            _ui.Root.UnregisterCallback<PointerMoveEvent>(OnPointerMove);
            _ui.Root.UnregisterCallback<PointerUpEvent>(OnPointerUp);
            _ui.ItemsLayer.UnregisterCallback<PointerDownEvent>(OnItemsLayerPointerDown);

            for (int i = 0; i < _slots.Count; i++)
                _slots[i].ve.UnregisterCallback<PointerDownEvent>(OnSlotPointerDown);
        }

        EndDrag();
    }

    // ===== Public API =====
    public void ShowBackpack(bool show) { _wantBackpack = show; ApplyVisibility(); if (show) RepaintAll(); }
    public void ShowLeftWorld(bool show) { _wantLeftWorld = show; ApplyVisibility(); }
    public void ShowLeftInQuota(bool show) { _wantLeftInQuota = show; ApplyVisibility(); }

    public void SetModeWorld()
    {
        _wantBackpack = true; _wantLeftWorld = true; _wantLeftInQuota = false;
        ApplyVisibility(); RepaintAll();
    }

    public void SetModeInQuota()
    {
        _wantBackpack = true; _wantLeftWorld = false; _wantLeftInQuota = true;
        ApplyVisibility(); RepaintAll();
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

    // ===== Inventory changed =====
    private void OnInventoryChanged()
    {
        // клетки не меняются от предметов
        RepaintItemsAndSlots();
    }

    private void OnGridGeometryChanged(GeometryChangedEvent _)
    {
        _staticDirty = true;
        RepaintAll();
    }

    // ===== Paint =====
    private void RepaintAll()
    {
        if (!_ui.IsReady) return;

        var inv = Inv;
        if (inv == null) return;

        if (!_wantBackpack)
        {
            RepaintSlotsOnly(inv);
            return;
        }

        var bp = inv.Backpack;
        if (bp == null) return;

        _cols = bp.Width;
        _rows = bp.Height;

        _layoutValid = _layoutCalc.TryCompute(_ui.Grid, _cols, _rows, out _layout);
        if (!_layoutValid) return;

        if (_staticDirty)
        {
            _renderer.DrawCells(_ui.CellsLayer, _cols, _rows, _layout);
            _staticDirty = false;
        }

        _renderer.DrawItems(_ui.ItemsLayer, bp, _layout);
        RepaintSlotsOnly(inv);
    }

    private void RepaintItemsAndSlots()
    {
        var inv = Inv;
        if (inv == null) return;

        if (_wantBackpack) RepaintAll();
        else RepaintSlotsOnly(inv);
    }

    private void RepaintSlotsOnly(PlayerInventory inv)
    {
        for (int i = 0; i < _slots.Count; i++)
        {
            var s = _slots[i];
            var it = inv.GetSlotItem(s.id);
            s.img.sprite = (it != null && it.Def != null) ? it.Def.icon : null;
        }
    }

    // ===== Slots UI =====
    private void BuildSlotsUI()
    {
        _slots.Clear();

        var inv = Inv;
        if (inv == null) return;

        foreach (var kv in inv.Slots)
        {
            string slotId = kv.Key;

            var ve = _ui.Root.Q<VisualElement>(slotId);
            if (ve == null) continue;

            ve.pickingMode = PickingMode.Position; // ВАЖНО: слот должен участвовать в hit-test

            // Image создаём один раз
            var img = ve.Q<Image>("slot-img");
            if (img == null)
            {
                img = new Image
                {
                    name = "slot-img",
                    scaleMode = ScaleMode.ScaleToFit,
                    tintColor = Color.white,
                    pickingMode = PickingMode.Ignore
                };

                img.style.width = Length.Percent(100);
                img.style.height = Length.Percent(100);
                img.style.paddingLeft = 6;
                img.style.paddingRight = 6;
                img.style.paddingTop = 6;
                img.style.paddingBottom = 6;

                ve.Add(img);
            }

            ve.userData = slotId;
            ve.UnregisterCallback<PointerDownEvent>(OnSlotPointerDown);
            ve.RegisterCallback<PointerDownEvent>(OnSlotPointerDown);

            _slots.Add(new SlotUI { id = slotId, ve = ve, img = img });
        }
    }

    // ===== Input: pick from backpack =====
    private void OnItemsLayerPointerDown(PointerDownEvent evt)
    {
        if (evt.button != 0) return;
        if (_dragging) return;

        if (!TryExtractItemId(evt.target as VisualElement, out int itemId))
            return;

        var inv = Inv;
        if (inv == null) return;

        if (!inv.TryPickUp(itemId, out _dragItem, out var view))
            return;

        _sourceType = DragSourceType.Backpack;
        _sourceSlotId = null;
        _sourceCell = new Vector2Int(view.col, view.row);

        _dragW = view.w;
        _dragH = view.h;

        StartDrag(evt.pointerId, evt.position, _dragItem.Def != null ? _dragItem.Def.icon : null);
        evt.StopPropagation();
    }

    private bool TryExtractItemId(VisualElement start, out int id)
    {
        id = 0;
        if (start == null) return false;

        var v = start;
        while (v != null && v != _ui.ItemsLayer)
        {
            if (v.userData is int itemId)
            {
                id = itemId;
                return true;
            }
            v = v.parent;
        }
        return false;
    }

    // ===== Input: pick from slot =====
    private void OnSlotPointerDown(PointerDownEvent evt)
    {
        if (evt.button != 0) return;
        if (_dragging) return;

        if (evt.currentTarget is not VisualElement ve) return;
        if (ve.userData is not string slotId) return;

        var inv = Inv;
        if (inv == null) return;

        if (!inv.TryTakeFromSlot(slotId, out _dragItem))
            return;

        _sourceType = DragSourceType.Slot;
        _sourceSlotId = slotId;

        _dragW = Mathf.Max(1, _dragItem.Def != null ? _dragItem.Def.width : 1);
        _dragH = Mathf.Max(1, _dragItem.Def != null ? _dragItem.Def.height : 1);

        StartDrag(evt.pointerId, evt.position, _dragItem.Def != null ? _dragItem.Def.icon : null);
        evt.StopPropagation();
    }

    // ===== Drag core =====
    private void StartDrag(int pointerId, Vector2 panelPos, Sprite sprite)
    {
        _dragging = true;
        _pointerId = pointerId;

        EnsureDropPreview();
        EnsureCursorIcon();
        SetupCursor(sprite);

        _ui.Root.CapturePointer(_pointerId);

        _hoverSlotIndex = -1;
        _hoverSlotCan = false;

        UpdateDrag(panelPos);
    }

    private void OnPointerMove(PointerMoveEvent evt)
    {
        if (!_dragging || evt.pointerId != _pointerId) return;
        UpdateDrag(evt.position);
    }

    private void OnPointerUp(PointerUpEvent evt)
    {
        if (!_dragging || evt.pointerId != _pointerId) return;

        var inv = Inv;
        if (inv == null || _dragItem == null)
        {
            EndDrag();
            return;
        }

        // 1) drop to slot?  (FIX: стабильный hover)
        if (TryGetHoveredSlotIndex(evt.position, out int slotIndex))
        {
            string slotId = _slots[slotIndex].id;

            if (inv.TryPutToSlot(slotId, _dragItem, out var swappedOut))
            {
                if (swappedOut != null)
                {
                    if (_sourceType == DragSourceType.Backpack)
                    {
                        if (!inv.TryPlace(swappedOut, _sourceCell.x, _sourceCell.y, out _))
                            inv.Backpack.TryAdd(swappedOut, out _, out _);
                    }
                    else
                    {
                        inv.Backpack.TryAdd(swappedOut, out _, out _);
                    }
                }

                EndDrag();
                evt.StopPropagation();
                return;
            }

            ReturnToSource(inv);
            EndDrag();
            evt.StopPropagation();
            return;
        }

        // 2) drop to backpack?
        if (TryDropToBackpack(inv, evt.position))
        {
            EndDrag();
            evt.StopPropagation();
            return;
        }

        // 3) return
        ReturnToSource(inv);
        EndDrag();
        evt.StopPropagation();
    }

    private void UpdateDrag(Vector2 panelPos)
    {
        UpdateCursorIcon(panelPos);

        // preview only when backpack visible and layout valid
        if (_wantBackpack && _layoutValid && TryPanelToCell(panelPos, out int col, out int row))
        {
            col = Mathf.Clamp(col, 0, Mathf.Max(0, _cols - _dragW));
            row = Mathf.Clamp(row, 0, Mathf.Max(0, _rows - _dragH));

            _dropPreview.style.display = DisplayStyle.Flex;
            BackpackRenderer.SetRect(_dropPreview, col, row, _dragW, _dragH, _layout);

            var inv = Inv;
            bool ok = (inv != null && inv.Backpack != null && inv.Backpack.CanPlaceAt(col, row, _dragW, _dragH));

            _dropPreview.style.backgroundColor = ok
                ? new Color(0f, 1f, 0f, 0.08f)
                : new Color(1f, 0f, 0f, 0.08f);
        }
        else
        {
            if (_dropPreview != null) _dropPreview.style.display = DisplayStyle.None;
        }

        UpdateSlotHover(panelPos);
    }

    private bool TryDropToBackpack(PlayerInventory inv, Vector2 panelPos)
    {
        if (!_wantBackpack || !_layoutValid) return false;
        if (!TryPanelToCell(panelPos, out int col, out int row)) return false;

        col = Mathf.Clamp(col, 0, Mathf.Max(0, _cols - _dragW));
        row = Mathf.Clamp(row, 0, Mathf.Max(0, _rows - _dragH));

        return inv.TryPlace(_dragItem, col, row, out _);
    }

    private void ReturnToSource(PlayerInventory inv)
    {
        if (_sourceType == DragSourceType.Backpack)
        {
            inv.TryPlace(_dragItem, _sourceCell.x, _sourceCell.y, out _);
            return;
        }

        if (_sourceType == DragSourceType.Slot && !string.IsNullOrEmpty(_sourceSlotId))
        {
            if (!inv.TryPutToSlot(_sourceSlotId, _dragItem, out _))
                inv.Backpack.TryAdd(_dragItem, out _, out _);
        }
    }

    private void EndDrag()
    {
        if (!_dragging) return;

        if (_ui.IsReady && _pointerId != -1)
            _ui.Root.ReleasePointer(_pointerId);

        _dragging = false;
        _pointerId = -1;

        _sourceType = DragSourceType.None;
        _sourceSlotId = null;

        _dragItem = null;
        _dragW = _dragH = 0;

        if (_dropPreview != null) _dropPreview.style.display = DisplayStyle.None;

        HideCursor();
        ClearSlotClasses();
    }

    // ===== Grid coordinate =====
    private bool TryPanelToCell(Vector2 panelPos, out int col, out int row)
    {
        col = row = 0;
        if (!_layoutValid || _layout.cellPx <= 0f) return false;

        Vector2 local = _ui.Grid.WorldToLocal(panelPos);

        if (local.x < 0f || local.y < 0f ||
            local.x > _ui.Grid.contentRect.width ||
            local.y > _ui.Grid.contentRect.height)
            return false;

        float step = _layout.cellPx + _layout.gap;
        col = Mathf.FloorToInt((local.x - _layout.originX) / step);
        row = Mathf.FloorToInt((local.y - _layout.originY) / step);
        return true;
    }

    // ===== Preview =====
    private void EnsureDropPreview()
    {
        if (_dropPreview != null) return;

        _dropPreview = new VisualElement();
        _dropPreview.style.position = Position.Absolute;
        _dropPreview.style.borderTopLeftRadius = 6;
        _dropPreview.style.borderTopRightRadius = 6;
        _dropPreview.style.borderBottomLeftRadius = 6;
        _dropPreview.style.borderBottomRightRadius = 6;
        _dropPreview.pickingMode = PickingMode.Ignore;
        _dropPreview.style.display = DisplayStyle.None;

        _ui.Grid.Add(_dropPreview);
        _dropPreview.BringToFront();
    }

    // ===== Slot hover/highlight (FIXED) =====
    private bool TryGetHoveredSlotIndex(Vector2 evtPos, out int idx)
    {
        // 1) пробуем как есть (evt.position обычно panel-space)
        if (TryGetHoveredSlotIndexPanel(evtPos, out idx))
            return true;

        // 2) fallback: реальная позиция мыши -> panel-space
        var panel = _ui.Root?.panel;
        if (panel != null)
        {
            Vector2 panelPos = RuntimePanelUtils.ScreenToPanel(panel, Input.mousePosition);
            if (TryGetHoveredSlotIndexPanel(panelPos, out idx))
                return true;
        }

        idx = -1;
        return false;
    }

    private bool TryGetHoveredSlotIndexPanel(Vector2 panelPos, out int idx)
    {
        for (int i = 0; i < _slots.Count; i++)
        {
            var ve = _slots[i].ve;
            if (ve == null) continue;
            if (ve.resolvedStyle.display == DisplayStyle.None) continue;

            // самый стабильный хит-тест при CapturePointer
            if (ve.worldBound.Contains(panelPos))
            {
                idx = i;
                return true;
            }
        }

        idx = -1;
        return false;
    }

    private void UpdateSlotHover(Vector2 evtPos)
    {
        if (!TryGetHoveredSlotIndex(evtPos, out int idx))
        {
            if (_hoverSlotIndex != -1) ClearSlotClasses();
            _hoverSlotIndex = -1;
            _hoverSlotCan = false;
            return;
        }

        var inv = Inv;
        string slotId = _slots[idx].id;
        bool can = (inv != null && inv.CanPutToSlot(slotId, _dragItem));

        if (_hoverSlotIndex == idx && _hoverSlotCan == can) return;

        ClearSlotClasses();

        _hoverSlotIndex = idx;
        _hoverSlotCan = can;

        var ve = _slots[idx].ve;
        ve.EnableInClassList(AcceptClass, can);
        ve.EnableInClassList(RejectClass, !can);
    }

    private void ClearSlotClasses()
    {
        for (int i = 0; i < _slots.Count; i++)
        {
            _slots[i].ve.EnableInClassList(AcceptClass, false);
            _slots[i].ve.EnableInClassList(RejectClass, false);
        }
    }

    // ===== Cursor icon (реюз + fallback если layout невалиден) =====
    private void EnsureCursorIcon()
    {
        if (_cursorIcon != null) return;

        _cursorIcon = new VisualElement();
        _cursorIcon.style.position = Position.Absolute;
        _cursorIcon.style.opacity = cursorIconOpacity;
        _cursorIcon.pickingMode = PickingMode.Ignore;
        _cursorIcon.style.display = DisplayStyle.None;

        _cursorIconImage = new Image
        {
            scaleMode = ScaleMode.ScaleToFit,
            tintColor = Color.white,
            pickingMode = PickingMode.Ignore
        };

        _cursorIconImage.style.width = Length.Percent(100);
        _cursorIconImage.style.height = Length.Percent(100);
        _cursorIconImage.style.paddingLeft = 6;
        _cursorIconImage.style.paddingRight = 6;
        _cursorIconImage.style.paddingTop = 6;
        _cursorIconImage.style.paddingBottom = 6;

        _cursorIcon.Add(_cursorIconImage);
        _ui.Root.Add(_cursorIcon);
        _cursorIcon.BringToFront();
    }

    private void SetupCursor(Sprite sprite)
    {
        // если layout ещё не готов — используем целевые значения cellSize/gap
        float cellPx = (_layoutValid && _layout.cellPx > 0f) ? _layout.cellPx : Mathf.Max(1f, cellSize);
        float g = (_layoutValid ? _layout.gap : gap);

        _cursorW = _dragW * cellPx + (_dragW - 1) * g;
        _cursorH = _dragH * cellPx + (_dragH - 1) * g;

        _cursorIcon.style.width = _cursorW;
        _cursorIcon.style.height = _cursorH;
        _cursorIconImage.sprite = sprite;

        _cursorIcon.style.display = DisplayStyle.Flex;
    }

    private void UpdateCursorIcon(Vector2 panelPos)
    {
        if (_cursorIcon == null) return;

        float halfW = _cursorW * 0.5f;
        float halfH = _cursorH * 0.5f;

        _cursorIcon.style.left = panelPos.x - halfW + cursorIconOffset.x;
        _cursorIcon.style.top = panelPos.y - halfH + cursorIconOffset.y;

        _cursorIcon.BringToFront();
    }

    private void HideCursor()
    {
        if (_cursorIcon == null) return;
        _cursorIcon.style.display = DisplayStyle.None;
        _cursorIconImage.sprite = null;
        _cursorW = _cursorH = 0f;
    }
}
