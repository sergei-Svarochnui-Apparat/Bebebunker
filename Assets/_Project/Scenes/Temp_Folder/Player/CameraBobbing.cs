using System;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public class CameraBobbing : MonoBehaviour
{
    [Header("Базовые настройки")]
    [SerializeField] private float smoothTime = 0.1f;
    [Tooltip("Максимальный крен (°) при боковом движении")] 
    [SerializeField] private float strafeLeanAngle = 5f;
    [Tooltip("Время сглаживания lean’а")] 
    [SerializeField] private float strafeLeanSmoothTime = 0.1f;
    private const float DivisionFrequency = 2;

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
    
    [Header("Звуки шагов")]
    [SerializeField] private AudioClip[] footstepClip;
    [SerializeField] private float footstepShakeX;
    [SerializeField] private float footstepShakeY;
    [SerializeField] private float footstepShakeZ;
    [SerializeField] private float footstepShakeDuration;
    
    [Header("Вес оружия")]
    [SerializeField] private float weight;
    [SerializeField] private float stepShakesMultiplier;
    
    private Vector3 posDamp;
    private Vector3 damp;
    private Vector3 pos;
    private float angularVelocity;
    private float angularVelocityZ;
    private float strafeTarget;
    private float strafeRoll;
    private float strafeRollVelocity;
    private bool footstepsPlayed;
    private float cosValue;
    private AudioSource audioSource;
    private StepsShakes stepsShakes;

    private float Weight
    {
        get
        {
            float clamped = Mathf.Clamp(weight, 0.3f, 15f);
            float t = (clamped - 0.3f) / (15f - 0.3f);
            float normalizeWeight = Mathf.Lerp(1f, 1.5f, t);

            return normalizeWeight;
        }
    }
    
    public float StrafeInput
    {
        set => strafeTarget = Mathf.Clamp(value, -1f, 1f);
    }
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        stepsShakes = GetComponentInChildren<StepsShakes>();
        cosValue = 0;

        footstepsPlayed = false;
    }

    public void WalkBobbing()
    {
        pos = Vector3.zero;
        strafeRoll = Mathf.SmoothDamp(strafeRoll, 0f, ref strafeRollVelocity, strafeLeanSmoothTime);
        
        pos.y += Mathf.Cos(Time.time * frequency / Weight) * yAmplitude * Weight;
        pos.x += Mathf.Sin(Time.time * frequency / DivisionFrequency / Weight) * xAmplitude * Weight;
        transform.localPosition = Vector3.SmoothDamp(transform.localPosition, pos, ref posDamp, smoothTime);

        var targetYRotation = Mathf.Cos(Time.time * frequency / DivisionFrequency / Weight) * yRotationAmplitude * Weight;
        var smoothRotation = Mathf.SmoothDampAngle(transform.localRotation.eulerAngles.y, targetYRotation,
            ref angularVelocity, smoothTime);
        
        float targetZRotation = Mathf.Cos(Time.time * frequency / DivisionFrequency / Weight) * yRotationAmplitude * Weight;
        float smoothZ = Mathf.SmoothDampAngle(
            transform.localRotation.eulerAngles.z,
            targetZRotation,
            ref angularVelocityZ,
            smoothTime
        );

        var baseBob = Quaternion.Euler(0f, smoothRotation, smoothZ);
        var lean = Quaternion.Euler(0f, 0f, strafeRoll);
        transform.localRotation = baseBob * lean;
        
        cosValue = pos.y;
            
        if (cosValue < -yAmplitude / 2 && !footstepsPlayed)
        {
            audioSource.PlayOneShot(footstepClip[Random.Range(0, footstepClip.Length)]);
            footstepsPlayed = true;
            stepsShakes.StepsShake(footstepShakeX * Weight, footstepShakeY * Weight, footstepShakeZ * Weight,
                footstepShakeDuration * Weight);
        }
        else if (cosValue > 0)
        {
            footstepsPlayed = false;
        }
        
    }

    public void SprintBobbing()
    {
        float desiredLean = -strafeTarget * strafeLeanAngle;
        strafeRoll = Mathf.SmoothDamp(
            strafeRoll,
            desiredLean,
            ref strafeRollVelocity,
            strafeLeanSmoothTime
        );
        
        pos = Vector3.zero;

        pos.y += Mathf.Cos(Time.time * sprintFrequency / Weight) * ySprintAmplitude * Weight;
        pos.x += Mathf.Sin(Time.time * sprintFrequency / DivisionFrequency / Weight) * xSprintAmplitude * Weight;

        transform.localPosition = Vector3.SmoothDamp(transform.localPosition, pos, ref posDamp, smoothTime);

        var targetYRotation = Mathf.Cos(Time.time * sprintFrequency / DivisionFrequency / Weight) * ySprintRotationAmplitude * Weight;
        var smoothRotation = Mathf.SmoothDampAngle(transform.localRotation.eulerAngles.y, targetYRotation,
            ref angularVelocity, smoothTime);
        
        float targetZRotation = Mathf.Cos(Time.time * sprintFrequency / DivisionFrequency / Weight) * ySprintRotationAmplitude * 2 * Weight;
        float smoothZ = Mathf.SmoothDampAngle(
            transform.localRotation.eulerAngles.z,
            targetZRotation,
            ref angularVelocityZ,
            smoothTime
        );

        var baseBob = Quaternion.Euler(0f, smoothRotation, smoothZ);
        var lean = Quaternion.Euler(0f, 0f, strafeRoll);
        transform.localRotation = baseBob * lean;
        
        cosValue = pos.y;
            
        if (cosValue < -yAmplitude / 2 && !footstepsPlayed)
        {
            audioSource.PlayOneShot(footstepClip[Random.Range(0, footstepClip.Length)]);
            footstepsPlayed = true;
            stepsShakes.StepsShake(footstepShakeX * 2 * Weight, footstepShakeY * 2 * Weight, footstepShakeZ * 2 * Weight,
                footstepShakeDuration * Weight);
        }
        else if (cosValue > 0)
        {
            footstepsPlayed = false;
        }
    }

    public void ResetPosition()
    {
        transform.localPosition = Vector3.SmoothDamp(
            transform.localPosition,
            Vector3.zero,
            ref damp,
            smoothTime
        );
        
        float smoothY = Mathf.SmoothDampAngle(
            transform.localRotation.eulerAngles.y,
            0f,
            ref angularVelocity,
            smoothTime
        );
        
        float smoothZ = Mathf.SmoothDampAngle(
            transform.localRotation.eulerAngles.z,
            0f,
            ref angularVelocityZ,
            smoothTime
        );
        
        var rotY = Quaternion.Euler(0f, smoothY, 0f);
        var rotZ = Quaternion.Euler(0f, 0f, smoothZ);
        transform.localRotation = rotY * rotZ;
        
        strafeRoll = 0f;
        strafeTarget = 0f;
        strafeRollVelocity = 0f;
    }
}
