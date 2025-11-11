using UnityEngine;

public class BuildingInteractable : AbstractInteractable
{
    [SerializeField] private GameObject _panelUI;
    [SerializeField] private GameObject _dotUI;
    [SerializeField] private Subject subject;

    public override void OnInteract()
    {
        Inventory.OnSubjAnim?.Invoke(subject);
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
}
