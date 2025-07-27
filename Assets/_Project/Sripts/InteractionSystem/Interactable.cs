using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public abstract void ShowUI();
    public abstract void HideUI();
    public abstract void Interact(InventoryStrg inventory);
}
