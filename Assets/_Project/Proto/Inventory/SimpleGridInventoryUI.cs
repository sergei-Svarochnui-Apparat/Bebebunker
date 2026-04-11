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
    private bool _isVisible;

    private void OnEnable()
    {
        if (!TryInitUI(out var inventoryRoot))
            return;

        CollectSlots(inventoryRoot);
        ApplyInventoryPosition();
        ApplyVisibility(ProtoPlayerController.IsInventoryOpen, true);

        ProtoPlayerController.OnInventoryStateChanged -= OnInventoryStateChanged;
        ProtoPlayerController.OnInventoryStateChanged += OnInventoryStateChanged;
    }

    private void OnDisable()
    {
        ProtoPlayerController.OnInventoryStateChanged -= OnInventoryStateChanged;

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
        if (!TryInitUI(out _))
            return;

        ApplyInventoryPosition();
    }

    private bool TryInitUI(out VisualElement inventoryRoot)
    {
        inventoryRoot = null;

        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
            return false;

        root = uiDocument.rootVisualElement;
        if (root == null)
            return false;

        inventoryRoot = root.Q<VisualElement>(inventoryRootName);
        if (inventoryRoot == null)
        {
            Debug.LogError($"Не найден элемент с name = '{inventoryRootName}'.");
            return false;
        }

        inventoryPanel = inventoryRoot.Q<VisualElement>(className: inventoryPanelClass);
        if (inventoryPanel == null)
        {
            Debug.LogError($"Не найден элемент с class = '{inventoryPanelClass}'.");
            return false;
        }

        return true;
    }

    private void CollectSlots(VisualElement inventoryRoot)
    {
        slots.Clear();
        slots.AddRange(inventoryRoot.Query<VisualElement>(className: "slot").ToList());

        var oldStates = new Dictionary<VisualElement, SlotState>(slotStates);
        slotStates.Clear();

        foreach (var slot in slots)
        {
            var state = oldStates.TryGetValue(slot, out var existingState) ? existingState : new SlotState();
            slotStates[slot] = state;

            var existingItem = slot.Q<VisualElement>(className: "item");
            if (existingItem != null)
            {
                state.itemElement = existingItem;

                existingItem.UnregisterCallback<PointerDownEvent>(OnItemPointerDown);
                existingItem.UnregisterCallback<PointerMoveEvent>(OnItemPointerMove);
                existingItem.UnregisterCallback<PointerUpEvent>(OnItemPointerUp);

                existingItem.RegisterCallback<PointerDownEvent>(OnItemPointerDown);
                existingItem.RegisterCallback<PointerMoveEvent>(OnItemPointerMove);
                existingItem.RegisterCallback<PointerUpEvent>(OnItemPointerUp);
            }
            else if (state.itemElement == null)
            {
                state.Clear();
            }
        }
    }

    public bool TryAddItem(ItemData itemData, int amount = 1)
    {
        if (itemData == null)
            return false;

        int amountToAdd = Mathf.Max(1, amount);

        if (!CanFitItem(itemData, amountToAdd))
            return false;

        if (itemData.isStackable)
        {
            amountToAdd = FillExistingStacks(itemData, amountToAdd);

            while (amountToAdd > 0)
            {
                var freeSlot = GetFirstFreeSlot();
                if (freeSlot == null)
                    break;

                int stackAmount = Mathf.Min(amountToAdd, GetMaxStack(itemData));
                PlaceItemInSlot(freeSlot, itemData, stackAmount);
                amountToAdd -= stackAmount;
            }

            return amountToAdd == 0;
        }

        while (amountToAdd > 0)
        {
            var freeSlot = GetFirstFreeSlot();
            if (freeSlot == null)
                break;

            PlaceItemInSlot(freeSlot, itemData, 1);
            amountToAdd--;
        }

        return amountToAdd == 0;
    }

    private void ApplyInventoryPosition()
    {
        if (inventoryPanel == null)
            return;

        if (!useCustomCenter)
            return;

        if (!Application.isPlaying && !applyPositionInEditMode)
            return;

        inventoryPanel.style.position = Position.Absolute;
        inventoryPanel.style.left = inventoryCenter.x;
        inventoryPanel.style.top = inventoryCenter.y;
        inventoryPanel.style.translate = new StyleTranslate(
            new Translate(
                new Length(-50f, LengthUnit.Percent),
                new Length(-50f, LengthUnit.Percent)
            )
        );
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
        if (!slotStates.TryGetValue(slot, out var state))
            return;

        if (state.itemElement != null)
        {
            state.itemElement.UnregisterCallback<PointerDownEvent>(OnItemPointerDown);
            state.itemElement.UnregisterCallback<PointerMoveEvent>(OnItemPointerMove);
            state.itemElement.UnregisterCallback<PointerUpEvent>(OnItemPointerUp);
            state.itemElement.RemoveFromHierarchy();
        }

        int clampedAmount = Mathf.Max(1, amount);
        var itemElement = CreateItemElement(itemData, clampedAmount);
        slot.Add(itemElement);

        state.itemData = itemData;
        state.amount = clampedAmount;
        state.itemElement = itemElement;
    }

    private VisualElement CreateItemElement(ItemData itemData, int amount)
    {
        var item = new VisualElement();
        item.AddToClassList("item");
        item.name = $"item-{itemData.name}";

        if (itemData.icon != null)
            item.style.backgroundImage = new StyleBackground(itemData.icon);

        item.style.backgroundColor = GetBackgroundColorByPrice(itemData.price);
        AddAmountLabel(item, amount);

        item.RegisterCallback<PointerDownEvent>(OnItemPointerDown);
        item.RegisterCallback<PointerMoveEvent>(OnItemPointerMove);
        item.RegisterCallback<PointerUpEvent>(OnItemPointerUp);

        return item;
    }

    private static void AddAmountLabel(VisualElement item, int amount)
    {
        var amountLabel = new Label(amount.ToString())
        {
            name = "amount-label"
        };

        amountLabel.pickingMode = PickingMode.Ignore;
        amountLabel.style.position = Position.Absolute;
        amountLabel.style.right = 4f;
        amountLabel.style.bottom = 2f;
        amountLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
        amountLabel.style.color = Color.white;
        amountLabel.style.fontSize = 12f;
        amountLabel.style.unityTextAlign = TextAnchor.LowerRight;
        amountLabel.style.backgroundColor = new Color(0f, 0f, 0f, 0.6f);
        amountLabel.style.paddingLeft = 4f;
        amountLabel.style.paddingRight = 4f;
        amountLabel.style.paddingTop = 1f;
        amountLabel.style.paddingBottom = 1f;
        amountLabel.style.borderTopLeftRadius = 4f;
        amountLabel.style.borderTopRightRadius = 4f;
        amountLabel.style.borderBottomLeftRadius = 4f;
        amountLabel.style.borderBottomRightRadius = 4f;

        item.Add(amountLabel);
    }

    private static Color GetBackgroundColorByPrice(int price)
    {
        if (price <= 49)
            return Color.clear;

        if (price <= 74)
            return new Color(0.4f, 0.4f, 0.4f, 0.45f);

        if (price <= 149)
            return new Color(0.15f, 0.6f, 0.15f, 0.45f);

        return new Color(0.2f, 0.45f, 0.95f, 0.5f);
    }

    private int FillExistingStacks(ItemData itemData, int amountToAdd)
    {
        int maxStack = GetMaxStack(itemData);

        foreach (var slot in slots)
        {
            if (amountToAdd <= 0)
                break;

            if (!slotStates.TryGetValue(slot, out var state))
                continue;

            if (state.IsEmpty || state.itemData != itemData)
                continue;

            if (!itemData.isStackable || state.amount >= maxStack)
                continue;

            int freeSpace = maxStack - state.amount;
            int addToStack = Mathf.Min(freeSpace, amountToAdd);
            int newAmount = state.amount + addToStack;

            PlaceItemInSlot(slot, itemData, newAmount);
            amountToAdd -= addToStack;
        }

        return amountToAdd;
    }

    private bool CanFitItem(ItemData itemData, int amountToAdd)
    {
        if (!itemData.isStackable)
        {
            return GetEmptySlotCount() >= amountToAdd;
        }

        int availableCapacity = 0;
        int maxStack = GetMaxStack(itemData);

        foreach (var slot in slots)
        {
            if (!slotStates.TryGetValue(slot, out var state) || state.IsEmpty)
            {
                availableCapacity += maxStack;
                continue;
            }

            if (state.itemData == itemData && state.amount < maxStack)
                availableCapacity += maxStack - state.amount;
        }

        return availableCapacity >= amountToAdd;
    }

    private int GetEmptySlotCount()
    {
        int count = 0;

        foreach (var slot in slots)
        {
            if (!slotStates.TryGetValue(slot, out var state) || state.IsEmpty)
                count++;
        }

        return count;
    }

    private static int GetMaxStack(ItemData itemData)
    {
        return Mathf.Max(1, itemData.maxStack);
    }

    private void OnItemPointerDown(PointerDownEvent evt)
    {
        if (evt.button != 0 || isDragging)
            return;

        draggedItem = (VisualElement)evt.currentTarget;
        sourceSlot = GetSlotByItem(draggedItem);

        if (sourceSlot == null || root == null)
            return;

        activePointerId = evt.pointerId;
        isDragging = true;

        Vector2 pointerPos = new Vector2(evt.position.x, evt.position.y);
        Vector2 itemWorldPos = draggedItem.worldBound.position;
        Vector2 itemRootPos = root.WorldToLocal(itemWorldPos);

        pointerOffset = pointerPos - itemWorldPos;

        float itemWidth = draggedItem.resolvedStyle.width;
        float itemHeight = draggedItem.resolvedStyle.height;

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
        if (!isDragging || draggedItem != evt.currentTarget || root == null)
            return;

        Vector2 pointerPos = new Vector2(evt.position.x, evt.position.y);
        Vector2 nextWorldPos = pointerPos - pointerOffset;
        Vector2 nextRootPos = root.WorldToLocal(nextWorldPos);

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

        Vector2 pointerPos = new Vector2(evt.position.x, evt.position.y);
        VisualElement targetSlot = FindSlotUnderPointer(pointerPos);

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
        VisualElement itemToPlace = draggedItem;
        VisualElement oldSlot = sourceSlot;

        isDragging = false;
        draggedItem = null;
        sourceSlot = null;
        activePointerId = -1;

        if (itemToPlace == null)
            return;

        ResetDraggedItemStyle(itemToPlace);

        if (oldSlot == null || !slotStates.TryGetValue(oldSlot, out var oldState))
        {
            itemToPlace.RemoveFromHierarchy();
            return;
        }

        if (targetSlot == null)
        {
            SpawnDroppedItem(oldState);
            itemToPlace.RemoveFromHierarchy();
            oldState.Clear();
            return;
        }

        if (!slotStates.TryGetValue(targetSlot, out var targetState))
        {
            oldSlot.Add(itemToPlace);
            oldState.itemElement = itemToPlace;
            return;
        }

        if (targetSlot == oldSlot)
        {
            oldSlot.Add(itemToPlace);
            oldState.itemElement = itemToPlace;
            return;
        }

        ItemData oldData = oldState.itemData;
        int oldAmount = oldState.amount;

        if (targetState.IsEmpty)
        {
            targetSlot.Add(itemToPlace);
            oldState.Clear();

            targetState.itemData = oldData;
            targetState.amount = oldAmount;
            targetState.itemElement = itemToPlace;
            return;
        }

        VisualElement targetItem = targetState.itemElement;
        ItemData targetData = targetState.itemData;
        int targetAmount = targetState.amount;

        if (targetItem != null)
        {
            targetItem.RemoveFromHierarchy();
            oldSlot.Add(targetItem);
        }

        targetSlot.Add(itemToPlace);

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
        item.style.left = new StyleLength(StyleKeyword.Null);
        item.style.top = new StyleLength(StyleKeyword.Null);
        item.style.width = new StyleLength(StyleKeyword.Null);
        item.style.height = new StyleLength(StyleKeyword.Null);
        item.style.opacity = 1f;
    }

    private void SpawnDroppedItem(SlotState state)
    {
        if (state == null || state.itemData == null || state.itemData.dropPrefab == null)
            return;

        if (!Application.isPlaying)
            return;

        Transform origin = dropOrigin != null ? dropOrigin : transform;
        Vector3 spawnPosition = origin.position + origin.forward * forwardDropOffset;
        Instantiate(state.itemData.dropPrefab, spawnPosition, origin.rotation);
    }

    private void OnInventoryStateChanged(bool isOpen)
    {
        ApplyVisibility(isOpen);
    }

    private void ApplyVisibility(bool isVisible, bool force = false)
    {
        if (!force && _isVisible == isVisible)
            return;

        _isVisible = isVisible;

        if (inventoryPanel == null)
            return;

        inventoryPanel.style.display = isVisible ? DisplayStyle.Flex : DisplayStyle.None;
    }
}
