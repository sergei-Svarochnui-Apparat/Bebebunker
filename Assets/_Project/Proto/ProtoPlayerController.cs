using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ProtoPlayerController : MonoBehaviour
{
    [Header("Links")]
    [SerializeField] private Transform cameraHolder;

    [Header("Move")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runSpeed = 8f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float jumpHeight = 1.5f;

    [Header("Look")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float maxLookAngle = 80f;

    [Header("Head Bob")]
    [SerializeField] private float walkBobSpeed = 10f;
    [SerializeField] private float runBobSpeed = 15f;
    [SerializeField] private float bobAmount = 0.05f;

    private CharacterController _characterController;
    private Vector3 _velocity;
    private Vector3 _moveDirection;
    private float _xRotation;
    private float _bobTimer;
    private Vector3 _cameraStartLocalPos;
    private bool _isRunning;

    private void Start()
    {
        _characterController = GetComponent<CharacterController>();

        if (cameraHolder == null)
            cameraHolder = Camera.main.transform;

        _cameraStartLocalPos = cameraHolder.localPosition;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Look();
        Move();
        HeadBob();
    }

    private void Look()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        _xRotation -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, -maxLookAngle, maxLookAngle);

        cameraHolder.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
    }

    private void Move()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        _moveDirection = (transform.right * moveX + transform.forward * moveZ).normalized;

        bool hasMoveInput = moveX != 0 || moveZ != 0;
        _isRunning = Input.GetKey(KeyCode.LeftShift) && hasMoveInput;

        float currentSpeed = _isRunning ? runSpeed : walkSpeed;

        if (_characterController.isGrounded && _velocity.y < 0f)
            _velocity.y = -2f;

        if (_characterController.isGrounded && Input.GetButtonDown("Jump"))
            _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        _velocity.y += gravity * Time.deltaTime;

        Vector3 finalMove = _moveDirection * currentSpeed;
        finalMove.y = _velocity.y;

        _characterController.Move(finalMove * Time.deltaTime);
    }

    private void HeadBob()
    {
        bool isMoving = _moveDirection.magnitude > 0.1f && _characterController.isGrounded;

        if (isMoving)
        {
            float currentBobSpeed = _isRunning ? runBobSpeed : walkBobSpeed;

            _bobTimer += Time.deltaTime * currentBobSpeed;

            float bobOffsetY = Mathf.Sin(_bobTimer) * bobAmount;
            float bobOffsetX = Mathf.Cos(_bobTimer * 0.5f) * bobAmount * 0.5f;

            cameraHolder.localPosition = _cameraStartLocalPos + new Vector3(bobOffsetX, bobOffsetY, 0f);
        }
        else
        {
            _bobTimer = 0f;
            cameraHolder.localPosition = Vector3.Lerp(
                cameraHolder.localPosition,
                _cameraStartLocalPos,
                Time.deltaTime * 8f
            );
        }
    }
}