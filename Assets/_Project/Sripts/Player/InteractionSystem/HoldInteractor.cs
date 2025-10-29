using System;
using UnityEngine;
using UnityEngine.UI;

public class HoldInteractor : AbstractInteractor
{
    [Header("UI")]
    [SerializeField] GameObject progressRoot;
    [SerializeField] Image progressFill;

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
    }
}
