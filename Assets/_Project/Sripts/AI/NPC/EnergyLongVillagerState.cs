using UnityEngine;

public class EnergyLongVillagerState : IVillagerState
{
    private VillagerStateMachine _stateMachine; //Через неё получаем все состояния
    private AbstractVillage _village;
    private int _villageIndex = 0;
    Transform[] VillageTarget;
    static readonly Collider[] _one = new Collider[1]; 
    
    public EnergyLongVillagerState(VillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        if (!Physics.CheckSphere(_stateMachine.currentVillager.transform.position, 0.2f, _stateMachine.currentVillager.VillageLayerMask)) return;
        Physics.OverlapSphereNonAlloc(_stateMachine.currentVillager.transform.position, 0.2f, _one, _stateMachine.currentVillager.VillageLayerMask);

        if (!_one[0].TryGetComponent(out AbstractVillage village)) return;

        _village = village;
        Transform bed = _village.GetBeds(_villageIndex);
        if (bed != null)
        {
            _stateMachine.currentVillager.navMeshAgent.SetDestination(bed.position);
        }
        else _stateMachine.TransitionTo(_stateMachine.DefaultState);
        Debug.Log("Мы в состоянии глубокого сна");
    }

    public void Execute()
    {
        if (_village == null)
        {
            Debug.Log("ты куда меня заспавнил алё");

            return;
        }
        if (!_stateMachine.currentVillager.navMeshAgent.pathPending &&
            _stateMachine.currentVillager.navMeshAgent.remainingDistance <= _stateMachine.currentVillager.navMeshAgent.stoppingDistance)
        {
            
        }
    }

    public void Exit()
    {

    }
}
