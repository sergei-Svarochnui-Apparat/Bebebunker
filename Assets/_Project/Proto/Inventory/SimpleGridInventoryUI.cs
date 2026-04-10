using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[ExecuteAlways]
[RequireComponent(typeof(UIDocument))]
public class SimpleGridInventoryUI : MonoBehaviour
{
    private class SlotState
    {
        public ItemData itemData;
        public int amount;
        public VisualElement itemElement;

        public bool IsEmpty => itemData == null || itemElement == null;

        public void Clear()
        {
            itemData = null;
            amount = 0;
            itemElement = null;
        }
    }

    [Header("Links")]
    [SerializeField] private UIDocument uiDocument;
    [SerializeField] private string inventoryRootName = "inventory-root";
    [SerializeField] private string inventoryPanelClass = "inventory-panel";

    [Header("Inventory Position")]
    [SerializeField] private bool useCustomCenter;
    [SerializeField] private Vector2 inventoryCenter = new(960f, 540f);
    [SerializeField] private bool applyPositionInEditMode = true;

    [Header("World Drop")]
    [SerializeField] private Transform dropOrigin;
    [SerializeField] private float forwardDropOffset = 1.2f;

    private VisualElement root;
    private VisualElement inventoryPanel;
    private readonly List<VisualElement> slots = new();
    private readonly Dictionary<VisualElement, SlotState> slotStates = new();

    private VisualElement draggedItem;
    private VisualElement sourceSlot;
    private Vector2 pointerOffset;
    private int activePointerId = -1;
    private bool isDragging;
    private bool isApplyingCenter;
    private Vector2 lastAppliedCenter = new(float.NaN, float.NaN);
    private Vector2 lastAppliedPanelSize = new(float.NaN, float.NaN);

    private void OnEnable()
    {
        if (!TryInitUI(out var inventoryRoot))
            return;

        slots.Clear();
        slots.AddRange(inventoryRoot.Query<VisualElement>(className: "slot").ToList());

        slotStates.Clear();
        foreach (var slot in slots)
        {
            var state = new SlotState();
            var existingItem = slot.Q<VisualElement>(className: "item");
            if (existingItem != null)
            {
                slot.Remove(existingItem);
            }

            slotStates[slot] = state;
        }

        if (inventoryPanel != null)
        {
            inventoryPanel.UnregisterCallback<GeometryChangedEvent>(OnInventoryGeometryChanged);
            inventoryPanel.RegisterCallback<GeometryChangedEvent>(OnInventoryGeometryChanged);
        }

        ApplyInventoryCenterIfNeeded(force: true);

        if (!Application.isPlaying)
            return;
    }


    private void OnDisable()
    {
        inventoryPanel?.UnregisterCallback<GeometryChangedEvent>(OnInventoryGeometryChanged);
        
        if (!Application.isPlaying)
            return;

        foreach (var state in slotStates.Values)
        {
            if (state.itemElement == null)
                continue;

            state.itemElement.UnregisterCallback<PointerDownEvent>(OnItemPointerDown);
            state.itemElement.UnregisterCallback<PointerMoveEvent>(OnItemPointerMove);
            state.itemElement.UnregisterCallback<PointerUpEvent>(OnItemPointerUp);
        }
    }

    private void OnValidate()
    {
        if (Application.isPlaying)
            return;

        if (TryInitUI(out _))
            ApplyInventoryCenterIfNeeded(force: true);
    }

    private bool TryInitUI(out VisualElement inventoryRoot)
    {
        inventoryRoot = null;

        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null || uiDocument.rootVisualElement == null)
            return false;

        root = uiDocument.rootVisualElement;
        inventoryRoot = root.Q<VisualElement>(inventoryRootName);
        if (inventoryRoot == null)
        {
            Debug.LogError($"Не найден {inventoryRootName}.");
            return false;
        }

