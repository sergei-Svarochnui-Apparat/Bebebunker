using System;
using UnityEngine;


public class InteractionSystem : MonoBehaviour
{
    
    public float MaxDistance;
    public LayerMask LayerMask;
    
    private RaycastHit hit;
    private Ray ray;
    private Camera _camera;
    private AbstractInteractor _currentInteractor;

    private void Awake()
    {
        _camera = Camera.main;
    }
    
    private void Update()
    {
        CheckInteraction();
    }
    

    public void CheckInteraction()
    {
        ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out hit, MaxDistance, LayerMask))
        {
            if (!hit.collider.TryGetComponent(out AbstractInteractor newInteractor) && _currentInteractor != null)
            {
                _currentInteractor.Deselect();
                _currentInteractor = null;
                return;
            }
            if (_currentInteractor == newInteractor) return;
            if (_currentInteractor)
                _currentInteractor.Deselect();

            newInteractor.Select();
            _currentInteractor = newInteractor;
        }
        else if (_currentInteractor)
        {
            _currentInteractor.Deselect();
            _currentInteractor = null;
            print("No interaction found");
        }
    }

    public void Interact()
    {
        if (_currentInteractor != null)
        {
            _currentInteractor.Interact();
        }
    }

}
