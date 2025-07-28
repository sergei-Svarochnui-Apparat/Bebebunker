using System;
using UnityEngine;

public class TestInteractable : AbstractInteractable
{
    [SerializeField] private GameObject _panelUI;
    [SerializeField] private GameObject _dotUI;
    [SerializeField] private Subject _subject;
    [SerializeField] private InventoryStorage _checkBag;

    public static event Action<Subject> OnSubjAnim;

    private void Awake()
    {
        _checkBag = FindFirstObjectByType<InventoryStorage>();
    }
    public override void OnInteract()
    {
        if (_checkBag.subjects.Length == _checkBag._containerIndex) return;
            OnSubjAnim?.Invoke(_subject);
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
}
