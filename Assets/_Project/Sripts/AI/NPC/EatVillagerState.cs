using UnityEngine;

public class EatVillagerState : IVillagerState
{
    private VillagerStateMachine _stateMachine;
    //private int _villageIndex = 0;
    float timeEat = 10f;

    public EatVillagerState(VillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    public void Enter()
    {
        if (_stateMachine.currentVillager.EatDot == null)//Переназначить на Length на число
        {
            Debug.Log("Поставь точку!! ЕДЫ");
        }
        if (_stateMachine.currentVillager.EatDot != null)
        {
            _stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager.EatDot.position);
        }
        else
        {
            _stateMachine.currentVillager.Eat = 1f; //Сделал + к еде потому что если мы оставим еду 0.12f меньше и она продолжит уменьшаться и будет переходить 
                //в  дефолтное состояние то оно может выполняться более 999 раз нам такое не нужно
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
