using UnityEngine;

namespace _Project.Scripts.Player.StatePattern
{
    public interface IPlayerState
    {
        public void Enter();
        public void Execute();
        public void Exit();
    }
}
