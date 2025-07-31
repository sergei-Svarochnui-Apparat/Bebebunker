using UnityEngine;
using DG.Tweening;
public class ChestScale : MonoBehaviour
{
    public int countSubject = 4;
    public YieldInstruction Open()
    {

        return transform.DOScale(0,1f).SetEase(Ease.InBack).Play().WaitForCompletion();
    }
}
