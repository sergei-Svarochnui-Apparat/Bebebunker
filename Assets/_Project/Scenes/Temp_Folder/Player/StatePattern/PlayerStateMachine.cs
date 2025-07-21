using UnityEngine;
using UnityEngine.InputSystem;

namespace _Project.Scripts.Player.StatePattern
{
    public class PlayerStateMachine
    {
        public IPlayerState CurrentState { get; private set; }
        public PlayerInput Input { get; private set; }
        public PlayerMovement Movement { get; private set; }
        public PlayerMouseControl MouseControl { get; private set; }
        public CameraBobbing CameraBobbing { get; private set; }
        public ObjectInHandBobbing ObjectInHandBobbing { get; private set; }
        //public Weapon CurrentWeapon { get; private set; }

        public IPlayerState idleState;
        public IPlayerState walkingState;
        public IPlayerState sprintingState;
        public IPlayerState pauseMenu;
        public IPlayerState dieState;

        public InputAction Move { get; private set; }
        public InputAction Sprint { get; private set; }
        public InputAction Jump { get; private set; }
        public InputAction Pause { get; private set; }
        public InputAction Look { get; private set; }

        public PlayerStateMachine()
        {
            idleState = new IdleState(this);
            walkingState = new WalkingState(this);
            sprintingState = new SprintingState(this);
        }

        public void Initialize(IPlayerState state, PlayerInput input, PlayerMovement movement,
            CameraBobbing cameraBobbing
            , PlayerMouseControl mouseControl, ObjectInHandBobbing objectInHandBobbing)
        {
            Input = input;
            Movement = movement;
            CameraBobbing = cameraBobbing;
            MouseControl = mouseControl;
            ObjectInHandBobbing = objectInHandBobbing;
            
            Move = Input.actions["Move"];
            Sprint = Input.actions["Sprint"];
            Jump = Input.actions["Jump"];
            Look = Input.actions["Look"];
            
            CurrentState = state;
            CurrentState.Enter();
        }
        
        public void TransitionTo(IPlayerState newState)
        {
            CurrentState.Exit();
            CurrentState = newState;
            CurrentState.Enter();
        }
        
        public void Execute()
        {
            if (CurrentState != null)
                CurrentState.Execute();
        }
    }
}
