using UnityEngine;
using UnityEngine.InputSystem;

namespace _Project.Scripts.Player.StatePattern
{
    public class IdleState : IPlayerState
    {
        private readonly PlayerStateMachine _stateMachine;
        private PlayerInput PlayerInput => _stateMachine.Input;
        private PlayerMovement PlayerMovementControl => _stateMachine.Movement;
        private PlayerMouseControl MouseControl => _stateMachine.MouseControl;
        private CameraBobbing CamBobbing => _stateMachine.CameraBobbing;
        private ObjectInHandBobbing ObjectInHandBobbing => _stateMachine.ObjectInHandBobbing;
        
        private InputAction _move;
        private InputAction _jump;
        private InputAction _look;
        
        public IdleState(PlayerStateMachine stateMachine)
        {
            _stateMachine = stateMachine;
        }

        public void Enter()
        {
            _look = _stateMachine.Look;
            _move = _stateMachine.Move;
            _jump = _stateMachine.Jump;
            
            _look.performed += Look;
            _jump.started += Jump;
            _move.started += ChangeToWalkingState;
            
            MouseControl.HideCursor();
        }

        public void Execute()
        {
            PlayerMovementControl.CheckGround();
            PlayerMovementControl.Movement();
            PlayerMovementControl.Gravity();
            
            CamBobbing.ResetPosition();
            
            ObjectInHandBobbing.ResetPosition();
            Vector2 lookInput  = _look.ReadValue<Vector2>();
            Vector2 moveInput  = _move.ReadValue<Vector2>();
        
            ObjectInHandBobbing.StrafeInput = moveInput.x;
            ObjectInHandBobbing.SwayPosition(lookInput);
            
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
        
        private void Jump(InputAction.CallbackContext ctx)
        {
            PlayerMovementControl.Jump();
        }
        
        private void ChangeToWalkingState(InputAction.CallbackContext context)
        {
            _stateMachine.TransitionTo(_stateMachine.walkingState);
        }
        
        private void UnSubEvents()
        {
            _look.performed -= Look;
            _jump.started -= Jump;
            _move.started -= ChangeToWalkingState;
        }
    }
}