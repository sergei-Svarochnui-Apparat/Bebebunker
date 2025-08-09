using System;
using UnityEngine;

public class ChestInteractable : UsefullObjectInteractable
{
    [SerializeField] private UnityEngine.GameObject _panelUI;
    [SerializeField] private UnityEngine.GameObject _dotUI;
    [SerializeField] private ChestUI chestUI;


    public override void OnInteract()
    {
        chestUI.DoChestOpen();
    }
    public override void ShowUI()
    {
        _panelUI.SetActive(true);
        _dotUI.SetActive(false);
    }
    public override void HideUI()
    {
        _panelUI.SetActive(false);
        _dotUI.SetActive(true);
    }

}
