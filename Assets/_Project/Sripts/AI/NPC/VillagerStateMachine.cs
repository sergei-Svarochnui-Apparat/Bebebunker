using UnityEngine;

public class VillagerStateMachine
{
    public IVillagerState currentState;
    public IVillagerState DefaultState => _defaultState;
        
    public Villager currentVillager { get; private set; }
    
    
    private IVillagerState _defaultState;
    
    public VillagerStateMachine()
    {
        _defaultState = new DefaultVillagerState(this);
    }
    
    public void Init(Villager villager, IVillagerState newState)
    {
        currentVillager = villager;
        currentState = newState;
        currentState.Enter();
    }

    public void TransitionTo(IVillagerState nextState)
    {
        currentState.Exit();
        currentState = nextState;
        currentState.Enter();
    }

    public void Execute()
    {
        if (currentState != null)
        {
            currentState.Execute();
        }
    }
}
