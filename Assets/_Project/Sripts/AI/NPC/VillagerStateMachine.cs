using UnityEngine;

public class VillagerStateMachine
{
    public IVillagerState currentState; //Текущее состояние
    public IVillagerState DefaultState => _defaultState; //Позволяет посмотреть в других классах, но не изменить
    public IVillagerState EatState => _eatState;
    public IVillagerState EnergyState => _energyState;
    public IVillagerState Sentiment => _sentimentState;


    public Villager currentVillager { get; private set; } //Текущий житель
    
    
    private IVillagerState _defaultState; //Ссылка на интерфейсы
    private IVillagerState _eatState;
    private IVillagerState _energyState;
    private IVillagerState _sentimentState;
    
    public VillagerStateMachine() 
    {
        _defaultState = new DefaultVillagerState(this); //через конструктор задаём значение _defaultState 
        _eatState = new EatVillagerState(this); //Передаём этот класс через this чтобы получить доступ к состояниям 
        _energyState = new EnergyVillagerState(this);
        _sentimentState = new SentimentVillagerState(this);

    }
    
    public void Init(Villager villager, IVillagerState newState) //Инициализация состояния
    {
        currentVillager = villager; //Назначение жителя
        currentState = newState; //Назначение состояния
        currentState.Enter(); //Вход в состояние
    }

    public void TransitionTo(IVillagerState nextState) //Переключение состояния
    {
        currentState.Exit();
        currentState = nextState;
        currentState.Enter();
        Debug.Log(currentState);
    }

    public void Execute() // Выполнение
    {

        if (currentState != null)
        {
            currentState.Execute();
        }
    }
}
