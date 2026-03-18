using UnityEngine;

public class AttackCollectBrainState : IBrainState
{
    private NpcCollectBrainStateMachine _stateMachine;
    
    private float _cooldown;
    private float _cooldownTimer;
    private bool _canSwapState;
    
    public AttackCollectBrainState(NpcCollectBrainStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    
    public void Enter()
    {
        _stateMachine.brain.aiManager.VisionAttack();
        
        _cooldown = 2f;
        _cooldownTimer = 0f;
        _canSwapState = false;
        Debug.LogWarning("Attack");
    }

    public void Execute()
    {
        _stateMachine.brain.Decay();

        if (_stateMachine.brain.Aggression < _stateMachine.brain.AggressionThreshold && _canSwapState)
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
        _stateMachine.brain.Interest = 0.4f;
    }
}
