using UnityEngine;

public class EnergyLongVillagerState : IVillagerState
{
    private VillagerStateMachine _stateMachine; //Через неё получаем все состояния

    private int _villageIndex = 0;

    
    public EnergyLongVillagerState(VillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        if (_stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager.BedDot.position))
        {
            _stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager.BedDot.position);
            Debug.Log("Мы в состоянии глубокого сна");
        }
        else _stateMachine.TransitionTo(_stateMachine.DefaultState);

    }

    public void Execute()
    {
        
        if (!_stateMachine.currentVillager.navMeshAgent
                .pathPending //Если pathPending не вычисляется и оставшееся расстояние до цели <= стоп дистанция это через сколько единиц ему
            && _stateMachine.currentVillager.navMeshAgent.remainingDistance <= _stateMachine.currentVillager.navMeshAgent.stoppingDistance)
        {
            
        }
    }

    public void Exit()
    {
        
    }
}
