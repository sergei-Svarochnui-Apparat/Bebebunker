using UnityEngine;

public class PressInteractor : AbstractInteractor
{
    public override void Select()
    {
        print("Press Interactor");
    }

    public override void Deselect()
    {
        print("Deselect Interactor");
    }

    public override void Interact()
    {
        print("Interact Interactor");
    }
}
