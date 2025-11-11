using UnityEditor.Search;
using UnityEngine;

public class WorkbenchInteractable : UsefullObjectInteractable
{

    public GameObject ObjCamera;
    public GameObject ObjField => _objField;
    [SerializeField] private GameObject _panelUItwo;
    [SerializeField] private GameObject _dotUI;
    [SerializeField] private GameObject _billBoard;
    [SerializeField] private GameObject _objField;
    [SerializeField] private Subject subject;
    
    private bool _active;

    public override void OnInteract()
    {

        PlayerStateManager.StateDeafOrStand.Invoke();
        InclusionCamera();
        
    }
    
    public override void OnTakeUseInteractable()
    {
        Destroy(gameObject);
        Inventory.OnSubjAnim?.Invoke(subject);
        HideUI();
    }

    public override void OnUnUseInteractable()
    {
        ShutDownCamera();
    }
    
    public override void ShowUI()
    {
        _panelUItwo.SetActive(true);
        _dotUI.SetActive(false);
    }
    public override void HideUI()
    {
        _panelUItwo.SetActive(false);
        _dotUI.SetActive(true);
    }

    void InclusionCamera()
    {
        ObjCamera.SetActive(true);
        _billBoard.SetActive(false);
    }
    void ShutDownCamera()
    {
        ObjCamera.SetActive(false);
        _billBoard.SetActive(true);
    }
}
