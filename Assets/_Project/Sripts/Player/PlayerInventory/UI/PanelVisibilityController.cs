using UnityEngine.UIElements;

public sealed class PanelVisibilityController
{
    private const string HiddenClass = "hidden";

    public bool WantBackpack { get; private set; } = true;
    public bool WantLeftWorld { get; private set; } = true;
    public bool WantLeftInQuota { get; private set; } = false;

    public void ShowBackpack(bool show) => WantBackpack = show;
    public void ShowLeftWorld(bool show) => WantLeftWorld = show;
    public void ShowLeftInQuota(bool show) => WantLeftInQuota = show;

    public void SetModeWorld()
    {
        WantBackpack = true;
        WantLeftWorld = true;
        WantLeftInQuota = false;
    }

    public void SetModeInQuota()
    {
        WantBackpack = true;
        WantLeftWorld = false;
        WantLeftInQuota = true;
    }

    public void Apply(UIRefs ui)
    {
        if (ui == null || !ui.IsReady) return;

        SetShown(ui.BackpackWindow, WantBackpack);
        SetShown(ui.LeftWorld, WantLeftWorld);
        SetShown(ui.LeftInQuota, WantLeftInQuota);
    }

    private static void SetShown(VisualElement ve, bool show)
    {
        if (ve == null) return;
        ve.EnableInClassList(HiddenClass, !show);
    }
}