using UnityEngine;

public class EatVillagerState : IVillagerState
{
    private VillagerStateMachine _stateMachine;
    private int _villageIndex = 0;
    float timeEat = 10f;

    public EatVillagerState(VillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    public void Enter()
    {
        

        if (_stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager.EatDot.position))
        {
            _stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager.EatDot.position);
        }
        else
        {
            //_stateMachine.currentVillager.Eat = 1f;
            _stateMachine.TransitionTo(_stateMachine.DefaultState);
        }
    }
    public void Execute()
    {
        if (!_stateMachine.currentVillager.navMeshAgent.pathPending &&
            _stateMachine.currentVillager.navMeshAgent.remainingDistance <= _stateMachine.currentVillager.navMeshAgent.stoppingDistance)
        {
            DoEat();
        }
    }
    public void Exit() 
    {
        timeEat = 10f;
    }
    void DoEat()
    {
        timeEat -= Time.deltaTime;
        if (timeEat < 0.00000f)
        {
            
            _stateMachine.currentVillager.Eat = 1f;
            //_stateMachine.currentVillager.; // когда поел нужно вернуть точку

            
            _stateMachine.TransitionTo(_stateMachine.DefaultState);
            
        }
    }
}
