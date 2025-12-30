using UnityEngine;

public class LootVillagerState : IVillagerState
{
    private CollectVillagerStateMachine _stateMachine;
    private int _villageIndex = 0;


    public LootVillagerState(CollectVillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        
        Debug.Log("ENTER");
        //Debug.Log(_stateMachine.currentCollectVillager.navMeshAgent.SetDestination(_stateMachine.currentCollectVillager.PointsValuablesNpc[_villageIndex++].position));почему то когда я не писал такой debug на 
        //проверку есть ли там точка или нет, у меня не работала проверка которая ниже,а вот когда я проверку ну то есть debug прописал всё заработало это пиздец я не знаю почему... unity удивляет
        
        if (_stateMachine.currentCollectVillager.navMeshAgent.SetDestination(_stateMachine.currentCollectVillager.PointsValuablesNpc[_villageIndex++].position))
        {
            Debug.Log("Loot villager entered");
            _stateMachine.currentCollectVillager.navMeshAgent.SetDestination(_stateMachine.currentCollectVillager.PointsValuablesNpc[_villageIndex++].position);
        }
        else Debug.Log("пусто");//_stateMachine.TransitionTo(_stateMachine.DefaultState);//пока что пусть в дефолт уходят если не будет точек лута
    }

    public void Execute()
    {
        // if (_village == null) //если null не выполнять 
        // {
        //     Debug.Log("Ты где меня заспавнил,ало");
        //     return;
        // }

        if (!_stateMachine.currentCollectVillager.navMeshAgent.pathPending //Если pathPending не вычисляется и оставшееся расстояние до цели <= стоп дистанция это через сколько единиц ему
            && _stateMachine.currentCollectVillager.navMeshAgent.remainingDistance <= _stateMachine.currentCollectVillager.navMeshAgent.stoppingDistance)
        {
            _stateMachine.currentCollectVillager.navMeshAgent.SetDestination(_stateMachine.currentCollectVillager.PointsValuablesNpc[_villageIndex++].position);
            _villageIndex %= _stateMachine.currentCollectVillager.PointsValuablesNpc.Length;
        }
    }
    public void Exit()
    {
        // _village.ReturnValueblesDots(_returnValuables);
    }
}