        inventoryPanel = inventoryRoot.Q<VisualElement>(className: inventoryPanelClass);
        ApplyInventoryCenterIfNeeded(force: true);
        return true;
    }
    public bool TryAddItem(ItemData itemData, int amount = 1)
    {
        if (itemData == null)
            return false;

        var freeSlot = GetFirstFreeSlot();
        if (freeSlot == null)
            return false;

        PlaceItemInSlot(freeSlot, itemData, amount);
        return true;
    }

    private void ApplyInventoryCenterIfNeeded(bool force = false)
    {
        if (inventoryPanel == null || !useCustomCenter)
            return;

        if (!Application.isPlaying && !applyPositionInEditMode)
            return;

        if (isApplyingCenter)
            return;

        float panelWidth = inventoryPanel.resolvedStyle.width;
        float panelHeight = inventoryPanel.resolvedStyle.height;
        if (panelWidth <= 0f || panelHeight <= 0f)
            return;

        if (!force &&
            Mathf.Abs(lastAppliedCenter.x - inventoryCenter.x) < 0.01f &&
            Mathf.Abs(lastAppliedCenter.y - inventoryCenter.y) < 0.01f &&
            Mathf.Abs(lastAppliedPanelSize.x - panelWidth) < 0.01f &&
            Mathf.Abs(lastAppliedPanelSize.y - panelHeight) < 0.01f)
            return;

        isApplyingCenter = true;
        SetupInventoryCenterImmediate(panelWidth, panelHeight);
        isApplyingCenter = false;

        lastAppliedCenter = inventoryCenter;
        lastAppliedPanelSize = new Vector2(panelWidth, panelHeight);
    }

    private void OnInventoryGeometryChanged(GeometryChangedEvent evt)
    {
        // Важно: при изменении left/top UI Toolkit тоже шлёт GeometryChangedEvent.
        // Если реагировать на любое изменение geometry, можно попасть в рекурсивный цикл layout.
        // Поэтому здесь обновляем позицию только когда реально изменилась ширина/высота панели.
        var oldSize = evt.oldRect.size;
        var newSize = evt.newRect.size;
        bool sizeChanged =
            Mathf.Abs(oldSize.x - newSize.x) > 0.01f ||
            Mathf.Abs(oldSize.y - newSize.y) > 0.01f;

        if (!sizeChanged)
            return;

        ApplyInventoryCenterIfNeeded();
    }

    private void SetupInventoryCenterImmediate(float panelWidth, float panelHeight)
    {
        if (inventoryPanel == null)
            return;

        inventoryPanel.style.position = Position.Absolute;
        inventoryPanel.style.left = inventoryCenter.x - (panelWidth * 0.5f);
        inventoryPanel.style.top = inventoryCenter.y - (panelHeight * 0.5f);
    }

    private VisualElement GetFirstFreeSlot()
    {
        foreach (var slot in slots)
        {
            if (!slotStates.TryGetValue(slot, out var state) || state.IsEmpty)
                return slot;
        }

        return null;
    }

    private void PlaceItemInSlot(VisualElement slot, ItemData itemData, int amount)
    {
        var itemElement = CreateItemElement(itemData);
        slot.Add(itemElement);

        slotStates[slot].itemData = itemData;
        slotStates[slot].amount = Mathf.Max(1, amount);
        slotStates[slot].itemElement = itemElement;
    }

    private VisualElement CreateItemElement(ItemData itemData)
    {
        var item = new VisualElement();
        item.AddToClassList("item");
        item.name = $"item-{itemData.name}";

        if (itemData.icon != null)
            item.style.backgroundImage = new StyleBackground(itemData.icon);

        item.RegisterCallback<PointerDownEvent>(OnItemPointerDown);
        item.RegisterCallback<PointerMoveEvent>(OnItemPointerMove);
        item.RegisterCallback<PointerUpEvent>(OnItemPointerUp);

        return item;
    }

    private void OnItemPointerDown(PointerDownEvent evt)
    {
        if (evt.button != 0 || isDragging)
            return;

        draggedItem = (VisualElement)evt.currentTarget;
        sourceSlot = GetSlotByItem(draggedItem);

        if (sourceSlot == null)
            return;

        activePointerId = evt.pointerId;
        isDragging = true;

        var pointerPos = new Vector2(evt.position.x, evt.position.y);
        var itemWorldPos = draggedItem.worldBound.position;
        var itemRootPos = root.WorldToLocal(itemWorldPos);

        pointerOffset = pointerPos - itemWorldPos;

        var itemWidth = draggedItem.resolvedStyle.width;
        var itemHeight = draggedItem.resolvedStyle.height;

        draggedItem.RemoveFromHierarchy();
        root.Add(draggedItem);

        draggedItem.style.position = Position.Absolute;
        draggedItem.style.left = itemRootPos.x;
        draggedItem.style.top = itemRootPos.y;
        draggedItem.style.width = itemWidth;
        draggedItem.style.height = itemHeight;
        draggedItem.style.opacity = 0.85f;
        draggedItem.pickingMode = PickingMode.Ignore;
        draggedItem.BringToFront();
        draggedItem.CapturePointer(activePointerId);

        evt.StopPropagation();
    }

    private void OnItemPointerMove(PointerMoveEvent evt)
    {
        if (!isDragging || draggedItem != evt.currentTarget)
            return;

        var pointerPos = new Vector2(evt.position.x, evt.position.y);
        var nextWorldPos = pointerPos - pointerOffset;
        var nextRootPos = root.WorldToLocal(nextWorldPos);

        draggedItem.style.left = nextRootPos.x;
        draggedItem.style.top = nextRootPos.y;

        evt.StopPropagation();
    }

    private void OnItemPointerUp(PointerUpEvent evt)
    {
        if (!isDragging || draggedItem != evt.currentTarget)
            return;

        if (draggedItem.HasPointerCapture(activePointerId))
            draggedItem.ReleasePointer(activePointerId);

        var pointerPos = new Vector2(evt.position.x, evt.position.y);
        var targetSlot = FindSlotUnderPointer(pointerPos);

        DropItem(targetSlot);

        evt.StopPropagation();
    }

    private VisualElement GetSlotByItem(VisualElement item)
    {
        foreach (var pair in slotStates)
        {
            if (pair.Value.itemElement == item)
                return pair.Key;
        }

        return null;
    }

    private VisualElement FindSlotUnderPointer(Vector2 pointerWorldPos)
    {
        foreach (var slot in slots)
        {
            if (slot.worldBound.Contains(pointerWorldPos))
                return slot;
        }

        return null;
    }

    private void DropItem(VisualElement targetSlot)
    {
        var itemToPlace = draggedItem;
        var oldSlot = sourceSlot;

        isDragging = false;
        draggedItem = null;
        sourceSlot = null;
        activePointerId = -1;

        ResetDraggedItemStyle(itemToPlace);

        if (oldSlot == null)
        {
            itemToPlace.RemoveFromHierarchy();
            return;
        }

        if (targetSlot == null)
        {
            SpawnDroppedItem(slotStates[oldSlot]);
            itemToPlace.RemoveFromHierarchy();
            slotStates[oldSlot].Clear();
            return;
        }

        if (targetSlot == oldSlot)
        {
            oldSlot.Add(itemToPlace);
            slotStates[oldSlot].itemElement = itemToPlace;
            return;
        }

        var oldState = slotStates[oldSlot];
        var targetState = slotStates[targetSlot];

        var oldData = oldState.itemData;
        var oldAmount = oldState.amount;

        if (targetState.IsEmpty)
        {
            targetSlot.Add(itemToPlace);
            oldState.Clear();

            targetState.itemData = oldData;
            targetState.amount = oldAmount;
            targetState.itemElement = itemToPlace;
            return;
        }

        var targetItem = targetState.itemElement;
        if (targetItem != null)
        {
            targetItem.RemoveFromHierarchy();
            oldSlot.Add(targetItem);
        }

        targetSlot.Add(itemToPlace);

        var targetData = targetState.itemData;
        var targetAmount = targetState.amount;

        targetState.itemData = oldData;
        targetState.amount = oldAmount;
        targetState.itemElement = itemToPlace;

        oldState.itemData = targetData;
        oldState.amount = targetAmount;
        oldState.itemElement = targetItem;
    }

    private static void ResetDraggedItemStyle(VisualElement item)
    {
        item.pickingMode = PickingMode.Position;
        item.style.position = Position.Relative;
        item.style.left = StyleKeyword.Null;
        item.style.top = StyleKeyword.Null;
        item.style.width = StyleKeyword.Null;
        item.style.height = StyleKeyword.Null;
        item.style.opacity = 1f;
    }

    private void SpawnDroppedItem(SlotState state)
    {
        if (state == null || state.itemData == null || state.itemData.dropPrefab == null)
            return;

        var origin = dropOrigin != null ? dropOrigin : transform;
        var spawnPosition = origin.position + origin.forward * forwardDropOffset;
        Instantiate(state.itemData.dropPrefab, spawnPosition, origin.rotation);
    }
}
