using UnityEngine;

public class CollectVillagerStateMachine
{
    public IVillagerState currentState;
    public IVillagerState LootState => _lootVillagerState;
    public IVillagerState FoldItemState => _foldItemState;
    public IVillagerState EnergyLongCollVillState => _energyLongCollVillagerState;
    public IVillagerState VisibilityVillagerState => _visibilityVillagerState;
    public IVillagerState AttackVillagerState => _attackVillagerState;
    
    public CollectVillager currentCollectVillager {get; private set;}
    public Transform currentPosCollectVillager { get; private set;}
    public Transform currentEnemy {get; private set;}
    
    private IVillagerState _lootVillagerState;
    private IVillagerState _foldItemState;
    private IVillagerState _energyLongCollVillagerState;
    private IVillagerState _visibilityVillagerState;
    private IVillagerState _attackVillagerState;
    
    public CollectVillagerStateMachine()
    {
        _lootVillagerState = new LootVillagerState(this);
        _foldItemState = new FoldItemState(this);
        _energyLongCollVillagerState = new EnergyLongCollVillagerState(this);
        _visibilityVillagerState = new VisibilityVillagerState(this);
        _attackVillagerState = new AttackVillagerState(this);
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
    
    public void UpdateParamEnemy(Transform currentNpc,Transform enemy)
    {
        currentPosCollectVillager = currentNpc;
        currentEnemy = enemy;
        Debug.Log(currentNpc);
        Debug.Log(enemy);
    }
    
    public void Execute()
    {
        if (currentState != null)
        {
            currentState.Execute();
        }
    }
    
}
