using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBarUI : MonoBehaviour
{
    [SerializeField] private ProtoPlayerController player;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Image healthFill;
    [SerializeField] private TextMeshProUGUI healthText;

    private void Awake()
    {
        if (player == null)
            player = FindFirstObjectByType<ProtoPlayerController>();
    }

    private void OnEnable()
    {
        if (player == null)
            return;

        player.OnHealthChanged += UpdateHealthUI;
        UpdateHealthUI(player.CurrentHealth, player.MaxHealth);
    }

    private void OnDisable()
    {
        if (player == null)
            return;

        player.OnHealthChanged -= UpdateHealthUI;
    }

    private void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        float normalized = maxHealth > 0f ? currentHealth / maxHealth : 0f;

        if (healthSlider != null)
            healthSlider.value = normalized;

        if (healthFill != null)
            healthFill.fillAmount = normalized;

        if (healthText != null)
            healthText.text = $"{Mathf.CeilToInt(currentHealth)}/{Mathf.CeilToInt(maxHealth)}";
    }
}
