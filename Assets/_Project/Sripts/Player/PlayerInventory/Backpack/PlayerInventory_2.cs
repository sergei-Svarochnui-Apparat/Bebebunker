using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerInventory_2 : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;
    [SerializeField] private BackpackDefinition currentBackpackDef;

    private PlayerBackpack _runtimeBackpack;
    private PlayerBackpack _pocket1;
    private PlayerBackpack _pocket2;

    private PlayerBackpack _quotaBackpack;
    private QuotaChest _openedQuotaChest;

    public static PlayerInventory_2 Instance { get; private set; }

    public InventoryUIController UIController => _inventoryUIController;
    public BackpackDefinition CurrentBackpackDef => currentBackpackDef;

    private DrawBackpack _drawBackpack;
    private DrawBackpack _drawPocket1;
    private DrawBackpack _drawPocket2;
    private DrawBackpack _drawQuota;

    private InventoryUIController _inventoryUIController;

    public struct BackpackSavedItem
    {
        public Valuables def;
        public int x;
        public int y;
    }

    private readonly List<BackpackSavedItem> _equippedBackpackItems = new();

    // ===== Drag =====
    private bool _draggingItem;
    private int _dragPointerId = -1;
    private BackpackSavedItem _draggedItem;
    private DrawBackpack _dragSourceView;

    private VisualElement _dragGhost;
    private Image _dragGhostImage;
    private float _dragGhostW;
    private float _dragGhostH;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        _drawBackpack = new DrawBackpack();
        _drawPocket1 = new DrawBackpack();
        _drawPocket2 = new DrawBackpack();
        _drawQuota = new DrawBackpack();

        _inventoryUIController = new InventoryUIController(uiDocument);
        _inventoryUIController.TryInit();

        _drawBackpack.Init(uiDocument, "backpack-root", "cells", "items-layer");
        _drawPocket1.Init(uiDocument, "pocket1-root", "pocket1-cells", "pocket1-items-layer");
        _drawPocket2.Init(uiDocument, "pocket2-root", "pocket2-cells", "pocket2-items-layer");
        _drawQuota.Init(uiDocument, "quota-root", "quota-cells", "quota-items-layer");

        _pocket1 = new PlayerBackpack(1, 2);
        _pocket2 = new PlayerBackpack(1, 2);

        _pocket1.Resize(1, 2);
        _pocket2.Resize(1, 2);

        _drawPocket1.RebuildCells(1, 2);
        _drawPocket2.RebuildCells(1, 2);

        _drawPocket1.Bind(_pocket1);
        _drawPocket2.Bind(_pocket2);

        _inventoryUIController.ShowQuota(false);

        RegisterDragCallbacks();
    }

    private void Start()
    {
        _inventoryUIController.SetBackpackSlot(currentBackpackDef);

        if (currentBackpackDef == null)
        {
            _inventoryUIController.ShowBackpack(false);
            _runtimeBackpack = null;
            return;
        }

        _inventoryUIController.ShowBackpack(true);
        SwapBackpack();
    }

    private void OnDestroy()
    {
        CancelAnyDrag();
    }

    // =========================================================
    // Drag registration
    // =========================================================
    private void RegisterDragCallbacks()
    {
        if (_inventoryUIController.Root == null) return;

        if (_drawBackpack.ItemsLayer != null)
            _drawBackpack.ItemsLayer.RegisterCallback<PointerDownEvent>(OnBackpackItemPointerDown);

        if (_drawPocket1.ItemsLayer != null)
            _drawPocket1.ItemsLayer.RegisterCallback<PointerDownEvent>(OnPocket1ItemPointerDown);

        if (_drawPocket2.ItemsLayer != null)
            _drawPocket2.ItemsLayer.RegisterCallback<PointerDownEvent>(OnPocket2ItemPointerDown);

        if (_drawQuota.ItemsLayer != null)
            _drawQuota.ItemsLayer.RegisterCallback<PointerDownEvent>(OnQuotaItemPointerDown);

        _inventoryUIController.Root.RegisterCallback<PointerMoveEvent>(OnGlobalPointerMove);
        _inventoryUIController.Root.RegisterCallback<PointerUpEvent>(OnGlobalPointerUp);
    }

    private void OnBackpackItemPointerDown(PointerDownEvent evt)
    {
        StartDragFromView(_drawBackpack, evt);
    }

    private void OnPocket1ItemPointerDown(PointerDownEvent evt)
    {
        StartDragFromView(_drawPocket1, evt);
    }

    private void OnPocket2ItemPointerDown(PointerDownEvent evt)
    {
        StartDragFromView(_drawPocket2, evt);
    }

    private void OnQuotaItemPointerDown(PointerDownEvent evt)
    {
        StartDragFromView(_drawQuota, evt);
    }

    private void StartDragFromView(DrawBackpack sourceView, PointerDownEvent evt)
    {
        if (evt.button != 0) return;
        if (_draggingItem) return;
        if (sourceView == null) return;

        if (!sourceView.TryTakeItemFromTarget(evt.target as VisualElement, out _draggedItem))
            return;

        _draggingItem = true;
        _dragPointerId = evt.pointerId;
        _dragSourceView = sourceView;

        EnsureDragGhost();
        SetupDragGhost(_draggedItem.def);
        UpdateDragGhostPosition(evt.position);
        UpdateDropPreview(evt.position);

        _inventoryUIController.Root.CapturePointer(_dragPointerId);
        evt.StopPropagation();
    }

    private void OnGlobalPointerMove(PointerMoveEvent evt)
    {
        if (!_draggingItem) return;
        if (evt.pointerId != _dragPointerId) return;

        UpdateDragGhostPosition(evt.position);
        UpdateDropPreview(evt.position);
        evt.StopPropagation();
    }

    private void OnGlobalPointerUp(PointerUpEvent evt)
    {
        if (!_draggingItem) return;
        if (evt.pointerId != _dragPointerId) return;

        bool placed =
            TryDropToView(_drawBackpack, evt.position) ||
            TryDropToView(_drawPocket1, evt.position) ||
            TryDropToView(_drawPocket2, evt.position) ||
            TryDropToView(_drawQuota, evt.position);

        if (!placed)
            ReturnDraggedItemToSource();

        EndItemDrag();
        evt.StopPropagation();
    }

    public void CancelAnyDrag()
    {
        if (!_draggingItem) return;

        ReturnDraggedItemToSource();
        EndItemDrag();
    }

    private bool TryDropToView(DrawBackpack view, Vector2 panelPos)
    {
        if (view == null) return false;
        if (_draggedItem.def == null) return false;

        if (!view.TryGetCellFromPanelPos(panelPos, _draggedItem.def.Width, _draggedItem.def.Height, out int x, out int y))
            return false;

        return view.TryPlaceItemAt(_draggedItem.def, x, y, out _);
    }

    private void ReturnDraggedItemToSource()
    {
        if (_dragSourceView == null || _draggedItem.def == null) return;

        if (_dragSourceView.TryPlaceItemAt(_draggedItem.def, _draggedItem.x, _draggedItem.y, out _))
            return;

        _dragSourceView.TryPlaceItemAnywhere(_draggedItem.def, out _);
    }

    private void EndItemDrag()
    {
        _drawBackpack.HidePreview();
        _drawPocket1.HidePreview();
        _drawPocket2.HidePreview();
        _drawQuota.HidePreview();

        if (_dragPointerId != -1 && _inventoryUIController.Root != null)
            _inventoryUIController.Root.ReleasePointer(_dragPointerId);

        _draggingItem = false;
        _dragPointerId = -1;
        _dragSourceView = null;
        _draggedItem = default;

        if (_dragGhost != null)
            _dragGhost.style.display = DisplayStyle.None;

        if (_dragGhostImage != null)
            _dragGhostImage.sprite = null;
    }

    private void EnsureDragGhost()
    {
        if (_dragGhost != null || _inventoryUIController.Root == null) return;

        _dragGhost = new VisualElement();
        _dragGhost.style.position = Position.Absolute;
        _dragGhost.style.opacity = 0.85f;
        _dragGhost.style.display = DisplayStyle.None;
        _dragGhost.style.backgroundColor = new Color(0f, 0.9f, 1f, 0.18f);
        _dragGhost.style.borderTopLeftRadius = 6;
        _dragGhost.style.borderTopRightRadius = 6;
        _dragGhost.style.borderBottomLeftRadius = 6;
        _dragGhost.style.borderBottomRightRadius = 6;
        _dragGhost.pickingMode = PickingMode.Ignore;

        _dragGhostImage = new Image
        {
            scaleMode = ScaleMode.ScaleToFit,
            pickingMode = PickingMode.Ignore,
            tintColor = Color.white
        };

        _dragGhostImage.style.width = Length.Percent(100);
        _dragGhostImage.style.height = Length.Percent(100);
        _dragGhostImage.style.paddingLeft = 6;
        _dragGhostImage.style.paddingRight = 6;
        _dragGhostImage.style.paddingTop = 6;
        _dragGhostImage.style.paddingBottom = 6;

        _dragGhost.Add(_dragGhostImage);
        _inventoryUIController.Root.Add(_dragGhost);
    }

    private void SetupDragGhost(Valuables def)
    {
        if (_dragGhost == null || _dragGhostImage == null || def == null) return;

        _dragGhostW = def.Width * 48f + Mathf.Max(0, def.Width - 1) * 4f;
        _dragGhostH = def.Height * 48f + Mathf.Max(0, def.Height - 1) * 4f;

        _dragGhost.style.width = _dragGhostW;
        _dragGhost.style.height = _dragGhostH;
        _dragGhostImage.sprite = def.Icon;
        _dragGhost.style.display = DisplayStyle.Flex;
        _dragGhost.BringToFront();
    }

    private void UpdateDragGhostPosition(Vector2 panelPos)
    {
        if (_dragGhost == null || _inventoryUIController.Root == null) return;

        Vector2 local = _inventoryUIController.Root.WorldToLocal(panelPos);

        _dragGhost.style.left = local.x - _dragGhostW * 0.5f;
        _dragGhost.style.top = local.y - _dragGhostH * 0.5f;
        _dragGhost.BringToFront();
    }

    private void UpdateDropPreview(Vector2 panelPos)
    {
        UpdatePreviewForView(_drawBackpack, panelPos);
        UpdatePreviewForView(_drawPocket1, panelPos);
        UpdatePreviewForView(_drawPocket2, panelPos);
        UpdatePreviewForView(_drawQuota, panelPos);
    }

    private void UpdatePreviewForView(DrawBackpack view, Vector2 panelPos)
    {
        if (view == null || _draggedItem.def == null)
            return;

        if (view.TryGetCellFromPanelPos(panelPos, _draggedItem.def.Width, _draggedItem.def.Height, out int x, out int y))
        {
            bool canPlace = view.CanPlaceAt(x, y, _draggedItem.def.Width, _draggedItem.def.Height);
            view.ShowPreview(x, y, _draggedItem.def.Width, _draggedItem.def.Height, canPlace);
        }
        else
        {
            view.HidePreview();
        }
    }

    // =========================================================
    // Inventory logic
    // =========================================================
    private void SwapBackpack()
    {
        if (currentBackpackDef == null)
        {
            _runtimeBackpack = null;
            _drawBackpack.Bind(null);

            _inventoryUIController.ShowBackpack(false);
            _inventoryUIController.SetBackpackSlot(null);
            return;
        }

        _runtimeBackpack = new PlayerBackpack(maxWidth: 16, maxHeight: 16);
        _runtimeBackpack.Resize(currentBackpackDef.Width, currentBackpackDef.Height);

        _drawBackpack.RebuildCells(_runtimeBackpack.Width, _runtimeBackpack.Height);
        _drawBackpack.Bind(_runtimeBackpack);
    }

    public void EquipBackpack(BackpackDefinition def)
    {
        if (def == null) return;

        currentBackpackDef = def;

        _inventoryUIController.SetBackpackSlot(def);
        _inventoryUIController.ShowBackpack(true);

        SwapBackpack();

        Debug.Log($"Equipped backpack: {def.name} ({def.Width}x{def.Height})");
    }

    public void UnEquipBackpack()
    {
        if (currentBackpackDef == null) return;

        List<BackpackSavedItem> saved = _drawBackpack.ExportSaved();

        var backpack = Instantiate(currentBackpackDef.BackpackPrefab, transform.position + Vector3.up, Quaternion.identity);

        if (backpack.TryGetComponent(out BackpackObj backpackObj))
            backpackObj.UpdateList(saved);

        currentBackpackDef = null;
        SwapBackpack();

        _equippedBackpackItems.Clear();

        Debug.Log("Backpack unequipped");
    }

    private void AddToGrid(Valuables valuables)
    {
        if (valuables == null) return;

        if (_drawBackpack.TryPlaceItemAnywhere(valuables, out BackpackSavedItem placedInBackpack))
        {
            _equippedBackpackItems.Add(placedInBackpack);
            return;
        }

        if (_drawPocket1.TryPlaceItemAnywhere(valuables, out _)) return;
        if (_drawPocket2.TryPlaceItemAnywhere(valuables, out _)) return;

        Debug.Log(_runtimeBackpack != null
            ? $"No space anywhere for {valuables.name} ({valuables.Width}x{valuables.Height})"
            : $"No pockets space for {valuables.name} ({valuables.Width}x{valuables.Height})");
    }

    public void TakeItem(ItemDef item)
    {
        if (item == null) return;

        if (item is Valuables valuables)
        {
            AddToGrid(valuables);
            return;
        }

        Debug.LogWarning($"Unknown ItemDef type: {item.GetType().Name}");
    }

    public void PickupWorldBackpack(BackpackDefinition def, List<BackpackSavedItem> saved)
    {
        if (def == null) return;

        if (currentBackpackDef != null)
            UnEquipBackpack();

        EquipBackpack(def);

        if (_runtimeBackpack == null) return;

        _equippedBackpackItems.Clear();
        _runtimeBackpack.ClearAllRows();
        _drawBackpack.ClearView();

        if (saved == null || saved.Count == 0)
            return;

        for (int i = 0; i < saved.Count; i++)
        {
            var s = saved[i];
            if (s.def == null) continue;

            if (_drawBackpack.TryPlaceItemAt(s.def, s.x, s.y, out BackpackSavedItem placed))
                _equippedBackpackItems.Add(placed);
            else if (_drawBackpack.TryPlaceItemAnywhere(s.def, out BackpackSavedItem fallbackPlaced))
                _equippedBackpackItems.Add(fallbackPlaced);
        }
    }

    public void OpenQuotaChest(QuotaChest chest)
    {
        if (chest == null) return;

        if (_openedQuotaChest != null && _openedQuotaChest != chest)
            CloseQuotaChest();

        _openedQuotaChest = chest;

        _quotaBackpack = new PlayerBackpack(16, 16);
        _quotaBackpack.Resize(chest.Width, chest.Height);

        _drawQuota.RebuildCells(_quotaBackpack.Width, _quotaBackpack.Height);
        _drawQuota.Bind(_quotaBackpack);

        _quotaBackpack.ClearAllRows();
        _drawQuota.ClearView();

        if (chest.SavedItems == null || chest.SavedItems.Count == 0)
            return;

        for (int i = 0; i < chest.SavedItems.Count; i++)
        {
            var s = chest.SavedItems[i];
            if (s.def == null) continue;

            if (!_drawQuota.TryPlaceItemAt(s.def, s.x, s.y, out _))
                _drawQuota.TryPlaceItemAnywhere(s.def, out _);
        }
    }

    public void CloseQuotaChest()
    {
        if (_openedQuotaChest != null)
        {
            _openedQuotaChest.SavedItems.Clear();
            _openedQuotaChest.SavedItems.AddRange(_drawQuota.ExportSaved());
        }

        _openedQuotaChest = null;
        _quotaBackpack = null;

        _drawQuota.ClearView();
        _drawQuota.Bind(null);
        _drawQuota.HidePreview();
    }
}