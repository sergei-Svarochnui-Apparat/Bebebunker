using UnityEngine;

public class EatVillagerState : IVillagerState
{
    string fff = "dfgdsgd";
    private VillagerStateMachine _stateMachine;
    private AbstractVillage _village;
    private int _villageIndex = 0;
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
        //_stateMachine.currentVillager.navMeshAgent.SetDestination(_village.GetDots(_villageIndex).position); 
    }
    public void Execute()
    {

    }
    public void Exit() 
    {

    }
}
