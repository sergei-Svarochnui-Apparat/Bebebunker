using UnityEngine;

public class RunBrainState : IBrainState
{
    private NpcBrainStateMachine _stateMachine;
    
    public RunBrainState(NpcBrainStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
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
