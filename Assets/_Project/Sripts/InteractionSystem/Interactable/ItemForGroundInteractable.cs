using System;
using UnityEngine;

public class ItemForGroundInteractable : AbstractInteractable
{
    [SerializeField] private UnityEngine.GameObject _panelUI;
    [SerializeField] private UnityEngine.GameObject _dotUI;
    [SerializeField] private Subject _subject;

    public static event Action<Subject> OnSubjAnim;

    public override void OnInteract()
    {

        OnSubjAnim?.Invoke(_subject);
        Destroy(gameObject);
        print("OnInteract");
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
