using UnityEngine;

public class BobbingSettings : MonoBehaviour
{
    [Header("Базовые настройки")]
    public float smoothTime = 0.1f;
    public float divisionFrequency = 2f;

    [Header("Настройки ходьбы")]
    public float yAmplitude = 0.03f;
    public float xAmplitude;
    public float frequency = 12f;
    public float yRotationAmplitude = 0.12f;

    [Header("Настройки спринта")]
    public float sprintFrequency = 18f;
    public float ySprintRotationAmplitude = 0.2f;
    public float ySprintAmplitude = 0.06f;
    public float xSprintAmplitude = 0.02f;
}
