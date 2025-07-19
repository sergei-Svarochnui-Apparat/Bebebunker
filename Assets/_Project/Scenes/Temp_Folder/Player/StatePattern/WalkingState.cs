using _Project.Scripts.Player.StatePattern;
using UnityEngine;
using UnityEngine.InputSystem;

public class WalkingState : IPlayerState
{
    private readonly PlayerStateMachine _stateMachine;
    
    private PlayerInput PlayerInput => _stateMachine.Input;
    
    private InputAction _move;
    private InputAction _sprint;
    private InputAction _jump;
    private InputAction _pause;
    private InputAction _look;
    private InputAction _fire;
    private InputAction _reload;
    private InputAction _interact;
    private InputAction _closeTip;
    
    private PlayerMovement CharMovement => _stateMachine.Movement;
    private CameraBobbing CamBobbing => _stateMachine.CameraBobbing;
    private PlayerMouseControl MouseControl => _stateMachine.MouseControl;
    private ObjectInHandBobbing ObjectInHandBobbing => _stateMachine.ObjectInHandBobbing;
    
    public WalkingState(PlayerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        _look = _stateMachine.Look;
        _pause = _stateMachine.Pause;
        _move = _stateMachine.Move;
        _sprint = _stateMachine.Sprint;
        _jump = _stateMachine.Jump;

        _jump.started += Jump;
        _look.performed += Look;
        //_move.started   += OnMoveStarted; 
        _move.canceled  += OnMoveCanceled;
        
        MouseControl.HideCursor();
    }

    public void Execute()
    {
        CharMovement.CheckGround();
        CharMovement.Movement();
        CharMovement.Gravity();
        
        ObjectInHandBobbing.ResetPosition();
        Vector2 lookInput  = _look.ReadValue<Vector2>();
        Vector2 moveInput  = _move.ReadValue<Vector2>();
        
        ObjectInHandBobbing.StrafeInput = moveInput.x;
        ObjectInHandBobbing.SwayPosition(lookInput);

        if (CharMovement.isGrounded)
        {
            CamBobbing.WalkBobbing();
            ObjectInHandBobbing.WalkBobbing();
        }
        
        
        if (_sprint.IsPressed())
        {
            _stateMachine.TransitionTo(_stateMachine.sprintingState);
        }
    }

    public void Exit()
    {
        UnSubEvents();
    }
    
    //
    private void Look(InputAction.CallbackContext ctx)
    {
        MouseControl.Look(ctx);
    }
    
    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        _stateMachine.TransitionTo(_stateMachine.idleState);
    }
    
    private void Jump(InputAction.CallbackContext ctx)
    {
        CharMovement.Jump();
    }
    
    private void UnSubEvents()
    {
        _jump.started -= Jump;
        _look.performed -= Look;
    }
}
