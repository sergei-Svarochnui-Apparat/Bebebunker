using System;
using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class ValuablesManager : MonoBehaviour
{
    [Header("Свободные здания с ценностями")]
    public List<ValuablesSpawner> valuablesSpawners;
    [Header("Занятые здания с ценностями")]
    public List<ValuablesSpawner> storageValuablesSpawners;
    private Transform[] _currentValuables;
    
    public Transform[] RequestValuables()
    {
        if (valuablesSpawners.Count == 0) return null;
        int random = Random.Range(0, valuablesSpawners.Count);
        _currentValuables = valuablesSpawners[random].SpawnPoints;
        storageValuablesSpawners.Add(valuablesSpawners[random]);
        valuablesSpawners.RemoveAt(random);
        return _currentValuables;
    }
    
}
