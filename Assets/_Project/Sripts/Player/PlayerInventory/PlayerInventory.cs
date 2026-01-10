using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class PlayerInventory : MonoBehaviour
{
    [Serializable]
    public struct SlotConfig
    {
        public string id;          // MUST match UXML name (например "weapon-slot")
        public ItemKind acceptKind;
    }

    public static PlayerInventory Instance { get; private set; }
    public event Action OnChanged;

    [Header("Backpack size")]
    [SerializeField] private int width = 6;
    [SerializeField] private int height = 4;

    [Header("Slots")]
    [SerializeField] private SlotConfig[] slotConfigs =
    {
        new SlotConfig { id = "weapon-slot", acceptKind = ItemKind.Weapon }
    };

    private Backpack _backpack;
    public Backpack Backpack => _backpack;

    private readonly Dictionary<string, SingleSlot> _slots = new();
    public IReadOnlyDictionary<string, SingleSlot> Slots => _slots;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        _backpack = new Backpack(width, height);

        _slots.Clear();
        if (slotConfigs == null || slotConfigs.Length == 0)
        {
            _slots["weapon-slot"] = new SingleSlot(new ItemKindRule(ItemKind.Weapon));
        }
        else
        {
            for (int i = 0; i < slotConfigs.Length; i++)
            {
                var c = slotConfigs[i];
                var id = c.id?.Trim();              
                if (string.IsNullOrEmpty(id)) continue;

                _slots[id] = new SingleSlot(new ItemKindRule(c.acceptKind));
            }
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ===== Add into backpack =====
    public bool TryAdd(ItemDefinition def, out Vector2Int pos, out Backpack.AddFailReason reason)
    {
        var item = new ItemInstance(def);
        bool ok = _backpack.TryAdd(item, out pos, out reason);
        if (ok) OnChanged?.Invoke();
        return ok;
    }

    public void AddItem(ItemDefinition def) => TryAdd(def, out _, out _);

    // ===== Drag: backpack =====
    public bool TryPickUp(int itemId, out ItemInstance item, out Backpack.ItemView view)
    {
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

    // ===== Slots API =====
    public ItemInstance GetSlotItem(string slotId)
        => _slots.TryGetValue(slotId, out var s) ? s.Item : null;

    public bool CanPutToSlot(string slotId, ItemInstance item)
        => _slots.TryGetValue(slotId, out var s) && s.CanAccept(item);

    public bool TryTakeFromSlot(string slotId, out ItemInstance item)
    {
        item = null;
        if (!_slots.TryGetValue(slotId, out var s)) return false;
        if (!s.HasItem) return false;

        item = s.Take();
        OnChanged?.Invoke();
        return true;
    }

    public bool TryPutToSlot(string slotId, ItemInstance item, out ItemInstance swappedOut)
    {
        swappedOut = null;
        if (!_slots.TryGetValue(slotId, out var s)) return false;

        bool ok;
        if (!s.HasItem) ok = s.TryPut(item);
        else ok = s.TrySwap(item, out swappedOut);

        if (ok) OnChanged?.Invoke();
        return ok;
    }
}
