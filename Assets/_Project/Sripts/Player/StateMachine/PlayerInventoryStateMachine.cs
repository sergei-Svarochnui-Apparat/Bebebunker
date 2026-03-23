using PlayerController;

public class PlayerInventoryStateMachine
{
    public Player_v1 CurrentPlayer { get; private set; }
    public IInventoryState CurrentState { get; private set; }

    public IInventoryState DefaultState => _defaultState;
    public IInventoryState InventoryState => _inInventoryState;
    public IInventoryState QuotaInventoryState => _inQuotaInventoryState;

    public QuotaChest ActiveQuotaChest { get; private set; }

    private readonly IInventoryState _defaultState;
    private readonly IInventoryState _inInventoryState;
    private readonly IInventoryState _inQuotaInventoryState;

    public PlayerInventoryStateMachine(Player_v1 player)
    {
        _defaultState = new DefaultInvetoryState(this);
        _inInventoryState = new InInventoryState(this);
        _inQuotaInventoryState = new InQuotaInventoryState(this);
    }

    public void Initialize(Player_v1 player, IInventoryState newState)
    {
        CurrentPlayer = player;
        CurrentState = newState;
        CurrentState.Enter();
    }

    public void OpenRegularInventory()
    {
        ActiveQuotaChest = null;
        TransitionTo(_inInventoryState);
    }

    public void OpenQuotaInventory(QuotaChest chest)
    {
        if (chest == null) return;

        ActiveQuotaChest = chest;
        TransitionTo(_inQuotaInventoryState);
    }

    public void CloseAnyInventory()
    {
        ActiveQuotaChest = null;
        TransitionTo(_defaultState);
    }

    public void TransitionTo(IInventoryState newState)
    {
        if (newState == null) return;

        CurrentState?.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }

    public void Execute()
    {
        CurrentState?.Execute();
    }
}