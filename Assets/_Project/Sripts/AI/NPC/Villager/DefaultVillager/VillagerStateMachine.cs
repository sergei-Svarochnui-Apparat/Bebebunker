using UnityEngine;

public class VillagerStateMachine
{
    public IVillagerState currentState;
    public IVillagerState DefaultState => _defaultState;
    public IVillagerState EatState => _eatState;
    public IVillagerState EnergyState => _energyState;
    public IVillagerState EnergyLongState => _energyLongState;
    public IVillagerState Sentiment => _sentimentState;
    public IVillagerState VisibilityState => _visibilityState;
    public IVillagerState AttackState => _attackState;
    
    public DefaultVillager currentVillager {get; private set;}
    
    private IVillagerState _defaultState;
    private IVillagerState _eatState;
    private IVillagerState _energyState;
    private IVillagerState _sentimentState;
    private IVillagerState _energyLongState;
    private IVillagerState _visibilityState;
    private IVillagerState _attackState;
    public VillagerStateMachine()
    {
        _defaultState = new DefaultVillagerState(this);
        _eatState = new EatVillagerState(this);
        _energyState = new EnergyVillagerState(this);
        _sentimentState = new SentimentVillagerState(this);
        _energyLongState = new EnergyLongVillagerState(this);
        _visibilityState = new VisibilityVillagerState(this);
        _attackState = new AttackVillagerState(this);
    }
    
    public void Init(DefaultVillager villager, IVillagerState newState)
    {
        currentVillager = villager;
        currentState = newState;
        currentState.Enter();
        Debug.Log(currentState);
    }

    public void TransitionTo(IVillagerState nextState)
    {
        currentState.Exit();
        currentState = nextState;
        currentState.Enter();
        Debug.Log(currentState);
        
    }

    public void Execute()
    {
        if (currentState != null)
        {
            currentState.Execute();
        }
    }
}
