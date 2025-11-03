using System.Linq;
using UnityEngine;

public class DefaultVillagerState : IVillagerState
{
    private VillagerStateMachine _stateMachine; //Через неё получаем все состояния
    private AbstractVillage _village; //
    private int _villageIndex = 0;
    Transform[] VillageTarget;
    static readonly Collider[] _one = new Collider[1]; //
    public DefaultVillagerState(VillagerStateMachine stateMachine) //Через конструктор при созданни с DefaultVillagerState присваиваем _stateMachine
    {
        _stateMachine = stateMachine; // stateMachine получаем через this => _defaultState = new DefaultVillagerState(this); 
    }

    private void SwitchEnergyLongState()
    {
        _stateMachine.TransitionTo(_stateMachine.EnergyLongState);
    }
    
    public void Enter()
    {
        TimeManager.TriggerNightCycle += SwitchEnergyLongState;
        if (!Physics.CheckSphere(_stateMachine.currentVillager.transform.position, 0.2f, _stateMachine.currentVillager.VillageLayerMask)) return; //Проверяем сферой нужный нам слои если !true = false, будет false будет return
        Physics.OverlapSphereNonAlloc(_stateMachine.currentVillager.transform.position, 0.2f, _one, _stateMachine.currentVillager.VillageLayerMask); //В массив _one записываем найденный коллайдер 

        if (!_one[0].TryGetComponent(out AbstractVillage village)) return; //Если !true = false то всё, если true выполняем дальше
        
        _village = village; //Нашли AbstractVillage назначаем в _village
        VillageTarget = _village.GetDots();
        //Debug.Log(VillageTarget);
        _stateMachine.currentVillager._targetNpc = VillageTarget;
        _stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager._targetNpc[_villageIndex++].position); //Получаем нулевая точка и идём
    }

    public void Execute()
    {
        
        _stateMachine.currentVillager.Eat = Mathf.Max(0, _stateMachine.currentVillager.Eat - Time.deltaTime / _stateMachine.currentVillager.EatEndTime);
        _stateMachine.currentVillager.Sentiment = Mathf.Max(0, _stateMachine.currentVillager.Sentiment - Time.deltaTime / _stateMachine.currentVillager.SentimentEndTime);
        _stateMachine.currentVillager.Energy = Mathf.Max(0, _stateMachine.currentVillager.Energy - Time.deltaTime / _stateMachine.currentVillager.EnergyEndTime);

        //Debug.Log("Еда: " + _stateMachine.currentVillager.Eat);
        //Debug.Log("Настроение: " +_stateMachine.currentVillager.Sentiment);
        //Debug.Log("Энергия: " +_stateMachine.currentVillager.Energy);
        if (_village == null) //если null не выполнять 
        {
            Debug.Log("Ты где меня заспавнил,ало");
            return;
        }
        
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
            else
            {
                //Debug.Log(_stateMachine.currentVillager._targetNpc.Length);
                _stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager._targetNpc[_villageIndex++].position);
                _villageIndex %= _stateMachine.currentVillager._targetNpc.Length;
                //_stateMachine.currentVillager.navMeshAgent.SetDestination(_village.ReturnDots(++_villageIndex).position);//При обращении к GetDots будем получать точку и идти к ней 
            }
        }
    }

    public void Exit()
    {
        TimeManager.TriggerNightCycle -= SwitchEnergyLongState;
        _villageIndex = 0;
    }
}
