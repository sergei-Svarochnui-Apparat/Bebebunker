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

        var inv = PlayerInventory_2.Instance;
        if (inv == null) return;

        if (inv.CurrentBackpackDef != null)
            inv.UIController.ShowBackpack(true);
        else
            inv.UIController.ShowBackpack(false);

        inv.UIController.ShowLeft(true);
        inv.UIController.ShowRight(true);
        inv.UIController.ShowQuota(false);

        inv.CloseQuotaChest();
    }

    public override void Execute()
    {
        InventoryStateMachine.CurrentPlayer.Controller.Gravity();
        InventoryStateMachine.CurrentPlayer.Controller.ApplyMove();
    }

    public override void Exit()
    {
        var inv = PlayerInventory_2.Instance;
        if (inv != null)
        {
            inv.CancelAnyDrag();
            inv.CloseQuotaChest();

            inv.UIController.ShowQuota(false);
            inv.UIController.ShowLeft(false);
            inv.UIController.ShowRight(false);
            inv.UIController.ShowBackpack(false);
        }

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}