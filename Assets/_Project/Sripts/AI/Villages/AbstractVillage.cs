using UnityEngine;

public abstract class AbstractVillage : MonoBehaviour
{
    public abstract Transform[] GetDots();
    public abstract Transform GetBeds(int index);
    public abstract void ReturnBeds(int index);
    public abstract Transform GetBar(int index);
    public abstract void ReturnBar(int index);
    public abstract Transform GetSentimentsPoint(int index);
    public abstract void ReturnSentimentsPoint(int index);
    public abstract Transform[] GetValueblesDots();
    public abstract void ReturnValueblesDots(int index);
    public abstract void TransferItems();

}
