using UnityEngine;

public class InteractionStateMachine 
{
    public IInteractionState CurrentState { get; private set; }
    public InteractionManager IManager { get; private set; }

    public IInteractionState StopAllInteractionState => _stopAllInteractionState;
    public IInteractionState CheckInteractionState => _checkInteractionState;
    public IInteractionState FindBuildPlaceState => _findBuildPlaceState;
    public IInteractionState OnTheUseInteractableState => _OnTheUseInteractableState;
    
    private IInteractionState _stopAllInteractionState;
    private IInteractionState _checkInteractionState;
    private IInteractionState _findBuildPlaceState;
    private IInteractionState _OnTheUseInteractableState;
    
    public InteractionStateMachine()
    {
        _stopAllInteractionState = new StopAllInteractionState(this);
        _checkInteractionState = new CheckInteractionState(this);
        _findBuildPlaceState = new FindBuildPlaceState(this);
        _OnTheUseInteractableState = new OnTeUseInteractableState(this);
    }

    public void Initialize(InteractionManager interactionManager, IInteractionState newState)
    {
        IManager = interactionManager;
        CurrentState = newState;
        CurrentState.Enter();
    }

    public void TransitionTo(IInteractionState nextState)
    {
        CurrentState.Exit();
        CurrentState = nextState;
        CurrentState.Enter();
    }

    public void Execute()
    {
        if (CurrentState != null)
        {
            CurrentState.Execute();
        }
    }
}
