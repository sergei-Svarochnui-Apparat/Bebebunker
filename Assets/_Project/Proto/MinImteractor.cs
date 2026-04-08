using UnityEngine;

public class MinImteractor : MonoBehaviour
{
    [SerializeField] private ItemData itemData;
    [SerializeField] private int amount = 1;

    public void Select()
    {
        if (itemData != null)
            Debug.Log($"Selected: {itemData.itemName}");
        else
            Debug.Log("Selected, but ItemData is null");
    }

    public void Deselect()
    {
        if (itemData != null)
            Debug.Log($"Deselected: {itemData.itemName}");
        else
            Debug.Log("Deselected, but ItemData is null");
    }

    public void Interact()
    {
        if (itemData == null)
        {
            Debug.LogWarning($"{gameObject.name}: ItemData не назначен.");
            return;
        }

        if (MinInventory.Instance == null)
        {
            Debug.LogWarning("MinInventory.Instance не найден в сцене.");
            return;
        }

        bool added = MinInventory.Instance.AddItem(itemData, amount);

        if (!added)
        {
            Debug.Log("Инвентарь заполнен, предмет не влез полностью.");
            return;
        }

        Debug.Log($"Поднят предмет: {itemData.itemName} x{amount}");
        Destroy(gameObject);
    }
}