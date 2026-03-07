using System;
using UnityEngine;

public class DayNightTimer : MonoBehaviour
{
    public event Action<int, int> OnTimeChanged;
    public event Action OnNight;
    
    public int Hours { get; private set; }
    public int Minutes { get; private set; }
    
    public int CurrentTime
    {
        get => _currentTime;
        set
        {
            int normalizedTime = value % 1440;
            
            if (normalizedTime < 0)
                normalizedTime = 0;
            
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
    


    private void Start()
    {
        OnNight += StartNight;
        OnTimeChanged += PrintTime;
    }

    void FixedUpdate()
    {
        _timer += Time.deltaTime;
        CurrentTime = (int)_timer;
    }

    public void StartNight()
    {
        print("StartNight");
    }

    public void PrintTime(int hours, int minutes)
    {
        print($"{hours:00}:{minutes:00}");
    }
}
