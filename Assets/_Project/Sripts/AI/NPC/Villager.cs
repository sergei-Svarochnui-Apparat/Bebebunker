using UnityEngine;
using UnityEngine.AI;

public class Villager : MonoBehaviour
{
    public VillagerStateMachine stateMachine => _stateMachine;
    public LayerMask VillageLayerMask;
    public NavMeshAgent navMeshAgent => _navMeshAgent;
    
    private VillagerStateMachine _stateMachine;
    private NavMeshAgent _navMeshAgent;

    Villager()
    {
        _stateMachine = new VillagerStateMachine();
    }
    
    void Start()
    {
        if (TryGetComponent(out NavMeshAgent navMesh))
            _navMeshAgent = navMesh;
        
        _stateMachine.Init(this, _stateMachine.DefaultState);
        
        
    }

    // Update is called once per frame
    void Update()
    {
        _stateMachine.Execute();
    }
    
    
}
