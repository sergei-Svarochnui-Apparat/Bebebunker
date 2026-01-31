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
        Debug.Log("Вошли в атаку");
        if (_collectVillagerStateMachine.currentCollectVillager.VisionCollectVillager.TMPTransformNpc != null)
        {
            _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.SetDestination(_collectVillagerStateMachine.currentCollectVillager.VisionCollectVillager.TMPTransformNpc.position);
        }
    }

    public void Execute()
    {
        if (!_collectVillagerStateMachine.currentCollectVillager.navMeshAgent.pathPending && 
            _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.remainingDistance <= _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.stoppingDistance )
        {
            //_collectVillagerStateMachine.currentCollectVillager.VisionCollectVillager.TMPTransformNpc
            if (_collectVillagerStateMachine.currentCollectVillager.VisionCollectVillager.TMPTransformNpc != null)
            {
                Debug.Log("Уничтожаем врага монолита!");
                _collectVillagerStateMachine.currentCollectVillager.VisionCollectVillager.DestroyEnemy();

            }
            else
                _collectVillagerStateMachine.TransitionTo(_collectVillagerStateMachine.LootState);
        }
    }

    public void Exit()
    {
        _collectVillagerStateMachine.currentCollectVillager.VisionCollectVillager.Switch = true;
    }
}
