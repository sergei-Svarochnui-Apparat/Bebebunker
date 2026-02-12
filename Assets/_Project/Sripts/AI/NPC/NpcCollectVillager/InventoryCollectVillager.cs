using UnityEngine;
using System.Collections.Generic;
public class InventoryCollectVillager : MonoBehaviour
{
    [Header("Инвентарь NPC")]
    public int MaxQuantityIndex; //Сколько items должен быть инвентарь
    public List<Subject> InventoryNpc;
    [HideInInspector] public StorageItems StrItems;
    [HideInInspector] public Transform Base;
    private ItemForGroundInteractable _Item;

    private void Start()
    {
        InventoryNpc = new List<Subject>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out ItemForGroundInteractable Item) && InventoryNpc.Count < MaxQuantityIndex)
        {
            _Item = Item;
            InventoryNpc.Add(_Item._subject);
            Destroy(other.gameObject);
        }
    }
}
