using UnityEngine;
using UnityEngine.InputSystem;

namespace _Project.Scripts.Player.StatePattern
{
    public class PlayerLogic : MonoBehaviour
    {
        private CameraBobbing _cameraBobbing;
        private PlayerInput _playerInput;
        private PlayerMovement _characterMovement;
        private PlayerMouseControl _characterMouseControl;
        private ObjectInHandBobbing _objectInHandBobbing;
        private FallingShake _fallingShake;
        private ObjFallingShake _objFallingShake;

        [SerializeField] private PlayerStateMachine _stateMachine;
        public void Awake()
        {
            _stateMachine = new PlayerStateMachine();
            _playerInput = GetComponent<PlayerInput>();
            _characterMovement = GetComponent<PlayerMovement>();
            _characterMouseControl = GetComponent<PlayerMouseControl>();
            _cameraBobbing = GetComponentInChildren<CameraBobbing>();
            _objectInHandBobbing = GetComponentInChildren<ObjectInHandBobbing>();
            _fallingShake = GetComponentInChildren<FallingShake>();
            _objFallingShake = GetComponentInChildren<ObjFallingShake>();
        }
        
        void Start()
        {
            _stateMachine.Initialize(_stateMachine.idleState, _playerInput, _characterMovement, _cameraBobbing, 
                _characterMouseControl, _objectInHandBobbing);

            _characterMovement.OnJumped += Jump;
            _characterMovement.OnLanded += Land;
        }
        
        public void TransitionToState(IPlayerState newState)
        {
            _stateMachine.TransitionTo(newState);
        }
        
        void Update()
        {
            if (_stateMachine.CurrentState != null)
            {
                _stateMachine.Execute();
            }
        }
        
        private void Jump()
        {
            _fallingShake.ShakeJump();
            _objFallingShake.ShakeJump();
        }

        private void Land()
        {
            _fallingShake.ShakeLand();
            _objFallingShake.ShakeLand();
        }
        private void OnDestroy()
        {
            if (_stateMachine.CurrentState != null)
            {
                _stateMachine.CurrentState.Exit();
            }
            
            _characterMovement.OnJumped -= Jump;
            _characterMovement.OnLanded -= Land;
        }
    }
    
    
}
