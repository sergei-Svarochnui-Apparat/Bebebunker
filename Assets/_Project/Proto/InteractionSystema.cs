using UnityEngine;

public class InteractionSystema : MonoBehaviour
{
    public float MaxDistance;
    public LayerMask LayerMask;

    private RaycastHit hit;
    private Ray ray;
    private Camera _camera;
    private SimpleInteractor _currentInteractor;


    private void Awake()
    {
        _camera = GetComponent<Camera>();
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
            if (!hit.collider.TryGetComponent(out SimpleInteractor newInteractor) && _currentInteractor != null)
            {
                _currentInteractor.Deselect();
                _currentInteractor = null;
                return;
            }
            if (_currentInteractor == newInteractor) return;
            if (_currentInteractor)
            {
                _currentInteractor.Deselect();
            }

            newInteractor.Select();
            _currentInteractor = newInteractor;
        }
        else if (_currentInteractor)
        {
            _currentInteractor.Deselect();
            _currentInteractor = null;
        }
    }

    public void Interact()
    {
        if (_currentInteractor == null) return;

        _currentInteractor.Interact();
    }

}
