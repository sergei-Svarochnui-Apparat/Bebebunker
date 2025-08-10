using System;
using Unity.Cinemachine;
using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    public InteractionStateMachine InteractionStateMachine => _interactionStateMachine;
    
    [SerializeField] private float _maxDistance;
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private Camera _camera;
    [SerializeField] private InventoryStorage _check;
    
    private AbstractInteractable _currentInteractable;
    private Ray ray;
    private RaycastHit hit;
    
    private InteractionStateMachine _interactionStateMachine;
    
    private void Awake()
    {
        _camera = Camera.main;
        _interactionStateMachine = new InteractionStateMachine();
        
    }

    private void Start()
    {
        _interactionStateMachine.Initialize(this ,_interactionStateMachine.CheckInteractionState);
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
        _interactionStateMachine.Execute();
    }
}
