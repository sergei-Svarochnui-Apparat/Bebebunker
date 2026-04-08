using System.Collections.Generic;
using UnityEngine;

public class MinInventoryUI : MonoBehaviour
{
    [Header("Visibility")]
    [SerializeField] private CanvasGroup inventoryCanvasGroup;

    [Header("References")]
    [SerializeField] private RectTransform gridParent;
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private MinDraggedItemUI draggedItemUI;

    [Header("Grid Size")]
    [SerializeField] private int columns = 5;
    [SerializeField] private int rows = 4;

    [Header("Cell Layout")]
    [SerializeField] private Vector2 cellSize = new Vector2(80, 80);
    [SerializeField] private Vector2 spacing = new Vector2(10, 10);
    [SerializeField] private Vector2 startOffset = Vector2.zero;

    private readonly List<MinInventorySlotUI> _slotUIs = new();

    private int _hoveredSlotIndex = -1;
    private bool _isDragging;
    private int _dragSourceIndex = -1;

    private MinInventory Inventory => MinInventory.Instance;

    private void Awake()
    {
        if (inventoryCanvasGroup == null)
            inventoryCanvasGroup = GetComponent<CanvasGroup>();

        SetVisible(false);
    }

    private void OnEnable()
    {
        ProtoPlayerController.OnInventoryStateChanged += HandleInventoryStateChanged;

        if (Inventory != null)
            Inventory.OnInventoryChanged += RefreshUI;
    }

    private void OnDisable()
    {
        ProtoPlayerController.OnInventoryStateChanged -= HandleInventoryStateChanged;

        if (Inventory != null)
            Inventory.OnInventoryChanged -= RefreshUI;
    }

    private void Start()
    {
        GenerateGrid();
        SetVisible(ProtoPlayerController.IsInventoryOpen);
        RefreshUI();
    }

    private void Update()
    {
        if (_isDragging && Input.GetMouseButtonUp(0))
            EndDrag();
    }

    private void HandleInventoryStateChanged(bool isOpen)
    {
        if (!isOpen)
            CancelDrag();

        SetVisible(isOpen);

        if (isOpen)
            RefreshUI();
    }

    private void SetVisible(bool visible)
    {
        if (inventoryCanvasGroup == null)
            return;

        inventoryCanvasGroup.alpha = visible ? 1f : 0f;
        inventoryCanvasGroup.blocksRaycasts = visible;
        inventoryCanvasGroup.interactable = visible;
    }

    public void GenerateGrid()
    {
        if (gridParent == null)
        {
            Debug.LogError("MinInventoryUI: Grid Parent не назначен.");
            return;
        }

        if (slotPrefab == null)
        {
            Debug.LogError("MinInventoryUI: Slot Prefab не назначен.");
            return;
        }

        ClearGrid();

        int totalSlots = columns * rows;

        for (int i = 0; i < totalSlots; i++)
        {
            GameObject slotObj = Instantiate(slotPrefab, gridParent);
            slotObj.name = $"Slot_{i}";

            RectTransform rect = slotObj.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchorMin = new Vector2(0, 1);
                rect.anchorMax = new Vector2(0, 1);
                rect.pivot = new Vector2(0, 1);
                rect.sizeDelta = cellSize;

                int x = i % columns;
                int y = i / columns;

                float posX = startOffset.x + x * (cellSize.x + spacing.x);
                float posY = startOffset.y - y * (cellSize.y + spacing.y);

                rect.anchoredPosition = new Vector2(posX, posY);
            }

            MinInventorySlotUI slotUI = slotObj.GetComponent<MinInventorySlotUI>();
            if (slotUI == null)
            {
                Debug.LogError($"MinInventoryUI: у slotPrefab '{slotPrefab.name}' отсутствует MinInventorySlotUI на корневом объекте.");
                Destroy(slotObj);
                return;
            }

            slotUI.Init(this, i);
            _slotUIs.Add(slotUI);
        }

        ResizeParent();
    }

    public void BeginDrag(int slotIndex)
    {
        if (!ProtoPlayerController.IsInventoryOpen)
            return;

        if (_isDragging || Inventory == null || !Inventory.IsValidIndex(slotIndex))
            return;

        InventorySlotData slot = Inventory.Slots[slotIndex];

        if (slot.IsEmpty)
            return;

        _isDragging = true;
        _dragSourceIndex = slotIndex;

        if (draggedItemUI != null)
            draggedItemUI.Show(slot.item, slot.amount);

        RefreshUI();
    }

    public void EndDrag()
    {
        if (!_isDragging || Inventory == null)
            return;

        if (_hoveredSlotIndex != -1 && _hoveredSlotIndex != _dragSourceIndex)
            Inventory.MoveOrMerge(_dragSourceIndex, _hoveredSlotIndex);

        _isDragging = false;
        _dragSourceIndex = -1;

        if (draggedItemUI != null)
            draggedItemUI.Hide();

        RefreshUI();
    }

    private void CancelDrag()
    {
        _isDragging = false;
        _dragSourceIndex = -1;
        _hoveredSlotIndex = -1;

        if (draggedItemUI != null)
            draggedItemUI.Hide();

        RefreshUI();
    }

    public void SetHoveredSlot(int slotIndex)
    {
        _hoveredSlotIndex = slotIndex;
    }

    public void ClearHoveredSlot(int slotIndex)
    {
        if (_hoveredSlotIndex == slotIndex)
            _hoveredSlotIndex = -1;
    }

    public void RefreshUI()
    {
        if (Inventory == null)
            return;

        for (int i = 0; i < _slotUIs.Count; i++)
        {
            bool hideContent = _isDragging && i == _dragSourceIndex;

            if (i < Inventory.Slots.Length)
                _slotUIs[i].Refresh(Inventory.Slots[i], hideContent);
            else
                _slotUIs[i].Refresh(null, false);
        }
    }

    private void ClearGrid()
    {
        _slotUIs.Clear();

        for (int i = gridParent.childCount - 1; i >= 0; i--)
            Destroy(gridParent.GetChild(i).gameObject);
    }

    private void ResizeParent()
    {
        float width = columns * cellSize.x + (columns - 1) * spacing.x;
        float height = rows * cellSize.y + (rows - 1) * spacing.y;

        gridParent.sizeDelta = new Vector2(width, height);
    }
}
