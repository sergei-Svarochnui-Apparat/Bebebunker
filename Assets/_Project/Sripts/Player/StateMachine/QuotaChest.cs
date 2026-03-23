using System.Collections.Generic;
using UnityEngine;

public class QuotaChest : MonoBehaviour
{
    [SerializeField] private int width = 8;
    [SerializeField] private int height = 6;
    [SerializeField] private List<PlayerInventory_2.BackpackSavedItem> savedItems = new();

    public int Width => width;
    public int Height => height;
    public List<PlayerInventory_2.BackpackSavedItem> SavedItems => savedItems;
}