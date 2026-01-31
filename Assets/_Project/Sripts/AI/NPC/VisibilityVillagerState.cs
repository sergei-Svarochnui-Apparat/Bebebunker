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
        _collectVillagerStateMachine.currentCollectVillager.VisionCollectVillager.OnCoroutineVisibleEnemy(_collectVillagerStateMachine);
        Debug.Log("Enter");
    }

    public void Execute()
    {
        if (!_collectVillagerStateMachine.currentCollectVillager.navMeshAgent.pathPending &&
            _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.remainingDistance <=
            _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.stoppingDistance)
        {
            if (_collectVillagerStateMachine.currentCollectVillager.VisionCollectVillager.TMPTransformNpc != null && _collectVillagerStateMachine.currentCollectVillager.VisionCollectVillager.VisionCol)
            {
                _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.SetDestination(_collectVillagerStateMachine.currentCollectVillager.VisionCollectVillager.TMPTransformNpc.position);
                _collectVillagerStateMachine.currentCollectVillager.VisionCollectVillager.VisionCol = false;
            }
            else
            {
                Debug.Log("Чувака не видно");
            }
        }
    }

    public void Exit()
    {
        _collectVillagerStateMachine.currentCollectVillager.VisionCollectVillager.OffCoroutineVisibleEnemy();
    }
}
