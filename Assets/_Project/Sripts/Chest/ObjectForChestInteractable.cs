using System;
using UnityEngine;

public class ObjectForChestInteractable : AbstractInteractable
{
    //public Subject _Subject => _subject;
    [SerializeField] private GameObject _panelUI;
    [SerializeField] private GameObject _dotUI;
    [SerializeField] private Subject _subject;
    
    public static event Action<Subject> OnSubjAnim;
    private void Start()
    {

    }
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
    private void DestroyObject()
    {
        Destroy(gameObject);
    }
    private void OnDestroy()
    {

    }
}
