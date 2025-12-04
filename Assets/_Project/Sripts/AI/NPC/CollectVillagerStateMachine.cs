using UnityEngine;

public class CollectVillagerStateMachine
{
    public IVillagerState currentState;
    public IVillagerState LootState => _lootVillagerState;
    public IVillagerState FoldItemState => _foldItemState;
    
    public CollectVillager currentVillager {get; private set;}
    
    private IVillagerState _lootVillagerState;
    private IVillagerState _foldItemState;
    
    public CollectVillagerStateMachine()
    {
        _lootVillagerState = new LootVillagerState(this);
        _foldItemState = new FoldItemState(this);
    }

    public void Init(CollectVillager villager, IVillagerState newState)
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
