using System;
using UnityEngine;

public class ItemForGroundInteractable : AbstractInteractable
{
    [SerializeField] private GameObject _panelUI;
    [SerializeField] private GameObject _dotUI;
    [SerializeField] private Subject _subject;

    public static event Action<Subject> OnSubjAnim;

    public void Start()
    {
        TimeOfYear.StartDay += DestroyObjectWhenStartNewDay;
    }

    public override void OnInteract()
    {
        OnSubjAnim?.Invoke(_subject);
        HideUI();
        Destroy(gameObject);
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

    private void DestroyObjectWhenStartNewDay()
    {
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        TimeOfYear.StartDay -= DestroyObjectWhenStartNewDay;
    }
}
