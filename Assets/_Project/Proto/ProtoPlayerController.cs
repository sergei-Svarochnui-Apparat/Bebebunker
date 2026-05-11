using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ProtoPlayerController : MonoBehaviour
{
    public static event Action<bool> OnInventoryStateChanged;
    public event Action<float, float> OnHealthChanged;
    public event Action OnDeath;
    public static bool IsInventoryOpen { get; private set; }
    private static ProtoPlayerController _instance;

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

    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;

    [Header("Fall Damage")]
    [SerializeField] private float minFallHeightForDamage = 3f;
    [SerializeField] private float fallDamagePerMeter = 10f;

    private CharacterController _characterController;
    private Vector3 _velocity;
    private Vector3 _moveDirection;
    private float _xRotation;
    private float _bobTimer;
    private Vector3 _cameraStartLocalPos;
    private bool _isRunning;

    private bool _controlEnabled = true;
    private bool _wasGroundedLastFrame;
    private float _airborneHighestY;
    private bool _isDead;

    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;

    private void Start()
    {
        _instance = this;
        _characterController = GetComponent<CharacterController>();

        if (cameraHolder == null)
            cameraHolder = Camera.main.transform;

        _cameraStartLocalPos = cameraHolder.localPosition;

        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        TryInvokeDeath();
        _wasGroundedLastFrame = _characterController.isGrounded;
        _airborneHighestY = transform.position.y;

        SetInventoryOpen(false, true);
    }

    private void OnDestroy()
    {
        if (_instance == this)
            _instance = null;
    }

    private void Update()
    {
        HandleInventoryToggle();

        if (_controlEnabled)
        {
            Look();
        }

        Move();
        HeadBob();
    }

    private void HandleInventoryToggle()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            SetInventoryOpen(!IsInventoryOpen);
        }
    }

    private void SetInventoryOpen(bool isOpen, bool force = false)
    {
        if (!force && IsInventoryOpen == isOpen)
            return;

        IsInventoryOpen = isOpen;

        SetControlEnabled(!isOpen);

        if (isOpen)
            UnlockCursor();
        else
            LockCursor();

        OnInventoryStateChanged?.Invoke(isOpen);
    }

    public static void ForceInventoryOpen(bool isOpen)
    {
        if (_instance == null)
            return;

        _instance.SetInventoryOpen(isOpen, true);
    }

    public void SetControlEnabled(bool enabled)
    {
        _controlEnabled = enabled;

        if (!enabled)
        {
            _moveDirection = Vector3.zero;
            _isRunning = false;
        }
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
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
        float moveX = 0f;
        float moveZ = 0f;

        if (_controlEnabled)
        {
            moveX = Input.GetAxisRaw("Horizontal");
            moveZ = Input.GetAxisRaw("Vertical");
        }

        _moveDirection = (transform.right * moveX + transform.forward * moveZ).normalized;

        bool hasMoveInput = moveX != 0 || moveZ != 0;
        _isRunning = _controlEnabled && Input.GetKey(KeyCode.LeftShift) && hasMoveInput;

        float currentSpeed = _isRunning ? runSpeed : walkSpeed;

        if (_characterController.isGrounded && _velocity.y < 0f)
            _velocity.y = -2f;

        if (_controlEnabled && _characterController.isGrounded && Input.GetButtonDown("Jump"))
            _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        _velocity.y += gravity * Time.deltaTime;

        Vector3 finalMove = _moveDirection * currentSpeed;
        finalMove.y = _velocity.y;

        _characterController.Move(finalMove * Time.deltaTime);

        ProcessFallDamage();
    }

    public void SetCurrentHealth(float value)
    {
        currentHealth = Mathf.Clamp(value, 0f, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        TryInvokeDeath();
    }

    public void SetMaxHealth(float value, bool clampCurrentHealth = true)
    {
        maxHealth = Mathf.Max(1f, value);
        if (clampCurrentHealth)
            currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        TryInvokeDeath();
    }

    public void TakeDamage(float damage)
    {
        if (damage <= 0f || currentHealth <= 0f)
            return;

        SetCurrentHealth(currentHealth - damage);
    }

    private void ProcessFallDamage()
    {
        bool isGroundedNow = _characterController.isGrounded;

        if (_wasGroundedLastFrame && !isGroundedNow)
        {
            _airborneHighestY = transform.position.y;
        }
        else if (!isGroundedNow)
        {
            if (transform.position.y > _airborneHighestY)
                _airborneHighestY = transform.position.y;
        }
        else if (!_wasGroundedLastFrame && isGroundedNow)
        {
            float fallDistance = _airborneHighestY - transform.position.y;
            if (fallDistance > minFallHeightForDamage)
            {
                float damage = (fallDistance - minFallHeightForDamage) * fallDamagePerMeter;
                TakeDamage(damage);
            }

            _airborneHighestY = transform.position.y;
        }

        _wasGroundedLastFrame = isGroundedNow;
    }

    private void OnValidate()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        minFallHeightForDamage = Mathf.Max(0f, minFallHeightForDamage);
        fallDamagePerMeter = Mathf.Max(0f, fallDamagePerMeter);

        if (Application.isPlaying)
        {
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            TryInvokeDeath();
        }
    }

    private void TryInvokeDeath()
    {
        if (currentHealth <= 0f)
        {
            if (_isDead)
                return;

            _isDead = true;
            OnDeath?.Invoke();
            return;
        }

        _isDead = false;
    }

    private void HeadBob()
    {
        bool isMoving = _controlEnabled &&
                        _moveDirection.magnitude > 0.1f &&
                        _characterController.isGrounded;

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
