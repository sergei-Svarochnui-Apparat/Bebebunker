using UnityEngine;

public class CheckInteractionState : IInteractionState
{
    private InteractionStateMachine _interactionStateMachine;

    public CheckInteractionState(InteractionStateMachine stateMachine)
    {
        _interactionStateMachine = stateMachine;
    }
    
    public void Enter()
    {
        
    }

    public void Execute()
    {
        _interactionStateMachine.IManager.CheckInteraction();
        if (Input.GetKeyDown(KeyCode.E))
        {
            _interactionStateMachine.IManager.Interact();
        }
        
    }

    public void Exit()
    {

    }
}
