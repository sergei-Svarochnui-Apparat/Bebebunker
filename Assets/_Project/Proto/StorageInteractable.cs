using UnityEngine;

public class ShopTerminalInteractable : AbstractSimpleInteractor
{
    private const string HintMessage = "Нажми на E";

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

        SimpleGridInventoryUI.Instance.OpenShopWindow();
        return true;
    }
}
