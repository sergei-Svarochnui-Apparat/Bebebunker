using UnityEngine;

public class FoldItemState : IVillagerState
{
    private CollectVillagerStateMachine _stateMachine;
    private AbstractVillage _village;
    private int j = 0;
    static readonly Collider[] _one = new Collider[1];
    

    public FoldItemState(CollectVillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    public void Enter()
    {
        if (!Physics.CheckSphere(_stateMachine.currentCollectVillager.transform.position, 0.2f, _stateMachine.currentCollectVillager.VillageLayerMask)) return;
        Physics.OverlapSphereNonAlloc(_stateMachine.currentCollectVillager.transform.position, 0.2f, _one, _stateMachine.currentCollectVillager.VillageLayerMask);
        if (!_one[0].TryGetComponent(out AbstractVillage village)) return;

        _village = village;
        
        Transform _base = _stateMachine.currentCollectVillager.MyBase;
        if (_base != null)
        {
            _stateMachine.currentCollectVillager.navMeshAgent.SetDestination(_base.position);
        }
        else Debug.Log("пока не знаю");//_stateMachine.TransitionTo(_stateMachine.DefaultState);
        
    }

    public void Execute()
    {
        if (!_stateMachine.currentCollectVillager.navMeshAgent
                .pathPending //Если pathPending не вычисляется и оставшееся расстояние до цели <= стоп дистанция это через сколько единиц ему
            && _stateMachine.currentCollectVillager.navMeshAgent.remainingDistance <= _stateMachine.currentCollectVillager.navMeshAgent.stoppingDistance)
        {
            _stateMachine.currentCollectVillager.strItems.StrSubject.AddRange(_stateMachine.currentCollectVillager.InventoryNpc);
            _stateMachine.currentCollectVillager.InventoryNpc.Clear();
            
            _stateMachine.TransitionTo(_stateMachine.LootState);
        }
    }
    public void Exit()
    {
        
    }
}
