using System;
using UnityEngine;
using EditorAttributes;
using Random = UnityEngine.Random;

public class ValuablesSpawner : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private UnityEngine.GameObject[] valuablesPrefabs;

    private UnityEngine.GameObject[] _valuablesStorage;
    
    private void Start()
    {
        BedInteractable.StartDay += SpawnValuables;
        _valuablesStorage = new UnityEngine.GameObject[spawnPoints.Length];
    }

    [Button]
    private void SpawnValuables()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("Игру сначала запусти");
            return;
        }
        
        foreach (var valuable in _valuablesStorage)
        {
            if (valuable != null)
            {
                Destroy(valuable);
            }
        }
        
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            _valuablesStorage[i] = Instantiate(valuablesPrefabs[Random.Range(0, valuablesPrefabs.Length)], spawnPoints[i].position, Quaternion.identity);
        }
    }
    private void OnDestroy()
    {
        BedInteractable.StartDay -= SpawnValuables;
    }
}
