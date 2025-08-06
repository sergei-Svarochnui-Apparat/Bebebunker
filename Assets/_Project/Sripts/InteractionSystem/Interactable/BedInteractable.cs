using System;
using UnityEngine;

public class BedInteractable : UsefullObjectInteractable
{

    [SerializeField] private GameObject _panelUI;
    [SerializeField] private GameObject _dotUI;

    public static event Action StartDay;

    public override void OnInteract()
    {
        print("work?");
        StartDay?.Invoke();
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
