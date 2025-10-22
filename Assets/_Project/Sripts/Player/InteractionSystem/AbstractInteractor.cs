using UnityEngine;

public abstract class AbstractInteractor : MonoBehaviour
{
    public abstract void Select();
    public abstract void Deselect();
    public abstract void Interact();

}
