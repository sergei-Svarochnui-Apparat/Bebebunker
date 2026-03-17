using UnityEngine;

public class RunBrainState : IBrainState
{
    private NpcCollectBrainStateMachine _stateMachine;
    
    private float _cooldown;
    private float _cooldownTimer;
    private bool _canSwapState;

    public RunBrainState(NpcCollectBrainStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    
    public void Enter()
    {
        _stateMachine.brain.aiManager.RunToCover();
        
        _cooldown = 2f;
        _cooldownTimer = 0f;
        _canSwapState = false;
        Debug.LogWarning("RUUUUUN");
    }
    
    public void Execute()
    {
        _stateMachine.brain.Decay();
        
        if (_stateMachine.brain.Fear < _stateMachine.brain.FearThreshold && _canSwapState)
        {
            _stateMachine.TransitionTo(_stateMachine.DefaultState);
        }
        
        if (_canSwapState) return;
        
        if (_cooldownTimer <= _cooldown)
        {
            _cooldownTimer += Time.fixedDeltaTime;
        }
        else
        {
            _canSwapState = true;
            
        }
    }

    public void Exit()
    {
        _stateMachine.brain.Interest *= 0.2f;
    }
}
