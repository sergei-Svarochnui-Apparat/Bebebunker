using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PlayerController
{
    [RequireComponent(typeof(FPController))]
    public class Player_v1 : MonoBehaviour
    {
        private bool _onJump = true;

        private FPController fpController;
        private InteractionSystem _interactionSystem;
        private PlayerInput _playerInput;
        private InputAction _move, _look, _jump, _sprint, _interact;

        private void Awake()
        {
            _playerInput = GetComponent<PlayerInput>();
        }

        private void OnMove(InputAction.CallbackContext context)
        {
            fpController.moveInput = context.ReadValue<Vector2>();
        }

        private void OnLook(InputAction.CallbackContext context)
        {
            fpController.lookInput = context.ReadValue<Vector2>();
        }

        private void OnSprint(InputAction.CallbackContext context)
        {
            fpController.sprintInput = context.ReadValueAsButton();
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            if (context.ReadValueAsButton())
            {
                fpController.TryJump();
            }

        }

        private void OnAttack(InputValue value)
        {

        }

        private void OnInteract(InputValue value)
        {
            if (!value.isPressed) // обычное нажатие
                _interactionSystem.Interact();
            
            
        }

        public void StartJump()
        {
            _onJump = true;
        }

        public void EndJump()
        {
            _onJump = false;
        }


        private void Start()
        {
            fpController = GetComponent<FPController>();
            _interactionSystem = GetComponent<InteractionSystem>();

            

            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }

        private void OnEnable()
        {
            var map = _playerInput.currentActionMap;
            
            _move = map["Move"];
            _look = map["Look"];
            _jump = map["Jump"];
            _sprint = map["Sprint"];
            _interact = map["Interact"];
            
            _move.performed += OnMove;
            
            _look.performed += OnLook;

            _sprint.started += OnSprint;
            _sprint.canceled += OnSprint;

            _jump.started += OnJump;
            _jump.canceled += OnJump;

        }
    }
}
