using UnityEngine;

public class FoldItemState : IVillagerState
{
    private CollectVillagerStateMachine _stateMachine;
    private AbstractVillage _village;
    private int _villageIndexDots = 0;
    static readonly Collider[] _one = new Collider[1];

    public FoldItemState(CollectVillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    public void Enter()
    {
        if (!Physics.CheckSphere(_stateMachine.currentVillager.transform.position, 0.2f, _stateMachine.currentVillager.VillageLayerMask)) return;
        Physics.OverlapSphereNonAlloc(_stateMachine.currentVillager.transform.position, 0.2f, _one, _stateMachine.currentVillager.VillageLayerMask);
        if (!_one[0].TryGetComponent(out AbstractVillage village)) return;

        _village = village;
        
        Transform _base = _stateMachine.currentVillager.MyBase;
        if (_base != null)
        {
            _stateMachine.currentVillager.navMeshAgent.SetDestination(_base.position);
        }
        else Debug.Log("пока не знаю");//_stateMachine.TransitionTo(_stateMachine.DefaultState);
    }

    public void Execute()
    {
        if (!_stateMachine.currentVillager.navMeshAgent
                .pathPending //Если pathPending не вычисляется и оставшееся расстояние до цели <= стоп дистанция это через сколько единиц ему
            && _stateMachine.currentVillager.navMeshAgent.remainingDistance <= _stateMachine.currentVillager.navMeshAgent.stoppingDistance)
        {
            
        }
    }
    public void Exit()
    {
        
    }
}
