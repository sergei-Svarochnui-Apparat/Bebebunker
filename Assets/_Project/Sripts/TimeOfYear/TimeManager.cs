using System.Collections;
using System;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    private TimeForWorld _timeForWorld;
    public static Action TriggerNightCycle;

    [Header("Во сколько сработает событие")]
    [SerializeField] private int delta = 1; //20:00
    public bool Dawn;
    public bool TrigEvent = true;
    private void Start()
    {
        _timeForWorld = GetComponent<TimeForWorld>();
    }
    public void Update()
    {
        if(_timeForWorld.Hour == delta && TrigEvent)
        {
            TriggerNightCycle?.Invoke();//если подписки есть тогда выполняем дальше
            TrigEvent = false; //доработать с флагом
        }
        if (Dawn)
        {
            _timeForWorld.StopTimer();
            print("Выполнилось?");
            Dawn = false;
        }
    }
}
