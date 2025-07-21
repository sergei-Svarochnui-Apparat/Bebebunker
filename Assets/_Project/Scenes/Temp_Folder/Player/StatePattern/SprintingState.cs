using _Project.Scripts.Player.StatePattern;
using UnityEngine;
using UnityEngine.InputSystem;

public class SprintingState : IPlayerState
{
    private readonly PlayerStateMachine _stateMachine;
    
    private PlayerInput PlayerInput => _stateMachine.Input;
    
    private InputAction _move;
    private InputAction _sprint;
    private InputAction _jump;
    private InputAction _look;
    
    private PlayerMovement CharMovement => _stateMachine.Movement;
    private CameraBobbing CamBobbing => _stateMachine.CameraBobbing;
    private PlayerMouseControl MouseControl => _stateMachine.MouseControl;
    private ObjectInHandBobbing ObjectInHandBobbing => _stateMachine.ObjectInHandBobbing;
    
    public SprintingState(PlayerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        _look = _stateMachine.Look;
        _jump = _stateMachine.Jump;
        _move = _stateMachine.Move;
        _sprint = _stateMachine.Sprint;
        
        _jump.started += Jump;
        _sprint.canceled += TransitionToWalking;
        _move.canceled += TransitionToIdle;
        _look.performed += Look;
        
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
            CamBobbing.StrafeInput = moveInput.x;
            CamBobbing.SprintBobbing();
            ObjectInHandBobbing.SprintBobbing();
        }
    }
    
    public void Exit()
    {
        UnSubEvents();
    }
    
    //
    private void TransitionToWalking(InputAction.CallbackContext context)
    {
        _stateMachine.TransitionTo(_stateMachine.walkingState);
    }
    private void TransitionToIdle(InputAction.CallbackContext context)
    {
        _stateMachine.TransitionTo(_stateMachine.idleState);
    }
    private void Jump(InputAction.CallbackContext ctx)
    {
        CharMovement.Jump();
    }
    private void Look(InputAction.CallbackContext ctx)
    {
        MouseControl.Look(ctx);
    }
    
    private void UnSubEvents()
    {
        _jump.started -= Jump;
        _sprint.canceled -= TransitionToWalking;
        _move.canceled -= TransitionToIdle;
        _look.performed -= Look;

    }
}
