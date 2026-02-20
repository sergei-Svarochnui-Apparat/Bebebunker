using UnityEngine;

public class DefaultBrainState : IBrainState
{
    private NpcBrainStateMachine _stateMachine;
    
    public DefaultBrainState(NpcBrainStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    
    public void Enter()
    {
        
    }
    
    public void Execute()
    {
        float dt = Time.fixedDeltaTime;
        var brain = _stateMachine.brain;
        
        brain.Fear = Mathf.Clamp(brain.Fear - dt * 1f, 0f, brain.maxValue);
        brain.Aggression = Mathf.Clamp(brain.Aggression - dt * 1f, 0f, brain.maxValue);
        brain.Interest = Mathf.Clamp(brain.Interest - dt * 1f, 0f, brain.maxValue);
        
        Debug.Log(brain.Fear + ", " + brain.Aggression + ", " + brain.Interest);

    }

    public void Exit()
    {
        
    }
}
