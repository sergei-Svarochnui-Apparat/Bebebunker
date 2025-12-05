using UnityEngine;

public class LootVillagerState : IVillagerState
{
    private CollectVillagerStateMachine _stateMachine;
    private AbstractVillage _village;
    private int _villageIndex = 0;
    private int _returnValuables = 0;
    private Transform[] LootTargets;
    static readonly Collider[] _one = new Collider[1];

    public LootVillagerState(CollectVillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        if (!Physics.CheckSphere(_stateMachine.currentCollectVillager.transform.position, 0.2f,
                _stateMachine.currentCollectVillager.VillageLayerMask)) return;
        Physics.OverlapSphereNonAlloc(_stateMachine.currentCollectVillager.transform.position, 0.2f, _one,
            _stateMachine.currentCollectVillager.VillageLayerMask);
        if (!_one[0].TryGetComponent(out AbstractVillage village)) return;

        _village = village;
        LootTargets = _village.GetValueblesDots();
        if (LootTargets != null)
        {
            _stateMachine.currentCollectVillager.navMeshAgent.SetDestination(LootTargets[_villageIndex++].position);
        }
        else Debug.Log("пусто");//_stateMachine.TransitionTo(_stateMachine.DefaultState);//пока что пусть в дефолт уходят если не будет точек лута
    }

    public void Execute()
    {
        if (_village == null) //если null не выполнять 
        {
            Debug.Log("Ты где меня заспавнил,ало");
            return;
        }

        if (!_stateMachine.currentCollectVillager.navMeshAgent
                .pathPending //Если pathPending не вычисляется и оставшееся расстояние до цели <= стоп дистанция это через сколько единиц ему
            && _stateMachine.currentCollectVillager.navMeshAgent.remainingDistance <= _stateMachine.currentCollectVillager.navMeshAgent.stoppingDistance)
        {
            _stateMachine.currentCollectVillager.navMeshAgent.SetDestination(LootTargets[_villageIndex++].position);
            _villageIndex %= LootTargets.Length;
        }
    }
    public void Exit()
    {
        _village.ReturnValueblesDots(_returnValuables);
    }
}