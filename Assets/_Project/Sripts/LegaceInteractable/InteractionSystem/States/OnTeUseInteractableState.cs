using UnityEngine;

public class OnTeUseInteractableState : IInteractionState
{
    private InteractionStateMachine _interactionStateMachine;
    
    public OnTeUseInteractableState(InteractionStateMachine stateMachine)
    {
        _interactionStateMachine = stateMachine;
    }
    
    public void Enter()
    {
        _interactionStateMachine.IManager.OnCheckEnum += UnInteract;
    }

    public void Execute()
    {

    }

    public void Exit()
    {
        _interactionStateMachine.IManager.OnCheckEnum -= UnInteract;
    }
    
    private void UnInteract(bool value)
    {
        if (value) return;
        
        _interactionStateMachine.IManager.InteractionStateMachine.TransitionTo(_interactionStateMachine.IManager.InteractionStateMachine.CheckInteractionState);
        _interactionStateMachine.IManager.PlayerManger.StateMachine.SwitchState(_interactionStateMachine.IManager.PlayerManger.StateMachine.DefaultState);
        _interactionStateMachine.IManager.OnUnUseInteractable();
    }
}
