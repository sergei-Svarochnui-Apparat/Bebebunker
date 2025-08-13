using UnityEngine;
using DG.Tweening;
using System;
using EditorAttributes;
using UnityEngine.UI;

public class TimeOfYear : MonoBehaviour
{
    [SerializeField] private Light _MoonOrSun;
    [SerializeField] private float _timeSun;
    [SerializeField] private float _timeMoon;
    [SerializeField] private Vector3 _startPosition;
    [SerializeField] private Vector3 _endPosition;
    private Color _colorNight = new Color(0.37f, 0.47f, 0.65f);
    private Color _colorDay = new Color(0.255f, 0.244f, 0.214f);

    public Sequence _sequence;
    public static Action StartDay;

    private void Start()
    {
        StartDay += MoonOrSun;
    }

    private void MoonOrSun()
    {
        if (_sequence != null)
            _sequence.Kill();
        _sequence = DOTween.Sequence();
        
        _sequence.Append(_MoonOrSun.transform.DORotate(_startPosition, 0));
        _sequence.Append(_MoonOrSun.transform.DORotate(_endPosition, _timeSun));
        _sequence.Join(_MoonOrSun.DOColor(_colorDay, 0f));
        _sequence.Append(_MoonOrSun.transform.DORotate(_startPosition, 0f));
        _sequence.Append(_MoonOrSun.transform.DORotate(_endPosition, _timeMoon));
        _sequence.Join(_MoonOrSun.DOColor(_colorNight, 0f));
    }

    [Button] 
    private void StartNewDay()
    {
        MoonOrSun();
    }
    private void OnDestroy()
    {
        StartDay -= MoonOrSun;
    }
}
