using UnityEngine;

public class SimpleQuota : MonoBehaviour, IProtoInteractable
{
    public void Select()
    {
    }

    public void Deselect()
    {
    }

    public bool Interact()
    {
        if (SimpleGridInventoryUI.Instance == null)
            return false;

        SimpleGridInventoryUI.Instance.OpenQuotaWindow();
        return true;
    }
}
