using System;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance { get; private set; }
    
    [Header("Backpack size")]
    [SerializeField] private int width = 6;
    [SerializeField] private int height = 4;
    
    [Header("Item definitions")]
    [SerializeField] private ItemDefinition apple; 
    [SerializeField] private ItemDefinition meds;  
    [SerializeField] private ItemDefinition rifle; 
    
    private Backpack _backpack;
    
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
    


    private void Start()
    {
        /*Debug.Log("=== Empty ===\n" + _backpack.ToMatrix01String(withHeader:false));

        var r1 = new ItemInstance(rifle);
        var r2 = new ItemInstance(rifle); // второй такой же, чтобы выбить NoSpace
        var m  = new ItemInstance(meds);
        var a  = new ItemInstance(apple);

        TryAddWithLog(r1);
        TryAddWithLog(m);

        Debug.Log("=== After add ===\n" + _backpack.ToMatrix01String(withHeader:false));

        // Попробуем добавить ещё один крупный предмет, который может не влезть
        TryAddWithLog(r2);

        Debug.Log("=== After trying add second rifle ===\n" + _backpack.ToMatrix01String(withHeader:false));
        _backpack.RemoveById(1);
        Debug.Log("=== After remove ===\n" + _backpack.ToMatrix01String(withHeader:false));
        TryAddWithLog(m);
        TryAddWithLog(a);
        Debug.Log("=== After trying add  ===\n" + _backpack.ToMatrix01String(withHeader:false));*/

    }
    
    private void TryAddWithLog(ItemInstance item)
    {
        if (_backpack.TryAdd(item, out var pos, out Backpack.AddFailReason reason))
        {
            Debug.Log($"Added {item.Def.itemName} at {pos}");
        }
        else
        {
            Debug.LogWarning($"FAILED to add {item.Def.itemName} ({item.Def.width}x{item.Def.height}): {reason}");
        }
    }

    public void AddItem(ItemDefinition item)
    {
        var newItem = new ItemInstance(item);
        TryAddWithLog(newItem);
        Debug.Log("=== After trying add ===\n" + _backpack.ToMatrix01String(withHeader:false));
    }
}
