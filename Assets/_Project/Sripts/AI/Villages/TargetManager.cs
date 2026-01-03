using System;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using Random = UnityEngine.Random;

public class TargetManager : MonoBehaviour
{
    [Header("Настройка маршрутов")] 
    private List<Transform[]> _targets;
    public List<Transform> Targets;
    private List<Transform> tmpTargets;
    
    private int QLT = 0;
    private int tmpInt = 0;
    
    public Transform[] TargetPath0;
    public Transform[] TargetPath1;
    public Transform[] TargetPath2;
    private List<List<Transform>> StageListTargetPath;
    public Transform[] DefaultWalkingPointsList;
    
    private void Awake()
    {
        tmpTargets = new List<Transform>();
        _targets = new List<Transform[]>();
        StageListTargetPath = new List<List<Transform>>();
        //DefaultWalkingPointsList = new List<Transform>();
        StageListTargetPath.Add(new List<Transform>(TargetPath0));
        StageListTargetPath.Add(new List<Transform>(TargetPath1));
        StageListTargetPath.Add(new List<Transform>(TargetPath2));
        // foreach (var target in Targets)
        // {
        //     if (target != null)
        //     {
        //         tmpInt++;
        //     }
        //     else
        //     { 
        //         _targets.Add(new Transform[]);
        //         tmpInt = 0;
        //     }
        //
        // }
        

        for (int i = 0; i < Targets.Count; i++)
        {
            if (Targets[i] != null)
            {
                tmpTargets.Add(Targets[i]);
                
            }
            else
            {
                print("Первый null");
                //_targets.Add(new Transform[tmpInt]);
                _targets.Add(tmpTargets.ToArray());
                tmpTargets.Clear();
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
        //DefaultWalkingPointsList = _targets[random].ToArray();
        return _targets[random].ToArray();
    }
}
