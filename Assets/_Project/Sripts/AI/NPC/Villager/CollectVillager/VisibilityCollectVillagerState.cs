using System.Collections;
using UnityEngine;

public class VisibilityCollectVillagerState : IVillagerState
{
    private CollectVillagerStateMachine _collectVillagerStateMachine;
    //Для интервала
    private float _timerFor = 0f;
    //Для таймера
    private float timeForAttack;//Сколько секунд для перехода в атаку наблюдение
    public VisibilityCollectVillagerState(CollectVillagerStateMachine  collectVillagerStateMachine)
    {
        _collectVillagerStateMachine = collectVillagerStateMachine;
    }
    void VisionPos()
    {
        if (_collectVillagerStateMachine.currentCollectVillager._aiSensor.tempObject != null && _collectVillagerStateMachine.currentCollectVillager._aiSensor.IsInSight(_collectVillagerStateMachine.currentCollectVillager._aiSensor.tempObject))
        {
            _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.SetDestination(_collectVillagerStateMachine.currentCollectVillager._aiSensor.tempObject.transform.position);
        }
        else
        {
            _collectVillagerStateMachine.currentCollectVillager.navMeshAgent.ResetPath();
            _collectVillagerStateMachine.TransitionTo(_collectVillagerStateMachine.LootState);
            _collectVillagerStateMachine.currentCollectVillager._aiSensor.isScanning = true;
        }
    }
    public void Enter()
    {        
        timeForAttack = _collectVillagerStateMachine.currentCollectVillager._aiSensor.TimeForVision;
        Debug.Log(timeForAttack);
    }

    public void Execute()
    {
        _timerFor -= Time.deltaTime; // Time.deltaTime вычисляет даже когда мы в другом состоянии !!! фиксится тем что нужно целое число присваивать
        if (_timerFor < 0)
        {
            _timerFor += 0.25f;
            VisionPos();
        }
        timeForAttack -= Time.deltaTime;
        if (timeForAttack < 0)
        {
            _collectVillagerStateMachine.TransitionTo(_collectVillagerStateMachine.AttackVillagerState);
        }
    }
    public void Exit()
    {
        _timerFor = 0f;
        timeForAttack = 0f;
    }
}
