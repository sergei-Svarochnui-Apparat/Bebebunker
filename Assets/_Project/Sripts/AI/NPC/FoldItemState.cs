using UnityEngine;

public class FoldItemState : IVillagerState
{
    private VillagerStateMachine _stateMachine;
    private AbstractVillage _village;
    private int _villageIndexDots = 0;
    static readonly Collider[] _one = new Collider[1];

    public FoldItemState(VillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    public void Enter()
    {
        if (!Physics.CheckSphere(_stateMachine.currentVillager.transform.position, 0.2f, _stateMachine.currentVillager.VillageLayerMask)) return;
        Physics.OverlapSphereNonAlloc(_stateMachine.currentVillager.transform.position, 0.2f, _one, _stateMachine.currentVillager.VillageLayerMask);
        if (!_one[0].TryGetComponent(out AbstractVillage village)) return;

        _village = village;
        Transform bed = _village.GetBeds(_villageIndexDots);
        if (bed != null)
        {
            _stateMachine.currentVillager.navMeshAgent.SetDestination(bed.position);
        }
        else _stateMachine.TransitionTo(_stateMachine.DefaultState);
    }

    public void Execute()
    {
        // _stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager.);
    }
    public void Exit()
    {
        
    }
}
