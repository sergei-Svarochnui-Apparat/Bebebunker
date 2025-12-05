using UnityEngine;

public class EnergyLongCollVillagerState : IVillagerState
{
    public CollectVillagerStateMachine  _stateMachine;
    private AbstractVillage _village;
    private int _villageIndex = 0;
    static readonly Collider[] _one = new Collider[1];
    
    public EnergyLongCollVillagerState(CollectVillagerStateMachine stateMachine)
    {
        _stateMachine =  stateMachine;
    }
    public void Enter()
    {
        if (!Physics.CheckSphere(_stateMachine.currentCollectVillager.transform.position, 0.2f, _stateMachine.currentCollectVillager.VillageLayerMask)) return;
        Physics.OverlapSphereNonAlloc(_stateMachine.currentCollectVillager.transform.position, 0.2f, _one, _stateMachine.currentCollectVillager.VillageLayerMask);

        if (!_one[0].TryGetComponent(out AbstractVillage village)) return;
        _village = village;

        Transform bed = _stateMachine.currentCollectVillager.MyBedDot.transform;
            //_village.GetBeds(_villageIndex);
        if (bed != null)
        {        
            Debug.Log("Мы в состоянии глубокого сна");
            _stateMachine.currentCollectVillager.navMeshAgent.SetDestination(bed.position);
        }
        else Debug.Log("нет свободных кроватей");//_stateMachine.TransitionTo(_stateMachine.DefaultState);
    }

    public void Execute()
    {
        if (!_stateMachine.currentCollectVillager.navMeshAgent.pathPending
            && _stateMachine.currentCollectVillager.navMeshAgent.remainingDistance <= _stateMachine.currentCollectVillager.navMeshAgent.stoppingDistance)
        {
            Debug.Log("Узбеки спяяяят");
        }
    }
    public void Exit()
    {
        
    }
}
