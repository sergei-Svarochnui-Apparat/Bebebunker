using UnityEngine;

public class SunRotationController : MonoBehaviour
{
    [SerializeField] private DayNightTimer timer;
    [SerializeField] private Light sunLight;
    [SerializeField] private float yaw = 170f;
    [SerializeField] private float orbitTilt = 15f;

    private float _fromAngle;
    private float _toAngle;
    private float _lerpTime;
    private bool _initialized;

    private void OnEnable()
    {
        DayNightTimer.OnTimeChanged += OnTimeChanged;
    }

    private void OnDisable()
    {
        DayNightTimer.OnTimeChanged -= OnTimeChanged;
    }

    private void Start()
    {
        if (sunLight == null)
            sunLight = GetComponent<Light>();

        if (timer == null)
            timer = FindFirstObjectByType<DayNightTimer>();

        if (timer == null || sunLight == null)
        {
            Debug.LogWarning("SunRotationController: timer or sunLight is missing.");
            enabled = false;
            return;
        }

        SyncFromTimer();
    }

    private void LateUpdate()
    {
        if (!_initialized)
            return;

        float stepDuration = Mathf.Max(0.0001f, timer.SecondsPerGameMinute);

        _lerpTime += Time.deltaTime / stepDuration;
        _lerpTime = Mathf.Clamp01(_lerpTime);

        float angle = Mathf.LerpAngle(_fromAngle, _toAngle, _lerpTime);
        ApplySunRotation(angle);
    }

    private void OnTimeChanged(int hours, int minutes)
    {
        float newAngle = TimeToAngle(hours, minutes);

        if (!_initialized)
        {
            _initialized = true;
            _fromAngle = newAngle;
            _toAngle = newAngle;
            _lerpTime = 1f;
            ApplySunRotation(newAngle);
            return;
        }

        _fromAngle = GetCurrentAngle();
        _toAngle = newAngle;
        _lerpTime = 0f;
    }

    private void SyncFromTimer()
    {
        float startAngle = TimeToAngle(timer.Hours, timer.Minutes);

        _initialized = true;
        _fromAngle = startAngle;
        _toAngle = startAngle;
        _lerpTime = 1f;

        ApplySunRotation(startAngle);
    }

    private float GetCurrentAngle()
    {
        return Mathf.LerpAngle(_fromAngle, _toAngle, _lerpTime);
    }

    private void ApplySunRotation(float angle)
    {
        Quaternion orbitBasis = Quaternion.Euler(0f, yaw, orbitTilt);
        Quaternion sunRotation = orbitBasis * Quaternion.Euler(angle, 0f, 0f);
        sunLight.transform.rotation = sunRotation;
    }

    private float TimeToAngle(int hours, int minutes)
    {
        return (hours * 60 + minutes) / 1440f * 360f - 90f;
    }
}