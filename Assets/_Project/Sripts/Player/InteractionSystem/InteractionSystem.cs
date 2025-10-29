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
    
    private enum Intent {Tap, Hold}

    private Intent _intent = Intent.Tap;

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
                CancelHold(); 
                _currentInteractor.Deselect();
                _currentInteractor = null;
                return;
            }
            if (_currentInteractor == newInteractor) return;
            if (_currentInteractor)
            {
                CancelHold(); 
                _currentInteractor.Deselect();
            }

            newInteractor.Select();
            _currentInteractor = newInteractor;
        }
        else if (_currentInteractor)
        {
            CancelHold(); 
            _currentInteractor.Deselect();
            _currentInteractor = null;
        }
    }

    public void Interact()
    {
        /*if (_currentInteractor != null)
        {
            _currentInteractor.Interact();
        }*/
        
        if (_currentInteractor == null) return;

        if (_intent == Intent.Hold)
        {
            _currentInteractor.InteractHoldCompleted();
        }
        else
        {
            _currentInteractor.InteractTap();
        }

        _intent = Intent.Tap;
    }

    public void BeginHold(float duration)
    {
        _intent = Intent.Hold;

        if (_currentInteractor != null)
        {
            _currentInteractor.HoldBegin(duration);
        }
    }

    public void UpdateHoldProgress(float t01)
    {
        if (_intent == Intent.Hold && _currentInteractor != null)
        {
            _currentInteractor.HoldUpdate(t01);
        } 
    }

    public void CancelHold()
    {
        if (_intent == Intent.Hold && _currentInteractor != null)
        {
            _currentInteractor.HoldCancel();
        }
        _intent = Intent.Tap;
    }

}
