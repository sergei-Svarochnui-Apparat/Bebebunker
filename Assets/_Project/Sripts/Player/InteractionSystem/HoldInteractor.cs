using System;
using UnityEngine;
using UnityEngine.UI;

public class HoldInteractor : AbstractInteractor
{
    [Header("UI")]
    [SerializeField] GameObject progressRoot;
    [SerializeField] Image progressFill;
    
    [Header("Pickup")]
    [SerializeField] private ItemDef itemDef;

    private void Awake()
    {
        progressFill.fillAmount = 0f;
        progressFill.raycastTarget = false;
    }

    public override void Select()
    {
        progressRoot.SetActive(true);
    }

    public override void Deselect()
    {
        progressRoot.SetActive(false);
        progressFill.fillAmount = 0f;
        
    }
    
    
    public override void HoldBegin(float duration)
    {
        if (progressFill) progressFill.fillAmount = 0f;
        if (progressRoot) progressRoot.SetActive(true);
    }

    public override void HoldUpdate(float t01)
    {
        if (progressFill) progressFill.fillAmount = t01;
    }

    public override void HoldCancel()
    {
        if (progressRoot) progressRoot.SetActive(false);
        if (progressFill) progressFill.fillAmount = 0f;
    }

    public override void InteractHoldCompleted()
    {
        progressRoot.SetActive(false);
        progressFill.fillAmount = 1f;
        Debug.Log("<color=green>Обыск завершён (hold)</color>");
        
        if (itemDef == null)
        {
            Debug.LogWarning($"[{name}] PressInteractor: ItemDef not set.");
            return;
        }

        var bp = Backpack.Instance;
        if (bp == null)
        {
            Debug.LogError("Backpack.Instance is null — добавь Backpack в сцену.");
            return;
        }

        if (bp.TryAdd(itemDef, out var _))
        {
            Debug.Log($"Picked up: {itemDef.id}");
            //Destroy(gameObject); // предмет из мира убираем
        }
        else
        {
            Debug.Log("Рюкзак заполнен или нет подходящего места под предмет.");
        }
    }
}
