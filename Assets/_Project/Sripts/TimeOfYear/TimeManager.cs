using System.Collections;
using System;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    private TimeForWorld _timeForWorld;
    public static Action TriggerNightCycle;
    public static Action TriggerMorningCycle;

    [Header("Во сколько сработает событие")]
    [SerializeField] private int nightDelta; //20:00 все нпс ложатся спать

    [SerializeField] private int morningDelta;
    public bool Dawn; //Флаг для теста остановки таймера через корутину
    public static bool TrigEvent = true;
    private void Start()
    {
        _timeForWorld = GetComponent<TimeForWorld>();
    }
    public void Update()
    {
        if(_timeForWorld.Hour == nightDelta && TrigEvent)
        {
            TriggerNightCycle?.Invoke();//если подписки есть тогда выполняем дальше
            TrigEvent = false; //доработать с флагом
        }
        if (_timeForWorld.Hour == morningDelta)
        {
            TriggerMorningCycle?.Invoke();
            
        }
        if (Dawn)
        {
            _timeForWorld.StopTimer();
            print("Выполнилось?");
            Dawn = false;
        }
        
    }
}
