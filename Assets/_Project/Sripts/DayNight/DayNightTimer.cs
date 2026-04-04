using System;
using UnityEngine;

public class DayNightTimer : MonoBehaviour
{
    public static event Action<int, int> OnTimeChanged;
    public static event Action OnNight;

    [Header("Start Time")]
    [SerializeField] private int startHours = 8;
    [SerializeField] private int startMinutes = 0;
    [SerializeField, Range(1, 100)] private int timeMultiply;
    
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

            _currentTime = normalizedTime;

            Hours = _currentTime / 60;
            Minutes = _currentTime % 60;

            OnTimeChanged?.Invoke(Hours, Minutes);

            if (Hours == 1 && Minutes == 0)
            {
                OnNight?.Invoke();
            }
        }
    }

    private int _currentTime;
    private float _timer;

    private void Awake()
    {
        startHours = Mathf.Clamp(startHours, 0, 23);
        startMinutes = Mathf.Clamp(startMinutes, 0, 59);

        _timer = StartTime;
        CurrentTime = StartTime;
    }

    private void Start()
    {
        OnNight += StartNight;
        OnTimeChanged += PrintTime;
    }

    private void FixedUpdate()
    {
        _timer += Time.deltaTime * timeMultiply;
        CurrentTime = (int)_timer;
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