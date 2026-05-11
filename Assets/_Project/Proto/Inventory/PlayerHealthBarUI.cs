using UnityEngine;
using UnityEngine.UIElements;

public class PlayerHealthBarUI : MonoBehaviour
{
    [SerializeField] private ProtoPlayerController player;
    [SerializeField] private string rootElementName = "hp-bar-root";
    [SerializeField] private string fillElementName = "hp-bar-fill";
    [SerializeField] private string hpTextElementName = "hp-text";

    private UIDocument _uiDocument;
    private VisualElement _rootElement;
    private VisualElement _fillElement;
    private Label _hpLabel;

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

        _rootElement = root.Q<VisualElement>(rootElementName);
        _fillElement = root.Q<VisualElement>(fillElementName);
        _hpLabel = root.Q<Label>(hpTextElementName);

        EnsureRuntimeHealthUI(root);
    }

    private void EnsureRuntimeHealthUI(VisualElement root)
    {
        if (_rootElement == null)
        {
            _rootElement = new VisualElement { name = rootElementName };
            _rootElement.style.position = Position.Absolute;
            _rootElement.style.left = 20;
            _rootElement.style.bottom = 20;
            _rootElement.style.width = 280;
            _rootElement.style.height = 28;
            _rootElement.style.backgroundColor = new Color(0.12f, 0.12f, 0.12f, 0.9f);
            _rootElement.style.borderTopLeftRadius = 6;
            _rootElement.style.borderTopRightRadius = 6;
            _rootElement.style.borderBottomLeftRadius = 6;
            _rootElement.style.borderBottomRightRadius = 6;
            root.Add(_rootElement);
        }

        if (_fillElement == null)
        {
            _fillElement = new VisualElement { name = fillElementName };
            _fillElement.style.height = Length.Percent(100);
            _fillElement.style.width = Length.Percent(100);
            _fillElement.style.backgroundColor = new Color(0.17f, 0.75f, 0.25f, 1f);
            _fillElement.style.borderTopLeftRadius = 6;
            _fillElement.style.borderBottomLeftRadius = 6;
            _rootElement.Add(_fillElement);
        }

        if (_hpLabel == null)
        {
            _hpLabel = new Label { name = hpTextElementName };
            _hpLabel.style.position = Position.Absolute;
            _hpLabel.style.left = 0;
            _hpLabel.style.right = 0;
            _hpLabel.style.top = 4;
            _hpLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            _hpLabel.style.color = Color.white;
            _hpLabel.pickingMode = PickingMode.Ignore;
            _rootElement.Add(_hpLabel);
        }
    }

    private void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        if (_fillElement == null)
            return;

        float normalized = maxHealth > 0f ? currentHealth / maxHealth : 0f;
        _fillElement.style.width = Length.Percent(normalized * 100f);
        if (_hpLabel != null)
            _hpLabel.text = $"HP: {Mathf.CeilToInt(currentHealth)}/{Mathf.CeilToInt(maxHealth)}";
    }
}
