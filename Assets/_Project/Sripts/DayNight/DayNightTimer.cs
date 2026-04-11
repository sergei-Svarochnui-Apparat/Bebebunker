using System;
using UnityEngine;

public class DayNightTimer : MonoBehaviour
{
    public static event Action<int, int> OnTimeChanged;
    public static event Action OnNight;

    [Header("Start Time")]
    [SerializeField] private int startHours = 8;
    [SerializeField] private int startMinutes = 0;
    [SerializeField, Range(1, 100)] private int timeMultiply = 1;
    [Header("Night Trigger Time")]
    [SerializeField, Range(0, 23)] private int nightTriggerHour = 1;
    [SerializeField, Range(0, 59)] private int nightTriggerMinute = 0;
    
    public int Hours { get; private set; }
    public int Minutes { get; private set; }
    public float SecondsPerGameMinute => 1f / timeMultiply;
    public int StartTime => startHours * 60 + startMinutes;

    public int CurrentTime
    {
        get => _currentTime;
        set
        {
            int normalizedTime = value % 1440;

            if (normalizedTime < 0)
                normalizedTime += 1440;

            if (normalizedTime == _currentTime)
                return;

            int previousTime = _currentTime;
            _currentTime = normalizedTime;

            Hours = _currentTime / 60;
            Minutes = _currentTime % 60;

            OnTimeChanged?.Invoke(Hours, Minutes);
            TryTriggerNight(previousTime, _currentTime);
        }
    }

    private int _currentTime;
    private float _timer;

    private void Awake()
    {
        startHours = Mathf.Clamp(startHours, 0, 23);
        startMinutes = Mathf.Clamp(startMinutes, 0, 59);
        nightTriggerHour = Mathf.Clamp(nightTriggerHour, 0, 23);
        nightTriggerMinute = Mathf.Clamp(nightTriggerMinute, 0, 59);
        timeMultiply = Mathf.Clamp(timeMultiply, 1, 100);

        _timer = StartTime;
        _currentTime = StartTime;
        Hours = _currentTime / 60;
        Minutes = _currentTime % 60;
        OnTimeChanged?.Invoke(Hours, Minutes);
    }

    private void Start()
    {
        OnNight += StartNight;
        OnTimeChanged += PrintTime;
    }

    private void FixedUpdate()
    {
        _timer += Time.fixedDeltaTime * timeMultiply;
        CurrentTime = (int)_timer;
    }

    private void TryTriggerNight(int previousTime, int currentTime)
    {
        int triggerTime = nightTriggerHour * 60 + nightTriggerMinute;

        if (previousTime == currentTime)
            return;

        bool crossedMidnight = currentTime < previousTime;
        bool crossedTrigger = crossedMidnight
            ? triggerTime > previousTime || triggerTime <= currentTime
            : triggerTime > previousTime && triggerTime <= currentTime;

        if (crossedTrigger)
            OnNight?.Invoke();
    }

    public void StartNight()
    {
        print("StartNight");
    }

    public void PrintTime(int hours, int minutes)
    {
        //print($"{hours:00}:{minutes:00}");
    }
}
