using UnityEngine;
using UnityEngine.AI;

public abstract class Villager : MonoBehaviour
{
    public NavMeshAgent navMeshAgent => _navMeshAgent;
    protected NavMeshAgent _navMeshAgent;
    //Общие маршруты
    public Transform BedDot;
    public abstract void TransitionToEnergyLongState();
    public abstract void TransitionToDefState();
    public abstract void InitializeStateMachine();
    
    public virtual void Start()
    {
        //TimeManager.TriggerNightCycle += TransitionToEnergyLongState; эти подписки будут пока что через aimanager настраиваться
        //TimeManager.TriggerMorningCycle += TransitionToDefState;
        if (TryGetComponent(out NavMeshAgent navMesh)) //пытаемся получить NavMesh
            _navMeshAgent = navMesh;

        InitializeStateMachine();
    }

    public virtual void OnDestroy()
    {
        //TimeManager.TriggerNightCycle -= TransitionToEnergyLongState;
        //TimeManager.TriggerMorningCycle -= TransitionToDefState;
    }
}