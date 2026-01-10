using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerInventory_2 : MonoBehaviour
{
    [SerializeField] UIDocument uiDocument;
    [SerializeField] private BackpackDefinition currentBackpackDef;
    private PlayerBackpack _runtimeBackpack;
    
    private PlayerBackpack _pocket1;
    private PlayerBackpack _pocket2;
    
    public static PlayerInventory_2 Instance { get; private set; }
    
    public InventoryUIController UIController => _inventoryUIController;
    public BackpackDefinition CurrentBackpackDef => currentBackpackDef;
    
    private DrawBackpack _drawBackpack;
    private DrawBackpack _drawPocket1;
    private DrawBackpack _drawPocket2;

    
    private InventoryUIController _inventoryUIController;
    
    public struct BackpackSavedItem
    {
        public Valuables def;
        public int x;
        public int y;
    }

    private readonly List<BackpackSavedItem> _equippedBackpackItems = new();
    

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        
        _drawBackpack = new DrawBackpack();
        _drawPocket1 = new DrawBackpack();
        _drawPocket2 = new DrawBackpack();
        
        _inventoryUIController = new InventoryUIController(uiDocument);
        _inventoryUIController.TryInit();
        _drawBackpack.Init(uiDocument, "backpack-root", "cells", "items-layer");

        _pocket1 = new PlayerBackpack(1, 2);
        _pocket2 = new PlayerBackpack(1, 2);
        
        _pocket1.Resize(1, 2);
        _pocket2.Resize(1, 2);
        
        _drawPocket1.Init(uiDocument, "pocket1-root", "pocket1-cells", "pocket1-items-layer");
        _drawPocket2.Init(uiDocument, "pocket2-root", "pocket2-cells", "pocket2-items-layer");
        
        _drawPocket1.RebuildCells(1, 2);
        _drawPocket2.RebuildCells(1, 2);
        
        _drawPocket1.Bind(_pocket1);
        _drawPocket2.Bind(_pocket2);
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

    private void SwapBackpack()
    {
        if (currentBackpackDef == null)
        {
            _runtimeBackpack = null;
            
            _drawBackpack.Bind(null);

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
        var backpack = Instantiate(currentBackpackDef.BackpackPrefab, transform.position + 1 * Vector3.up, Quaternion.identity);
        currentBackpackDef = null;
        
        SwapBackpack();
        
        if (backpack.TryGetComponent(out BackpackObj backpackObj))
        {
            backpackObj.UpdateList(_drawBackpack.ExportSaved());
        }
        
        _equippedBackpackItems.Clear();
        
        Debug.Log("Backpack unequipped");
    }
    
    
    private void AddToGrid(Valuables valuables)
    {
        if (valuables == null) return;

        if (TryAddToContainer(_runtimeBackpack, _drawBackpack, valuables, out int x, out int y))
        {
            _equippedBackpackItems.Add(new BackpackSavedItem { def = valuables, x = x, y = y });
            
            return;
        }
        if (TryAddToContainer(_pocket1, _drawPocket1, valuables)) return;
        if (TryAddToContainer(_pocket2, _drawPocket2, valuables)) return;

        Debug.Log(_runtimeBackpack != null
            ? $"No space anywhere for {valuables.name} ({valuables.Width}x{valuables.Height})"
            : $"No pockets space for {valuables.name} ({valuables.Width}x{valuables.Height})");
    }

    public void TakeItem(ItemDef item)
    {
        if (item == null) return;
        /*
        if (item is BackpackDefinition backpack)
        {
            EquipBackpack(backpack);
            return;
        }*/
        
        if (item is Valuables valuables)
        {
            AddToGrid(valuables);
            return;
        }
        Debug.LogWarning($"Unknown ItemDef type: {item.GetType().Name}");
    }

    public void PickupWorldBackpack(BackpackDefinition def, List<BackpackSavedItem> saved)
    {
        if (def == null) return;
        
        if (currentBackpackDef != null)
            UnEquipBackpack();

        EquipBackpack(def);
        
        if (_runtimeBackpack == null) return;
        
        _equippedBackpackItems.Clear();
        
        _runtimeBackpack.ClearAllRows(); 

        _drawBackpack.ClearView(); 

        if (saved == null || saved.Count == 0)
            return;
        
        for (int i = 0; i < saved.Count; i++)
        {
            var s = saved[i];
            if (s.def == null) continue;
            
            if (_runtimeBackpack.CanPlace(s.x, s.y, s.def.Width, s.def.Height))
            {
                _runtimeBackpack.PlaceRectAt(s.x, s.y, s.def.Width, s.def.Height);
                _drawBackpack.DrawItem(s.def, s.x, s.y);

                _equippedBackpackItems.Add(s);
            }
            else
            {
                if (TryAddToContainer(_runtimeBackpack, _drawBackpack, s.def, out int x, out int y))
                    _equippedBackpackItems.Add(new BackpackSavedItem { def = s.def, x = x, y = y });
                print("grid");
            }
        }
    }

    private bool TryAddToContainer(PlayerBackpack container, DrawBackpack view, Valuables v)
    {
        if (container == null || view == null || v == null) return false;
        
        if (v.Width > container.Width || v.Height > container.Height)
            return false;

        if (!container.TryFindPlace(v.Width, v.Height, out int x, out int y))
            return false;

        container.PlaceRectAt(x, y, v.Width, v.Height);
        view.DrawItem(v, x, y);

        Debug.Log($"Added {v.name} to {container.Width}x{container.Height} at ({x},{y})\n{container.Draw()}");
        return true;
    }
    
    private bool TryAddToContainer(PlayerBackpack container, DrawBackpack view, Valuables v, out int placedX, out int placedY)
    {
        placedX = -1;
        placedY = -1;
        
        if (container == null || view == null || v == null) return false;
        
        if (v.Width > container.Width || v.Height > container.Height)
            return false;

        if (!container.TryFindPlace(v.Width, v.Height, out int x, out int y))
            return false;

        container.PlaceRectAt(x, y, v.Width, v.Height);
        view.DrawItem(v, x, y);
        
        placedX = x;
        placedY = y;

        Debug.Log($"Added {v.name} to {container.Width}x{container.Height} at ({x},{y})\n{container.Draw()}");
        return true;
    }
    
}