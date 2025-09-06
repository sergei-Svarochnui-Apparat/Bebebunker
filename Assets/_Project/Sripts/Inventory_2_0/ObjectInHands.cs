using UnityEngine;

public class ObjectInHands : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private Transform handAnchor;
    [SerializeField] private GameObject[] frames;
    [SerializeField] private InteractionManager interactionManager;

    public int CurrentIndexForUI { get; private set;}
    public int CurrentIndex { get; private set; } = -1;
    public Subject CurrentSubject { get; private set; }
    public GameObject CurrentItemGO { get; private set; }
    
    public void SelectSlot(int index)
    {
        if (index < 0 || index >= inventory.Capacity) return;

        if (CurrentIndex == index)
        {
            DeselectSlot();
            
            return;
        }
        
        var item = inventory.Get(index);
        DeselectSlot();
        
        if (item == null) return;

        if (item.prefab)
        {
            CurrentItemGO = Instantiate(item.prefab, handAnchor ? handAnchor : transform, false);

            Transform gg = CurrentItemGO.transform.Find("AllActions");
            gg.gameObject.SetActive(false);
        }

        CurrentSubject = item;
        CurrentIndex = index;

        if (CurrentSubject.canPlace)
        {
            interactionManager.InteractionStateMachine.TransitionTo(interactionManager.InteractionStateMachine.FindBuildPlaceState);
            interactionManager.HideUI();
        }
        
        UpdateFrames();
        CurrentIndexForUI = index;
    }

    public void DeselectSlot()
    {
        if (CurrentItemGO) Destroy(CurrentItemGO);
        CurrentItemGO = null;
        CurrentSubject = null;
        CurrentIndex = -1;

        interactionManager.InteractionStateMachine.TransitionTo(interactionManager.InteractionStateMachine.CheckInteractionState);
        UpdateFrames();
    }
    
    private void UpdateFrames()
    {
        if (frames == null) return;
        
        for (int i = 0; i < frames.Length; i++)
        {
            if (!frames[i]) continue;
            frames[i].SetActive(i == CurrentIndex && CurrentIndex >= 0);
        }
    }
}
