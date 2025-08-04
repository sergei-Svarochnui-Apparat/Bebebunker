using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class InventoryAnimUI : MonoBehaviour
{
    public UnityEngine.GameObject[] _gameObjects;
    [SerializeField] private float _timesInv;
    private int _incrementCounIco;

    private void Start()
    {
        _incrementCounIco = 0;
        ItemForGroundInteractable.OnSubjAnim += InventoryIcon;
        ObjectForChestInteractable.OnSubjAnim += InventoryIcon;
    }

    private void InventoryIcon(Subject subject)
    {
        Sequence sequence = DOTween.Sequence();
        Image img = _gameObjects[_incrementCounIco].GetComponent<Image>();
        sequence.AppendCallback(() =>
        {
            img.sprite = subject.spriteSubj;
        });
        sequence.Append(_gameObjects[_incrementCounIco].transform.DOScaleX(1.2f, _timesInv));
        sequence.Join(_gameObjects[_incrementCounIco].transform.DOScaleY(1.2f, _timesInv));
        sequence.Append(_gameObjects[_incrementCounIco].transform.DOScaleX(1f, _timesInv));
        sequence.Join(_gameObjects[_incrementCounIco].transform.DOScaleY(1f, _timesInv));
        _incrementCounIco++;
    }

    private void OnDestroy()
    {
        ItemForGroundInteractable.OnSubjAnim -= InventoryIcon;
        ObjectForChestInteractable.OnSubjAnim -= InventoryIcon;
    }
}
