using UnityEngine;
using DG.Tweening;
using System;
using EditorAttributes;
using UnityEngine.UI;
using Unity.Mathematics;
using System.Collections;

public class TimeOfYear : MonoBehaviour
{
    [Header("Shader Settings")]
    [SerializeField] private Material _skyboxMaterial;
    [SerializeField] private string _сloudScale = "";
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

    private float mathf = 0.000f;
    private float _allTime;
    private float _dayNightCycleDuration = 300f;
    private float timeForPeriod;
    public Sequence _sequenceTime;
    public static Action StartDay;
    private bool sss; 

    private void Start()
    {
        SetValueDayNight(0);
        SetValueTest(1);
        StartDay += ImSleepy;
        //DooTweenToScale();
    }
    
    private void Update()
    {
        _allTime += Time.deltaTime;
        timeForPeriod = Mathf.Repeat(_allTime, _dayNightCycleDuration) / _dayNightCycleDuration;
        GlobalPeriod();
    }
    private void DefualtValue()
    {
        float morningRegress = GetValueTest();
        SetValueTest(morningRegress + 0.005f);
        if (morningRegress <= 1f)
        {
            Invoke("DefualtValue",0.1f);
        }
    }
    private void GlobalPeriod()
    {
        if (_allTime > 0 && _allTime <= 75f)
        {
            SetValueDayNight(timeForPeriod);

            if (_allTime > 0f && _allTime < 15f)
            {
                float morningProgress = (_allTime - 0f) / 75f;
                SetValueTest(1f - morningProgress);
                print("Рассвет");
            }
            if (_allTime > 20f && _allTime < 75f)
            {
                float morningProgress = (_allTime - 0f) / 75f;
                if (sss != true)
                {
                    DefualtValue();
                    sss = true;
                }
                print("Рассвет убирается");
            }
            print("MorningPeriod");
        }
        if (_allTime > 75f && _allTime <= 150f)
        {
            SetValueDayNight(timeForPeriod);
           
            print("DayPeriod");
        }
        if (_allTime > 150f && _allTime <= 225f)
        {
            SetValueDayNight(timeForPeriod);

            print("EveningPeriod");
        }
        if (_allTime > 225f && _allTime <= 300f)
        {
            SetValueDayNight(timeForPeriod);

            print("EveningPeriod");
        }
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
        //DOTween.To(() => GetValueDayNight(), x =>
        //{
        //    currentTweenValue = x;
        //    SetValueDayNight(x);
        //}, 1f, _timeMoon);
    }
    private void MoonOrSun()
    {
        //print(mathf);
        //mathf = Mathf.Lerp(1f, 0f, currentTweenValue);
        //SetValueTest(mathf);
        //print(mathf);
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
