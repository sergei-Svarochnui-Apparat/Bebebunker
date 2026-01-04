using UnityEngine;

public class EnergyLongCollVillagerState : IVillagerState
{
    public CollectVillagerStateMachine  _stateMachine;

    private int _villageIndex = 0;

    
    public EnergyLongCollVillagerState(CollectVillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    public void Enter()
    {
        if (_stateMachine.currentCollectVillager.BedDot == null)
        {
            Debug.Log("Поставь точку!! ДОБАВЬ КРОВАТЕЙ");
        }
        if (_stateMachine.currentCollectVillager.BedDot != null)
        {
            _stateMachine.currentCollectVillager.navMeshAgent.SetDestination(_stateMachine.currentCollectVillager.BedDot.position);
            Debug.Log("Мы в состоянии глубокого сна");
        }
        else
        {
            _stateMachine.TransitionTo(_stateMachine.LootState);
        }
    }

    public void Execute()
    {
        if (!_stateMachine.currentCollectVillager.navMeshAgent.pathPending
            && _stateMachine.currentCollectVillager.navMeshAgent.remainingDistance <= _stateMachine.currentCollectVillager.navMeshAgent.stoppingDistance)
        {
            //Debug.Log("Узбеки спяяяят");
        }
    }
    public void Exit()
    {
        
    }
}
