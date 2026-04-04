using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

namespace PlayerController
{
    [RequireComponent(typeof(FPController))]
    public class Player_v1 : MonoBehaviour
    {
        public FPController Controller => fpController;

        private FPController fpController;
        private InteractionSystem _interactionSystem;
        private PlayerInput _playerInput; 
        //private PlayerInventoryStateMachine _stateMachine;

        private InputAction _move;
        private InputAction _look;
        private InputAction _jump;
        private InputAction _sprint;
        private InputAction _interact;
        private InputAction _inventory;

        private bool _holdActive;
        private double _holdStart;
        private float _holdDuration;

        private void Awake()
        {
            _playerInput = GetComponent<PlayerInput>();
        }

        private void Start()
        {
            fpController = GetComponent<FPController>();
            _interactionSystem = GetComponent<InteractionSystem>();

            //_stateMachine = new PlayerInventoryStateMachine(this);
            //_stateMachine.Initialize(this, _stateMachine.DefaultState);
        }

        private void OnEnable()
        {
            if (_playerInput == null)
                _playerInput = GetComponent<PlayerInput>();

            var map = _playerInput.currentActionMap;
            if (map == null) return;

            _move = map["Move"];
            _look = map["Look"];
            _jump = map["Jump"];
            _sprint = map["Sprint"];
            _interact = map["Interact"];
            _inventory = map["Inventory"];

            if (_move != null) _move.performed += OnMove;
            if (_move != null) _move.canceled += OnMove;

            if (_look != null) _look.performed += OnLook;
            if (_look != null) _look.canceled += OnLook;

            if (_sprint != null) _sprint.started += OnSprint;
            if (_sprint != null) _sprint.canceled += OnSprint;

            if (_jump != null) _jump.started += OnJump;

            if (_interact != null) _interact.started += OnInteract;
            if (_interact != null) _interact.performed += OnInteract;
            if (_interact != null) _interact.canceled += OnInteract;

            if (_inventory != null) _inventory.started += OnInventoryToggle;
        }

        private void OnDisable()
        {
            if (_move != null) _move.performed -= OnMove;
            if (_move != null) _move.canceled -= OnMove;

            if (_look != null) _look.performed -= OnLook;
            if (_look != null) _look.canceled -= OnLook;

            if (_sprint != null) _sprint.started -= OnSprint;
            if (_sprint != null) _sprint.canceled -= OnSprint;

            if (_jump != null) _jump.started -= OnJump;

            if (_interact != null) _interact.started -= OnInteract;
            if (_interact != null) _interact.performed -= OnInteract;
            if (_interact != null) _interact.canceled -= OnInteract;

            if (_inventory != null) _inventory.started -= OnInventoryToggle;
        }

        private void Update()
        {
            //_stateMachine?.Execute();

            if (!_holdActive) return;

            double elapsed = Time.realtimeSinceStartupAsDouble - _holdStart;
            float t = Mathf.Clamp01((float)(elapsed / _holdDuration));
            _interactionSystem.UpdateHoldProgress(t);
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
                fpController.TryJump();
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

        private void OnInventoryToggle(InputAction.CallbackContext context)
        {
            /*if (!context.started) return;
            if (_stateMachine == null) return;

            if (_stateMachine.CurrentState == _stateMachine.InventoryState ||
                _stateMachine.CurrentState == _stateMachine.QuotaInventoryState)
            {
                _stateMachine.CloseAnyInventory();
            }
            else
            {
                _stateMachine.OpenRegularInventory();
            }*/
        }

        public void OpenQuotaChest(QuotaChest chest)
        {
            /*if (_stateMachine == null || chest == null) return;
            _stateMachine.OpenQuotaInventory(chest);*/
        }
    }
}