using System;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    [SerializeField] private TimeForWorld _timeForWorld;
    public static Action TriggerNightCycle;
    public bool SwitchTime;

    [Header("Во сколько сработает событие")]
    public int delta = 1;
    private void Start()
    {
        
    }
    private void Update()
    {
        if(_timeForWorld.Hour == delta)
        {
            //print(_timeForWorld.Hour);
            TriggerNightCycle?.Invoke();
        }
    }
}
