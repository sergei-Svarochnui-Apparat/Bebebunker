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
    //[SerializeField] private string _�loudScale = "";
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

    private float _allTime = 0f;
    private float _dayNightCycleDuration = 100f;
    private float timeForPeriod;
    public Sequence _sequenceTime;
    public static Action StartDay;
    private bool switchDawn;
    [SerializeField] private bool switchTime;
    public static bool OnNight {get; set;}


    private void Awake()
    {

    }
    private void Start()
    {
        SetValueDayNight(0);
        SetValueTest(0.8f);

        StartDay += ImSleepy;
        //DooTweenToScale();
    }
    
    private void Update()
    {
        if (switchTime != true)
        {
            AllTimePlus();
        }
        if (switchTime == true)
        {
            AllTimeMinus();
        }

        GlobalPeriod();
    }
    private void AllTimePlus()
    {
        //Debug.Log(_allTime);
        if (_allTime <= 100f)
        {
            _allTime += Time.deltaTime;
        }
        timeForPeriod = Mathf.Repeat(_allTime, _dayNightCycleDuration) / _dayNightCycleDuration;
    }
    private void AllTimeMinus()
    {
        if (_allTime >= 0f)
        {
            _allTime -= Time.deltaTime;
        }
        timeForPeriod = Mathf.Repeat(_allTime, _dayNightCycleDuration) / _dayNightCycleDuration;
    }
    private void MorningDawnValue()
    {
        float morningRegress = GetValueTest();
        SetValueTest(morningRegress + 0.0025f);
        if (morningRegress <= 1f)
        {
            Invoke("DefualtDawnValue", 0.1f);
        }
    }
    private void NightDawnValue()
    {
        float nightingRegress = GetValueTest();
        SetValueTest(nightingRegress - 0.0025f);
        if (nightingRegress >= 0.75f)
        {
            Invoke("NightDawnValue", 0.1f);
        }
    }
    private void GlobalPeriod()
    {

        //MorningPeriod
        if (_allTime > 0 && _allTime <= 25f)
        {
            SetValueDayNight(timeForPeriod);

            if (_allTime > 40f && _allTime < 60f)
            {
                float morningProgress = (_allTime - 0f) / 75f;
                SetValueTest(1f - morningProgress);
                print("�������");
            }
            if (_allTime > 3f && _allTime < 25f && switchDawn != true)
            {
                MorningDawnValue();
                StartCoroutine(MorningDawnValueCor());
                switchDawn = true;
                //print("������� ���������");
            }
            //print("MorningPeriod");
        }
        //DayPeriod
        if (_allTime > 25f && _allTime <= 50f)
        {
            SetValueDayNight(timeForPeriod);

            //print("DayPeriod");
        }
        //EveningPeriod
        if (_allTime > 50f && _allTime <= 75f)
        {
            SetValueDayNight(timeForPeriod);

            //print("EveningPeriod");
        }
        //NightPeriod
        if (_allTime > 75f && _allTime <= 100f)
        {
            OnNight = true;
            
            SetValueDayNight(timeForPeriod);
            if (_allTime > 80f && _allTime < 90f && switchDawn == true)
            {

                NightDawnValue();
                switchDawn = false;

            }
            //print("NightPeriod");
        }

    }
    private void ImSleepy()
    {
        if (_sequenceTime != null)
        _sequenceTime.Kill();
        SetValueDayNight(0);
        SetValueTest(0.8f);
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
    private IEnumerator MorningDawnValueCor()
    {
        float targetValue = 1f;
        float currentValue = GetValueTest();
        while (currentValue < targetValue)
        {
            currentValue = Mathf.MoveTowards(currentValue, targetValue, 0.0025f);
            SetValueTest(currentValue);
            yield return new WaitForSeconds(0.1f);
        }
    }
    private IEnumerator NightDawnValueCor()
    {
        float targetValue = 0f;// ����������
        float currentValue = GetValueTest();
        while (currentValue < targetValue)
        {
            currentValue = Mathf.MoveTowards(currentValue, targetValue, 0.0025f);
            SetValueTest(currentValue);
            yield return new WaitForSeconds(0.1f);
        }
    }
}
