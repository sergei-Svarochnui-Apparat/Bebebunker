using UnityEngine;

public class CollectVillagerStateMachine
{
    public IVillagerState currentState;
    public IVillagerState LootState => _lootVillagerState;
    public IVillagerState FoldItemState => _foldItemState;
    public IVillagerState EnergyLongCollVillState => _energyLongCollVillagerState;
    
    public CollectVillager currentCollectVillager {get; private set;}
    
    private IVillagerState _lootVillagerState;
    private IVillagerState _foldItemState;
    private IVillagerState _energyLongCollVillagerState;
    
    public CollectVillagerStateMachine()
    {
        _lootVillagerState = new LootVillagerState(this);
        _foldItemState = new FoldItemState(this);
        _energyLongCollVillagerState = new EnergyLongCollVillagerState(this);
        
    }

    public void Init(CollectVillager villager, IVillagerState newState)
    {
        currentCollectVillager = villager;
        currentState = newState;
        currentState.Enter();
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
