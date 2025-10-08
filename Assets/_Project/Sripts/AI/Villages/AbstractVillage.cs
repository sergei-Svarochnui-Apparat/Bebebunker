using UnityEngine;

public abstract class AbstractVillage : MonoBehaviour
{
    public abstract Transform GetDots(int a);
    public abstract Transform GetBeds(int b);
    public abstract void ReturnBeds();
    public abstract Transform GetBar(int d);
}
