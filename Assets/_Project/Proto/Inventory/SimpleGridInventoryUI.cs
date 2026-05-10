using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

[ExecuteAlways]
[RequireComponent(typeof(UIDocument))]
public class SimpleGridInventoryUI : MonoBehaviour
{
    public static SimpleGridInventoryUI Instance { get; private set; }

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
    [SerializeField] private string inventoryGridName = "grid";

    [Header("Inventory Grid")]
    [SerializeField, Min(1)] private int slotCount = 20;

    [Header("Inventory Position")]
    [SerializeField] private bool useCustomCenter;
    [SerializeField] private Vector2 inventoryCenter = new(960f, 540f);
    [SerializeField] private bool applyPositionInEditMode = true;

    [Header("World Drop")]
    [SerializeField] private Transform dropOrigin;
    [SerializeField] private float forwardDropOffset = 1.2f;

    [Header("Quota UI")]
    [SerializeField] private bool useCustomQuotaCenter;
    [SerializeField] private Vector2 quotaCenter = new(620f, 540f);
    [SerializeField] private string confirmText = "Подтвердить";

    private VisualElement root;
    private VisualElement inventoryPanel;
    private VisualElement inventoryGrid;
    private readonly List<VisualElement> slots = new();
    private readonly Dictionary<VisualElement, SlotState> slotStates = new();

    private VisualElement draggedItem;
    private VisualElement sourceSlot;
    private VisualElement contextMenu;
    private VisualElement quotaPanel;
    private VisualElement quotaSlot;
    private Label quotaAllowedLabel;
    private Label quotaPointsLabel;
    private Label personalMoneyLabel;
    private Button quotaConfirmButton;
    private Button quotaClaimRewardButton;
    private ItemData quotaPendingItemData;
    private int quotaPendingAmount;
    private bool _isQuotaOpen;
    private bool _isShopOpen;
    private bool _isStorageOpen;

    private VisualElement shopPanel;
    private Label shopInfoLabel;
    private Label shopUpgradeStateLabel;
    private Button shopBuyButton;
    private Label shopStorageUpgradeStateLabel;
    private Button shopStorageBuyButton;

    private VisualElement storagePanel;
    private VisualElement storageGrid;
    private Label storageInfoLabel;
    private readonly List<VisualElement> storageSlots = new();
    private readonly Dictionary<VisualElement, SlotState> storageSlotStates = new();

    private const int ShopMaxUpgrades = 5;
    private const int ShopSlotUpgradeStep = 2;
    private const int ShopBasePrice = 50;
    private const int ShopPriceStep = 50;
    private const int StorageBaseSlots = 5;
    private const int StorageMaxUpgrades = 5;
    private int purchasedSlotUpgrades;
    private int purchasedStorageUpgrades;

    private float personalMoney;
    private float deferredQuotaMoney;
    private float claimableQuotaReward;
    private int cycleStartQuotaPoints;
    private Vector2 pointerOffset;
    private int activePointerId = -1;
    private bool isDragging;
    private bool _isVisible;

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Debug.LogWarning("SimpleGridInventoryUI singleton already exists in scene. Replacing with a newer instance.");

