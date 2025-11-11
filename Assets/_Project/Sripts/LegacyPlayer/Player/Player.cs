using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PlayerController
{
    [RequireComponent(typeof(FPController))]
    public class Player : MonoBehaviour
    {
        private bool _onJump = true;
        [Header("Components")] 
        [SerializeField] private FPController fpController;
        [SerializeField] private InteractionManager interactionManager;

        private void OnMove(InputValue value)
        {
            fpController.moveInput = value.Get<Vector2>();
        }

        private void OnLook(InputValue value)
        {
            fpController.lookInput = value.Get<Vector2>();
        }

        private void OnSprint(InputValue value)
        {
            fpController.sprintInput = value.isPressed;
        }

        private void OnJump(InputValue value)
        {

            if (value.isPressed && _onJump)
            {
                fpController.TryJump();
            }
            
        }

        private void OnAttack(InputValue value)
        {
            interactionManager.SetPlaceBuilding();
        }
        
        private void OnInteract(InputValue value)
        {
            interactionManager.OnCheckEnum(value.isPressed);
        }
        
        public void StartJump()
        {
            _onJump = true;
        }
        public void EndJump()
        {
            _onJump = false;
        }

        private void OnValidate()
        {
            if (fpController == null) fpController = GetComponent<FPController>();
        }

        private void Start()
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
        
        
    }
}
