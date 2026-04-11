using NUnit.Framework.Interfaces;
using UnityEngine;

public abstract class AbstractSimpleInteractor : MonoBehaviour
{
    public abstract void Select();

    public abstract void Deselect();

    public abstract bool Interact();

}
