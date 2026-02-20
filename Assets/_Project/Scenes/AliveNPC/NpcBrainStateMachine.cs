using UnityEngine;

public class NpcBrainStateMachine 
{
    public Brain brain { get; private set; }
    
    public IBrainState CurrentState { get; private set; }
    
    public IBrainState DefaultState { get; private set; }
    public IBrainState RunState { get; private set; }

    public NpcBrainStateMachine(Brain brain)
    {
        this.brain = brain;

        DefaultState = new DefaultBrainState(this);
        RunState = new RunBrainState(this);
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
