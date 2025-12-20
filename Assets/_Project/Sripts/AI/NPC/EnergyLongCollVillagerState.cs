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
        
        //_stateMachine.currentCollectVillager.navMeshAgent.SetDestination(_stateMachine.cu);
        //else Debug.Log("нет свободных кроватей");//_stateMachine.TransitionTo(_stateMachine.DefaultState);
    }

    public void Execute()
    {
        if (!_stateMachine.currentCollectVillager.navMeshAgent.pathPending
            && _stateMachine.currentCollectVillager.navMeshAgent.remainingDistance <= _stateMachine.currentCollectVillager.navMeshAgent.stoppingDistance)
        {
            Debug.Log("Узбеки спяяяят");
        }
    }
    public void Exit()
    {
        
    }
}
