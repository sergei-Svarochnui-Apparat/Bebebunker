using UnityEngine;

public class FoldItemState : IVillagerState
{
    private CollectVillagerStateMachine _stateMachine;

    public FoldItemState(CollectVillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    public void Enter()
    {
        
        if (_stateMachine.currentCollectVillager.navMeshAgent.SetDestination(_stateMachine.currentCollectVillager.Base.position))
        {
            Debug.Log("Сработало?");
            _stateMachine.currentCollectVillager.navMeshAgent.SetDestination(_stateMachine.currentCollectVillager.Base.position);
        }
        else Debug.Log("пока не знаю");//_stateMachine.TransitionTo(_stateMachine.DefaultState);
    }

    public void Execute()
    {
        if (!_stateMachine.currentCollectVillager.navMeshAgent
                .pathPending //Если pathPending не вычисляется и оставшееся расстояние до цели <= стоп дистанция это через сколько единиц ему
            && _stateMachine.currentCollectVillager.navMeshAgent.remainingDistance <= _stateMachine.currentCollectVillager.navMeshAgent.stoppingDistance)
        {
            _stateMachine.currentCollectVillager.StrItems.StrSubject.AddRange(_stateMachine.currentCollectVillager.InventoryNpc);
            _stateMachine.currentCollectVillager.InventoryNpc.Clear();
            
            _stateMachine.TransitionTo(_stateMachine.LootState);
        }
    }
    public void Exit()
    {
        
    }
}
