using UnityEngine;

public class CollectVillager : Villager                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      
{
    public CollectVillagerStateMachine StateMachineCollVill => _stateMachineCollVill;
    private CollectVillagerStateMachine _stateMachineCollVill; //state machine
    public ValuablesManager _valuablesManager {get; set;}
    
    public AISensor _aiSensor;
    public InventoryCollectVillager InventoryCollVil;
    
    public Transform[] PointsValuablesNpc;
    
    public CollectVillager()
    {
        _stateMachineCollVill = new CollectVillagerStateMachine();
    }
    public override void TransitionToEnergyLongState()
    {
        _stateMachineCollVill.TransitionTo(_stateMachineCollVill.EnergyLongCollVillState);
    }
    public override void TransitionToDefState()
    {
        _stateMachineCollVill.TransitionTo(_stateMachineCollVill.LootState);
    }
    public override void InitializeStateMachine()
    {
        _stateMachineCollVill.Init(this,_stateMachineCollVill.LootState);
    }

    public void DestroyEnemy(GameObject obj)
    {
        obj.SetActive(false);
    }
    private void EventFullInventory()
    {
        _stateMachineCollVill.TransitionTo(_stateMachineCollVill.FoldItemState);
    }
    private void EventSeeEnemies() //Метод для перехода в visibility
    {
        _stateMachineCollVill.TransitionTo(_stateMachineCollVill.VisibilityVillagerState);
        _aiSensor.isScanning = false;
    }
    public void Awake()
    {
        _aiSensor = GetComponent<AISensor>();
        InventoryCollVil = GetComponent<InventoryCollectVillager>();
    }

    public override void Start()
    {
        _aiSensor.EnemyVision += EventSeeEnemies;
        InventoryCollVil.FullInventory += EventFullInventory;
        base.Start();
    }

    public void Update()
    {
        _stateMachineCollVill.Execute();
    }

    public override void OnDestroy()
    {
        _aiSensor.EnemyVision -= EventSeeEnemies;
        InventoryCollVil.FullInventory -= EventFullInventory;
        base.OnDestroy();
    }
}
