using UnityEngine;

public class FindBuildPlaceState : IInteractionState
{
    private InteractionStateMachine _interactionStateMachine;
    
    private Ray ray;
    private RaycastHit hit;
    
    public FindBuildPlaceState(InteractionStateMachine stateMachine)
    {
        _interactionStateMachine = stateMachine;
    }
    
    public void Enter()
    {
        Debug.Log("FindBuildPlaceState");
        _interactionStateMachine.IManager.SpawnBuilding();
    }

    public void Execute()
    {
        ray = _interactionStateMachine.IManager.PlayerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out hit, _interactionStateMachine.IManager.MaxDistanceToBuild, _interactionStateMachine.IManager.BuildingLayer))
        {
            _interactionStateMachine.IManager.MoveBuildingToPosition(hit.point);
        }
    }

    public void Exit()
    {
        _interactionStateMachine.IManager.DestroyBuilding();
    }
}
