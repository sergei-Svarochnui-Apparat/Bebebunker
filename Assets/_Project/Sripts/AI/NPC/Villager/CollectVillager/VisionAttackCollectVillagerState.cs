using UnityEngine;

public class VisionAttackCollectVillagerState : IVillagerState
{
    private CollectVillagerStateMachine _collectVillagerStateMachine;
    //Для интервала
    private float _timerFor = 0f;
    //Для таймера
    private float timeForAttack;//Сколько секунд для перехода в атаку наблюдение
    public VisionAttackCollectVillagerState(CollectVillagerStateMachine collectVillagerStateMachine)
    {
        _collectVillagerStateMachine = collectVillagerStateMachine;
    }
    void VisionPos()
    {
        //Debug.Log(_collectVillagerStateMachine.currentCollectVillager._aiManager.Sensor.IsVisionObj);
        
        // if (_collectVillagerStateMachine.)
        // {
        //     
        // }
        // if (_collectVillagerStateMachine.currentCollectVillager._aiSensor.tempObject != null && _collectVillagerStateMachine.currentCollectVillager._aiSensor.IsInSight(_collectVillagerStateMachine.currentCollectVillager._aiSensor.tempObject))
        // {
        //     _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.SetDestination(_collectVillagerStateMachine.currentCollectVillager._aiSensor.tempObject.transform.position);
        // }
        // else
        // {
        //     _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.ResetPath();
        //     _collectVillagerStateMachine.TransitionTo(_collectVillagerStateMachine.LootState);
        //     _collectVillagerStateMachine.currentCollectVillager._aiSensor.isScanning = true;
        // }
    }
    public void Enter()
    {
        //if ()
        {
            
        }
        //else
        {
            
        }
    }
    public void Execute()
    {
        // _timerFor -= Time.deltaTime;
        // if (_timerFor < 0)
        // {
        //     _timerFor += 0.25f;
        //     VisionPos();
        // }
        // timeForAttack -= Time.deltaTime;
        // if (timeForAttack < 0)
        // {
        //     _collectVillagerStateMachine.TransitionTo(_collectVillagerStateMachine.VisionAttackVillagerState);
        // }
        // if (!_collectVillagerStateMachine.currentCollectVillager.navMeshAgent.pathPending && 
        //     _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.remainingDistance <= _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.stoppingDistance)
        // {
        //     //_collectVillagerStateMachine.currentCollectVillager.DestroyEnemy(_collectVillagerStateMachine.currentCollectVillager._aiSensor.memoryLastObj);
        //     _collectVillagerStateMachine.TransitionTo(_collectVillagerStateMachine.LootState);
        // }
    }

    public void Exit()
    {
        // _timerFor = 0f;
        // timeForAttack = 0f;
        //_collectVillagerStateMachine.currentCollectVillager._aiSensor.isScanning = true;
    }
}
