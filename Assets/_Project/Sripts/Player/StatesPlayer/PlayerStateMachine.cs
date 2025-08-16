using UnityEngine;

public class PlayerStateMachine
{
    public IPlayerStates CurrentPlayerStates;

    public IPlayerStates DefaultState => _defaultState;
    public IPlayerStates StandStay => _standStay;

    private IPlayerStates _defaultState;
    private IPlayerStates _standStay;

    public PlayerStateMachine()
    {
        _defaultState = new DeafaultState(this);
        _standStay = new StandStay(this);
    }
    public void InitializeState(IPlayerStates newState)
    {
        CurrentPlayerStates = newState;
        CurrentPlayerStates.Enter();
    }
    public void SwitchState(IPlayerStates nextState)
    {
        CurrentPlayerStates.Exit();
        CurrentPlayerStates = nextState;
        CurrentPlayerStates.Enter();
    }
    public void UpdateState()
    {
        if (CurrentPlayerStates != null)
        {
            CurrentPlayerStates.Execute();
        }
    }
}
