using PlayerController;
using UnityEngine;

public class DefaultInvetoryState : IInventoryState 
{
    protected PlayerInventoryStateMachine InventoryStateMachine;
    
    public DefaultInvetoryState(PlayerInventoryStateMachine stateMachine)
    {
        InventoryStateMachine = stateMachine;
    }
    
    public virtual void Enter()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        
        PlayerInventory_2.Instance.UIController.ShowBackpack(false);
        PlayerInventory_2.Instance.UIController.ShowLeft(false);
        PlayerInventory_2.Instance.UIController.ShowRight(false);
        
        //UIInventoryPresenter.Instance.ShowBackpack(false);
        //UIInventoryPresenter.Instance.ShowLeftWorld(false);
        //UIInventoryPresenter.Instance.ShowLeftInQuota(false);
    }

    public virtual void Execute()
    {
        InventoryStateMachine.CurrentPlayer.Controller.LookUpdate();
        InventoryStateMachine.CurrentPlayer.Controller.CameraUpdate();
        InventoryStateMachine.CurrentPlayer.Controller.Movement();
        InventoryStateMachine.CurrentPlayer.Controller.Gravity();
        InventoryStateMachine.CurrentPlayer.Controller.Jump();
        
        InventoryStateMachine.CurrentPlayer.Controller.ApplyMove();
    }

    public virtual void Exit()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    
}
