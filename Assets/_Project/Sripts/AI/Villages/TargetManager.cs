using System;
using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class TargetManager : MonoBehaviour
{
    [Header("Настройка маршрутов")]
    public Transform[] TargetPath0;
    public Transform[] TargetPath1;
    public Transform[] TargetPath2;
    private List<List<Transform>> StageListTargetPath;
    public List<Transform> DefaultWalkingPointsList;

    private void Awake()
    {
        StageListTargetPath = new List<List<Transform>>();
    }

    public Transform[] RequestTargetDots()
    {        
        if (StageListTargetPath.Count == 0) return null;
        int random = Random.Range(0, StageListTargetPath.Count);
        DefaultWalkingPointsList = StageListTargetPath[random];
        
        return DefaultWalkingPointsList.ToArray();
    }
    
}
