using UnityEngine;

public class SentimentVillagerState : IVillagerState
{
    private VillagerStateMachine _stateMachine; 
    private AbstractVillage _village;
    private int _villageIndex = 0;
    private float _sentimentTime = 10f;
    static readonly Collider[] _one = new Collider[1];

    public SentimentVillagerState(VillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    public void Enter()
    {
        if (!Physics.CheckSphere(_stateMachine.currentVillager.transform.position, 0.2f, _stateMachine.currentVillager.VillageLayerMask)) return; 
        Physics.OverlapSphereNonAlloc(_stateMachine.currentVillager.transform.position, 0.2f, _one, _stateMachine.currentVillager.VillageLayerMask); 

        if (!_one[0].TryGetComponent(out AbstractVillage village)) return;

        _village = village;
        Transform sent = _village.GetSentimentsPoint(_villageIndex);
        if (sent != null)
        {
            _stateMachine.currentVillager.navMeshAgent.SetDestination(sent.position);
        }
        else _stateMachine.TransitionTo(_stateMachine.DefaultState);
    }
    public void Execute()
    {
        if (_village == null)
        {
            Debug.Log("�� ��� ���� ���������,���");

            return;
        }
        if (!_stateMachine.currentVillager.navMeshAgent.pathPending
        && _stateMachine.currentVillager.navMeshAgent.remainingDistance <= _stateMachine.currentVillager.navMeshAgent.stoppingDistance)
        {
            DoSentiment();
        }
    }
    public void Exit()
    {
        _sentimentTime = 10f;
        _village.ReturnSentimentsPoint(_villageIndex);
    }
    void DoSentiment()
    {
        _sentimentTime -= Time.deltaTime;
        if (_sentimentTime < 0.00000f)
        {
            //Debug.Log("����� �������");
            _stateMachine.currentVillager.Sentiment = 1f;
            _stateMachine.TransitionTo(_stateMachine.DefaultState);
        }
    }
}
