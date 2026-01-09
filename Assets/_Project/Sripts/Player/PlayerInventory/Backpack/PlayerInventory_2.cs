using System;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerInventory_2 : MonoBehaviour
{
    [SerializeField] UIDocument uiDocument;
    [SerializeField] private BackpackDefinition currentBackpackDef;
    private PlayerBackpack _runtimeBackpack;
    
    public static PlayerInventory_2 Instance { get; private set; }
    
    public InventoryUIController UIController => _inventoryUIController;
    public BackpackDefinition CurrentBackpackDef => currentBackpackDef;
    
    private DrawBackpack _drawBackpack;
    private InventoryUIController _inventoryUIController;
    

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        
        _drawBackpack = new DrawBackpack();
        _inventoryUIController = new InventoryUIController(uiDocument);
        _inventoryUIController.TryInit();
        _drawBackpack.Init(uiDocument);
    }

    public void Start()
    {
        _inventoryUIController.SetBackpackSlot(currentBackpackDef);
        
        if (currentBackpackDef == null)
        {
            _inventoryUIController.ShowBackpack(false);
            _runtimeBackpack = null;
            
            return;
        }
        
        _inventoryUIController.ShowBackpack(true);
        SwapBackpack();
    }

    public void SwapBackpack()
    {
        if (currentBackpackDef == null)
        {
            _runtimeBackpack = null;
            _inventoryUIController.ShowBackpack(false);
            _inventoryUIController.SetBackpackSlot(null);
            
            return;
        }

        _runtimeBackpack = new PlayerBackpack(maxWidth: 16, maxHeight: 16);
        _runtimeBackpack.Resize(currentBackpackDef.Width, currentBackpackDef.Height);
        
        _drawBackpack.RebuildCells(_runtimeBackpack.Width, _runtimeBackpack.Height);
        _drawBackpack.Bind(_runtimeBackpack);
    }
    
    public void EquipBackpack(BackpackDefinition def)
    {
        if (def == null) return;
        
        currentBackpackDef = def;
        
        _inventoryUIController.SetBackpackSlot(def);
        _inventoryUIController.ShowBackpack(true);
        
        SwapBackpack();

        Debug.Log($"Equipped backpack: {def.name} ({def.Width}x{def.Height})");
    }
    
    public void UnEquipBackpack()
    {
        currentBackpackDef = null;
        
        SwapBackpack();

        Debug.Log("Backpack unequipped");
    }
    
    
    private void AddToGrid(Valuables valuables)
    {
        if (valuables == null) return;

        if (_runtimeBackpack == null)
        {
            Debug.Log("No backpack equipped.");
            return;
        }

        if (_runtimeBackpack.TryFindPlace(valuables.Width, valuables.Height, out int x, out int y))
        {
            _runtimeBackpack.PlaceRectAt(x, y, valuables.Width, valuables.Height);
            _drawBackpack.DrawItem(valuables, x, y);
            Debug.Log($"Added {valuables.name} at ({x},{y})\n{_runtimeBackpack.Draw()}");
        }
        else
        {
            Debug.Log($"No space for {valuables.name} ({valuables.Width}x{valuables.Height})");
        }
    }

    public void TakeItem(ItemDef item)
    {
        if (item == null) return;

        if (item is BackpackDefinition backpack)
        {
            EquipBackpack(backpack);
            return;
        }
        
        if (item is Valuables valuables)
        {
            AddToGrid(valuables);
            return;
        }
        Debug.LogWarning($"Unknown ItemDef type: {item.GetType().Name}");
    }
    
}