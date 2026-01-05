using System;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using Random = UnityEngine.Random;

public class TargetManager : MonoBehaviour
{
    [Header("Настройка маршрутов")] 
    private List<Transform[]> _targets; //Очищать после заполнения
    public List<Transform> Targets;
    private List<Transform> tmpTargets;
    
    private void Awake()
    {
        tmpTargets = new List<Transform>();
        _targets = new List<Transform[]>();

        for (int i = 0; i < Targets.Count; i++) //Продумать над безопасностью
        {
            if (Targets[i] != null)
            {
                tmpTargets.Add(Targets[i]);
            }
            else
            {
                print("Первый null");
                _targets.Add(tmpTargets.ToArray()); //Как сказал дипсик здесь какая то аллокация
                tmpTargets.Clear();                 //если нужно оптимизировать, дипсик сказал что это не критично 
            }
        }
        //Это проверка на количество маршрутов и содержание в этих маршрутах точек
        // for (int i = 0; i < _targets.Count; i++)
        // {
        //     Debug.Log($"Группа {i}: {_targets[i].Length} элементов");
        //     foreach (var transform in _targets[i])
        //     {
        //         Debug.Log($"  - {transform.name}");
        //     }
        // }
    }
    public Transform[] RequestTargetDots()
    {        
        if (_targets.Count == 0) return null;
        int random = Random.Range(0, _targets.Count);
        return _targets[random].ToArray();
    }
}
