using UnityEngine;

public class InteractionSystema : MonoBehaviour
{
    public float MaxDistance;
    public LayerMask LayerMask;

    [SerializeField] private KeyCode interactKey = KeyCode.E;

    private RaycastHit hit;
    private Ray ray;
    private Camera _camera;
    private AbstractSimpleInteractor _currentInteractor;


    private void Awake()
    {
        _camera = GetComponent<Camera>();
    }

    private void Update()
    {
        CheckInteraction();

        if (Input.GetKeyDown(interactKey))
            Interact();
    }


    public void CheckInteraction()
    {
        ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out hit, MaxDistance, LayerMask))
        {
            if (!TryGetInteractor(hit.collider, out AbstractSimpleInteractor newInteractor) && _currentInteractor != null)
            {
                _currentInteractor.Deselect();
                _currentInteractor = null;
                return;
            }

            if (_currentInteractor == newInteractor)
                return;

            if (_currentInteractor != null)
                _currentInteractor.Deselect();

            newInteractor.Select();
            _currentInteractor = newInteractor;
        }
        else if (_currentInteractor != null)
        {
            _currentInteractor.Deselect();
            _currentInteractor = null;
        }
    }

    private static bool TryGetInteractor(Collider collider, out AbstractSimpleInteractor interactor)
    {
        if (collider.TryGetComponent(out interactor))
            return true;

        interactor = collider.GetComponentInParent<AbstractSimpleInteractor>();
        if (interactor != null)
            return true;

        interactor = collider.GetComponentInChildren<AbstractSimpleInteractor>();
        return interactor != null;
    }

    public void Interact()
    {
        if (_currentInteractor == null)
            return;

        var picked = _currentInteractor.Interact();
        if (picked)
        {
            _currentInteractor.Deselect();
            _currentInteractor = null;
        }
    }
}
