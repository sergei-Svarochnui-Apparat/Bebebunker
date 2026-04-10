using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class SimpleGridInventoryUI : MonoBehaviour
{
    [Header("Links")]
    [SerializeField] private UIDocument uiDocument;

    [Header("Item Icons")]
    [SerializeField] private Texture2D knifeIcon;
    [SerializeField] private Texture2D bandageIcon;
    [SerializeField] private Texture2D ammoIcon;

    private VisualElement root;
    private List<VisualElement> slots = new();
    private List<VisualElement> items = new();

    private VisualElement draggedItem;
    private VisualElement sourceSlot;
    private Vector2 pointerOffset;
    private int activePointerId = -1;
    private bool isDragging;

    private void OnEnable()
    {
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        root = uiDocument.rootVisualElement;
        VisualElement inventoryRoot = root.Q<VisualElement>("inventory-root");

        if (inventoryRoot == null)
        {
            Debug.LogError("Не найден inventory-root.");
            return;
        }

        slots = inventoryRoot.Query<VisualElement>(className: "slot").ToList();
        items = inventoryRoot.Query<VisualElement>(className: "item").ToList();

        SetupItemIcons();
        RegisterItemCallbacks();
    }

    private void OnDisable()
    {
        UnregisterItemCallbacks();
    }

    private void SetupItemIcons()
    {
        VisualElement item0 = root.Q<VisualElement>("item0");
        VisualElement item1 = root.Q<VisualElement>("item1");
        VisualElement item2 = root.Q<VisualElement>("item2");

        if (item0 != null && knifeIcon != null)
            item0.style.backgroundImage = new StyleBackground(knifeIcon);

        if (item1 != null && bandageIcon != null)
            item1.style.backgroundImage = new StyleBackground(bandageIcon);

        if (item2 != null && ammoIcon != null)
            item2.style.backgroundImage = new StyleBackground(ammoIcon);
    }

    private void RegisterItemCallbacks()
    {
        foreach (var item in items)
        {
            item.RegisterCallback<PointerDownEvent>(OnItemPointerDown);
            item.RegisterCallback<PointerMoveEvent>(OnItemPointerMove);
            item.RegisterCallback<PointerUpEvent>(OnItemPointerUp);
        }
    }

    private void UnregisterItemCallbacks()
    {
        if (items == null)
            return;

        foreach (var item in items)
        {
            if (item == null)
                continue;

            item.UnregisterCallback<PointerDownEvent>(OnItemPointerDown);
            item.UnregisterCallback<PointerMoveEvent>(OnItemPointerMove);
            item.UnregisterCallback<PointerUpEvent>(OnItemPointerUp);
        }
    }

    private void OnItemPointerDown(PointerDownEvent evt)
    {
        if (evt.button != 0 || isDragging)
            return;

        draggedItem = (VisualElement)evt.currentTarget;
        sourceSlot = draggedItem.parent;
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
        if (!isDragging || draggedItem != evt.currentTarget)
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

        ResetDraggedItemStyle(itemToPlace);

        if (targetSlot == null)
        {
            oldSlot.Add(itemToPlace);
            return;
        }

        if (targetSlot == oldSlot)
        {
            oldSlot.Add(itemToPlace);
            return;
        }

        VisualElement targetItem = targetSlot.Q<VisualElement>(className: "item");

        if (targetItem == null)
        {
            targetSlot.Add(itemToPlace);
            return;
        }

        targetItem.RemoveFromHierarchy();
        oldSlot.Add(targetItem);
        targetSlot.Add(itemToPlace);
    }

    private void ResetDraggedItemStyle(VisualElement item)
    {
        item.pickingMode = PickingMode.Position;
        item.style.position = Position.Relative;
        item.style.left = StyleKeyword.Null;
        item.style.top = StyleKeyword.Null;
        item.style.width = StyleKeyword.Null;
        item.style.height = StyleKeyword.Null;
        item.style.opacity = 1f;
    }
}