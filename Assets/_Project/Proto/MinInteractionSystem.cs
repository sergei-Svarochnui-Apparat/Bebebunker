using UnityEngine;

public class MinInteractionSystem : MonoBehaviour
{
    public float MaxDistance;
    public LayerMask LayerMask;

    private RaycastHit hit;
    private Ray ray;
    private Camera _camera;
    private MinImteractor _currentInteractor;

    private bool _interactionEnabled = true;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
    }

    private void OnEnable()
    {
        ProtoPlayerController.OnInventoryStateChanged += HandleInventoryStateChanged;
    }

    private void OnDisable()
    {
        ProtoPlayerController.OnInventoryStateChanged -= HandleInventoryStateChanged;
    }

    private void HandleInventoryStateChanged(bool isOpen)
    {
        SetInteractionEnabled(!isOpen);
    }


    private void Update()
    {
        if (!_interactionEnabled)
        {
            ClearCurrentInteractor();
            return;
        }

        CheckInteraction();

        if (Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }

    public void SetInteractionEnabled(bool enabled)
    {
        _interactionEnabled = enabled;

        if (!enabled)
        {
            ClearCurrentInteractor();
        }
    }

    private void ClearCurrentInteractor()
    {
        if (_currentInteractor != null)
        {
            _currentInteractor.Deselect();
            _currentInteractor = null;
        }
    }

    public void CheckInteraction()
    {
        ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out hit, MaxDistance, LayerMask))
        {
            if (!hit.collider.TryGetComponent(out MinImteractor newInteractor) && _currentInteractor != null)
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
        print("Interacted");
    }
}