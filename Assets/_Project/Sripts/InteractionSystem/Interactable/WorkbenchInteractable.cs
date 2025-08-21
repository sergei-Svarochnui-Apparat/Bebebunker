using PlayerController;
using System;
using UnityEngine;

public class WorkbenchInteractable : UsefullObjectInteractable
{ 
    [SerializeField] private UnityEngine.GameObject _panelUI;
    [SerializeField] private UnityEngine.GameObject _panelUItwo;
    [SerializeField] private UnityEngine.GameObject _dotUI;
    [SerializeField] private UnityEngine.GameObject _billBoard;
    private bool _active;
    public GameObject ObjCamera;
    public static Action _OnCamera;

    
    public override void OnInteract()
    {
        PlayerStateManager.StateDeafOrStand.Invoke();
        InclusionCamera();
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

    void InclusionCamera()
    {
        ObjCamera.SetActive(true);
        _billBoard.SetActive(false);
        _OnCamera += ShutDownCamera;
    }
    void ShutDownCamera()
    {
        ObjCamera.SetActive(false);
        _billBoard.SetActive(true);
        print(_OnCamera);
        _OnCamera -= ShutDownCamera;
        print(_OnCamera);
    }
    private void OnDestroy()
    {
        _OnCamera -= ShutDownCamera;
    }
}
