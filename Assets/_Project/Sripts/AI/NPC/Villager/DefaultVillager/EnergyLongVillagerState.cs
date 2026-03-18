using UnityEngine;

public class EnergyLongVillagerState : IVillagerState
{
    private VillagerStateMachine _stateMachine; //Через неё получаем все состояния
    
    public EnergyLongVillagerState(VillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        if (_stateMachine.currentVillager.BedDot != null)
        {
            _stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager.BedDot.position);
            Debug.Log("Мы в состоянии глубокого сна");
        }
        else
        {
            Debug.Log("Поставь точку!! ДОБАВЬ КРОВАТЕЙ");
            _stateMachine.TransitionTo(_stateMachine.DefaultState);
        }

    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        
    }
}
