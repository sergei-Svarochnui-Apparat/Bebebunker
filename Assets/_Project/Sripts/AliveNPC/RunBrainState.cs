using UnityEngine;

public class RunBrainState : IBrainState
{
    private NpcCollectBrainStateMachine _stateMachine;
    
    public RunBrainState(NpcCollectBrainStateMachine stateMachine)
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
