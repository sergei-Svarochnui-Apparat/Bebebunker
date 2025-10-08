using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class EnergyVillagerState : IVillagerState
{

    private VillagerStateMachine _stateMachine;
    private AbstractVillage _village;
    private int _villageIndexDots;
    private float _sleepTime = 10f;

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
        _villageIndexDots = Random.Range(0,6);
        Debug.Log(_villageIndexDots);
        _stateMachine.currentVillager.navMeshAgent.SetDestination(_village.GetBeds(_villageIndexDots).position);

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
            DoSleep();
        }
    }
    public void Exit()
    {

    }
    void DoSleep()
    {

        _sleepTime -= Time.deltaTime;
        //Debug.Log(_sleepTime);
        if (_sleepTime < 0.00000f)
        {
            Debug.Log("Спит");
            _stateMachine.currentVillager.Energy = 1;
            _stateMachine.TransitionTo(_stateMachine.DefaultState);
            _village.ReturnBeds();
            _sleepTime = 10f;
        }
        //_stateMachine.currentVillager.navMeshAgent.SetDestination(_village.GetBeds(++_villageIndexDots).position);

    }
}
