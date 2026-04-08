using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MinInventorySlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text amountText;

    private int _slotIndex;
    private MinInventoryUI _inventoryUI;

    public void Init(MinInventoryUI inventoryUI, int slotIndex)
    {
        _inventoryUI = inventoryUI;
        _slotIndex = slotIndex;
    }

    public void Refresh(InventorySlotData slotData, bool hideContent)
    {
        if (hideContent || slotData == null || slotData.IsEmpty)
        {
            iconImage.enabled = false;
            iconImage.sprite = null;
            amountText.text = "";
            return;
        }

        iconImage.enabled = true;
        iconImage.sprite = slotData.item.icon;

        if (slotData.item.isStackable && slotData.amount > 1)
            amountText.text = slotData.amount.ToString();
        else
            amountText.text = "";
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _inventoryUI.SetHoveredSlot(_slotIndex);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _inventoryUI.ClearHoveredSlot(_slotIndex);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            _inventoryUI.BeginDrag(_slotIndex);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            _inventoryUI.EndDrag();
    }
}