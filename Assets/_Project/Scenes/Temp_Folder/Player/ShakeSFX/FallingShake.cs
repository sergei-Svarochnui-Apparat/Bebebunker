using UnityEngine;

public class FallingShake : MonoBehaviour
{
    enum ShakeState { Idle, Punch, Bounce, Settle }

    [Header("Punch Settings(Настройка толчка)")]
    [SerializeField] private Vector3 jumpPunch = new Vector3(0f, 1f, 1f);
    [SerializeField] private Vector3 landPunch = new Vector3(1f, 1f, 0f);
    [SerializeField] private float baseDuration = 0.4f;
    [SerializeField] [Range(0f, 0.2f)] private float durationVariance = 0.1f;
    [SerializeField] [Range(0f, 0.5f)] private float punchVariance = 0.1f;
    [SerializeField] [Range(0f, 1f)] private float overshootFactor = 0.2f;

    [Header("Shape Settings(настройка формы)")]
    [SerializeField] [Range(0.1f, 3f)] private float shapeExponent   = 0.5f;
    [SerializeField] private float punchSmoothTime = 0.05f;

    [Header("Bounce Settings")]
    [Tooltip("Насколько за ноль уйти при возврате")]
    [Range(0f, 1f)] private float bounceFactor         = 0.3f;
    [Tooltip("Доля baseDuration для фазы Bounce")]
    [Range(0f, 1f)] private float bounceDurationFactor = 0.5f;
    [Tooltip("Доля baseDuration для фазы Settle")]
    [Range(0f, 1f)] private float settleDurationFactor = 0.5f;

    private ShakeState _state = ShakeState.Idle;
    private Quaternion _initialRot;
    private Vector3 _shakeOffset;
    private Vector3 _punchVel;
    private Vector3 bounceStart;
    private Vector3 bounceTarget;
    private Vector3 _targetPunch;
    private float _timer;
    private float _duration;
    private bool _fastStart;
    private float bounceTimer;
    private float bounceDuration;
    private float settleTimer;
    private float settleDuration;

    private void Awake()
    {
        _initialRot = transform.localRotation;
    }

    public void ShakeJump() => StartShake(jumpPunch, fastStart: false);
    public void ShakeLand() => StartShake(landPunch, fastStart: true);

    private void StartShake(Vector3 basePunch, bool fastStart)
    {
        _state      = ShakeState.Punch;
        _duration   = baseDuration * Random.Range(1f - durationVariance, 1f + durationVariance);
        _timer      = 0f;
        _fastStart  = fastStart;

        // Не обнуляем _shakeOffset — сохраняем текущее для плавного перехода
        _punchVel = Vector3.zero;

        // Рандомная амплитуда
        Vector3 p = new Vector3(
            basePunch.x * Random.Range(1f - punchVariance, 1f + punchVariance),
            basePunch.y * Random.Range(1f - punchVariance, 1f + punchVariance) * (Random.value < 0.5f ? -1f : 1f),
            basePunch.z * Random.Range(1f - punchVariance, 1f + punchVariance)
        );
        if (fastStart) p *= 1f + overshootFactor;

        _targetPunch = p;
    }

    private void Update()
    {
        switch (_state)
        {
            case ShakeState.Punch:
                _timer += Time.deltaTime;
                float t = Mathf.Clamp01(_timer / _duration);

                // синус 0→1→0
                float raw   = Mathf.Sin(Mathf.PI * t);
                float shape = Mathf.Sign(raw) * Mathf.Pow(Mathf.Abs(raw), shapeExponent);
                Vector3 desired = _targetPunch * shape;

                _shakeOffset = Vector3.SmoothDamp(
                    _shakeOffset,
                    desired,
                    ref _punchVel,
                    punchSmoothTime
                );

                if (_timer >= _duration)
                {
                    _state          = ShakeState.Bounce;
                    bounceStart     = _shakeOffset;
                    bounceTarget    = -_targetPunch * bounceFactor;
                    bounceTimer     = 0f;
                    bounceDuration  = baseDuration * bounceDurationFactor;
                }
                break;

            case ShakeState.Bounce:
                bounceTimer += Time.deltaTime;
                float bt = Mathf.Clamp01(bounceTimer / bounceDuration);
                // easeOutQuad
                float eb = 1f - (1f - bt) * (1f - bt);
                _shakeOffset = Vector3.Lerp(bounceStart, bounceTarget, eb);

                if (bounceTimer >= bounceDuration)
                {
                    _state         = ShakeState.Settle;
                    settleTimer    = 0f;
                    settleDuration = baseDuration * settleDurationFactor;
                }
                break;

            case ShakeState.Settle:
                settleTimer += Time.deltaTime;
                float st = Mathf.Clamp01(settleTimer / settleDuration);
                float es = 1f - Mathf.Pow(1f - st, 3f);
                _shakeOffset = Vector3.Lerp(bounceTarget, Vector3.zero, es);

                if (settleTimer >= settleDuration)
                {
                    _state        = ShakeState.Idle;
                    _shakeOffset  = Vector3.zero;
                }
                break;

            case ShakeState.Idle:
            default:
            break;
        }

        transform.localRotation = _initialRot * Quaternion.Euler(_shakeOffset);
    }
}
