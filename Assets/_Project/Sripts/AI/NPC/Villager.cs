using UnityEngine;
using UnityEngine.AI;

public class Villager : MonoBehaviour
{
    public VillagerStateMachine stateMachine => _stateMachine; 
    public LayerMask VillageLayerMask;
    public float Eat { get; set;}
    public float Sentiment { get; set; }
    public float Energy { get; set; }

    public NavMeshAgent navMeshAgent => _navMeshAgent;
    private VillagerStateMachine _stateMachine;
    private NavMeshAgent _navMeshAgent;


    [Header("NeedsParameters")]
    public float EatEndTime { get; set; }
    public float SentimentEndTime { get; set; }
    public float EnergyEndTime { get; set; }

    Villager()
    {
        _stateMachine = new VillagerStateMachine();
    }
    
    void Start()
    {
        Eat = 1f;
        Sentiment = 1f;
        Energy = 1f;
        EatEndTime = 5f;
        SentimentEndTime = 7f;
        EnergyEndTime = 9f;
        if (TryGetComponent(out NavMeshAgent navMesh)) //пытаемся получить NavMesh
            _navMeshAgent = navMesh; //Получаем 
        
        _stateMachine.Init(this, _stateMachine.DefaultState);
    }


    void Update()
    {
        _stateMachine.Execute();


        //if (!_stateMachine._active)
        //{
        //    _stateMachine.Execute(); //Выполнение в Update состояния 
        //}
        //else
        //{
        //    //if (_eat <= 0.55f)
        //    //{
        //    //    _stateMachine.TransitionTo(stateMachine.EatState);
        //    //    _stateMachine._active = false;
        //    //}
        //    //else if (_sentiment <= 0.25f)
        //    //{
        //    //    _stateMachine.TransitionTo(stateMachine.Sentiment);
        //    //    _stateMachine._active = false;
        //    //}
        //    if (_energy <= 0.50)
        //    {
        //        _stateMachine.TransitionTo(stateMachine.EnergyState);
        //        _stateMachine._active = false;
        //    }
        //    else
        //    {
        //        _stateMachine.TransitionTo(stateMachine.DefaultState);
        //        _stateMachine._active = false;
        //    }
        //}



    }
    
    
}
