using UnityEngine;

public class DefaultVillagerState : IVillagerState
{
    private VillagerStateMachine _stateMachine;
    private AbstractVillage _village;
    
    static readonly Collider[] _one = new Collider[1];
    
    public DefaultVillagerState(VillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    
    public void Enter()
    {
        if (!Physics.CheckSphere(_stateMachine.currentVillager.transform.position, 0.2f, _stateMachine.currentVillager.VillageLayerMask)) return;
        Physics.OverlapSphereNonAlloc(_stateMachine.currentVillager.transform.position, 0.2f, _one, _stateMachine.currentVillager.VillageLayerMask);
        
        if (!_one[0].TryGetComponent(out AbstractVillage village)) return;
        
        _village = village;
        _stateMachine.currentVillager.navMeshAgent.SetDestination(_village.GetDots().position);

    }

    public void Execute()
    {
        if (_village == null)
        {
            Debug.Log("Ты где меня заспавнил,ало");
                
            return;
        }
        
        if (!_stateMachine.currentVillager.navMeshAgent.pathPending &&
            _stateMachine.currentVillager.navMeshAgent.remainingDistance <=
            _stateMachine.currentVillager.navMeshAgent.stoppingDistance)
        {

            _stateMachine.currentVillager.navMeshAgent.SetDestination(_village.GetDots().position);
        }
    }

    public void Exit()
    {

    }
}
