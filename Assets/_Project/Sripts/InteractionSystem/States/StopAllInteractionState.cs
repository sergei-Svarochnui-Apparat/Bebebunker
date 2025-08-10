using UnityEngine;

public class StopAllInteractionState : IInteractionState
{
    private InteractionStateMachine _interactionStateMachine;
    
    public StopAllInteractionState(InteractionStateMachine stateMachine)
    {
        _interactionStateMachine = stateMachine;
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
