using UnityEngine;

public class BackpackObj : PressInteractor
{
    public override void InteractTap()
    {
        base.InteractTap();
        Destroy(gameObject);
    }
}
