using UnityEngine;

public class UsefullObjectInteractable : AbstractInteractable
{
    private AbstractInteractable _abstractInteractableImplementation;
    public override void OnInteract()
    {
        _abstractInteractableImplementation.OnInteract();
    }

    public override void ShowUI()
    {
        _abstractInteractableImplementation.ShowUI();
    }
    public override void HideUI()
    {
        _abstractInteractableImplementation.HideUI();
    }
    
}