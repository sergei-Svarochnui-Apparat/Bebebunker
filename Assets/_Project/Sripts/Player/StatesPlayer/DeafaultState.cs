using PlayerController;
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
        _playerStateMachine.BrainPlayer.StartJump();
        //Debug.Log("Дефолт");

    }
    public void Execute()
    {
        _playerStateMachine.FPControlleR.MoveUpdate();
        _playerStateMachine.FPControlleR.LookUpdate();
        _playerStateMachine.FPControlleR.CameraUpdate();
    }
    public void Exit()
    {

    }
}
