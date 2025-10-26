using System;
using Unity.Cinemachine;
using UnityEngine;

namespace PlayerController
{

    public class FPController : MonoBehaviour
    {
        [Header("Movement Parameters")] 
        [SerializeField] float coyoteTime = 0.15f;
        [SerializeField] float jumpBufferTime = 0.10f;
        [SerializeField] private float walkSpeed = 15;
        [SerializeField] private float runSpeed = 60;
        [SerializeField] private float accelerationWalkSpeed = 90;
        [SerializeField] private float accelerationRunSpeed = 300;
        [SerializeField] private float jumpHeight = 2f;
        
        [Header("Camera Parameters")] 
        [SerializeField] private float cameraNormalFOV = 75;
        [SerializeField] private float cameraSprintFOV = 90;
        [SerializeField] private float CameraFOVSmoothing = 1f;
        
        [Header("Inputs")] 
        public Vector2 moveInput;
        public Vector2 lookInput;
        public bool sprintInput;
        
        [Header("Components")]
        [SerializeField] CinemachineCamera fpCamera;
        private CharacterController _characterController;
        
        [Header("Look Parameters")]
        public Vector2 lookSensitivity = new Vector2(0.01f, 0.01f);
        public int lookSensMultiplier = 10;
        public float pitchLimit = 90f;
        [SerializeField] private float currentPitch = 0f;

        [Header("Physics Params")] 
        [SerializeField] private float gravityScale = 3f;
        public float verticalVelocity;
        public Vector3 CurrentVelocity { get; private set; }
        public float CurrentSpeed { get; private set; }
        public bool isGrounded => _characterController.isGrounded;
        
        //public bool OnStay => _onStay;
        
        
        private float _currSpeed => sprintInput & moveInput.y >= 1 ? runSpeed : moveInput.y <= -0.5f ?  walkSpeed / 2 : walkSpeed;
        private float Acceleration => sprintInput & moveInput.y >= 1 ? accelerationRunSpeed : moveInput.y <= -0.5f ? accelerationWalkSpeed / 2 : accelerationRunSpeed;
        private float _coyoteTimer;
        private bool _groundedPrev;
        private float _jumpBufferTimer;
        
        public bool isSprinting
        {
            get
            {
                return sprintInput && CurrentSpeed > 0.1f;
            }
        }

        private float TargetCameraFOV
        {
            get
            {
                return isSprinting & moveInput.y >= 1 ? cameraSprintFOV : cameraNormalFOV;
            }
        }
        
        public float CurrentPitch
        {
            get => currentPitch;
            set
            {
                currentPitch = Mathf.Clamp(value, -pitchLimit, pitchLimit);
            }
        }

        void Start()
        {
            _characterController = GetComponent<CharacterController>();
        }

        private void Update()
        {
            LookUpdate();
            CameraUpdate();
            Movement();
        }

        public void CurrentVelocityZ()
        {
            CurrentVelocity = Vector3.zero;
        }

        

        public void Movement()
        {
            if (_coyoteTimer > 0f) _coyoteTimer -= Time.deltaTime;
            if (_jumpBufferTimer > 0f) _jumpBufferTimer -= Time.deltaTime;
            
            Vector3 dir = transform.right * moveInput.x + transform.forward * moveInput.y;
            if (dir.sqrMagnitude > 1f) dir.Normalize();
            Vector3 vel = dir * _currSpeed;
            
            if (_groundedPrev && verticalVelocity <= 0f) verticalVelocity = -2f;
            else verticalVelocity += Physics.gravity.y * gravityScale * Time.deltaTime;
            
            if (_jumpBufferTimer > 0f && (_groundedPrev || _coyoteTimer > 0f))
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * Physics.gravity.y * gravityScale);
                _jumpBufferTimer = 0f;
                _coyoteTimer = 0f;
                _groundedPrev = false;
            }

            vel.y = verticalVelocity;
            
            CollisionFlags flags = _characterController.Move(vel * Time.deltaTime);
            
            if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
                verticalVelocity = 0f;
            
            bool groundedNow = (flags & CollisionFlags.Below) != 0;
            if (groundedNow)
            {
                _coyoteTimer = coyoteTime; 
                if (verticalVelocity < 0f) verticalVelocity = -2f;
            }
            _groundedPrev = groundedNow;
            
        }

        
        
        public void UpMove()
        {
            if (isGrounded && verticalVelocity <= 0.01f)
                verticalVelocity = -gravityScale;
            else
            {
                verticalVelocity += Physics.gravity.y * (gravityScale * Time.deltaTime);
            }
            Vector3 fullVector = new Vector3(CurrentVelocity.x, verticalVelocity, CurrentVelocity.z);

            _characterController.Move(fullVector * Time.deltaTime);
        }
        
        public void LookUpdate()
        {
            Vector2 input = new Vector2(lookInput.x * lookSensitivity.x * lookSensMultiplier, lookInput.y * lookSensitivity.y * lookSensMultiplier);
            
            CurrentPitch -= input.y;
            fpCamera.transform.localRotation = Quaternion.Euler(currentPitch, 0f, 0f);
            
            transform.Rotate(Vector3.up * input.x);
        }

        public void CameraUpdate()
        {
            float targetFOV = cameraNormalFOV;

            if (isSprinting)
            {
                float speedRatio = CurrentSpeed / runSpeed;
                
                targetFOV = Mathf.Lerp(cameraNormalFOV, cameraSprintFOV, speedRatio);
            }
            
            fpCamera.Lens.FieldOfView = Mathf.Lerp(fpCamera.Lens.FieldOfView, targetFOV, CameraFOVSmoothing * Time.deltaTime);
        }

        public void TryJump()
        {
            _jumpBufferTimer = jumpBufferTime;
        }
    }
}
