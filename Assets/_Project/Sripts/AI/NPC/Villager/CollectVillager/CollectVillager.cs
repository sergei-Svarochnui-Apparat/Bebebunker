using UnityEngine;

public class CollectVillager : Villager                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      
{
    public CollectVillagerStateMachine StateMachineCollVill => _stateMachineCollVill;
    private CollectVillagerStateMachine _stateMachineCollVill;
    
    public InventoryCollectVillager _inventoryCollVil;
    public AIManager _aiManager;
    
    //Получаем эти вещи через спавнер
    public Transform[] PointsValuablesNpc;
    public ValuablesManager _valuablesManager; 
    public CollectVillager()
    {
        _stateMachineCollVill = new CollectVillagerStateMachine();
    }
    public void TransitionToVisibility()
    {
        _stateMachineCollVill.TransitionTo(_stateMachineCollVill.VisibilityVillagerState);
    }
    public void TransitionToAttack()
    {
        
    }
    public void TransitionToFoldItem()
    {
        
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
        _stateMachineCollVill.Init(this, _stateMachineCollVill.LootState);
    }
    public void DestroyEnemy(GameObject obj)
    {
        obj.SetActive(false);
    }
    private void EventSeeEnemies() //Метод для перехода в visibility
    {
        _stateMachineCollVill.TransitionTo(_stateMachineCollVill.VisibilityVillagerState);
        _aiSensor.isScanning = false;
    }
    public void Awake()
    {
        _aiManager = GetComponent<AIManager>();
        _inventoryCollVil = GetComponent<InventoryCollectVillager>();
    }

    public override void Start()
    {
        _aiManager.OnAttack += TransitionToAttack;
        _aiManager.OnVisibility += TransitionToVisibility;
        _aiManager.OnDefault += TransitionToDefState;
        _aiManager.OnEnergyLong += TransitionToEnergyLongState;
        _aiManager.OnFoldItem += TransitionToFoldItem;
            
        //_aiSensor.EnemyVision += EventSeeEnemies;
        //InventoryCollVil.FullInventory += EventFullInventory;
        base.Start();
    }

    public void Update()
    {
        _stateMachineCollVill.Execute();
    }

    public override void OnDestroy()
    {
        _aiManager.OnAttack -= TransitionToAttack;
        _aiManager.OnVisibility -= TransitionToVisibility;
        _aiManager.OnDefault -= TransitionToDefState;
        _aiManager.OnEnergyLong -= TransitionToEnergyLongState;
        _aiManager.OnFoldItem -= TransitionToFoldItem;
        
        //_aiSensor.EnemyVision -= EventSeeEnemies;
        //InventoryCollVil.FullInventory -= EventFullInventory;
        base.OnDestroy();
    }
}
