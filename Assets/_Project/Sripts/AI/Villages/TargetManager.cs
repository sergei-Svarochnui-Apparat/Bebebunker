using System;
using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class TargetManager : MonoBehaviour
{
    [Header("Настройка маршрутов")] 
    private List<Transform[]> _targets;
    public List<Transform> Targets;
    public int QuantityListTargets;
    
    public Transform[] TargetPath0;
    public Transform[] TargetPath1;
    public Transform[] TargetPath2;
    private List<List<Transform>> StageListTargetPath;
    public List<Transform> DefaultWalkingPointsList;

    public TargetManager()
    {
        
    }
    private void Awake()
    {
        StageListTargetPath = new List<List<Transform>>();
        DefaultWalkingPointsList = new List<Transform>();
        StageListTargetPath.Add(new List<Transform>(TargetPath0));
        StageListTargetPath.Add(new List<Transform>(TargetPath1));
        StageListTargetPath.Add(new List<Transform>(TargetPath2));
    }

    public Transform[] RequestTargetDots()
    {        
        if (StageListTargetPath.Count == 0) return null;
        int random = Random.Range(0, StageListTargetPath.Count);
        DefaultWalkingPointsList = StageListTargetPath[random];
        
        return DefaultWalkingPointsList.ToArray();
    }
}
