using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PlayerController
{
    [RequireComponent(typeof(FPController))]
    public class Player : MonoBehaviour
    {
        [Header("Components")] 
        [SerializeField] private FPController fpController;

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
            print(fpController.sprintInput);
        }

        private void OnJump(InputValue value)
        {
            if (value.isPressed)
            {
                print("Jump");
                fpController.TryJump();
            }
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
