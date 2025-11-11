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
        _interactionStateMachine.IManager.OnCheckEnum += InteractOrTake;
    }

    public void Execute()
    {
        _interactionStateMachine.IManager.CheckInteraction();

        //if (_interactionStateMachine.IManager.InventoryManager.ObjInHands.CurrentSubject)
            //Debug.Log(_interactionStateMachine.IManager.InventoryManager.ObjInHands.CurrentSubject.NameSubj);
    }

    public void Exit()
    {
        _interactionStateMachine.IManager.OnCheckEnum -= InteractOrTake;
    }

    private void InteractOrTake(bool value)
    {
        if (value)
        {
            _interactionStateMachine.IManager.OnTakeUseInteractable();
        }
        else
        {
            _interactionStateMachine.IManager.Interact();
        }
    }
}
