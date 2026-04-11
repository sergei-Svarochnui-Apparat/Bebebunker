using UnityEngine;

public class QuotaTerminalInteractable : AbstractSimpleInteractor
{
    private const string HintMessage = "Íאזלט םא E";

    public override void Select()
    {
        if (HUD.Instance != null)
            HUD.Instance.ShowMessage(HintMessage);
    }

    public override void Deselect()
    {
        if (HUD.Instance != null)
            HUD.Instance.HideMessage(HintMessage);
    }


    public override bool Interact()
    {
        if (SimpleGridInventoryUI.Instance == null)
            return false;

        SimpleGridInventoryUI.Instance.OpenQuotaWindow();
        return true;
    }
}
