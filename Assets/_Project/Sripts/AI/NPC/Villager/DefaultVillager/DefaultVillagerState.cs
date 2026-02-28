using System.Linq;
using UnityEngine;

public class DefaultVillagerState : IVillagerState
{
    private VillagerStateMachine _stateMachine; //Через неё получаем все состояния
    private int _villageIndex;
    public DefaultVillagerState(VillagerStateMachine stateMachine) //Через конструктор при созданни с DefaultVillagerState присваиваем _stateMachine
    {
        _stateMachine = stateMachine; // stateMachine получаем через this => _defaultState = new DefaultVillagerState(this); 
    }
    public void Enter()
    {
        if (_stateMachine.currentVillager.DefDotNpc.Length != 0)
        {
            _stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager.DefDotNpc[_villageIndex++].position); //Получаем нулевую точку и идём
        }
        else
        {
            Debug.Log("ОПРЕДЕЛИ МАРШРУТЫ ДЛЯ НПС!!!");
        }
    }

    public void Execute()
    {
        if (!_stateMachine.currentVillager.navMeshAgent.pathPending //Если pathPending не вычисляется и оставшееся расстояние до цели <= стоп дистанция это через сколько единиц ему
            && _stateMachine.currentVillager.navMeshAgent.remainingDistance <= _stateMachine.currentVillager.navMeshAgent.stoppingDistance) // остановится и идти к след. точке
        {
            if (_stateMachine.currentVillager.DefDotNpc.Length != 0)
            {
                _stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager.DefDotNpc[_villageIndex++].position);
                _villageIndex %= _stateMachine.currentVillager.DefDotNpc.Length;
            }
        }
    }
    public void Exit()
    {
        _villageIndex = 0;
    }
}
