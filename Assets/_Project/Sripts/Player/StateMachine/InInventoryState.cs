using UnityEngine;

public class InInventoryState : DefaultInvetoryState
{
    public InInventoryState(PlayerInventoryStateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void Enter()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        
        UIInventoryPresenter.Instance.ShowBackpack(true);
        UIInventoryPresenter.Instance.ShowLeftWorld(true);
        UIInventoryPresenter.Instance.ShowLeftInQuota(false);
    }
    
    public override void Execute()
    {
        InventoryStateMachine.CurrentPlayer.Controller.Gravity();
        InventoryStateMachine.CurrentPlayer.Controller.ApplyMove();
    }
    
    public override void Exit()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
