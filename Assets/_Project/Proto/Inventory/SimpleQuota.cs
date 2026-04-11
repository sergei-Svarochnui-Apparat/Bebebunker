using UnityEngine;

public class SimpleQuota : AbstractSimpleInteractor
{
    private QuotaSystem quotaSystem;

    private void Awake()
    {
        quotaSystem = GetComponent<QuotaSystem>();
    }

    public override void Deselect()
    {
        throw new System.NotImplementedException();
    }

    public override bool Interact()
    {
        throw new System.NotImplementedException();
    }

    public override void Select()
    {
        throw new System.NotImplementedException();
    }
}
