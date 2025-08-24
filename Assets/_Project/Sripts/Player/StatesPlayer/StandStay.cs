using Unity.VisualScripting;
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
        _playerStateMachine.FPControlleR.CurrentVelocityZ();
        _playerStateMachine.BrainPlayer.EndJump();
    }
    public void Execute()
    {
        _playerStateMachine.FPControlleR.UpMove();
    }
    public void Exit()
    {

    }
}
