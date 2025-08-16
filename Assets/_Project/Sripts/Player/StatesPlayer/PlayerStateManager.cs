using UnityEngine;

public class PlayerStateManager : MonoBehaviour
{
    private PlayerStateMachine _playerStateMachine;

    private void Awake()
    {
        _playerStateMachine = new PlayerStateMachine();
    }
    private void Start()
    {
        _playerStateMachine.InitializeState(_playerStateMachine.DefaultState);
    }
    private void Update()
    {
        _playerStateMachine.UpdateState();
    }
}
