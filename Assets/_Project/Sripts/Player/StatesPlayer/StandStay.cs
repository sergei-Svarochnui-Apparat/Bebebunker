using UnityEngine;

public class StandStay : IPlayerStates
{
    private PlayerStateMachine _playerStateMachine;
    public StandStay(PlayerStateMachine playerStateMachine)
    {
        _playerStateMachine = playerStateMachine;
    }

    public void Enter()
    {

    }
    public void Execute()
    {

    }
    public void Exit()
    {

    }
}
