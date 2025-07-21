using UnityEngine;

public class ObjectInHandBobbing : MonoBehaviour
{
    [Header("Базовые настройки")]
    [SerializeField] private GameObject objectInHand;
    [SerializeField] private float smoothTime = 0.1f;
    private const float DivisionFrequency = 2f;
    private const float deadZone = 0.02f;

    [Header("Настройки ходьбы")]
    [SerializeField] private float yAmplitude = 0.03f;
    [SerializeField] private float xAmplitude;
    [SerializeField] private float frequency = 12f;
    [SerializeField] private float yRotationAmplitude = 0.12f;

    [Header("Настройки спринта")]
    [SerializeField] private float sprintFrequency = 18f;
    [SerializeField] private float ySprintRotationAmplitude = 0.2f;
    [SerializeField] private float ySprintAmplitude = 0.06f;
    [SerializeField] private float xSprintAmplitude = 0.02f;
    
    [Header("Вращение Амплитуды по Z и Вращение Амплитуды по X")]
    [SerializeField] private float _zRotationAmplitude;
    [SerializeField] private float _zSprintRotationAmplitude;
    [SerializeField] private float _xRotationAmplitude;
    [SerializeField] private float _xSprintRotationAmplitude;
    
    [Header("Настройки управления")]
    [SerializeField] private float swayAmount = 1;
    [SerializeField] private float swaySlowdown = 10;
    [SerializeField] private float smooth;

    
    [Header("Настройки вращения качания")]
    [SerializeField] private float swayRotAmount = 5f;       
    [SerializeField] private float swayRotSlowdown = 5f;  
    [SerializeField] private float smoothRot = 5f;  

    [Header("Ускорения качания")]
    [Tooltip("Если <1 — ускоряет к краям, если >1 — замедляет")]
    [SerializeField] private float walkBobExponent = 0.5f;
    [SerializeField] private float sprintBobExponent = 0.2f;
    
    [Header("Тряска")]
    [SerializeField] private float footstepShakeX;
    [SerializeField] private float footstepShakeY;
    [SerializeField] private float footstepShakeZ;
    [SerializeField] private float footstepShakeDuration;
    
    [Header("Раскачивание на основе движения (Strafe)")]
    [SerializeField] private float moveSwayAmount = 0.1f;        
    [SerializeField] private float moveRotLeanAmount = 10f;     
    [SerializeField] private float moveDeadZone = 0.05f; 
    [SerializeField] private float smoothPos = 8f;
    [SerializeField] private float positionSmoothTime = 0.1f;
    [SerializeField] private float rotationSmoothTime = 0.1f;
    [SerializeField] private float moveSwaySmoothTime = 0.2f;

    private Vector3 StartLocalPosition;
    private Vector3 _posVelocity;        
    private Vector3 _swayOffset;   
    private Vector3 _posDamp;
    private Vector3 _damp;
    private Vector3 pos;
    private float _moveOffsetX;
    private float _moveOffsetVel;
    private float _rotZVelocity;       
    private float _swayRotZ;     
    private float _angularVelocity;
    private float _strafeInput;
    private float _angularVelocityZ;
    private float _angularVelocityX;

    public float StrafeInput
    {
        set => _strafeInput = value;
    }

    private StepsShakes _stepsShakes;
    private SwayPosition _swayPosition;
    private float cosValue;
    private bool _footstepsPlayed;
    private Quaternion _startLocalRotation;
    
    private void Start()
    {
        StartLocalPosition = transform.localPosition;
        _startLocalRotation = transform.localRotation;
        _stepsShakes = GetComponentInChildren<StepsShakes>();
        _swayPosition = GetComponentInChildren<SwayPosition>();
        cosValue = 0;
        _footstepsPlayed = false;
    }

