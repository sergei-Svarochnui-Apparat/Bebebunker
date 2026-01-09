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
        
        if (_stateMachine.currentCollectVillager.Base !=null)
        {
            _stateMachine.currentCollectVillager.navMeshAgent.SetDestination(_stateMachine.currentCollectVillager.Base.position);
        }
        else
        {
            Debug.Log("Нужна БАЗА!!!");
            _stateMachine.TransitionTo(_stateMachine.LootState);
            //если точки базы нет надо сделать предупреждение на всякий а можно оставить LootState но тогда он будет бесконечно ходить по точкам ценностям
            //_stateMachine.currentCollectVillager.navMeshAgent.SetDestination(_stateMachine.currentCollectVillager.PointsValuablesNpc[_villageIndex++].position);
        }
    }

    public void Execute()
    {
        if (!_stateMachine.currentCollectVillager.navMeshAgent.pathPending && _stateMachine.currentCollectVillager.navMeshAgent.remainingDistance 
            <= _stateMachine.currentCollectVillager.navMeshAgent.stoppingDistance)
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
