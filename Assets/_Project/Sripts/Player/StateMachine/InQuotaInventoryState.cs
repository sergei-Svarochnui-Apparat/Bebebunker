using UnityEngine;

public class InQuotaInventoryState : InInventoryState
{
    public InQuotaInventoryState(PlayerInventoryStateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();

        var inv = PlayerInventory_2.Instance;
        var chest = InventoryStateMachine.ActiveQuotaChest;

        if (inv == null)
        {
            Debug.LogWarning("PlayerInventory_2.Instance is null");
            return;
        }

        if (chest == null)
        {
            Debug.LogWarning("ActiveQuotaChest is null");
            return;
        }

        inv.OpenQuotaChest(chest);
        inv.UIController.ShowQuota(true);
    }
}