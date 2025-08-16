using UnityEngine;

public class DeafaultState : IPlayerStates
{
    private PlayerStateMachine _playerStateMachine;
    public DeafaultState(PlayerStateMachine playerStateMachine)
    {
        _playerStateMachine = playerStateMachine;
    }
    public void Enter()
    {

    }
    public void Execute()
    {
        //if ()
        {

        }
    }
    public void Exit()
    {

    }
}
