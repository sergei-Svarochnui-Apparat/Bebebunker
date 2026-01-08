using System;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerInventory_2 : MonoBehaviour
{
    [SerializeField] UIDocument uiDocument;
    
    [Header("For Test")]
    public int StartWidth;
    public int StartHeight;
    
    public static PlayerInventory_2 Instance { get; private set; }
    
    public PlayerBackpack Backpack => _playerBackpack;
    public InventoryUIController UIController => _inventoryUIController;
    
    private PlayerBackpack _playerBackpack;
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
        
        _playerBackpack = new PlayerBackpack(6,3);
        _drawBackpack = new DrawBackpack();
        _inventoryUIController = new InventoryUIController(uiDocument);
    }

    public void Start()
    {
        _drawBackpack.Init(uiDocument);
        _drawBackpack.RebuildCells(StartWidth, StartHeight);
        _drawBackpack.Bind(_playerBackpack);
        
        _playerBackpack.Resize(StartWidth, StartHeight);
        _inventoryUIController.TryInit();
    }

    public void TakeItem(Valuables valuables)
    {
        if (valuables == null) return;

        if (_playerBackpack.TryFindPlace(valuables.Width, valuables.Height, out int x, out int y))
        {
            _playerBackpack.PlaceRectAt(x, y, valuables.Width, valuables.Height);
            _drawBackpack.DrawItem(valuables, x, y);
            Debug.Log($"Added {valuables.name} at ({x},{y})\n{_playerBackpack.Draw()}");
        }
        else
        {
            Debug.Log($"No space for {valuables.name} ({valuables.Width}x{valuables.Height})");
        }
    }
    
}