    public void WalkBobbing()
{
    pos = Vector3.zero;

    float rawY = Mathf.Cos(Time.time * frequency);
    float rawX = Mathf.Sin(Time.time * frequency / DivisionFrequency);

    float accelY = Mathf.Sign(rawY) * Mathf.Pow(Mathf.Abs(rawY), walkBobExponent);
    float accelX = Mathf.Sign(rawX) * Mathf.Pow(Mathf.Abs(rawX), walkBobExponent);


    pos.y = accelY * yAmplitude;
    pos.x = accelX * xAmplitude;
    
    transform.localPosition = Vector3.SmoothDamp(
        transform.localPosition,
        pos,
        ref _posDamp,
        smoothTime
    );

    // ротация по Y
    float targetY = Mathf.Cos(Time.time * frequency / DivisionFrequency) * yRotationAmplitude;
    float smoothY = Mathf.SmoothDampAngle(
        transform.localRotation.eulerAngles.y,
        targetY,
        ref _angularVelocity,
        smoothTime
    );

    // ротация по Z
    float targetZ = Mathf.Cos(Time.time * frequency / DivisionFrequency) * _zRotationAmplitude;
    float smoothZ = Mathf.SmoothDampAngle(
        transform.localRotation.eulerAngles.z,
        targetZ,
        ref _angularVelocityZ,
        smoothTime
    );
    
    float targetX = Mathf.Cos(Time.time * frequency) * _xRotationAmplitude;
    float smoothX = Mathf.SmoothDampAngle(
        transform.localRotation.eulerAngles.x,
        targetX,
        ref _angularVelocityX,
        smoothTime
    );
    
    transform.localRotation = Quaternion.Euler(smoothX, smoothY, smoothZ);
    
    cosValue = pos.y;
    if (cosValue < -yAmplitude / 2 && !_footstepsPlayed)
    {
        _footstepsPlayed = true;
        _stepsShakes.StepsShake(footstepShakeX, footstepShakeY, footstepShakeZ, footstepShakeDuration);
    }
    else if (cosValue > 0)
    {
        _footstepsPlayed = false;
    }
}

public void SprintBobbing()
{
    pos = Vector3.zero;
    
    float rawY = Mathf.Cos(Time.time * sprintFrequency);
    float rawX = Mathf.Sin(Time.time * sprintFrequency / DivisionFrequency);

    float accelY = Mathf.Sign(rawY) * Mathf.Pow(Mathf.Abs(rawY), sprintBobExponent);
    float accelX = Mathf.Sign(rawX) * Mathf.Pow(Mathf.Abs(rawX), sprintBobExponent);

    pos.y = accelY * ySprintAmplitude;
    pos.x = accelX * xSprintAmplitude;

    transform.localPosition = Vector3.SmoothDamp(
        transform.localPosition,
        pos,
        ref _posDamp,
        smoothTime
    );

    // ротация по Y
    float targetY = Mathf.Cos(Time.time * sprintFrequency / DivisionFrequency) * ySprintRotationAmplitude;
    float smoothY = Mathf.SmoothDampAngle(
        transform.localRotation.eulerAngles.y,
        targetY,
        ref _angularVelocity,
        smoothTime
    );

    // ротация по Z
    float targetZ = Mathf.Cos(Time.time * sprintFrequency / DivisionFrequency) * _zSprintRotationAmplitude * 2f;
    float smoothZ = Mathf.SmoothDampAngle(
        transform.localRotation.eulerAngles.z,
        targetZ,
        ref _angularVelocityZ,
        smoothTime
    );
    
    float targetX = Mathf.Cos(Time.time * sprintFrequency) * _xSprintRotationAmplitude;
    float smoothX = Mathf.SmoothDampAngle(
        transform.localRotation.eulerAngles.x,
        targetX,
        ref _angularVelocityX,
        smoothTime
    );
    
    transform.localRotation = Quaternion.Euler(smoothX, smoothY, smoothZ);
    
    cosValue = pos.y;
    if (cosValue < -yAmplitude / 2 && !_footstepsPlayed)
    {
        _footstepsPlayed = true;
        _stepsShakes.StepsShake(footstepShakeX, footstepShakeY, footstepShakeZ, footstepShakeDuration);
    }
    else if (cosValue > 0)
    {
        _footstepsPlayed = false;
    }
}

    

public void SwayPosition(Vector2 lookInput)
{
    _swayPosition.Sway(lookInput, _strafeInput);
}

    public void ResetPosition()
    {
        // позиция
        if (transform.localPosition != Vector3.zero)
        {
            transform.localPosition = Vector3.SmoothDamp(
                transform.localPosition,
                Vector3.zero,
                ref _damp,
                smoothTime
            );
        }

        // вращение по X, Y, Z
        float smoothX = Mathf.SmoothDampAngle(
            transform.localRotation.eulerAngles.x,
            0f,
            ref _angularVelocityX,
            smoothTime
        );
        float smoothY = Mathf.SmoothDampAngle(
            transform.localRotation.eulerAngles.y,
            0f,
            ref _angularVelocity,
            smoothTime
        );
        float smoothZ = Mathf.SmoothDampAngle(
            transform.localRotation.eulerAngles.z,
            0f,
            ref _angularVelocityZ,
            smoothTime
        );

        transform.localRotation = Quaternion.Euler(smoothX, smoothY, smoothZ);
    }

}
