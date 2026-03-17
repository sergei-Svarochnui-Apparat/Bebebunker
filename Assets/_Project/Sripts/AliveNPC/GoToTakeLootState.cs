using UnityEngine;

public class GoToTakeLootState : IBrainState
{
    private NpcCollectBrainStateMachine _stateMachine;

    public GoToTakeLootState(NpcCollectBrainStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    
    public void Enter()
    {
        _stateMachine.brain.aiManager.GoToLoot();
        Debug.LogWarning("Looting");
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
        
    }

    public void Exit()
    {
        
    }
}
