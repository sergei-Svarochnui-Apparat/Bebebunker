using UnityEngine;

public class AttackVillagerState : IVillagerState
{
    private CollectVillagerStateMachine _collectVillagerStateMachine;

    public AttackVillagerState(CollectVillagerStateMachine collectVillagerStateMachine)
    {
        _collectVillagerStateMachine = collectVillagerStateMachine;
    }
    public void Enter()
    {
        _collectVillagerStateMachine.currentCollectVillager.OffCoroutineVisible();
        
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        
    }
}
