using UnityEngine;
using DG.Tweening;
using System;
using EditorAttributes;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class TimeOfYear : MonoBehaviour
{
    [SerializeField] private Light _MoonOrSun;
    [SerializeField] private float _timeSun;
    [SerializeField] private float _timeMoon;
    [SerializeField] private Vector3 _startPosition;
    [SerializeField] private Vector3 _endPosition;
    private Color _colorNight = new Color(0.37f, 0.47f, 0.65f);
    private Color _colorDay = new Color(0.255f, 0.244f, 0.214f);

    [Header("Shader Settings")]
    [SerializeField] private Material _skyboxMaterial;
    [SerializeField] private string _ñloudScale = "";
    [SerializeField] private string _panSpeed = "";
    [SerializeField] private string _blendHeight = "";
    [SerializeField] private string _cloudDensity = "";
    [SerializeField] private string _cloudScatter = "";
    [SerializeField] private string _cloudIntensity = "";
    [SerializeField] private string _dayNightSlider = "";
    [SerializeField] private string _test = "";
    [SerializeField] private string _starHeight = "";
    [SerializeField] private string _starPower = "";
    [SerializeField] private string _starIntensity = "";

    public Sequence _sequence;
    public static Action StartDay;

    private void Start()
    {
        StartDay += ImSleepy;
        MoonOrSun();
        //_skyboxMaterial.SetFloat(_floatParameter, 0f);
    }
    private void ImSleepy()
    {
        _skyboxMaterial.SetFloat(_dayNightSlider,0f);
    }
    private void MoonOrSun()
    {
        if (_sequence != null)
        _sequence.Kill();
        _sequence = DOTween.Sequence()
            .Append(DOTween.To(() => GetValueDayNight(), x => SetValueDayNight(x), 1f, _timeMoon))
            .Append(DOTween.To(() => GetValueDayNight(), x => SetValueDayNight(x), 0f, _timeSun))
            .SetLoops(-1);
    }
    private float GetValueDayNight()
    {
        return _skyboxMaterial.GetFloat(_dayNightSlider);
    }
    private void SetValueDayNight(float value)
    {
        _skyboxMaterial.SetFloat(_dayNightSlider, value);
    }
    [Button] 
    private void StartNewDay()
    {
        ImSleepy();
    }
    private void OnDestroy()
    {
        StartDay -= ImSleepy;
    }
}
