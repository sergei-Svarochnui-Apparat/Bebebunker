using System;
using Unity.Cinemachine;
using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    [SerializeField] private float _maxDistance;
    [SerializeField] private LayerMask _layerMask;
    private AbstractInteractable _currentInteractable;
    private Ray ray;
    private RaycastHit hit;
    [SerializeField] private Camera _camera;
    [SerializeField] private InventoryStorage _check;

    private void Awake()
    {
        _camera = Camera.main;
    }
    public void Interact()
    {
        if (_currentInteractable == null) return;
        if (_check.subjects.Length == _check._containerIndex && !(_currentInteractable is UsefullObjectInteractable)) return;
        
        _currentInteractable.OnInteract();
    }
    public void CheckInteraction()
    {
        ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out hit, _maxDistance, _layerMask))
        {
            if (!hit.collider.TryGetComponent(out AbstractInteractable newInteractable)) return;
            if (_currentInteractable == newInteractable) return;
            if (_currentInteractable) 
            _currentInteractable.HideUI();

            newInteractable.ShowUI();
            _currentInteractable = newInteractable;
        }
        else if (_currentInteractable)
        {
            _currentInteractable.HideUI();
            _currentInteractable = null;
        }
    }
    void Update()
    {
        //print(_currentInteractable);
        CheckInteraction();
        if (Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }
}
