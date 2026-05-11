using System.Collections;
using UnityEngine;

public class RespawnSystem : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float delayBeforeDestroy = 1f;
    [SerializeField] private float delayAfterDestroyBeforeSpawn = 1f;
    [SerializeField] private bool requireZeroQuotaForRespawn = false;

    private GameObject currentPlayer;
    private ProtoPlayerController currentPlayerController;
    private Coroutine respawnCoroutine;

    private void OnEnable()
    {
        SubscribeToPlayerDeath();
    }

    private void OnDisable()
    {
        UnsubscribeFromPlayerDeath();
    }

    private void Start()
    {
        Spawn();
    }

    private void Spawn()
    {
        UnsubscribeFromPlayerDeath();
        currentPlayer = Instantiate(playerPrefab, spawnPoint.position, Quaternion.identity);
        currentPlayerController = currentPlayer != null
            ? currentPlayer.GetComponent<ProtoPlayerController>()
            : null;
        SubscribeToPlayerDeath();
    }

    private void StartRespawn()
    {
        if (requireZeroQuotaForRespawn && QuotaSystem.CurrentQuotaPoints > 0)
            return;

        if (respawnCoroutine != null)
            StopCoroutine(respawnCoroutine);

        respawnCoroutine = StartCoroutine(RespawnWithDelay());
    }

    private void SubscribeToPlayerDeath()
    {
        if (currentPlayerController != null)
            currentPlayerController.OnDeath += StartRespawn;
    }

    private void UnsubscribeFromPlayerDeath()
    {
        if (currentPlayerController != null)
            currentPlayerController.OnDeath -= StartRespawn;
    }

    private IEnumerator RespawnWithDelay()
    {
        var playerToDestroy = currentPlayer;

        if (delayBeforeDestroy > 0f)
            yield return new WaitForSeconds(delayBeforeDestroy);

        if (playerToDestroy != null)
        {
            var controller = playerToDestroy.GetComponent<ProtoPlayerController>();
            if (controller != null)
                controller.OnDeath -= StartRespawn;

            Destroy(playerToDestroy);
        }

        if (delayAfterDestroyBeforeSpawn > 0f)
            yield return new WaitForSeconds(delayAfterDestroyBeforeSpawn);

        Spawn();

        if (currentPlayerController != null)
            currentPlayerController.SetControlEnabled(true);

        respawnCoroutine = null;
    }
}
