using System;
using UnityEngine;
using System.Collections.Generic;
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
    public List<Transform> DefaultWalkingPointsList;
    
    private void Awake()
    {
        tmpTargets = new List<Transform>();
        _targets = new List<Transform[]>();
        StageListTargetPath = new List<List<Transform>>();
        DefaultWalkingPointsList = new List<Transform>();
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
                print(tmpTargets[i].name);
                tmpInt++;
            }
            else
            {
                print("Первый null");
                _targets.Add(new Transform[tmpInt]);
                //_targets[QLT] = ;
                QLT++;
                //print(_targets[QLT][tmpInt]);

            }
        }
        

    }

    public Transform[] RequestTargetDots()
    {        
        if (StageListTargetPath.Count == 0) return null;
        int random = Random.Range(0, StageListTargetPath.Count);
        DefaultWalkingPointsList = StageListTargetPath[random];
        
        return DefaultWalkingPointsList.ToArray();
    }
}
