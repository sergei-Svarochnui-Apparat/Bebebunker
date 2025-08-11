using System;
using Unity.Cinemachine;
using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    public InteractionStateMachine InteractionStateMachine => _interactionStateMachine;
    public Inventory InventoryManager => _inventory;
    public float MaxDistanceToBuild => maxDistanceToBuild;
    public LayerMask BuildingLayer => _buildingLayerMask;
    public LayerMask AnotherPlace => _anotherLayerMask;
    public Camera PlayerCamera => _camera;
    
    [SerializeField] private float _maxDistance;
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private LayerMask _buildingLayerMask;
    [SerializeField] private LayerMask _anotherLayerMask;
    [SerializeField] private Camera _camera;
    [SerializeField] private Inventory _inventory;
    [SerializeField] private float maxDistanceToBuild;
    
    private AbstractInteractable _currentInteractable;
    private Ray ray;
    private RaycastHit hit;
    private GameObject _currentBuilding;
    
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
        if (_inventory.IsFull && _currentInteractable is ItemForGroundInteractable) return;
        
        _currentInteractable.OnInteract();
    }

    public void SpawnBuilding()
    {
        _currentBuilding = Instantiate(_inventory.ObjInHands.CurrentSubject.prefab);
    }

    public void MoveBuildingToPosition(Vector3 pos)
    {
        _currentBuilding.transform.position = pos;
    }

    public void DestroyBuilding()
    {
        Destroy(_currentBuilding);
        _currentBuilding = null;
    }
    
    
    
    // CheckInteraction Logic, потом унести ее отдельно
    public void CheckInteraction()
    {
        ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out hit, _maxDistance, _layerMask))
        {
            if (!hit.collider.TryGetComponent(out AbstractInteractable newInteractable)) return;
            if (_currentInteractable == newInteractable) return;
            if (_currentInteractable)
                HideUI();

            newInteractable.ShowUI();
            _currentInteractable = newInteractable;
        }
        else if (_currentInteractable)
        {
            HideUI();
            _currentInteractable = null;
        }
    }

    public void HideUI()
    {
        if (_currentInteractable != null)
            _currentInteractable.HideUI();
    }
    
    
    void Update()
    {
        _interactionStateMachine.Execute();
    }
}
