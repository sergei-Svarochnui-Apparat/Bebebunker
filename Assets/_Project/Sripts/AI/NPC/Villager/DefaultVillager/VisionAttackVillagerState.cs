using UnityEngine;

public class VisionAttackVillagerState : IVillagerState
{
    private VillagerStateMachine _stateMachine;
    
    public VisionAttackVillagerState(VillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    void VisionPos()
    {
        // if (_stateMachine.currentVillager._aiManager.Sensor.tempObject != null && _stateMachine.currentVillager._aiManager.Sensor.IsInSight(_stateMachine.currentVillager._aiManager.Sensor.tempObject))
        // {
        //     _stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager._aiManager.Sensor.tempObject.transform.position);
        // }
        // else
        // {
        //     Debug.Log("Цель не обнаружена");
        //     _stateMachine.currentVillager.navMeshAgent.ResetPath();
        //     _stateMachine.TransitionTo(_stateMachine.DefaultState);
        // }
    }
    public void Enter()
    {
        
    }
    public void Execute()
    {
        
    }
    public void Exit()
    {
        
    }
}
