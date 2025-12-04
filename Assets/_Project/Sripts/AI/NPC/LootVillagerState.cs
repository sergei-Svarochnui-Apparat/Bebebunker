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
        if (!Physics.CheckSphere(_stateMachine.currentVillager.transform.position, 0.2f,
                _stateMachine.currentVillager.VillageLayerMask)) return;
        Physics.OverlapSphereNonAlloc(_stateMachine.currentVillager.transform.position, 0.2f, _one,
            _stateMachine.currentVillager.VillageLayerMask);
        if (!_one[0].TryGetComponent(out AbstractVillage village)) return;

        _village = village;
        LootTargets = _village.GetValueblesDots();
        if (LootTargets != null)
        {
            _stateMachine.currentVillager.navMeshAgent.SetDestination(LootTargets[_villageIndex++].position);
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

        if (!_stateMachine.currentVillager.navMeshAgent
                .pathPending //Если pathPending не вычисляется и оставшееся расстояние до цели <= стоп дистанция это через сколько единиц ему
            && _stateMachine.currentVillager.navMeshAgent.remainingDistance <= _stateMachine.currentVillager.navMeshAgent.stoppingDistance)
        {
            _stateMachine.currentVillager.navMeshAgent.SetDestination(LootTargets[_villageIndex++].position);
            _villageIndex %= LootTargets.Length;
        }
    }
    public void Exit()
    {
        _village.ReturnValueblesDots(_returnValuables);
    }
}