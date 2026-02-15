using System.Collections;
using UnityEngine;

public class VisibilityVillagerState : IVillagerState
{
    private CollectVillagerStateMachine _collectVillagerStateMachine;
    private Vector3 _directionLerp;
    private Vector3 _directionLook;
    //Для интервала
    private float _timerFor;
    public VisibilityVillagerState(CollectVillagerStateMachine  collectVillagerStateMachine)
    {
        _collectVillagerStateMachine = collectVillagerStateMachine;
    }
    void VisionPos()
    {
        // Debug.Log(_collectVillagerStateMachine.currentCollectVillager._aiSensor.IsInSight(_collectVillagerStateMachine.currentEnemy.gameObject));
        // if (_collectVillagerStateMachine.currentCollectVillager._aiSensor.IsInSight(_collectVillagerStateMachine.currentEnemy.gameObject))
        // {
        //     _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.SetDestination(_collectVillagerStateMachine.currentEnemy.position);
        // }
        // else
        // {
        //     _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.ResetPath();
        //     _collectVillagerStateMachine.TransitionTo(_collectVillagerStateMachine.LootState);
        // }
            
    }
    public void Enter()
    {        
        Debug.Log("Enter");
    }

    public void Execute()
    {
        _timerFor -= Time.deltaTime;
        if (_timerFor < 0)
        {
            _timerFor += 0.25f;
            VisionPos();
        }
        
        // if (!_collectVillagerStateMachine.currentCollectVillager.navMeshAgent.pathPending && 
        //     _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.remainingDistance <= _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.stoppingDistance )
        // {
        //     if (_collectVillagerStateMachine.currentCollectVillager._aiSensor.waitMoment == 0 && _collectVillagerStateMachine.currentCollectVillager._aiSensor.tempObject == null)
        //     { 
        //         _collectVillagerStateMachine.TransitionTo(_collectVillagerStateMachine.LootState);
        //         _collectVillagerStateMachine.currentCollectVillager._aiSensor.isScanning = true;
        //     }
        //     if (_collectVillagerStateMachine.currentCollectVillager._aiSensor.waitMoment >=
        //         _collectVillagerStateMachine.currentCollectVillager._aiSensor._timeVis) 
        //     {
        //         _collectVillagerStateMachine.currentCollectVillager._aiSensor.waitMoment = 0f;
        //         _collectVillagerStateMachine.TransitionTo(_collectVillagerStateMachine.AttackVillagerState);
        //     }
        // }
    }
    public void Exit()
    {

    }
}
