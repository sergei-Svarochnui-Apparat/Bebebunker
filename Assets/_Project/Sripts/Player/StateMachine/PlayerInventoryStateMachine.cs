using PlayerController;
using UnityEngine;

public class PlayerInventoryStateMachine
{
    public Player_v1 CurrentPlayer { get; private set; }
    
    public IInventoryState CurrentState { get; private set; }
    public IInventoryState DefaultState => _defaultState;
    public IInventoryState InventoryState => _inInventoryState;
    

    
    private IInventoryState _defaultState;
    private IInventoryState _inInventoryState;

    public PlayerInventoryStateMachine(Player_v1 player)
    {
        _defaultState = new DefaultInvetoryState(this);
        _inInventoryState = new InInventoryState(this);
    }

    public void Initialize(Player_v1 player, IInventoryState newState)
    {
        CurrentPlayer = player;
        CurrentState = newState;
        CurrentState.Enter();
    }

    public void TransitionTo(IInventoryState newState)
    {
        CurrentState.Exit();
        CurrentState = newState;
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
