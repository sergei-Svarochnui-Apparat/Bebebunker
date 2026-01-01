using System.Linq;
using UnityEngine;

public class DefaultVillagerState : IVillagerState
{
    private VillagerStateMachine _stateMachine; //Через неё получаем все состояния
    private int _villageIndex = 0;
    public DefaultVillagerState(VillagerStateMachine stateMachine) //Через конструктор при созданни с DefaultVillagerState присваиваем _stateMachine
    {
        _stateMachine = stateMachine; // stateMachine получаем через this => _defaultState = new DefaultVillagerState(this); 
    }
    public void Enter()
    {
        Debug.Log(_stateMachine.currentVillager.DefDotNpc);
        if (_stateMachine.currentVillager.DefDotNpc != null)
        {
            _stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager.DefDotNpc[_villageIndex++].position); //Получаем нулевая точка и идём
        }
        else
        {
            Debug.Log("ОПРЕДЕЛИ МАРШРУТЫ ДЛЯ НПС!!!");
        }
    }

    public void Execute()
    {
        
        _stateMachine.currentVillager.Eat = Mathf.Max(0, _stateMachine.currentVillager.Eat - Time.deltaTime / _stateMachine.currentVillager.EatEndTime);
        _stateMachine.currentVillager.Sentiment = Mathf.Max(0, _stateMachine.currentVillager.Sentiment - Time.deltaTime / _stateMachine.currentVillager.SentimentEndTime);
        _stateMachine.currentVillager.Energy = Mathf.Max(0, _stateMachine.currentVillager.Energy - Time.deltaTime / _stateMachine.currentVillager.EnergyEndTime);

        //Debug.Log("Еда: " + _stateMachine.currentVillager.Eat);
        //Debug.Log("Настроение: " +_stateMachine.currentVillager.Sentiment);
        //Debug.Log("Энергия: " +_stateMachine.currentVillager.Energy);
        
        if (!_stateMachine.currentVillager.navMeshAgent.pathPending //Если pathPending не вычисляется и оставшееся расстояние до цели <= стоп дистанция это через сколько единиц ему
            && _stateMachine.currentVillager.navMeshAgent.remainingDistance <= _stateMachine.currentVillager.navMeshAgent.stoppingDistance)// остановится и идти к след. точке
        {
            if (_stateMachine.currentVillager.Energy <= 0.12f) //Сначала чекаем статы
            {
                _stateMachine.TransitionTo(_stateMachine.EnergyState);
                return; //Сделал для того что не выполнять следующее движение к точке 
            }
            else if (_stateMachine.currentVillager.Eat <= 0.15f)
            {
                _stateMachine.TransitionTo(_stateMachine.EatState);
                return;
            }
            else if (_stateMachine.currentVillager.Sentiment <= 0.18f)
            {
                _stateMachine.TransitionTo(_stateMachine.Sentiment);
                return;
            }
            //if ()
            else
            {
                //Debug.Log(_stateMachine.currentVillager._targetNpc.Length);
                _stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager.DefDotNpc[_villageIndex++].position);
                _villageIndex %= _stateMachine.currentVillager.DefDotNpc.Length;
                //_stateMachine.currentVillager.navMeshAgent.SetDestination(_village.ReturnDots(++_villageIndex).position);//При обращении к GetDots будем получать точку и идти к ней 
            }
        }
    }
    public void Exit()
    {
        _villageIndex = 0;
    }
}
