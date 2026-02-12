using System.Collections;
using UnityEngine;

public class VisibilityVillagerState : IVillagerState
{
    private CollectVillagerStateMachine _collectVillagerStateMachine;

    
    public VisibilityVillagerState(CollectVillagerStateMachine  collectVillagerStateMachine)
    {
        _collectVillagerStateMachine = collectVillagerStateMachine;
    }
    public void Enter()
    {
        Debug.Log("Enter");
        _collectVillagerStateMachine.currentCollectVillager._aiSensor.OnCoroutineVisibleEnemy();
        //Прошёл половину пути
    }

    public void Execute()
    {
        
        if (_collectVillagerStateMachine.currentCollectVillager._aiSensor.waitMoment == 0 && _collectVillagerStateMachine.currentCollectVillager._aiSensor.tempObject == null)
        {
            _collectVillagerStateMachine.TransitionTo(_collectVillagerStateMachine.LootState);
            _collectVillagerStateMachine.currentCollectVillager._aiSensor.isScanning = true;
        }
        if (_collectVillagerStateMachine.currentCollectVillager._aiSensor.waitMoment >=
            _collectVillagerStateMachine.currentCollectVillager._aiSensor._timeVis)
        {
            _collectVillagerStateMachine.currentCollectVillager._aiSensor.waitMoment = 0f;
            _collectVillagerStateMachine.TransitionTo(_collectVillagerStateMachine.AttackVillagerState);
        }
        
    }

    public void Exit()
    {
        _collectVillagerStateMachine.currentCollectVillager._aiSensor.OffCoroutineVisibleEnemy();
    }
    
}
