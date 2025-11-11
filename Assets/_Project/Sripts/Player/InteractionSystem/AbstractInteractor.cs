using UnityEngine;

public abstract class AbstractInteractor : MonoBehaviour
{
    public abstract void Select();
    public abstract void Deselect();
    public virtual void InteractTap() {}
    public virtual void InteractHoldCompleted() {}
    public virtual void HoldBegin(float duration) {}
    public virtual void HoldUpdate(float t01) {}
    public virtual void HoldCancel() {}
}
