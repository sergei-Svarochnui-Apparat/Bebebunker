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
        
    }

    public void Execute()
    {
        if (!_collectVillagerStateMachine.currentCollectVillager.navMeshAgent.pathPending && 
            _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.remainingDistance <= _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.stoppingDistance )
        {

        }
    }

    public void Exit()
    {

    }
}
