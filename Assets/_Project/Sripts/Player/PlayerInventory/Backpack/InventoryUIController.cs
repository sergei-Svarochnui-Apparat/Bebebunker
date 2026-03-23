using UnityEngine;
using UnityEngine.UIElements;

public sealed class InventoryUIController
{
    public static InventoryUIController Instance { get; private set; }

    public VisualElement Root => _root;

    private readonly UIDocument _uiDocument;

    private VisualElement _root;
    private VisualElement _leftLayer;
    private VisualElement _rightLayer;
    private VisualElement _backpackRoot;
    private VisualElement _backpackSlot;
    private VisualElement _backpackSlotIcon;
    private VisualElement _quotaRoot;

    private bool _initialized;

    private bool _draggingBackpack;
    private int _dragPointerId = -1;

    private VisualElement _iconOriginalParent;
    private int _iconOriginalIndex;

    private bool _backpackWasVisible;

    private float _iconW = 44f;
    private float _iconH = 44f;

    public InventoryUIController(UIDocument uiDocument)
    {
        _uiDocument = uiDocument;
        Instance = this;
    }

    public void TryInit()
    {
        if (_initialized) return;
        if (_uiDocument == null) return;

        _root = _uiDocument.rootVisualElement;
        if (_root == null) return;

        _leftLayer = _root.Q<VisualElement>("left-layer");
        _rightLayer = _root.Q<VisualElement>("right-layer");
        _backpackRoot = _root.Q<VisualElement>("backpack-root");
        _backpackSlot = _root.Q<VisualElement>("backpack-slot");
        _backpackSlotIcon = _root.Q<VisualElement>("backpack-slot-icon");
        _quotaRoot = _root.Q<VisualElement>("quota-root");

        RegisterBackpackSlotDrag();
        _initialized = true;
    }

    public void ShowLeft(bool show) => SetVisible(_leftLayer, show);
    public void ShowRight(bool show) => SetVisible(_rightLayer, show);
    public void ShowBackpack(bool show) => SetVisible(_backpackRoot, show);
    public void ShowQuota(bool show) => SetVisible(_quotaRoot, show);

    public void SetBackpackSlot(BackpackDefinition def)
    {
        if (_backpackSlotIcon == null) return;

        if (def != null && def.Icon != null)
        {
            _backpackSlotIcon.style.backgroundImage = new StyleBackground(def.Icon);
            _backpackSlotIcon.style.opacity = 1f;
        }
        else
        {
            _backpackSlotIcon.style.backgroundImage = StyleKeyword.None;
            _backpackSlotIcon.style.opacity = 0.25f;
        }
    }

    private static void SetVisible(VisualElement ve, bool show)
    {
        if (ve == null) return;
        ve.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
    }

    private void RegisterBackpackSlotDrag()
    {
        if (_backpackSlot == null || _backpackSlotIcon == null || _root == null) return;

        _backpackSlot.RegisterCallback<PointerDownEvent>(OnBackpackPointerDown);
        _backpackSlot.RegisterCallback<PointerMoveEvent>(OnBackpackPointerMove);
        _backpackSlot.RegisterCallback<PointerUpEvent>(OnBackpackPointerUp);
        _backpackSlot.RegisterCallback<PointerCaptureOutEvent>(_ => CancelDragIfNeeded());
    }

    private void OnBackpackPointerDown(PointerDownEvent evt)
    {
        if (evt.button != 0) return;
        if (_draggingBackpack) return;

        var inv = PlayerInventory_2.Instance;
        if (inv == null) return;
        if (inv.CurrentBackpackDef == null) return;

        _draggingBackpack = true;
        _dragPointerId = evt.pointerId;

        _backpackWasVisible = _backpackRoot != null && _backpackRoot.resolvedStyle.display != DisplayStyle.None;

        if (_backpackRoot != null)
            _backpackRoot.style.display = DisplayStyle.None;

        _iconOriginalParent = _backpackSlotIcon.parent;
        _iconOriginalIndex = _iconOriginalParent != null ? _iconOriginalParent.IndexOf(_backpackSlotIcon) : -1;

        CacheIconSize();

        _root.Add(_backpackSlotIcon);
        _backpackSlotIcon.style.position = Position.Absolute;

        UpdateIconPosition(evt.position);

        _backpackSlot.CapturePointer(_dragPointerId);
        evt.StopPropagation();
    }

    private void OnBackpackPointerMove(PointerMoveEvent evt)
    {
        if (!_draggingBackpack) return;
        if (evt.pointerId != _dragPointerId) return;

        UpdateIconPosition(evt.position);
        evt.StopPropagation();
    }

    private void OnBackpackPointerUp(PointerUpEvent evt)
    {
        if (!_draggingBackpack) return;
        if (evt.pointerId != _dragPointerId) return;

        bool droppedOnSlot = _backpackSlot.worldBound.Contains(evt.position);

        FinishDrag(restoreBackpackWindow: true);

        if (!droppedOnSlot)
            PlayerInventory_2.Instance?.UnEquipBackpack();

        evt.StopPropagation();
    }

    private void CancelDragIfNeeded()
    {
        if (!_draggingBackpack) return;
        FinishDrag(restoreBackpackWindow: true);
    }

    private void FinishDrag(bool restoreBackpackWindow)
    {
        ReturnIconToSlot();

        if (restoreBackpackWindow && _backpackRoot != null)
            _backpackRoot.style.display = _backpackWasVisible ? DisplayStyle.Flex : DisplayStyle.None;

        if (_dragPointerId != -1)
            _backpackSlot?.ReleasePointer(_dragPointerId);

        _draggingBackpack = false;
        _dragPointerId = -1;
        _iconOriginalParent = null;
        _iconOriginalIndex = -1;
    }

    private void ReturnIconToSlot()
    {
        if (_backpackSlotIcon == null) return;

        _backpackSlotIcon.style.position = Position.Relative;
        _backpackSlotIcon.style.left = StyleKeyword.Auto;
        _backpackSlotIcon.style.top = StyleKeyword.Auto;

        if (_iconOriginalParent == null)
        {
            _backpackSlot?.Add(_backpackSlotIcon);
            return;
        }

        if (_iconOriginalIndex >= 0 && _iconOriginalIndex <= _iconOriginalParent.childCount)
            _iconOriginalParent.Insert(_iconOriginalIndex, _backpackSlotIcon);
        else
            _iconOriginalParent.Add(_backpackSlotIcon);
    }

    private void CacheIconSize()
    {
        if (_backpackSlotIcon == null) return;

        float w = _backpackSlotIcon.layout.width;
        float h = _backpackSlotIcon.layout.height;

        if (w > 0f) _iconW = w;
        if (h > 0f) _iconH = h;
    }

    private void UpdateIconPosition(Vector2 worldPos)
    {
        if (_backpackSlotIcon == null || _root == null) return;

        Vector2 local = _root.WorldToLocal(worldPos);

        _backpackSlotIcon.style.left = local.x - _iconW * 0.5f;
        _backpackSlotIcon.style.top = local.y - _iconH * 0.5f;
    }
}