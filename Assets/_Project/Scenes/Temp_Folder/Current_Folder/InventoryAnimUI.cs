using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class InventoryAnimUI : MonoBehaviour
{
    public GameObject[] gameObjects;
    [SerializeField] private float timesInv;
    private int IncrementCounIco;

    private void Start()
    {
        IncrementCounIco = 0;
        //gameObjects = new GameObject;
        InventoryStorage.OnSubjAnim += InventoryIcon;
    }

    private void InventoryIcon(Subject subject)
    {
        Sequence sequence = DOTween.Sequence();
        Image img = gameObjects[IncrementCounIco].GetComponent<Image>();
        sequence.AppendCallback(() =>
        {
            img.sprite = subject.spriteSubj;
        });
        sequence.Append(gameObjects[IncrementCounIco].transform.DOScaleX(1.2f, timesInv));
        sequence.Join(gameObjects[IncrementCounIco].transform.DOScaleY(1.2f, timesInv));
        sequence.Append(gameObjects[IncrementCounIco].transform.DOScaleX(1f, timesInv));
        sequence.Join(gameObjects[IncrementCounIco].transform.DOScaleY(1f, timesInv));
        IncrementCounIco++;
    }

    private void OnDestroy()
    {
        InventoryStorage.OnSubjAnim -= InventoryIcon;
    }
}
