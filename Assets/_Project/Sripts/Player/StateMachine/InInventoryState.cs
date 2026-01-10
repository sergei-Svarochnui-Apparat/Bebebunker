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
        
        if (PlayerInventory_2.Instance.CurrentBackpackDef != null)
            PlayerInventory_2.Instance.UIController.ShowBackpack(true);
        
        PlayerInventory_2.Instance.UIController.ShowLeft(true);
        PlayerInventory_2.Instance.UIController.ShowRight(true);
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
