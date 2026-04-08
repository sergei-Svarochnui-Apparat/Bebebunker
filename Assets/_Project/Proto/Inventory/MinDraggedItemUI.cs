using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MinDraggedItemUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text amountText;

    private CanvasGroup _canvasGroup;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();

        if (_canvasGroup == null)
            _canvasGroup = gameObject.AddComponent<CanvasGroup>();

        _canvasGroup.blocksRaycasts = false;
        _canvasGroup.interactable = false;

        Hide();
    }

    private void Update()
    {
        if (gameObject.activeSelf)
            transform.position = Input.mousePosition;
    }

    public void Show(ItemData itemData, int amount)
    {
        if (itemData == null)
            return;

        gameObject.SetActive(true);

        iconImage.enabled = true;
        iconImage.sprite = itemData.icon;

        if (itemData.isStackable && amount > 1)
            amountText.text = amount.ToString();
        else
            amountText.text = "";
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        iconImage.enabled = false;
        iconImage.sprite = null;
        amountText.text = "";
    }
}