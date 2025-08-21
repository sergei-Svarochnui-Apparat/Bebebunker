using PlayerController;
using System;
using UnityEngine;

public class WorkbenchInteractable : UsefullObjectInteractable
{ 
    [SerializeField] private UnityEngine.GameObject _panelUItwo;
    [SerializeField] private UnityEngine.GameObject _dotUI;
    [SerializeField] private UnityEngine.GameObject _billBoard;
    private bool _active;
    public GameObject ObjCamera;
    
    public override void OnInteract()
    {
        PlayerStateManager.StateDeafOrStand.Invoke();
        InclusionCamera();
    }
    
    public override void OnTakeUseInteractable()
    {
        Destroy(gameObject);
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
