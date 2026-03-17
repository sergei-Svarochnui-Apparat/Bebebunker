using UnityEngine;

public class NpcCollectBrainStateMachine 
{
    public Brain brain { get; private set; }
    
    public IBrainState CurrentState { get; private set; }
    
    public IBrainState DefaultState { get; private set; }
    public IBrainState Attack { get; private set; }
    public IBrainState RunState { get; private set; }
    public IBrainState GoToTakeLoot { get; private set; }

    public NpcCollectBrainStateMachine(Brain brain)
    {
        this.brain = brain;

        DefaultState = new DefaultBrainState(this);
        RunState = new RunBrainState(this);
        Attack = new AttackCollectBrainState(this);
        GoToTakeLoot = new GoToTakeLootState(this);
    }
    
    public void Initialize(IBrainState newState)
    {
        CurrentState = newState;
        CurrentState.Enter();
    }

    public void TransitionTo(IBrainState newState)
    {
        CurrentState.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }

    public void Execute()
    {
        if (CurrentState != null)
        {
            CurrentState.Execute();
        }
    }
}
