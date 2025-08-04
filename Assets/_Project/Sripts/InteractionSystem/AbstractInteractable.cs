using UnityEngine;

public abstract class AbstractInteractable : MonoBehaviour
{

    public abstract void OnInteract();
    public abstract void ShowUI();
    public abstract void HideUI();

}
