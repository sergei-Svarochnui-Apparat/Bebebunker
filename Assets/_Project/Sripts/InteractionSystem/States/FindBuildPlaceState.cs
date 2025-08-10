using UnityEngine;

public class FindBuildPlaceState : IInteractionState
{
    private InteractionStateMachine _interactionStateMachine;
    
    public FindBuildPlaceState(InteractionStateMachine stateMachine)
    {
        _interactionStateMachine = stateMachine;
        Debug.Log("FindBuildPlaceState");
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
