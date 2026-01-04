using UnityEngine;

public class SentimentVillagerState : IVillagerState
{
    private VillagerStateMachine _stateMachine;
    private float _sentimentTime = 10f;

    public SentimentVillagerState(VillagerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
    public void Enter()
    {
        if (_stateMachine.currentVillager.SentimentDot == null)
        {
            Debug.Log("Поставь точку!! НАСТРОЕНИЯ");
        }
        if (_stateMachine.currentVillager.SentimentDot != null)
        {
            _stateMachine.currentVillager.navMeshAgent.SetDestination(_stateMachine.currentVillager.SentimentDot.position);
        }
        else
        {
            _stateMachine.currentVillager.Sentiment = 1f;// тоже самое что и с едой на всякий случай чтобы не было повторений 999 раз
            
            _stateMachine.TransitionTo(_stateMachine.DefaultState);
        }
    }
    public void Execute()
    {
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
            
            _stateMachine.TransitionTo(_stateMachine.DefaultState);
        }
    }
}
