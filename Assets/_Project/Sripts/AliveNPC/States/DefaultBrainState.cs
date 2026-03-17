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
        Debug.LogWarning("Default");
    }
    
    public void Execute()
    {
        _stateMachine.brain.Decay();
        
        float fear = _stateMachine.brain.Fear;
        float aggro = _stateMachine.brain.Aggression;
        float interest = _stateMachine.brain.Interest;
        
        if (fear >= _stateMachine.brain.FearThreshold && fear > aggro && fear > interest)
        {
            _stateMachine.TransitionTo(_stateMachine.RunState);
        }
        
        if (aggro >= _stateMachine.brain.AggressionThreshold && aggro > fear && aggro > interest)
        {
            _stateMachine.TransitionTo(_stateMachine.Attack);
        }
        
        if (interest >= _stateMachine.brain.InterestThreshold && interest > fear && interest > aggro)
        {
            _stateMachine.TransitionTo(_stateMachine.GoToTakeLoot);
        }
    }

    public void Exit()
    {
        
    }
}
