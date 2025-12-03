using UnityEngine;

public class VillagerStateMachine
{
    public IVillagerState currentState;
    public IVillagerState DefaultState => _defaultState;
    public IVillagerState EatState => _eatState;
    public IVillagerState EnergyState => _energyState;
    public IVillagerState EnergyLongState => _energyLongState;
    public IVillagerState Sentiment => _sentimentState;
    public IVillagerState LootState => _lootVillagerState;
    public IVillagerState FoldItemState => _foldItemState;
    public Villager currentVillager { get; private set; }
    
    private IVillagerState _defaultState;
    private IVillagerState _eatState;
    private IVillagerState _energyState;
    private IVillagerState _sentimentState;
    private IVillagerState _energyLongState;
    private IVillagerState _lootVillagerState;
    private IVillagerState _foldItemState;
    
    public VillagerStateMachine() 
    {
        _defaultState = new DefaultVillagerState(this);
        _eatState = new EatVillagerState(this);
        _energyState = new EnergyVillagerState(this);
        _sentimentState = new SentimentVillagerState(this);
        _energyLongState = new EnergyLongVillagerState(this);
        _lootVillagerState = new LootVillagerState(this);
        _foldItemState = new FoldItemState(this);
    }
    
    public void Init(Villager villager, IVillagerState newState)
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
