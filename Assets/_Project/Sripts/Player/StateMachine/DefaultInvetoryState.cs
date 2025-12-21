using PlayerController;
using UnityEngine;

public class DefaultInvetoryState : IInventoryState 
{
    protected PlayerInventoryStateMachine InventoryStateMachine;
    
    public DefaultInvetoryState(PlayerInventoryStateMachine stateMachine)
    {
        InventoryStateMachine = stateMachine;
        Debug.Log(InventoryStateMachine);
    }
    
    public virtual void Enter()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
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
