using UnityEngine;

public abstract class AbstractInteractable : MonoBehaviour
{

    private void Start()
    {
        TimeOfYear.StartDay += DestroyObject;
    }
    public abstract void OnInteract();
    public abstract void ShowUI();
    public abstract void HideUI();
    private void DestroyObject()
    {
        Destroy(gameObject);
    }
    private void OnDestroy()
    {
        TimeOfYear.StartDay -= DestroyObject;
    }
}
