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
        QuotaSystem.OnQuotaCycleCompleted += Lose;
    }

    private void OnDisable()
    {
        QuotaSystem.OnQuotaCycleCompleted -= Lose;
    }

    private void Lose()
    {
        if (QuotaSystem.CurrentQuotaPoints <= 0)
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
