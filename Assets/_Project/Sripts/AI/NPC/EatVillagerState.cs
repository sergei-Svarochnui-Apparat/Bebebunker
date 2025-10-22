using UnityEngine;

public class EatVillagerState : IVillagerState
{
    private VillagerStateMachine _stateMachine;
    private AbstractVillage _village;
    private int _villageIndex = 0;
    float timeEat = 10f;
    static readonly Collider[] _one = new Collider[1];
    public EatVillagerState(VillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    public void Enter()
    {
        if (!Physics.CheckSphere(_stateMachine.currentVillager.transform.position, 0.2f, _stateMachine.currentVillager.VillageLayerMask)) return; 
        Physics.OverlapSphereNonAlloc(_stateMachine.currentVillager.transform.position, 0.2f, _one, _stateMachine.currentVillager.VillageLayerMask); 

        if (!_one[0].TryGetComponent(out AbstractVillage village)) return; 

        _village = village;
        Transform bar = _village.GetBar(_villageIndex);
        if (bar != null)
        {
            _stateMachine.currentVillager.navMeshAgent.SetDestination(bar.position);
        }
        else
        {
            //_stateMachine.currentVillager.Eat = 1f;
            _stateMachine.TransitionTo(_stateMachine.DefaultState);
        }
    }
    public void Execute()
    {
        if (_village == null)
        {
            Debug.Log("Ты где меня заспавнил,ало");

            return;
        }
        if (!_stateMachine.currentVillager.navMeshAgent.pathPending &&
            _stateMachine.currentVillager.navMeshAgent.remainingDistance <= _stateMachine.currentVillager.navMeshAgent.stoppingDistance)
        {
            DoEat();
        }
    }
    public void Exit() 
    {
        timeEat = 10f;
        _village.ReturnBar(_villageIndex);
    }
    void DoEat()
    {
        timeEat -= Time.deltaTime;
        if (timeEat < 0.00000f)
        {
            Debug.Log("Чувак покушал");
            _stateMachine.currentVillager.Eat = 1f;
            _stateMachine.TransitionTo(_stateMachine.DefaultState);
        }
    }
}
