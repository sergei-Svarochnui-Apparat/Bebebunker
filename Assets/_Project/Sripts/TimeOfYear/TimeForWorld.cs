using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class TimeForWorld : MonoBehaviour
{
    private int sec = 0;
    private int min = 0;
    private int hour = 0;
    [SerializeField] private TMP_Text _timerTxt;
    
    [Header("Настройка времени")]
    [SerializeField] private int delta = 0;

    private void Start()
    {
        StartCoroutine(ITimer());
    }

    private void FixedUpdate()
    {
        print(sec);
    }

    private IEnumerator ITimer()
    {
        while (true)
        {
            //min = (sec / 60) % 60;
            //hour = min / 3600;
            if (sec >= 60)
            {
                min += 1;
                sec = 0;
            }
            if (min >= 60)
            {
                hour  += 1;
                min = 0;
            }
            if (hour >= 24)
            {
                hour = 0;
                min = 0;
                sec = 0;
            }
            _timerTxt.text = hour.ToString("D2") + " : " + min.ToString("D2");
            yield return new WaitForSeconds(0.5f);
            sec += delta;
        }
    }
}
