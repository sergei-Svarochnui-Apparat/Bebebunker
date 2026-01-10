using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

namespace PlayerController
{
    [RequireComponent(typeof(FPController))]
    public class Player_v1 : MonoBehaviour
    {
        public FPController Controller => fpController;

        private bool _onJump = true;

        private FPController fpController;
        private InteractionSystem _interactionSystem;
        private PlayerInput _playerInput;
        private InputAction _move, _look, _jump, _sprint, _interact, _inventory;
        private PlayerInventoryStateMachine _stateMachine;
        
        bool _holdActive;
        double _holdStart;
        float _holdDuration;

        private void Awake()
        {
            _playerInput = GetComponent<PlayerInput>();
        }

        private void Start()
        {
            fpController = GetComponent<FPController>();
            _interactionSystem = GetComponent<InteractionSystem>();
            _stateMachine = new PlayerInventoryStateMachine(this);
            
            _stateMachine.Initialize(this, _stateMachine.DefaultState);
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

        private void OnInteract(InputAction.CallbackContext context)
        {
            if (context.started && context.interaction is HoldInteraction hold)
            {
                _holdDuration = hold.duration > 0 ? hold.duration : InputSystem.settings.defaultHoldTime;
                _holdStart = Time.realtimeSinceStartupAsDouble;
                _holdActive = true;
                _interactionSystem.BeginHold(_holdDuration);
            }
            else if (context.performed)
            {
                _holdActive = false;
                _interactionSystem.Interact();
            }
            else if (context.canceled && context.interaction is HoldInteraction)
            {
                _holdActive = false;
                _interactionSystem.CancelHold();
            }
        }
        
        private void OnInteractLegacy(InputValue value)
        {
            if (!value.isPressed) // обычное нажатие
                _interactionSystem.Interact();
        }

        private void OnOpenInventory(InputAction.CallbackContext context)
        {
            _stateMachine.TransitionTo(_stateMachine.InventoryState);
        }

        private void OnCloseInventory(InputAction.CallbackContext context)
        {
            _stateMachine.TransitionTo(_stateMachine.DefaultState);
        }



        private void OnEnable()
        {
            var map = _playerInput.currentActionMap;
            
            _move = map["Move"];
            _look = map["Look"];
            _jump = map["Jump"];
            _sprint = map["Sprint"];
            _interact = map["Interact"];
            _inventory = map["Inventory"];
            
            
            _move.performed += OnMove;
            
            _look.performed += OnLook;

            _sprint.started += OnSprint;
            _sprint.canceled += OnSprint;

            _jump.started += OnJump;
            _jump.canceled += OnJump;
            
            _interact.started += OnInteract;
            _interact.performed += OnInteract;
            _interact.canceled += OnInteract;
            
            
            _inventory.started += OnOpenInventory;
            _inventory.canceled += OnCloseInventory;

        }

        private bool isInventory;
        
        private void Update()
        {
            _stateMachine.Execute();
            
            if (!_holdActive) return;
            
            double elapsed = Time.realtimeSinceStartupAsDouble - _holdStart;
            float t = Mathf.Clamp01((float)(elapsed / _holdDuration));
            _interactionSystem.UpdateHoldProgress(t);
            
        }
    }
}
