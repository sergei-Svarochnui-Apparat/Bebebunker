using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using System;

public class InventoryAnimUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private ObjectInHands _objinventory;
    [SerializeField] private float _timesInv;
    [SerializeField] private Sprite _sprite;

    public GameObject[] _gameObjects;
    public Image[] img;
    public static Action RemoveSlot;

    private int _incrementCounIco;
    private Sequence sequence;


    private void Start()
    {
        img = new Image[inventory.Capacity];
        Inventory.OnSubjAnim += InventoryIcon;
        RemoveSlot += HideIcon;
    }
    private void FixedUpdate()
    {
        //print(_objinventory.CurrentIndexForUI);
    }
    private void InventoryIcon(Subject subject)
    {

        _incrementCounIco = inventory.Counting;
        _incrementCounIco --;
        sequence = DOTween.Sequence();
        img[_incrementCounIco] = _gameObjects[_incrementCounIco].GetComponent<Image>();
        sequence.AppendCallback(() => {img[_incrementCounIco].sprite = subject.spriteSubj;});
        sequence.Append(_gameObjects[_incrementCounIco].transform.DOScaleX(1.2f, _timesInv));
        sequence.Join(_gameObjects[_incrementCounIco].transform.DOScaleY(1.2f, _timesInv));
        sequence.Append(_gameObjects[_incrementCounIco].transform.DOScaleX(1f, _timesInv));
        sequence.Join(_gameObjects[_incrementCounIco].transform.DOScaleY(1f, _timesInv));

    }
    private void HideIcon()
    {

        img[_objinventory.CurrentIndexForUI].sprite = _sprite;
        img[_objinventory.CurrentIndexForUI] = null;

    }
    private void OnDestroy()
    {
        Inventory.OnSubjAnim -= InventoryIcon;
        RemoveSlot -= HideIcon;

    }
}
