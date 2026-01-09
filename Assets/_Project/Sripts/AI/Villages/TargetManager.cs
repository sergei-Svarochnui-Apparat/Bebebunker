using System;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using Random = UnityEngine.Random;

public class TargetManager : MonoBehaviour
{
    [Serializable]
    public class TransformTarget
    {
        public List<Transform> items;
    }
    
    [Header("Настройка маршрутов")]
    [SerializeField] private List<TransformTarget> targets;
    
    public Transform[] RequestTargetDots()
    {
        if (targets.Count == 0) return null;
        int random = Random.Range(0, targets.Count);
        return targets[random].items.ToArray();
    }
}

