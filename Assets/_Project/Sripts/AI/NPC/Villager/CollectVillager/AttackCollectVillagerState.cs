using UnityEngine;

public class AttackCollectVillagerState : IVillagerState
{
    private CollectVillagerStateMachine _collectVillagerStateMachine;

    public AttackCollectVillagerState(CollectVillagerStateMachine collectVillagerStateMachine)
    {
        _collectVillagerStateMachine = collectVillagerStateMachine;
    }
    public void Enter()
    {
        
    }

    public void Execute()
    {
        if (!_collectVillagerStateMachine.currentCollectVillager.navMeshAgent.pathPending && 
            _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.remainingDistance <= _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.stoppingDistance)
        {
            _collectVillagerStateMachine.currentCollectVillager.DestroyEnemy(_collectVillagerStateMachine.currentCollectVillager._aiSensor.memoryLastObj);
            _collectVillagerStateMachine.TransitionTo(_collectVillagerStateMachine.LootState);
        }
    }

    public void Exit()
    {
        _collectVillagerStateMachine.currentCollectVillager._aiSensor.isScanning = true;
    }
}
