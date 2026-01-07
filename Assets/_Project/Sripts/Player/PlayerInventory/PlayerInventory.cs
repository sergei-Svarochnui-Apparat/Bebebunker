using System;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance { get; private set; }
    public event Action OnChanged;

    [Header("Backpack size")]
    [SerializeField] private int width = 6;
    [SerializeField] private int height = 4;

    [Header("Weapon slot accepts")]
    [SerializeField] private ItemKind weaponSlotKind = ItemKind.Weapon;

    private Backpack _backpack;
    public Backpack Backpack => _backpack;

    public SingleSlot WeaponSlot { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        _backpack = new Backpack(width, height);
        WeaponSlot = new SingleSlot(new ItemKindRule(weaponSlotKind));
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ===== Simple add =====
    public bool TryAdd(ItemDefinition def, out Vector2Int pos, out Backpack.AddFailReason reason)
    {
        var newItem = new ItemInstance(def);
        bool ok = _backpack.TryAdd(newItem, out pos, out reason);
        if (ok) OnChanged?.Invoke();
        return ok;
    }

    public void AddItem(ItemDefinition def)
    {
        TryAdd(def, out _, out _);
    }

    // ===== Drag API: backpack =====
    public bool TryPickUp(int itemId, out ItemInstance item, out Backpack.ItemView view)
    {
        item = null;
        view = default;

        bool ok = _backpack.TryExtract(itemId, out item, out view);
        if (ok) OnChanged?.Invoke();
        return ok;
    }

    public bool TryPlace(ItemInstance item, int col, int row, out Backpack.AddFailReason reason)
    {
        bool ok = _backpack.TryPlaceAt(item, col, row, out reason);
        if (ok) OnChanged?.Invoke();
        return ok;
    }

    // ===== Weapon slot API =====
    public bool CanPutToWeaponSlot(ItemInstance item)
    {
        return WeaponSlot != null && WeaponSlot.CanAccept(item);
    }

    public bool TryPutToWeaponSlot(ItemInstance item, out ItemInstance swappedOut)
    {
        swappedOut = null;
        if (WeaponSlot == null) return false;

        if (!WeaponSlot.HasItem)
        {
            bool ok = WeaponSlot.TryPut(item);
            if (ok) OnChanged?.Invoke();
            return ok;
        }

        bool swapped = WeaponSlot.TrySwap(item, out swappedOut);
        if (swapped) OnChanged?.Invoke();
        return swapped;
    }

    public bool TryTakeFromWeaponSlot(out ItemInstance item)
    {
        item = null;
        if (WeaponSlot == null || !WeaponSlot.HasItem) return false;

        item = WeaponSlot.Take();
        OnChanged?.Invoke();
        return true;
    }
}
