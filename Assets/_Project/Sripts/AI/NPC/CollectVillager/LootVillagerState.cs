using UnityEngine;

public class LootVillagerState : IVillagerState
{
    private CollectVillagerStateMachine _stateMachine;
    private int _villageIndex = 0;

    public LootVillagerState(CollectVillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        if (_stateMachine.currentCollectVillager.PointsValuablesNpc.Length != 0 )
        {
            _stateMachine.currentCollectVillager.navMeshAgent.SetDestination(_stateMachine.currentCollectVillager.PointsValuablesNpc[_villageIndex++].position);
        }
        else Debug.Log("ПУСТО НУЖНЫ ТОЧКИ ЦЕННОСТЕЙ!!!");
    }

    public void Execute()
    {
        if (!_stateMachine.currentCollectVillager.navMeshAgent.pathPending && _stateMachine.currentCollectVillager.navMeshAgent.remainingDistance
            <= _stateMachine.currentCollectVillager.navMeshAgent.stoppingDistance && _stateMachine.currentCollectVillager.PointsValuablesNpc.Length != 0)
        {
            _stateMachine.currentCollectVillager.navMeshAgent.SetDestination(_stateMachine.currentCollectVillager.PointsValuablesNpc[_villageIndex++].position);
            _villageIndex %= _stateMachine.currentCollectVillager.PointsValuablesNpc.Length;
            
            if (_stateMachine.currentCollectVillager.InventoryCollVil.InventoryNpc.Count == _stateMachine.currentCollectVillager.InventoryCollVil.MaxQuantityIndex)
            {
                _stateMachine.TransitionTo(_stateMachine.FoldItemState);
                Debug.Log("инвентарь переполнен");
            }
        }
        
    }
    public void Exit()
    {
        _villageIndex = 0;
    }
}