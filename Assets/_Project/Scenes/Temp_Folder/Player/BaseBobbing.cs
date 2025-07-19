using UnityEngine;

public class BaseBobbing : MonoBehaviour
{
    protected const float DivisionFrequency = 2;

    [Header("WalkBobbing Settings")] [SerializeField]
    protected float yAmplitude = 0.03f;

    [SerializeField] protected float xAmplitude;
    [SerializeField] protected float frequency = 12f;
    [SerializeField] protected float yRotationAmplitude = 0.12f;

    [Header("SprintBobbing Settings")] [SerializeField]
    protected float ySprintAmplitude = 0.06f;

    [SerializeField] protected float xSprintAmplitude = 0.02f;
    [SerializeField] protected float sprintFrequency = 18f;
    [SerializeField] protected float ySprintRotationAmplitude = 0.2f;

    [Header("Smooth time to bobbing")] [SerializeField]
    protected float smoothTime = 0.1f;

    protected Vector3 _damp;
    protected Vector3 _posDamp;
    protected float _angularVelocity;
    protected Vector3 pos;

    public virtual void WalkBobbing()
    {
        pos = Vector3.zero;
        
        pos.y += Mathf.Cos(Time.time * frequency) * yAmplitude;
        pos.x += Mathf.Sin(Time.time * frequency / DivisionFrequency) * xAmplitude;

        transform.localPosition = Vector3.SmoothDamp(transform.localPosition, pos, ref _posDamp, smoothTime);

        var targetYRotation = Mathf.Cos(Time.time * frequency / DivisionFrequency) * yRotationAmplitude;
        var smoothRotation = Mathf.SmoothDampAngle(transform.localRotation.eulerAngles.y, targetYRotation,
            ref _angularVelocity, smoothTime);

        transform.localRotation = Quaternion.Euler(0f, smoothRotation, 0f);
    }

    public virtual void SprintBobbing()
    {
        pos = Vector3.zero;

        pos.y += Mathf.Cos(Time.time * sprintFrequency) * ySprintAmplitude;
        pos.x += Mathf.Sin(Time.time * sprintFrequency / DivisionFrequency) * xSprintAmplitude;

        transform.localPosition = Vector3.SmoothDamp(transform.localPosition, pos, ref _posDamp, smoothTime);

        var targetYRotation = Mathf.Cos(Time.time * sprintFrequency / DivisionFrequency) * ySprintRotationAmplitude;
        var smoothRotation = Mathf.SmoothDampAngle(transform.localRotation.eulerAngles.y, targetYRotation,
            ref _angularVelocity, smoothTime);

        transform.localRotation = Quaternion.Euler(0f, smoothRotation, 0f);
    }

    public virtual void ResetPosition()
    {
        if (transform.localPosition == Vector3.zero) return;

        transform.localPosition = Vector3.SmoothDamp(transform.localPosition, Vector3.zero, ref _damp, smoothTime);
        var smoothRotation =
            Mathf.SmoothDampAngle(transform.localRotation.eulerAngles.y, 0, ref _angularVelocity, smoothTime);
        
        var smoothRotationZ =
            Mathf.SmoothDampAngle(transform.localRotation.eulerAngles.z, 0, ref _angularVelocity, smoothTime);

        transform.localRotation = Quaternion.Euler(0f, smoothRotation, smoothRotationZ);
    }
}