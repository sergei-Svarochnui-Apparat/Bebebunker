using System.Collections;
using UnityEngine;
using EditorAttributes;
using Random = UnityEngine.Random;

public class ValuablesSpawner : MonoBehaviour
{
    public Transform[] SpawnPoints => spawnPoints;

    [Header("Точки спавна")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Префабы по шансам")]
    [SerializeField] private GameObject[] fivePercentPrefabs;
    [SerializeField] private GameObject[] thirtyPercentPrefabs;
    [SerializeField] private GameObject[] sixtyFivePercentPrefabs;

    private GameObject[] _spawnedItems;

    private void Start()
    {
        _spawnedItems = new GameObject[spawnPoints.Length];

        QuotaSystem.OnQuotaCycleCompleted += SpawnValuablesAfterCleanup;

        // Первый цикл начинается сразу при старте игры.
        SpawnValuables();
    }

    private void SpawnValuablesAfterCleanup()
    {
        StartCoroutine(SpawnAtEndOfFrame());
    }

    private IEnumerator SpawnAtEndOfFrame()
    {
        yield return null;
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

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (spawnPoints[i] == null)
                continue;

            if (_spawnedItems[i] != null && !_spawnedItems[i].activeInHierarchy)
                _spawnedItems[i] = null;

            if (_spawnedItems[i] != null)
                continue;

            GameObject prefabToSpawn = GetPrefabByChance();
            if (prefabToSpawn == null)
                continue;

            _spawnedItems[i] = Instantiate(prefabToSpawn, spawnPoints[i].position, Quaternion.identity);
        }
    }

    private GameObject GetPrefabByChance()
    {
        int chance = Random.Range(0, 100);

        if (chance < 5)
            return GetRandomPrefab(fivePercentPrefabs);

        if (chance < 15)
            return GetRandomPrefab(thirtyPercentPrefabs);

        if (chance < 80)
            return GetRandomPrefab(sixtyFivePercentPrefabs);

        return null;
    }

    private static GameObject GetRandomPrefab(GameObject[] prefabs)
    {
        if (prefabs == null || prefabs.Length == 0)
            return null;

        return prefabs[Random.Range(0, prefabs.Length)];
    }

    private void OnDestroy()
    {
        QuotaSystem.OnQuotaCycleCompleted -= SpawnValuablesAfterCleanup;
    }
}
