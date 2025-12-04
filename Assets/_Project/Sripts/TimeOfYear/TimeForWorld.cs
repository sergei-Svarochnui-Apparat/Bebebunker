using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class TimeForWorld : MonoBehaviour
{
    public int Sec => sec;
    public int Min => min;
    public int Hour => hour;
    private int sec = 0;
    private int min = 0;
    public int hour = 0; 
    
    private Coroutine _timerCoroutine;
    [SerializeField] private TMP_Text _timerTxt;
    [Header("Настройка времени в игре")]
    [SerializeField] private int _delta1 = 0;
    [Header("Настройка времени в реальной жизни")]
    [SerializeField] private int _delta2 = 0;

    private void Start()
    {
        StartTimer();
    }
    public IEnumerator ITimer()
    {
        while (true)
        {
            sec += _delta1;
            min = (sec / 60) % 60;
            hour = (sec / 3600) % 24;
            _timerTxt.text = hour.ToString("D2") + " : " + min.ToString("D2") + " : " + sec.ToString("D2");
            yield return new WaitForSeconds(_delta2);
        }
    }
    public void StartTimer() //стартуем через метод иначе будет ошибка Coroutine continue failure
    { 
        _timerCoroutine = StartCoroutine(ITimer());
    }
    public void StopTimer() //останавливаем
    {
        StopCoroutine(_timerCoroutine);
    }
}
