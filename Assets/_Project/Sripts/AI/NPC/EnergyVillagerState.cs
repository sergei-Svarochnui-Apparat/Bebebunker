using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class EnergyVillagerState : IVillagerState
{

    private VillagerStateMachine _stateMachine;
    private AbstractVillage _village;
    private int _villageIndexDots = 0;
    private float _sleepTime = 10f;
    private float _sleepTimeNight = 100f;

    static readonly Collider[] _one = new Collider[1];

    public EnergyVillagerState(VillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    public void Enter()
    {
        if (!Physics.CheckSphere(_stateMachine.currentVillager.transform.position, 0.2f, _stateMachine.currentVillager.VillageLayerMask)) return;
        Physics.OverlapSphereNonAlloc(_stateMachine.currentVillager.transform.position, 0.2f, _one, _stateMachine.currentVillager.VillageLayerMask);

        if (!_one[0].TryGetComponent(out AbstractVillage village)) return;

        _village = village;
        Transform bed = _village.GetBeds(_villageIndexDots); //ЗАТЫЧКА!!!
        if (bed != null) // крч если кроватей не осталось ну или по какой то причине всё занято переходим в состояние дефолт 
        {
            _stateMachine.currentVillager.navMeshAgent.SetDestination(bed.position);
        }
        else _stateMachine.TransitionTo(_stateMachine.DefaultState);


    }
    public void Execute()
    {
        if (_village == null)
        {
            Debug.Log("Ты где меня заспавнил,ало");

            return;
        }
        if (!_stateMachine.currentVillager.navMeshAgent.pathPending
        && _stateMachine.currentVillager.navMeshAgent.remainingDistance <= _stateMachine.currentVillager.navMeshAgent.stoppingDistance)
        {
            if (TimeOfYear.OnNight == true)
            {
                DoSleepNight();
                return;
            }
            DoSleep();

        }
    }
    public void Exit()
    {            
        _sleepTime = 10f;
        _village.ReturnBeds(_villageIndexDots);
    }
    void DoSleep()
    {
        _sleepTime -= Time.deltaTime;
        //Debug.Log(_sleepTime);
        if (_sleepTime < 0.00000f)
        {
            Debug.Log("Спит");
            _stateMachine.currentVillager.Energy = 1f;
            _stateMachine.TransitionTo(_stateMachine.DefaultState);

        }
    }
    void DoSleepNight()
    {
        _sleepTimeNight -= Time.deltaTime;
        Debug.Log(_sleepTimeNight);
        if (_sleepTimeNight < 0.00000f)
        {
            Debug.Log("Спит");
            _stateMachine.currentVillager.Energy = 1f;
            TimeOfYear.OnNight = false;
            _stateMachine.TransitionTo(_stateMachine.DefaultState);

        }
    }
}
