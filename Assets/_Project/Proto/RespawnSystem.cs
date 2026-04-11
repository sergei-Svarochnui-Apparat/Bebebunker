using System.Collections;
using UnityEngine;

public class RespawnSystem : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float respawnDelay = 1f;
    [SerializeField] private float destroyDelay = 2f;

    private GameObject currentPlayer;
    private Coroutine respawnCoroutine;

    private void OnEnable()
    {
        QuotaSystem.OnQuotaCycleCompleted += StartRespawn;
    }

    private void OnDisable()
    {
        QuotaSystem.OnQuotaCycleCompleted -= StartRespawn;
    }

    private void Start()
    {
        Spawn();
    }

    private void Spawn()
    {
        currentPlayer = Instantiate(playerPrefab, spawnPoint.position, Quaternion.identity);
    }

    private void StartRespawn()
    {
        if (respawnCoroutine != null)
            StopCoroutine(respawnCoroutine);

        respawnCoroutine = StartCoroutine(RespawnWithDelay());
    }

    private IEnumerator RespawnWithDelay()
    {
        var playerToDestroy = currentPlayer;

        if (playerToDestroy != null)
            Destroy(playerToDestroy, destroyDelay);

        yield return new WaitForSeconds(respawnDelay);

        Spawn();

        var playerController = currentPlayer != null
            ? currentPlayer.GetComponent<ProtoPlayerController>()
            : null;

        if (playerController != null)
            playerController.SetControlEnabled(true);

        respawnCoroutine = null;
    }
}
