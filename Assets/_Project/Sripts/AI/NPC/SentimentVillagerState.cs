using UnityEngine;

public class SentimentVillagerState : IVillagerState
{
    private VillagerStateMachine _stateMachine; 
    private AbstractVillage _village;
    private int _villageIndex = 0;
    private float _sentimentTime = 10f;


    public SentimentVillagerState(VillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    public void Enter()
    {
        if (_stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager.SentimentDot.position))
        {
            _stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager.SentimentDot.position);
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
    }
    void DoSentiment()
    {
        _sentimentTime -= Time.deltaTime;
        if (_sentimentTime < 0.00000f)
        {
            _stateMachine.currentVillager.Sentiment = 1f;
            _village.ReturnSentimentsPoint(_villageIndex);
            _stateMachine.TransitionTo(_stateMachine.DefaultState);
        }
    }
}
