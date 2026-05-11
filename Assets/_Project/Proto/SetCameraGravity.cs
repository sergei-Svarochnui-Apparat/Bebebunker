using UnityEngine;

public class SetCameraGravity : MonoBehaviour
{
    private Rigidbody rb;
    private ProtoPlayerController playerController;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerController = FindAnyObjectByType<ProtoPlayerController>();
    }

    private void OnEnable()
    {
        if (playerController == null)
            playerController = GetComponentInParent<ProtoPlayerController>();

        if (playerController == null)
            playerController = FindAnyObjectByType<ProtoPlayerController>();

        if (playerController != null)
            playerController.OnDeath += Lose;

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    private void OnDisable()
    {
        if (playerController != null)
            playerController.OnDeath -= Lose;
    }

    private void Lose()
    {
        if (QuotaSystem.CurrentQuotaPoints > 0)
            return;

        if (playerController == null)
            playerController = FindAnyObjectByType<ProtoPlayerController>();

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }

        if (playerController != null)
            playerController.SetControlEnabled(false);
    }

}
