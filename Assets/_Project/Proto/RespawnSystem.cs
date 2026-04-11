using System.Collections;
using UnityEngine;

public class RespawnSystem : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float delayBeforeDestroy = 1f;
    [SerializeField] private float delayAfterDestroyBeforeSpawn = 1f;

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
        if (QuotaSystem.CurrentQuotaPoints <= 0)
            return;

        if (respawnCoroutine != null)
            StopCoroutine(respawnCoroutine);

        respawnCoroutine = StartCoroutine(RespawnWithDelay());
    }

    private IEnumerator RespawnWithDelay()
    {
        var playerToDestroy = currentPlayer;

        if (delayBeforeDestroy > 0f)
            yield return new WaitForSeconds(delayBeforeDestroy);

        if (playerToDestroy != null)
            Destroy(playerToDestroy);

        if (delayAfterDestroyBeforeSpawn > 0f)
            yield return new WaitForSeconds(delayAfterDestroyBeforeSpawn);

        Spawn();

        var playerController = currentPlayer != null
            ? currentPlayer.GetComponent<ProtoPlayerController>()
            : null;

        if (playerController != null)
            playerController.SetControlEnabled(true);

        respawnCoroutine = null;
    }
}
