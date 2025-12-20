using Unity.VisualScripting;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class EnergyVillagerState : IVillagerState
{
    private VillagerStateMachine _stateMachine;
    private int _villageIndexDots = 0;
    private float _sleepTime = 10f;
    private float _sleepTimeNight = 100f;
    

    public EnergyVillagerState(VillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    public void Enter()
    {
        if (_stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager.BedDot.position))
        {
            
            _stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager.BedDot.position);
        }
        else _stateMachine.TransitionTo(_stateMachine.DefaultState);
    }
    public void Execute()
    {
        if (!_stateMachine.currentVillager.navMeshAgent.pathPending
        && _stateMachine.currentVillager.navMeshAgent.remainingDistance <= _stateMachine.currentVillager.navMeshAgent.stoppingDistance)
        {
            DoSleep();
        }
    }
    public void Exit()
    {            
        _sleepTime = 10f;
    }
    void DoSleep()
    {
        _sleepTime -= Time.deltaTime;
        //Debug.Log(_sleepTime);
        if (_sleepTime < 0.00000f)
        {
            
            _stateMachine.currentVillager.Energy = 1f;
            //_village.ReturnBeds(_villageIndexDots);//
            
            _stateMachine.TransitionTo(_stateMachine.DefaultState);
        }
    }
    void DoSleepNight()
    {
        _sleepTimeNight -= Time.deltaTime;
        Debug.Log(_sleepTimeNight);
        if (_sleepTimeNight < 0.00000f)
        {
            _stateMachine.currentVillager.Energy = 1f;
            _stateMachine.TransitionTo(_stateMachine.DefaultState);
            
        }
    }
}
