using UnityEngine;

public class SwayPosition : MonoBehaviour
{


    [Header("Mouse-based Sway (Position) ")]
    [SerializeField] private float swayAmount = 1f;
    [SerializeField] private float swaySlowdown = 10f;

    [Header("Movement-based Sway (Strafe)")]
    [SerializeField] private float moveSwayAmount = 0.1f;
    [SerializeField] private float moveDeadZone = 0.05f;
    [SerializeField] private float moveSwaySmoothTime = 0.2f;

    [Header("Overall Position Smoothing")]
    [SerializeField] private float positionSmoothTime = 0.1f;

    [Header("Mouse-based Sway (Rotation Z)")]
    [SerializeField] private float swayRotAmount = 5f;
    [SerializeField] private float swayRotSlowdown = 5f;

    [Header("Movement-based Lean (Rotation Z)")]
    [SerializeField] private float moveRotLeanAmount = 10f;

    [Header("Overall Rotation Smoothing")]
    [SerializeField] private float rotationSmoothTime = 0.1f;

    private Quaternion _startLocalRotation;
    private Vector3 _swayOffset;
    private Vector3 _posVelocity;
    private Vector3 _startLocalPosition;
    private const float deadZone = 0.02f;
    private float _moveOffsetX;
    private float _moveOffsetVel;
    private float _swayRotZ;
    private float _rotZVelocity;

    private void Awake()
    {
        _startLocalPosition = transform.localPosition;
        _startLocalRotation = transform.localRotation;
    }

    public void Sway(Vector2 lookInput, float strafeInput)
    {

        float mouseX = Mathf.Clamp(-lookInput.x / swaySlowdown, -swayAmount, swayAmount);
        float mouseY = Mathf.Clamp(-lookInput.y / swaySlowdown, -swayAmount, swayAmount);
        Vector3 finalPosition = new Vector3(mouseX, mouseY, 0f);

        float m = Mathf.Clamp(strafeInput, -1f, 1f);
        if (Mathf.Abs(m) < moveDeadZone) m = 0f;
        float moveShaped = Mathf.Sign(m) * (m * m);
        float desiredOffsetX = moveShaped * moveSwayAmount;
        _moveOffsetX = Mathf.SmoothDamp(_moveOffsetX, desiredOffsetX, ref _moveOffsetVel,moveSwaySmoothTime);
        finalPosition.x += _moveOffsetX;

        _swayOffset = Vector3.SmoothDamp(
            _swayOffset,
            finalPosition,
            ref _posVelocity,
            positionSmoothTime
        );
        transform.localPosition = _startLocalPosition + _swayOffset;

        float norm = Mathf.Clamp(-lookInput.x / swayRotSlowdown, -1f, 1f);
        if (Mathf.Abs(norm) < deadZone) norm = 0f;
        float lookShaped = Mathf.Sign(norm) * (norm * norm);
        float baseRotZ = lookShaped * swayRotAmount;

        float leanZ = moveShaped * moveRotLeanAmount;
        float targetRotZ = baseRotZ + leanZ;

        _swayRotZ = Mathf.SmoothDampAngle(
            _swayRotZ,
            targetRotZ,
            ref _rotZVelocity,
            rotationSmoothTime
        );

        Quaternion newRel = Quaternion.Euler(0f, 0f, _swayRotZ);
        transform.localRotation = _startLocalRotation * newRel;
    }
}
