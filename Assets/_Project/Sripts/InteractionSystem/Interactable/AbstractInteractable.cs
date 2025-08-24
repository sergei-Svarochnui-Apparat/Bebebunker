using UnityEngine;

public abstract class AbstractInteractable : MonoBehaviour
{

    public abstract void OnInteract();
    public abstract void ShowUI();
    public abstract void HideUI();

    public virtual void OnTakeUseInteractable()
    {
        Debug.Log("OnUseInteractable");
    }
    public virtual void OnUnUseInteractable()
    {
        Debug.Log("OnUseInteractable");
    }
}
