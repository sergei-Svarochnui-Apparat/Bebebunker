using UnityEngine;

public class WorkbenchInteractable : UsefullObjectInteractable
{

    [SerializeField] private UnityEngine.GameObject _panelUI;
    [SerializeField] private UnityEngine.GameObject _panelUItwo;
    [SerializeField] private UnityEngine.GameObject _dotUI;
    public override void OnInteract()
    {

    }
    public override void ShowUI()
    {
        _panelUI.SetActive(true);
        _panelUItwo.SetActive(true);
        _dotUI.SetActive(false);
    }
    public override void HideUI()
    {
        _panelUI.SetActive(false);
        _panelUItwo.SetActive(false);
        _dotUI.SetActive(true);
    }

}
