using UnityEngine;
using UnityEngine.UIElements;

public class PlayerHealthBarUI : MonoBehaviour
{
    [SerializeField] private ProtoPlayerController player;
    [SerializeField] private string fillElementName = "hp-bar-fill";

    private UIDocument _uiDocument;
    private VisualElement _fillElement;

    private void Awake()
    {
        if (player == null)
            player = FindFirstObjectByType<ProtoPlayerController>();

        _uiDocument = ResolveUiDocument();
    }

    private void OnEnable()
    {
        ResolveVisualElements();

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

    private UIDocument ResolveUiDocument()
    {
        if (SimpleGridInventoryUI.Instance != null)
            return SimpleGridInventoryUI.Instance.GetComponent<UIDocument>();

        return FindFirstObjectByType<UIDocument>();
    }

    private void ResolveVisualElements()
    {
        if (_uiDocument == null)
            _uiDocument = ResolveUiDocument();

        if (_uiDocument == null)
            return;

        var root = _uiDocument.rootVisualElement;
        if (root == null)
            return;

        _fillElement = root.Q<VisualElement>(fillElementName);
    }

    private void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        if (_fillElement == null)
            return;

        float normalized = maxHealth > 0f ? currentHealth / maxHealth : 0f;
        _fillElement.style.width = Length.Percent(normalized * 100f);
    }
}