        Instance = this;
    }

    private void OnEnable()
    {
        if (!TryInitUI(out var inventoryRoot))
            return;

        SyncSlotVisuals();
        personalMoney = HUD.PersonalMoney;
        CollectSlots(inventoryRoot);
        ApplyInventoryPosition();
        EnsureQuotaUI();
        EnsureShopUI();
        EnsureStorageUI();
        ApplyQuotaPosition();
        SetQuotaPanelVisible(false);
        SetShopPanelVisible(false);
        SetStoragePanelVisible(false);
        ApplyVisibility(ProtoPlayerController.IsInventoryOpen, true);
        cycleStartQuotaPoints = Mathf.Max(0, QuotaSystem.CurrentQuotaPoints);

        ProtoPlayerController.OnInventoryStateChanged -= OnInventoryStateChanged;
        ProtoPlayerController.OnInventoryStateChanged += OnInventoryStateChanged;
        QuotaSystem.OnQuotaCycleCompleted -= OnQuotaCycleCompleted;
        QuotaSystem.OnQuotaCycleCompleted += OnQuotaCycleCompleted;

        root.UnregisterCallback<PointerDownEvent>(OnRootPointerDown);
        root.RegisterCallback<PointerDownEvent>(OnRootPointerDown);
    }

    private void OnDisable()
    {
        ProtoPlayerController.OnInventoryStateChanged -= OnInventoryStateChanged;
        QuotaSystem.OnQuotaCycleCompleted -= OnQuotaCycleCompleted;
        RemoveContextMenu();
        if (root != null)
            root.UnregisterCallback<PointerDownEvent>(OnRootPointerDown);

        foreach (var state in slotStates.Values)
        {
            if (state.itemElement == null)
                continue;

            state.itemElement.UnregisterCallback<PointerDownEvent>(OnItemPointerDown);
            state.itemElement.UnregisterCallback<PointerMoveEvent>(OnItemPointerMove);
            state.itemElement.UnregisterCallback<PointerUpEvent>(OnItemPointerUp);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void OnValidate()
    {
        if (!TryInitUI(out var inventoryRoot))
            return;

        SyncSlotVisuals();
        CollectSlots(inventoryRoot);
        ApplyInventoryPosition();
        ApplyQuotaPosition();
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

        inventoryGrid = inventoryRoot.Q<VisualElement>(inventoryGridName);
        if (inventoryGrid == null)
        {
            Debug.LogError($"Не найден элемент с name = '{inventoryGridName}'.");
            return false;
        }

        return true;
    }

    private void SyncSlotVisuals()
    {
        if (inventoryGrid == null)
            return;

        slotCount = Mathf.Max(1, slotCount);

        var visualSlots = inventoryGrid.Query<VisualElement>(className: "slot").ToList();

        for (int i = visualSlots.Count; i < slotCount; i++)
        {
            var slot = new VisualElement { name = $"slot{i}" };
            slot.AddToClassList("slot");
            inventoryGrid.Add(slot);
        }

        for (int i = visualSlots.Count - 1; i >= slotCount; i--)
            inventoryGrid.Remove(visualSlots[i]);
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

    private void ApplyQuotaPosition()
    {
        if (quotaPanel == null || !useCustomQuotaCenter)
            return;

        if (!Application.isPlaying && !applyPositionInEditMode)
            return;

        quotaPanel.style.position = Position.Absolute;
        quotaPanel.style.left = quotaCenter.x;
        quotaPanel.style.top = quotaCenter.y;
        quotaPanel.style.translate = new StyleTranslate(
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
        var item = (VisualElement)evt.currentTarget;
        var slot = GetSlotByItem(item);
        if (slot == null)
            return;

        if (evt.button == 1)
        {
            ShowContextMenu(slot, evt.position);
            evt.StopPropagation();
            return;
        }

        if (evt.button != 0 || isDragging)
            return;

        RemoveContextMenu();

        draggedItem = item;
        sourceSlot = slot;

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

        DropItem(targetSlot, pointerPos);

        evt.StopPropagation();
    }

    private VisualElement GetSlotByItem(VisualElement item)
    {
        foreach (var pair in slotStates)
        {
            if (pair.Value.itemElement == item)
                return pair.Key;
        }
        foreach (var pair in storageSlotStates)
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
        foreach (var slot in storageSlots)
        {
            if (slot.worldBound.Contains(pointerWorldPos))
                return slot;
        }

        return null;
    }

    private void DropItem(VisualElement targetSlot, Vector2 pointerWorldPos)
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

        if (oldSlot == null || !TryGetSlotState(oldSlot, out var oldState))
        {
            itemToPlace.RemoveFromHierarchy();
            return;
        }

        if (targetSlot == null)
        {
            if (TryDropToQuota(oldSlot, oldState, itemToPlace, pointerWorldPos))
                return;
            if (TryDropToLearnCraft(oldSlot, oldState, itemToPlace))
                return;

            oldSlot.Add(itemToPlace);
            oldState.itemElement = itemToPlace;
            return;
        }

        if (!TryGetSlotState(targetSlot, out var targetState))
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

        if (!targetState.IsEmpty &&
            targetState.itemData == oldData &&
            oldData != null &&
            oldData.isStackable)
        {
            int maxStack = GetMaxStack(oldData);
            int totalAmount = targetState.amount + oldAmount;

            if (totalAmount <= maxStack)
            {
                MoveOrPlaceItem(targetSlot, oldData, totalAmount);
                itemToPlace.RemoveFromHierarchy();
                oldState.Clear();
                return;
            }

            int movedAmount = maxStack - targetState.amount;
            if (movedAmount > 0)
            {
                MoveOrPlaceItem(targetSlot, oldData, maxStack);
                MoveOrPlaceItem(oldSlot, oldData, oldAmount - movedAmount);
                itemToPlace.RemoveFromHierarchy();
                return;
            }

            oldSlot.Add(itemToPlace);
            oldState.itemElement = itemToPlace;
            return;
        }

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

    private bool TryGetSlotState(VisualElement slot, out SlotState state)
    {
        if (slotStates.TryGetValue(slot, out state))
            return true;
        if (storageSlotStates.TryGetValue(slot, out state))
            return true;
        return false;
    }

    private void MoveOrPlaceItem(VisualElement slot, ItemData data, int amount)
    {
        if (slotStates.ContainsKey(slot))
        {
            PlaceItemInSlot(slot, data, amount);
            return;
        }

        if (!storageSlotStates.TryGetValue(slot, out var state))
            return;

        if (state.itemElement != null)
        {
            state.itemElement.UnregisterCallback<PointerDownEvent>(OnItemPointerDown);
            state.itemElement.UnregisterCallback<PointerMoveEvent>(OnItemPointerMove);
            state.itemElement.UnregisterCallback<PointerUpEvent>(OnItemPointerUp);
            state.itemElement.RemoveFromHierarchy();
        }

        var itemElement = CreateItemElement(data, amount);
        slot.Add(itemElement);
        state.itemData = data;
        state.amount = amount;
        state.itemElement = itemElement;
        RefreshStorageUI();
    }

    private void ShowContextMenu(VisualElement slot, Vector2 pointerWorldPos)
    {
        if (root == null || !slotStates.TryGetValue(slot, out var state) || state.IsEmpty)
            return;

        RemoveContextMenu();

        contextMenu = new VisualElement { name = "inventory-context-menu" };
        contextMenu.style.position = Position.Absolute;
        contextMenu.style.flexDirection = FlexDirection.Column;
        contextMenu.style.backgroundColor = new Color(0.12f, 0.12f, 0.12f, 0.96f);
        contextMenu.style.borderTopLeftRadius = 6f;
        contextMenu.style.borderTopRightRadius = 6f;
        contextMenu.style.borderBottomLeftRadius = 6f;
        contextMenu.style.borderBottomRightRadius = 6f;
        contextMenu.style.paddingTop = 4f;
        contextMenu.style.paddingBottom = 4f;
        contextMenu.style.paddingLeft = 4f;
        contextMenu.style.paddingRight = 4f;
        contextMenu.style.minWidth = 118f;
        contextMenu.style.borderTopWidth = 1f;
        contextMenu.style.borderRightWidth = 1f;
        contextMenu.style.borderBottomWidth = 1f;
        contextMenu.style.borderLeftWidth = 1f;
        contextMenu.style.borderTopColor = new Color(0.35f, 0.35f, 0.35f, 1f);
        contextMenu.style.borderRightColor = new Color(0.35f, 0.35f, 0.35f, 1f);
        contextMenu.style.borderBottomColor = new Color(0.35f, 0.35f, 0.35f, 1f);
        contextMenu.style.borderLeftColor = new Color(0.35f, 0.35f, 0.35f, 1f);

        string itemName = string.IsNullOrWhiteSpace(state.itemData.itemName) ? "Без названия" : state.itemData.itemName;
        string itemTheme = state.itemData.quotaTheme.ToString();

        var itemInfoLabel = new Label($"Тема: {itemTheme}\nПредмет: {itemName}");
        itemInfoLabel.style.fontSize = 11f;
        itemInfoLabel.style.color = new Color(0.9f, 0.9f, 0.9f, 1f);
        itemInfoLabel.style.marginLeft = 2f;
        itemInfoLabel.style.marginRight = 2f;
        itemInfoLabel.style.marginBottom = 4f;
        contextMenu.Add(itemInfoLabel);

        var splitButton = CreateMenuButton("Разделить", () => SplitStack(slot));
        var dropButton = CreateMenuButton("Выкинуть", () => DropOneFromStack(slot));

        splitButton.SetEnabled(state.amount > 1);

        contextMenu.Add(splitButton);
        contextMenu.Add(dropButton);

        Vector2 pos = root.WorldToLocal(pointerWorldPos);
        contextMenu.style.left = pos.x;
        contextMenu.style.top = pos.y;

        root.Add(contextMenu);
        contextMenu.BringToFront();
    }

    private void OnRootPointerDown(PointerDownEvent evt)
    {
        if (evt.button != 0 || contextMenu == null)
            return;

        if (IsTargetInsideContextMenu(evt.target as VisualElement))
            return;

        RemoveContextMenu();
    }

    private bool IsTargetInsideContextMenu(VisualElement target)
    {
        if (target == null || contextMenu == null)
            return false;

        VisualElement current = target;
        while (current != null)
        {
            if (current == contextMenu)
                return true;

            current = current.parent;
        }

        return false;
    }

    private Button CreateMenuButton(string text, System.Action onClick)
    {
        var button = new Button(() =>
        {
            onClick?.Invoke();
            RemoveContextMenu();
        })
        {
            text = text
        };

        button.style.unityTextAlign = TextAnchor.MiddleLeft;
        button.style.marginBottom = 2f;
        button.style.height = 26f;
        return button;
    }

    private void RemoveContextMenu()
    {
        if (contextMenu == null)
            return;

        contextMenu.RemoveFromHierarchy();
        contextMenu = null;
    }

    private void SplitStack(VisualElement source)
    {
        if (!slotStates.TryGetValue(source, out var sourceState) || sourceState.IsEmpty)
            return;

        if (sourceState.amount <= 1)
            return;

        var freeSlot = GetFirstFreeSlot();
        if (freeSlot == null)
        {
            Debug.Log("Нет свободного слота для разделения стака.");
            return;
        }

        int newStackAmount = sourceState.amount / 2;
        int sourceAmountAfterSplit = sourceState.amount - newStackAmount;

        ItemData data = sourceState.itemData;
        PlaceItemInSlot(source, data, sourceAmountAfterSplit);
        PlaceItemInSlot(freeSlot, data, newStackAmount);
    }

    private void DropOneFromStack(VisualElement source)
    {
        if (!slotStates.TryGetValue(source, out var sourceState) || sourceState.IsEmpty)
            return;

        SpawnOneDroppedItem(sourceState.itemData);

        if (sourceState.amount <= 1)
        {
            if (sourceState.itemElement != null)
            {
                sourceState.itemElement.UnregisterCallback<PointerDownEvent>(OnItemPointerDown);
                sourceState.itemElement.UnregisterCallback<PointerMoveEvent>(OnItemPointerMove);
                sourceState.itemElement.UnregisterCallback<PointerUpEvent>(OnItemPointerUp);
                sourceState.itemElement.RemoveFromHierarchy();
            }

            sourceState.Clear();
            return;
        }

        PlaceItemInSlot(source, sourceState.itemData, sourceState.amount - 1);
    }

    private void SpawnOneDroppedItem(ItemData itemData)
    {
        if (itemData == null || itemData.dropPrefab == null)
            return;

        if (!Application.isPlaying)
            return;

        Transform origin = dropOrigin != null ? dropOrigin : transform;
        Vector3 spawnPosition = origin.position + origin.forward * forwardDropOffset;
        Instantiate(itemData.dropPrefab, spawnPosition, origin.rotation);
    }

    public ItemData TakeFirstItemForCraft()
    {
        foreach (var slot in slots)
        {
            if (!slotStates.TryGetValue(slot, out var state) || state.IsEmpty)
                continue;

            ItemData data = state.itemData;
            if (state.itemElement != null)
            {
                state.itemElement.UnregisterCallback<PointerDownEvent>(OnItemPointerDown);
                state.itemElement.UnregisterCallback<PointerMoveEvent>(OnItemPointerMove);
                state.itemElement.UnregisterCallback<PointerUpEvent>(OnItemPointerUp);
                state.itemElement.RemoveFromHierarchy();
            }
            state.Clear();
            return data;
        }

        return null;
    }

    private bool TryDropToQuota(VisualElement oldSlot, SlotState oldState, VisualElement itemToPlace, Vector2 pointerWorldPos)
    {
        if (!_isQuotaOpen || quotaSlot == null)
            return false;

        if (!quotaSlot.worldBound.Contains(pointerWorldPos))
            return false;

        if (oldState == null || oldState.itemData == null)
            return false;

        if (quotaPendingItemData != null)
        {
            Debug.Log("Ячейка квоты уже занята. Сначала подтвердите текущий предмет.");
            return false;
        }

        quotaPendingItemData = oldState.itemData;
        quotaPendingAmount = Mathf.Max(1, oldState.amount);

        itemToPlace.RemoveFromHierarchy();
        oldState.Clear();

        RefreshQuotaSlot();
        return true;
    }

    private bool TryDropToLearnCraft(VisualElement oldSlot, SlotState oldState, VisualElement itemToPlace)
    {
        if (LearnAndCraftInteractable.Instance == null || !LearnAndCraftInteractable.Instance.IsCraftOpen)
            return false;
        if (oldState == null || oldState.itemData == null)
            return false;

        bool accepted = LearnAndCraftInteractable.Instance.TryPlaceFromInventory(oldState.itemData);
        if (!accepted)
            return false;

        itemToPlace.RemoveFromHierarchy();
        oldState.Clear();
        return true;
    }

    private void EnsureQuotaUI()
    {
        if (root == null || quotaPanel != null)
            return;

        EnsurePersonalMoneyLabel();

        quotaPanel = new VisualElement { name = "quota-panel" };
        quotaPanel.style.flexDirection = FlexDirection.Column;
        quotaPanel.style.width = 340f;
        quotaPanel.style.maxWidth = 40f * 12f;
        quotaPanel.style.paddingLeft = 12f;
        quotaPanel.style.paddingRight = 12f;
        quotaPanel.style.paddingTop = 12f;
        quotaPanel.style.paddingBottom = 12f;
        quotaPanel.style.backgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.95f);
        quotaPanel.style.borderTopLeftRadius = 8f;
        quotaPanel.style.borderTopRightRadius = 8f;
        quotaPanel.style.borderBottomLeftRadius = 8f;
        quotaPanel.style.borderBottomRightRadius = 8f;

        quotaAllowedLabel = new Label();
        quotaAllowedLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
        quotaAllowedLabel.style.color = Color.white;
        quotaAllowedLabel.style.marginBottom = 8f;
        quotaAllowedLabel.style.whiteSpace = WhiteSpace.Normal;

        quotaPointsLabel = new Label();
        quotaPointsLabel.style.color = Color.white;
        quotaPointsLabel.style.marginBottom = 8f;
        quotaPointsLabel.style.whiteSpace = WhiteSpace.Normal;

        quotaSlot = new VisualElement { name = "quota-slot" };
        quotaSlot.style.width = 80f;
        quotaSlot.style.height = 80f;
        quotaSlot.style.alignSelf = Align.Center;
        quotaSlot.style.justifyContent = Justify.Center;
        quotaSlot.style.alignItems = Align.Center;
        quotaSlot.style.backgroundColor = new Color(0.2f, 0.2f, 0.2f, 1f);
        quotaSlot.style.borderTopWidth = 1f;
        quotaSlot.style.borderRightWidth = 1f;
        quotaSlot.style.borderBottomWidth = 1f;
        quotaSlot.style.borderLeftWidth = 1f;
        quotaSlot.style.borderTopColor = new Color(0.4f, 0.4f, 0.4f, 1f);
        quotaSlot.style.borderRightColor = new Color(0.4f, 0.4f, 0.4f, 1f);
        quotaSlot.style.borderBottomColor = new Color(0.4f, 0.4f, 0.4f, 1f);
        quotaSlot.style.borderLeftColor = new Color(0.4f, 0.4f, 0.4f, 1f);

        quotaConfirmButton = new Button(ConfirmQuota)
        {
            text = confirmText
        };
        quotaConfirmButton.style.marginTop = 10f;

        quotaClaimRewardButton = new Button(ClaimQuotaReward)
        {
            text = "Получить награду"
        };
        quotaClaimRewardButton.style.marginTop = 8f;

        quotaPanel.Add(quotaAllowedLabel);
        quotaPanel.Add(quotaPointsLabel);
        quotaPanel.Add(quotaSlot);
        quotaPanel.Add(quotaConfirmButton);
        quotaPanel.Add(quotaClaimRewardButton);
        root.Add(quotaPanel);

        RefreshQuotaInfo();
        RefreshQuotaSlot();
    }

    private void EnsurePersonalMoneyLabel()
    {
        if (inventoryPanel == null || personalMoneyLabel != null)
            return;

        personalMoneyLabel = new Label();
        personalMoneyLabel.name = "personal-money-label";
        personalMoneyLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
        personalMoneyLabel.style.color = Color.white;
        personalMoneyLabel.style.marginBottom = 8f;

        inventoryPanel.Insert(0, personalMoneyLabel);
        RefreshPersonalMoneyLabel();
    }

    private void RefreshPersonalMoneyLabel()
    {
        if (personalMoneyLabel == null)
            return;

        personalMoneyLabel.text = $"Личные деньги: {personalMoney.ToString("0.0", CultureInfo.InvariantCulture)}";
    }

    private float CalculateSubmittedItemsReward(int itemPrice, int amount, float multiplier = 1f)
    {
        if (amount <= 0 || itemPrice <= 0)
            return 0f;

        float clampedMultiplier = Mathf.Max(1f, multiplier);
        float rewardPerItem = Mathf.Round(itemPrice / 11f * 10f) / 10f;
        return rewardPerItem * amount * clampedMultiplier;
    }

    private float CalculateQuotaCompletionReward()
    {
        float quotaPart = Mathf.Max(0, cycleStartQuotaPoints) * 0.1f;
        float moneyPart = Mathf.Max(0f, deferredQuotaMoney) * 0.1f;
        float baseReward = quotaPart + moneyPart;
        float streakMultiplier = QuotaSystem.GetConsecutiveSuccessRewardMultiplier();
        return Mathf.Round(baseReward * streakMultiplier * 10f) / 10f;
    }

    private void RefreshQuotaInfo()
    {
        if (quotaAllowedLabel != null)
        {
            int streakPercent = QuotaSystem.CurrentSuccessStreak * 10;
            quotaAllowedLabel.text =
                $"Бонусная тема: {QuotaSystem.CurrentBonusTheme} (+{QuotaSystem.CurrentBonusPercent}%)\n" +
                $"Серия квот +{streakPercent}%";
        }

        if (quotaPointsLabel != null)
        {
            if (QuotaSystem.CurrentQuotaPoints > 0)
            {
                quotaPointsLabel.text = $"Осталось очков квоты: {QuotaSystem.CurrentQuotaPoints}\nДней до закрытия квоты: {QuotaSystem.DaysUntilThemeChange}";
            }
            else
            {
                float reward = CalculateQuotaCompletionReward();
                int streakPercent = QuotaSystem.CurrentSuccessStreak * 10;
                quotaPointsLabel.text =
                    $"Награда: {reward.ToString("0.0", CultureInfo.InvariantCulture)} (серия +{streakPercent}%)\n" +
                    $"Квота закрыта! До выдачи награды: {QuotaSystem.DaysUntilThemeChange} дн.";
            }
        }

        if (quotaClaimRewardButton != null)
        {
            bool canClaimReward = claimableQuotaReward > 0f;
            quotaClaimRewardButton.style.display = canClaimReward ? DisplayStyle.Flex : DisplayStyle.None;
            quotaClaimRewardButton.SetEnabled(canClaimReward);
            if (canClaimReward)
                quotaClaimRewardButton.text = $"Получить награду: {claimableQuotaReward.ToString("0.0", CultureInfo.InvariantCulture)}";
        }

        RefreshPersonalMoneyLabel();
    }

    private void RefreshQuotaSlot()
    {
        if (quotaSlot == null)
            return;

        quotaSlot.Clear();

        if (quotaPendingItemData == null)
            return;

        var icon = new VisualElement();
        icon.style.width = 70f;
        icon.style.height = 70f;
        if (quotaPendingItemData.icon != null)
            icon.style.backgroundImage = new StyleBackground(quotaPendingItemData.icon);

        var amount = new Label(quotaPendingAmount.ToString());
        amount.style.position = Position.Absolute;
        amount.style.bottom = 2f;
        amount.style.right = 4f;
        amount.style.color = Color.white;
        amount.style.unityFontStyleAndWeight = FontStyle.Bold;

        icon.Add(amount);
        quotaSlot.Add(icon);
    }

    private void ConfirmQuota()
    {
        if (quotaPendingItemData == null)
            return;

        int amount = quotaPendingAmount <= 0 ? 1 : quotaPendingAmount;
        int baseItemValue = Mathf.Max(0, quotaPendingItemData.price);
        float rewardMultiplier = QuotaSystem.GetRewardMultiplierForTheme(quotaPendingItemData.quotaTheme);
        int totalItemValue = Mathf.RoundToInt(baseItemValue * amount * rewardMultiplier);
        if (deferredQuotaMoney <= 0f && QuotaSystem.CurrentQuotaPoints > 0)
            cycleStartQuotaPoints = QuotaSystem.CurrentQuotaPoints;
        float submittedReward = CalculateSubmittedItemsReward(baseItemValue, amount, rewardMultiplier);
        deferredQuotaMoney += submittedReward;
        deferredQuotaMoney = Mathf.Round(deferredQuotaMoney * 10f) / 10f;

        QuotaSystem.ReduceQuotaPoints(totalItemValue);

        quotaPendingItemData = null;
        quotaPendingAmount = 0;
        RefreshQuotaSlot();
        RefreshQuotaInfo();
    }

    private void OnQuotaCycleCompleted()
    {
        bool quotaClosedSuccessfully = QuotaSystem.CurrentQuotaPoints <= 0;
        if (quotaClosedSuccessfully)
        {
            claimableQuotaReward += CalculateQuotaCompletionReward();
            claimableQuotaReward = Mathf.Round(claimableQuotaReward * 10f) / 10f;
        }

        deferredQuotaMoney = 0f;
        cycleStartQuotaPoints = Mathf.Max(0, QuotaSystem.CurrentQuotaPoints);
        personalMoney = HUD.PersonalMoney;
        RefreshPersonalMoneyLabel();
        RefreshQuotaInfo();
    }

    private void ClaimQuotaReward()
    {
        if (claimableQuotaReward <= 0f)
            return;

        HUD.AddPersonalMoney(claimableQuotaReward);
        personalMoney = HUD.PersonalMoney;
        claimableQuotaReward = 0f;
        RefreshQuotaInfo();
    }





    private int CurrentStorageSlotCount => StorageBaseSlots + purchasedStorageUpgrades * ShopSlotUpgradeStep;

    private void EnsureStorageUI()
    {
        if (root == null || storagePanel != null)
            return;

        storagePanel = new VisualElement { name = "storage-panel" };
        storagePanel.style.position = Position.Absolute;
        storagePanel.style.left = 380f;
        storagePanel.style.top = 20f;
        storagePanel.style.width = 360f;
        storagePanel.style.paddingLeft = 12f;
        storagePanel.style.paddingRight = 12f;
        storagePanel.style.paddingTop = 12f;
        storagePanel.style.paddingBottom = 12f;
        storagePanel.style.backgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.95f);

        storageInfoLabel = new Label();
        storageInfoLabel.style.color = Color.white;
        storageInfoLabel.style.marginBottom = 8f;

        storageGrid = new VisualElement();
        storageGrid.style.flexDirection = FlexDirection.Row;
        storageGrid.style.flexWrap = Wrap.Wrap;

        storagePanel.Add(storageInfoLabel);
        storagePanel.Add(storageGrid);
        root.Add(storagePanel);

        RefreshStorageUI();
    }

    private void RefreshStorageUI()
    {
        if (storageGrid == null || storageInfoLabel == null)
            return;

        while (storageSlots.Count < CurrentStorageSlotCount)
        {
            var slot = new VisualElement();
            slot.style.width = 60f;
            slot.style.height = 60f;
            slot.style.marginRight = 4f;
            slot.style.marginBottom = 4f;
            slot.style.backgroundColor = new Color(0.2f, 0.2f, 0.2f, 1f);
            slot.style.borderTopWidth = slot.style.borderRightWidth = slot.style.borderBottomWidth = slot.style.borderLeftWidth = 1f;
            slot.style.borderTopColor = slot.style.borderRightColor = slot.style.borderBottomColor = slot.style.borderLeftColor = new Color(0.4f, 0.4f, 0.4f, 1f);
            storageSlots.Add(slot);
            storageSlotStates[slot] = new SlotState();
        }

        while (storageSlots.Count > CurrentStorageSlotCount)
        {
            var slot = storageSlots[storageSlots.Count - 1];
            storageSlots.RemoveAt(storageSlots.Count - 1);
            storageSlotStates.Remove(slot);
        }

        storageInfoLabel.text = $"Хранилище: {GetStorageUsedSlotsCount()}/{CurrentStorageSlotCount}";

        storageGrid.Clear();
        for (int i = 0; i < storageSlots.Count; i++)
        {
            var slot = storageSlots[i];
            storageGrid.Add(slot);
        }
    }

    private int GetStorageUsedSlotsCount()
    {
        int used = 0;
        foreach (var pair in storageSlotStates)
            if (!pair.Value.IsEmpty) used++;
        return used;
    }

    public void OpenStorageWindow()
    {
        _isStorageOpen = true;
        ProtoPlayerController.ForceInventoryOpen(true);
        SetStoragePanelVisible(true);
        RefreshStorageUI();
    }

    private void SetStoragePanelVisible(bool isVisible)
    {
        if (storagePanel == null)
            return;

        storagePanel.style.display = isVisible ? DisplayStyle.Flex : DisplayStyle.None;
    }

    private void EnsureShopUI()
    {
        if (root == null || shopPanel != null)
            return;

        shopPanel = new VisualElement { name = "shop-panel" };
        shopPanel.style.position = Position.Absolute;
        shopPanel.style.left = 20f;
        shopPanel.style.top = 20f;
        shopPanel.style.flexDirection = FlexDirection.Column;
        shopPanel.style.width = 340f;
        shopPanel.style.paddingLeft = 12f;
        shopPanel.style.paddingRight = 12f;
        shopPanel.style.paddingTop = 12f;
        shopPanel.style.paddingBottom = 12f;
        shopPanel.style.backgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.95f);
        shopPanel.style.borderTopLeftRadius = 8f;
        shopPanel.style.borderTopRightRadius = 8f;
        shopPanel.style.borderBottomLeftRadius = 8f;
        shopPanel.style.borderBottomRightRadius = 8f;

        shopInfoLabel = new Label("Магазин");
        shopInfoLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
        shopInfoLabel.style.color = Color.white;
        shopInfoLabel.style.marginBottom = 6f;

        shopUpgradeStateLabel = new Label();
        shopUpgradeStateLabel.style.color = Color.white;
        shopUpgradeStateLabel.style.whiteSpace = WhiteSpace.Normal;
        shopUpgradeStateLabel.style.marginBottom = 8f;

        shopBuyButton = new Button(TryBuyInventorySlotsUpgrade);
        shopBuyButton.style.marginTop = 4f;

        shopStorageUpgradeStateLabel = new Label();
        shopStorageUpgradeStateLabel.style.color = Color.white;
        shopStorageUpgradeStateLabel.style.whiteSpace = WhiteSpace.Normal;
        shopStorageUpgradeStateLabel.style.marginTop = 10f;

        shopStorageBuyButton = new Button(TryBuyStorageSlotsUpgrade);
        shopStorageBuyButton.style.marginTop = 4f;

        shopPanel.Add(shopInfoLabel);
        shopPanel.Add(shopUpgradeStateLabel);
        shopPanel.Add(shopBuyButton);
        shopPanel.Add(shopStorageUpgradeStateLabel);
        shopPanel.Add(shopStorageBuyButton);
        root.Add(shopPanel);

        RefreshShopUI();
    }

    private int GetCurrentUpgradePrice()
    {
        return ShopBasePrice + purchasedSlotUpgrades * ShopPriceStep;
    }

    private void TryBuyInventorySlotsUpgrade()
    {
        if (purchasedSlotUpgrades >= ShopMaxUpgrades)
        {
            RefreshShopUI();
            return;
        }

        int price = GetCurrentUpgradePrice();
        float currentMoney = HUD.PersonalMoney;
        if (currentMoney < price)
        {
            RefreshShopUI();
            return;
        }

        HUD.AddPersonalMoney(-price);
        personalMoney = HUD.PersonalMoney;

        purchasedSlotUpgrades++;
        slotCount += ShopSlotUpgradeStep;

        SyncSlotVisuals();
        if (root != null)
            CollectSlots(root.Q<VisualElement>(inventoryRootName));

        RefreshShopUI();
        RefreshPersonalMoneyLabel();
    }

    private void RefreshShopUI()
    {
        if (shopUpgradeStateLabel == null || shopBuyButton == null)
            return;

        int upgradesLeft = ShopMaxUpgrades - purchasedSlotUpgrades;
        if (upgradesLeft <= 0)
        {
            shopUpgradeStateLabel.text =
                $"Улучшение инвентаря: куплено {ShopMaxUpgrades}/{ShopMaxUpgrades}\n" +
                $"Всего добавлено ячеек: {ShopMaxUpgrades * ShopSlotUpgradeStep}";
            shopBuyButton.text = "Максимум куплен";
            shopBuyButton.SetEnabled(false);
            return;
        }

        int price = GetCurrentUpgradePrice();
        shopUpgradeStateLabel.text =
            $"Улучшение инвентаря: куплено {purchasedSlotUpgrades}/{ShopMaxUpgrades}\n" +
            $"Добавляет +{ShopSlotUpgradeStep} ячейки";

        bool canAfford = HUD.PersonalMoney >= price;
        shopBuyButton.text = canAfford ? $"Купить (+{ShopSlotUpgradeStep}) за {price}" : $"Не хватает денег ({price})";
        shopBuyButton.SetEnabled(canAfford);

        RefreshStorageShopUI();
    }

    private void TryBuyStorageSlotsUpgrade()
    {
        if (purchasedStorageUpgrades >= StorageMaxUpgrades)
        {
            RefreshStorageShopUI();
            return;
        }

        int price = ShopBasePrice + purchasedStorageUpgrades * ShopPriceStep;
        if (HUD.PersonalMoney < price)
        {
            RefreshStorageShopUI();
            return;
        }

        HUD.AddPersonalMoney(-price);
        personalMoney = HUD.PersonalMoney;
        purchasedStorageUpgrades++;

        RefreshStorageUI();
        RefreshPersonalMoneyLabel();
        RefreshStorageShopUI();
    }

    private void RefreshStorageShopUI()
    {
        if (shopStorageUpgradeStateLabel == null || shopStorageBuyButton == null)
            return;

        if (purchasedStorageUpgrades >= StorageMaxUpgrades)
        {
            shopStorageUpgradeStateLabel.text = $"Хранилище: куплено {StorageMaxUpgrades}/{StorageMaxUpgrades}";
            shopStorageBuyButton.text = "Максимум куплен";
            shopStorageBuyButton.SetEnabled(false);
            return;
        }

        int price = ShopBasePrice + purchasedStorageUpgrades * ShopPriceStep;
        shopStorageUpgradeStateLabel.text = $"Улучшение хранилища: куплено {purchasedStorageUpgrades}/{StorageMaxUpgrades}\nДобавляет +{ShopSlotUpgradeStep} ячейки";
        bool canAfford = HUD.PersonalMoney >= price;
        shopStorageBuyButton.text = canAfford ? $"Купить хранилище (+{ShopSlotUpgradeStep}) за {price}" : $"Не хватает денег ({price})";
        shopStorageBuyButton.SetEnabled(canAfford);
    }

    public void OpenShopWindow()
    {
        _isShopOpen = true;
        ProtoPlayerController.ForceInventoryOpen(true);
        SetShopPanelVisible(true);
        RefreshShopUI();
    }

    private void SetShopPanelVisible(bool isVisible)
    {
        if (shopPanel == null)
            return;

        shopPanel.style.display = isVisible ? DisplayStyle.Flex : DisplayStyle.None;
    }

    public void OpenQuotaWindow()
    {
        _isQuotaOpen = true;
        ProtoPlayerController.ForceInventoryOpen(true);
        SetQuotaPanelVisible(true);
        RefreshQuotaInfo();
    }

    private void OnInventoryStateChanged(bool isOpen)
    {
        ApplyVisibility(isOpen);
        SetQuotaPanelVisible(isOpen && _isQuotaOpen);
        SetShopPanelVisible(isOpen && _isShopOpen);
        SetStoragePanelVisible(isOpen && _isStorageOpen);
        RefreshQuotaInfo();
        RefreshShopUI();
    }

    private void ApplyVisibility(bool isVisible, bool force = false)
    {
        if (!force && _isVisible == isVisible)
            return;

        _isVisible = isVisible;

        if (!isVisible)
            RemoveContextMenu();

        if (inventoryPanel == null)
            return;

        inventoryPanel.style.display = isVisible ? DisplayStyle.Flex : DisplayStyle.None;
    }

    private void SetQuotaPanelVisible(bool isVisible)
    {
        if (quotaPanel == null)
            return;

        quotaPanel.style.display = isVisible ? DisplayStyle.Flex : DisplayStyle.None;
    }

    private void LateUpdate()
    {
        if (_isQuotaOpen && !ProtoPlayerController.IsInventoryOpen)
            _isQuotaOpen = false;

        if (_isShopOpen && !ProtoPlayerController.IsInventoryOpen)
            _isShopOpen = false;

        if (_isStorageOpen && !ProtoPlayerController.IsInventoryOpen)
            _isStorageOpen = false;

        if (_isQuotaOpen)
            RefreshQuotaInfo();

        if (_isShopOpen)
            RefreshShopUI();
    }
}
