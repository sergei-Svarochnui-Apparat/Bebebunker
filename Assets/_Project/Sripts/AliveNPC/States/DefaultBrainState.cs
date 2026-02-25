using UnityEngine;

public class DefaultBrainState : IBrainState
{
    private NpcCollectBrainStateMachine _stateMachine;
    
    public DefaultBrainState(NpcCollectBrainStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    
    public void Enter()
    {
        
    }
    
    public void Execute()
    {
        _stateMachine.brain.Decay();
        
        //Debug.Log(_stateMachine.brain.Fear + ", " + _stateMachine.brain.Aggression + ", " + _stateMachine.brain.Interest);
        //Debug.Log(_stateMachine.brain.Aggression);
        if (_stateMachine.brain.Aggression >= _stateMachine.brain.AggressionThreshold)
        {
            _stateMachine.TransitionTo(_stateMachine.Attack);
        }

    }

    public void Exit()
    {
        
    }
}
