using UnityEngine;

public abstract class AbstractVillage : MonoBehaviour
{
    public abstract Transform[] GetDots();
    public abstract Transform ReturnDots(int g);
    public abstract Transform GetBeds(int b);
    public abstract void ReturnBeds(int c);
    public abstract Transform GetBar(int d);
}
