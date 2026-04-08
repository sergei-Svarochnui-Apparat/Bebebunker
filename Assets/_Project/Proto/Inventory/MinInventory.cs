using UnityEngine;

public class MinInventory : MonoBehaviour
{
    public static MinInventory Instance { get; private set; }

    [SerializeField] private int inventorySize = 20;

    private InventorySlotData[] _slots;

    public InventorySlotData[] Slots => _slots;
    public int InventorySize => inventorySize;

    public System.Action OnInventoryChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        _slots = new InventorySlotData[inventorySize];

        for (int i = 0; i < _slots.Length; i++)
        {
            _slots[i] = new InventorySlotData();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public bool AddItem(ItemData itemData, int amount = 1)
    {
        if (itemData == null || amount <= 0)
            return false;

        int leftToAdd = amount;

        if (itemData.isStackable)
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                InventorySlotData slot = _slots[i];

                if (slot.item == itemData && slot.amount < itemData.maxStack)
                {
                    int freeSpace = itemData.maxStack - slot.amount;
                    int addAmount = Mathf.Min(freeSpace, leftToAdd);

                    slot.amount += addAmount;
                    leftToAdd -= addAmount;

                    if (leftToAdd <= 0)
                    {
                        OnInventoryChanged?.Invoke();
                        return true;
                    }
                }
            }
        }

        for (int i = 0; i < _slots.Length; i++)
        {
            InventorySlotData slot = _slots[i];

            if (slot.IsEmpty)
            {
                int addAmount = itemData.isStackable
                    ? Mathf.Min(itemData.maxStack, leftToAdd)
                    : 1;

                slot.Set(itemData, addAmount);
                leftToAdd -= addAmount;

                if (leftToAdd <= 0)
                {
                    OnInventoryChanged?.Invoke();
                    return true;
                }
            }
        }

        OnInventoryChanged?.Invoke();
        return false;
    }

    public void MoveOrMerge(int fromIndex, int toIndex)
    {
        if (!IsValidIndex(fromIndex) || !IsValidIndex(toIndex) || fromIndex == toIndex)
            return;

        InventorySlotData from = _slots[fromIndex];
        InventorySlotData to = _slots[toIndex];

        if (from.IsEmpty)
            return;

        if (to.IsEmpty)
        {
            to.Set(from.item, from.amount);
            from.Clear();
            OnInventoryChanged?.Invoke();
            return;
        }

        if (from.item == to.item && from.item.isStackable)
        {
            int maxStack = from.item.maxStack;
            int total = from.amount + to.amount;

            if (total <= maxStack)
            {
                to.amount = total;
                from.Clear();
            }
            else
            {
                to.amount = maxStack;
                from.amount = total - maxStack;
            }

            OnInventoryChanged?.Invoke();
            return;
        }

        ItemData tempItem = to.item;
        int tempAmount = to.amount;

        to.item = from.item;
        to.amount = from.amount;

        from.item = tempItem;
        from.amount = tempAmount;

        OnInventoryChanged?.Invoke();
    }

    public bool IsValidIndex(int index)
    {
        return index >= 0 && index < _slots.Length;
    }
}