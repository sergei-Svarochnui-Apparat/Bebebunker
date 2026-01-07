using System;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance { get; private set; }
    public event Action OnChanged;

    [Header("Backpack size")]
    [SerializeField] private int width = 6;
    [SerializeField] private int height = 4;

    private Backpack _backpack;
    public Backpack Backpack => _backpack;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        _backpack = new Backpack(width, height);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public bool TryAdd(ItemDefinition def, out Vector2Int pos, out Backpack.AddFailReason reason)
    {
        var newItem = new ItemInstance(def);
        bool ok = _backpack.TryAdd(newItem, out pos, out reason);
        if (ok) OnChanged?.Invoke();
        return ok;
    }

    public bool Remove(int itemId)
    {
        bool ok = _backpack.RemoveById(itemId);
        if (ok) OnChanged?.Invoke();
        return ok;
    }

    // ===== Drag API =====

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
}