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
        Debug.Log("Стэй");
    }
    public void Execute()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            _playerStateMachine.SwitchState(_playerStateMachine.DefaultState);
            WorkbenchInteractable._OnCamera.Invoke();
        }
        _playerStateMachine.FPControlleR.UpMove();
        //_playerStateMachine.BrainPlayer.enabled = false;
    }
    public void Exit()
    {

    }
}
