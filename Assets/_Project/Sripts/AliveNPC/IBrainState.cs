using UnityEngine;

public interface IBrainState
{
    public void Enter();
    public void Execute();
    public void Exit();
}
