using UnityEngine;

public class QuotaTerminalInteractable : AbstractSimpleInteractor
{
    public override void Select()
    {

    }

    public override void Deselect()
    {

    }

    public override bool Interact()
    {
        if (SimpleGridInventoryUI.Instance == null)
            return false;

        SimpleGridInventoryUI.Instance.OpenQuotaWindow();
        return true;
    }
}
