using DG.Tweening;
using UnityEngine;

public class StepsShakes : MonoBehaviour
{
    [Header("Shake Profile")]
    [Tooltip("Кривая 0→1→0 для фазы панча")]
    [SerializeField] private AnimationCurve shakeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Return Settings")]
    [Tooltip("Доля от общей длительности, отданная на возврат")]
    [Range(0f, 1f)] [SerializeField] private float returnFactor = 0.5f;
    [Tooltip("Плавная кривая возврата")]
    [SerializeField] private Ease returnEase = Ease.InOutSine;

    private Quaternion _initialRotation;
    private Sequence   _shakeSequence;

    void Awake()
    {
        _initialRotation = transform.localRotation;
    }

    /// <summary>
    /// Вызывается из CameraBobbing при каждом шаге.
    /// </summary>
    public void StepsShake(float footstepShakeX,float footstepShakeY,float footstepShakeZ,float footstepShakeDuration)
    {
        // 1) Завершаем предыдущие твины и доводим их до конца (внутренний возврат к 0)
        transform.DOKill(complete: true);

        // 2) Случайная амплитуда для панча
        Vector3 punch = new Vector3(
            Random.Range(-footstepShakeX, footstepShakeX),
            Random.Range(-footstepShakeY, footstepShakeY),
            Random.Range(-footstepShakeZ, footstepShakeZ)
        );

        // 3) Деление общей длительности на «панч» и «возврат»
        float shakeDur  = footstepShakeDuration * (1f - returnFactor);
        float returnDur = footstepShakeDuration * returnFactor;

        // 4) Собираем последовательность
        _shakeSequence = DOTween.Sequence()
            // 4.1) Фаза панча по вашей кривой
            .Append(
                DOTween.To(
                    () => 0f,
                    t => {
                        float v = shakeCurve.Evaluate(t);
                        transform.localRotation = 
                            _initialRotation * Quaternion.Euler(punch * v);
                    },
                    1f,
                    shakeDur
                )
                .SetEase(Ease.Linear)
            )
            // 4.2) Плавный возврат в ноль
            .Append(
                transform
                    .DOLocalRotateQuaternion(_initialRotation, returnDur)
                    .SetEase(returnEase)
            );
    }
}
