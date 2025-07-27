using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private float maxDistance;
    [SerializeField] private InventoryStrg _inventory;

    private Interactable _currentInteractable;

    private void Update()
    {
        RaycastHit hit;
        bool isHit = Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, maxDistance, _layerMask);
        if (isHit)
        {
            //print("Если");
            Interactable newInteractable = hit.collider.GetComponent<Interactable>();

            if (newInteractable != _currentInteractable)
            {
                if (_currentInteractable != null)
                {
                    _currentInteractable.HideUI();
                }
                _currentInteractable = newInteractable;
                _currentInteractable.ShowUI();
            }
            if (Input.GetKeyDown(KeyCode.E) && _currentInteractable != null)
            {
                _currentInteractable.Interact(_inventory);
                _currentInteractable = null;
            }
        }
        else
        {
            if (_currentInteractable != null)
            {
                _currentInteractable.HideUI();
                _currentInteractable = null;
            }
            //print("иначе");
        }
    }
}
