using UnityEngine;

public class VisionAttackCollectVillagerState : IVillagerState
{
    private CollectVillagerStateMachine _collectVillagerStateMachine;
    
    private Vector3 _lastPos;
    
    public VisionAttackCollectVillagerState(CollectVillagerStateMachine collectVillagerStateMachine)
    {
        _collectVillagerStateMachine = collectVillagerStateMachine;
    }
    void EnterTargeting()
    {
        // if (_collectVillagerStateMachine.currentCollectVillager._aiManager.TargetingSystem.TargetInSight)
        // {
        //     Vector3 targetPos = _collectVillagerStateMachine.currentCollectVillager._aiManager.TargetingSystem.TargetPosition;
        //     _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.SetDestination(targetPos);
        //     _lastPos = targetPos;
        // }
        // else
        // {
        //     _collectVillagerStateMachine.TransitionTo(_collectVillagerStateMachine.LootState);
        // }
    }

    void ExecuteTargeting()
    {
        // if (_collectVillagerStateMachine.currentCollectVillager._aiManager.TargetingSystem.TargetInSight)
        // {
        //     Vector3 targetPos = _collectVillagerStateMachine.currentCollectVillager._aiManager.TargetingSystem.TargetPosition;
        //     _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.SetDestination(targetPos);
        //     _lastPos = targetPos;
        // }
        // else
        // {
        //     _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.SetDestination(_lastPos); //?
        // }
    }

    // void TargetPosCheck()
    // {
    //     Vector3 targetPos = _collectVillagerStateMachine.currentCollectVillager._aiManager.TargetingSystem.TargetPosition;
    //     _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.SetDestination(targetPos);
    //     _lastPos = targetPos;
    // }
    void Attack()
    {
        // _collectVillagerStateMachine.currentCollectVillager._aiManager.TargetingSystem.Target.TryGetComponent<Health>(out Health health);
        // health.TakeDamage(25);
    }
    
    public void Enter()
    {
        EnterTargeting();
    }
    public void Execute()
    {
        // ExecuteTargeting();
        // if (Input.GetMouseButtonDown(0) && _collectVillagerStateMachine.currentCollectVillager._aiManager.TargetingSystem.TargetInSight)
        // {
        //     Attack();
        // }
    }

    public void Exit()
    {

    }
}
