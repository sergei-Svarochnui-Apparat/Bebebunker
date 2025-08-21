using System;
using Unity.Cinemachine;
using UnityEngine;

namespace PlayerController
{
    [RequireComponent(typeof(CharacterController))]
    public class FPController : MonoBehaviour
    {
        [Header("Movement Parameters")] 
        public float MaxSpeed => sprintInput ? runSpeed : walkSpeed;
        public float Acceleration => sprintInput ? accelerationRunSpeed : accelerationWalkSpeed;
        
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
        public Vector2 lookSensitivity = new Vector2(0.1f, 0.1f);
        public float pitchLimit = 90f;
        [SerializeField] private float currentPitch = 0f;

        [Header("Physics Params")] 
        [SerializeField] private float gravityScale = 3f;
        public float verticalVelocity;
        public Vector3 CurrentVelocity { get; private set; }
        public float CurrentSpeed { get; private set; }
        public bool isGrounded => _characterController.isGrounded;
        [SerializeField] private bool _onStay = true;
        public bool OnStay => _onStay;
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
                return isSprinting ? cameraSprintFOV : cameraNormalFOV;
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

        void Update()
        {

            print(verticalVelocity);
            //MoveUpdate();
            //LookUpdate();
            //CameraUpdate();

            if (Input.GetKeyDown(KeyCode.R))
            {
                verticalVelocity = 0;
            }
        }

        private void OnCollisionEnter(Collision other)
        {
            print(other.gameObject.name);
        }
        
        public void CurrentVelocityZ()
        {
            CurrentVelocity = Vector3.zero;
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

            CollisionFlags flags = _characterController.Move(fullVector * Time.deltaTime);
        }

        public void MoveUpdate()
        {
            Vector3 motion = transform.forward * moveInput.y + transform.right * moveInput.x;
            motion.y = 0f;
            motion.Normalize();
            
            if (motion.sqrMagnitude > 0.01f)
            {
                CurrentVelocity = Vector3.MoveTowards(CurrentVelocity, motion * MaxSpeed,
                    Acceleration * Time.deltaTime);

            }
            else
            {
                CurrentVelocity = Vector3.MoveTowards(CurrentVelocity, Vector3.zero, Acceleration * Time.deltaTime);
            }

            if (isGrounded && verticalVelocity <= 0.01f)
                verticalVelocity = -gravityScale;
            else
            {
                verticalVelocity += Physics.gravity.y * (gravityScale * Time.deltaTime);
            }

            Vector3 fullVector = new Vector3(CurrentVelocity.x, verticalVelocity, CurrentVelocity.z);
            
            CollisionFlags flags = _characterController.Move(fullVector * Time.deltaTime);

            if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0.1f)
            {
                verticalVelocity = 0;
            }
            
            CurrentSpeed = CurrentVelocity.magnitude;
        }

        public void LookUpdate()
        {
            Vector2 input = new Vector2(lookInput.x * lookSensitivity.x, lookInput.y * lookSensitivity.y);
            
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

            print(isGrounded);
            if (isGrounded == false)
            {
                
                return;
            }
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * Physics.gravity.y * gravityScale);

        }
    }
}
