using UnityEngine;

public abstract class AbstractSimpleInteractor : MonoBehaviour
{
    public virtual void Select()
    {
    }

    public virtual void Deselect()
    {
    }

    public abstract bool Interact();
}
