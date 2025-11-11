using System.Collections;
using System;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    private TimeForWorld _timeForWorld;
    public static Action TriggerNightCycle;

    [Header("Во сколько сработает событие")]
    [SerializeField] private int delta = 1; //20:00
    public bool dawn;
    private void Start()
    {
        _timeForWorld = GetComponent<TimeForWorld>();
    }
    public void Update()
    {
        if(_timeForWorld.Hour >= delta) //если подписки есть тогда выполняем дальше
        {
            TriggerNightCycle?.Invoke(); //
        }
        //ещё миллиард событии
        if (dawn)
        {
            _timeForWorld.StopTimer();
            print("Выполнилось?");
            dawn = false;
        }

    }
    
}
