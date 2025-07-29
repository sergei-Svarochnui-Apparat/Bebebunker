using System;
using UnityEngine;

public class TestInteractable : AbstractInteractable
{
    [SerializeField] private GameObject _panelUI;
    [SerializeField] private GameObject _dotUI;
    [SerializeField] private Subject _subject;


    public static event Action<Subject, GameObject> OnSubjAnim;

    public override void OnInteract()
    {
        OnSubjAnim?.Invoke(_subject, this.gameObject);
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
