using UnityEngine;
using DG.Tweening;
using System;
using EditorAttributes;
using UnityEngine.UI;
using Unity.Mathematics;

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
    //public float testSky ; 
    //public float testSky1; 
    //public float testSky2;
    [SerializeField] private float currentTweenValue;
    [SerializeField] private float currentTweenV = 0.5f;
    [SerializeField] private float TestMF = 0f;
    float mathf = 0.000f;
    public Sequence _sequenceTime;
    public static Action StartDay;

    private void Start()
    {
        StartDay += ImSleepy;
        DooTweenToScale();
        //float mathff = (currentTweenValue - 1f) * (-1f);
        //print(mathff.ToString("F6"));
        //_skyboxMaterial.SetFloat(_floatParameter, 0f);

    }
    private void Update()
    {

        //float mathff = (0.1f - 1f)*(-1f);
        //print(mathff);
        //float currentIn = GetValueTest();
        //float currentT = GetValueDayNight();

        //Mathf.Lerp(testSky1, testSky2, testSky);
        MoonOrSun();
    }
    private void ImSleepy()
    {
        if (_sequenceTime != null)
        _sequenceTime.Kill();
        //_skyboxMaterial.SetFloat(_dayNightSlider,0f);
        //MoonOrSun();
    }

    private void DooTweenToScale()
    {
        DOTween.To(() => GetValueDayNight(), x =>
        {
            currentTweenValue = x;
            SetValueDayNight(x);
        }, 1f, _timeMoon);
    }
    private void MoonOrSun()
    {

        //if (mathf <=  ) return;
        print(mathf);
        mathf = Mathf.Lerp(1f, 0f, currentTweenValue);
        SetValueTest(mathf);
        print(mathf);

        //if (_sequenceTime != null)
        //_sequenceTime.Kill();
        //float matf = Mathf.Lerp(setValueDayNight, setValueTest, currentTweenValue);
        //SetValueTest(matf);
        //print(matf);    

    }
    private float GetValueDayNight()
    {
        return _skyboxMaterial.GetFloat(_dayNightSlider);
    }
    private void SetValueDayNight(float value)
    {
        _skyboxMaterial.SetFloat(_dayNightSlider, value);
    }
    private float GetValueTest()
    {
        return _skyboxMaterial.GetFloat(_test);
    }
    private void SetValueTest(float value)
    {
        _skyboxMaterial.SetFloat(_test, value);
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
