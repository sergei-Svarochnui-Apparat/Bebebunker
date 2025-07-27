using UnityEngine;

public class PickableItem : Interactable
{
    [SerializeField] private Subject _subjectData;
    [SerializeField] private GameObject _UIPanel;
    [SerializeField] private GameObject _UIDot;

    public override void ShowUI()
    {
        _UIPanel.SetActive(true);
        _UIDot.SetActive(false);
    }
    public override void HideUI()
    {
        _UIPanel.SetActive(false);
        _UIDot.SetActive(true);
    }
    public override void Interact(InventoryStrg inventory)
    {
        inventory.AddItem(_subjectData);
        Destroy(gameObject.transform.parent.gameObject);
    }
}
