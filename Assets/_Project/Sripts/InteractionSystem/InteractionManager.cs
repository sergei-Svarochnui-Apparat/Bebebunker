using System;
using Unity.Cinemachine;
using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    [SerializeField] private float _maxDistance;
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private LayerMask _layerMaskChest;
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
        if (_currentInteractable != null)
        {
            if (_check.subjects.Length == _check._containerIndex) return;
            _currentInteractable.OnInteract();
        }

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
        else if (Physics.Raycast(ray, out hit, _maxDistance, _layerMaskChest))
        {
            if (!hit.collider.TryGetComponent(out AbstractInteractable _newInteractable)) return; //Если объект имеет коллайдер и пытается получить компонент AbstractInteractable и его нет на объекте return!
            if (_currentInteractable == _newInteractable) return;
            if (_currentInteractable)
                _currentInteractable.HideUI();

            _newInteractable.ShowUI();
            _currentInteractable = _newInteractable;

        }
        else if (_currentInteractable)
        {
            _currentInteractable.HideUI();
            _currentInteractable = null;
        }
    }
    void Update()
    {
        CheckInteraction();
        if (Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }
}
