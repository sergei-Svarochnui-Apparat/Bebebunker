using System.Collections;
using UnityEngine;

public class VisibilityVillagerState : IVillagerState
{
    private CollectVillagerStateMachine _collectVillagerStateMachine;

    public VisibilityVillagerState(CollectVillagerStateMachine  collectVillagerStateMachine)
    {
        _collectVillagerStateMachine = collectVillagerStateMachine;
    }
    public void Enter()
    {
        if (_collectVillagerStateMachine.currentCollectVillager.TmpTransformNpc != null)
        {
            _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.SetDestination(_collectVillagerStateMachine.currentCollectVillager.TmpTransformNpc.position);
        }
        Debug.Log("Enter");
    }

    public void Execute()
    {
        if (!_collectVillagerStateMachine.currentCollectVillager.navMeshAgent.pathPending && 
            _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.remainingDistance <= _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.stoppingDistance)
        {
            //_collectVillagerStateMachine.currentCollectVillager.Switch = true;
            Debug.Log("Ушёл");
            _collectVillagerStateMachine.TransitionTo(_collectVillagerStateMachine.LootState);
        }
    }

    public void Exit()
    {
        
    }
}
