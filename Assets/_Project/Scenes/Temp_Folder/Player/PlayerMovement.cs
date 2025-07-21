using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class PlayerMovement : MonoBehaviour
{
    public Action OnJumped;
    public Action OnLanded;
    
    [Header("Movement")]
    [SerializeField] private float movementSpeed = 4;
    [SerializeField] private float sprintSpeed = 6;
    [SerializeField] private float smoothMovementTime = 0.1f;
    
    [Header("Jump(Прыжок)")]
    [SerializeField] private float jumpHeight = 2;
    
    [Header("Gravity")]
    [SerializeField] private float gravityForce = 10;
    
    [Header("Ground Check(Проверка на земле?)")]
    [SerializeField] private float groundedOffset = 0.75f;
    [SerializeField] private float sphereRadius = 0.35f;
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private Vector3 boxSize = new Vector3(0.5f, 0.1f, 0.5f);
    
    [HideInInspector]
    public bool isGrounded;
    
    private float _fallSpeed;
    private float _maxFallSpeed;
    
    private PlayerInput _playerInput;
    private CharacterController _characterController;
    
    private InputAction _move;
    private InputAction _sprint;
    private InputAction _jump;
    
    private Vector3 _movementDamp;
    private Vector3 _horizontalDirection;
    private Vector3 _verticalDirection;
    
    [SerializeField] private AudioClip[] jumpSound;
    [SerializeField] private AudioClip fallingSound;
    private AudioSource _audioSource;
    private bool _falling;
    private bool _jumping;
    
    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
        _characterController = GetComponent<CharacterController>();
        _audioSource = GetComponentInChildren<AudioSource>();
        _falling = true;
        _jumping = true;
    }
    
    private void OnEnable()
    {
        _move = _playerInput.actions.FindAction("Move");
        _sprint = _playerInput.actions.FindAction("Sprint");
        _jump = _playerInput.actions.FindAction("Jump");
    }
    
    public void Movement()
    {
        var input = _move.ReadValue<Vector2>();
        var direction = new Vector3(input.x, 0, input.y);
        var speed = _sprint.IsPressed() ? sprintSpeed : movementSpeed;
        var targetDirection = transform.TransformDirection(direction);
        
        _horizontalDirection = Vector3.SmoothDamp(_horizontalDirection, targetDirection * speed , ref _movementDamp, smoothMovementTime);
        _characterController.Move(_horizontalDirection * Time.deltaTime);
    }
    
    public void Gravity()
    {
        if (isGrounded && !_jump.IsPressed())
        {
            _verticalDirection = Vector3.zero;
            _fallSpeed = 0;
            _jumping = false;

            if (!_falling && _maxFallSpeed <= -1)
            {
                _audioSource.PlayOneShot(fallingSound);
                OnLanded?.Invoke();
                _maxFallSpeed = 0;
                
                _falling = true;
            }
        }
        else
        {
            _fallSpeed -= gravityForce * Time.deltaTime;
            _verticalDirection = Vector3.up * (gravityForce * _fallSpeed);
            _falling = false;
            
            if (_maxFallSpeed > _fallSpeed)
            {
                _maxFallSpeed = _fallSpeed;
            }
        }
         
        _characterController.Move(_verticalDirection * Time.deltaTime);
    }
    
    public void Jump()
    {
        if (!isGrounded) return;
        if (!_jumping)
        {
            _audioSource.PlayOneShot(jumpSound[Random.Range(0, jumpSound.Length)]);
            _jumping = true;
            OnJumped?.Invoke();
        }
        _fallSpeed = jumpHeight;
    }
    
    public void CheckGround()
    {
        Vector3 boxCenter = transform.position + Vector3.down * groundedOffset;
        Vector3 halfExtents = boxSize * 0.5f;
        
        isGrounded = Physics.CheckBox(boxCenter, halfExtents, Quaternion.identity, groundLayers, QueryTriggerInteraction.Ignore);
    }
    
    private void OnDrawGizmosSelected()
    {
        Vector3 boxCenter   = transform.position + Vector3.down * groundedOffset;
        Vector3 halfExtents = boxSize * 0.5f;
        Vector3 cubeSize    = halfExtents * 2f;

        Gizmos.color = isGrounded ? new Color(0f, 1f, 0f, 0.35f) : new Color(1f, 0f, 0f, 0.35f);
        
        Gizmos.DrawCube(boxCenter, cubeSize);
    
    }
}
