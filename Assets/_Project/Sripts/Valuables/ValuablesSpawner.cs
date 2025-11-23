using System;
using UnityEngine;
using EditorAttributes;
using Random = UnityEngine.Random;

public class ValuablesSpawner : MonoBehaviour
{
    public Transform[] SpawnPoints => spawnPoints;
    
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private GameObject[] valuablesPrefabs;
    
    private GameObject[] _valuablesStorage;
    
    private void Start()
    {
        TimeOfYear.StartDay += SpawnValuables;
        _valuablesStorage = new GameObject[spawnPoints.Length];
        SpawnValuables();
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
            int randomIndex = Random.Range(0, 4);
            if (randomIndex == 0)
                _valuablesStorage[i] = Instantiate(valuablesPrefabs[Random.Range(0, valuablesPrefabs.Length)], spawnPoints[i].position, Quaternion.identity);
        }
    }
    private void OnDestroy()
    {
        TimeOfYear.StartDay -= SpawnValuables;
    }
}
