using PlayerController;
using System;
using UnityEngine;

public class PlayerStateManager : MonoBehaviour
{
    public PlayerStateMachine StateMachine => _playerStateMachine;
    
    [SerializeField] private FPController _fpController;
    [SerializeField] private Player _player;
    
    private PlayerStateMachine _playerStateMachine;

    public static Action StateDeafOrStand;


    private void Awake()
    {
        _playerStateMachine = new PlayerStateMachine();
    }
    private void Start()
    {
        _playerStateMachine.InitializeState(_player, _fpController, _playerStateMachine.DefaultState);
        StateDeafOrStand += OnInState;

    }
    private void Update()
    {
        _playerStateMachine.UpdateState();
    }
    void OnInState()
    {
        _playerStateMachine.SwitchState(_playerStateMachine.StandStay);
    }
    private void OnDestroy()
    {
        StateDeafOrStand -= OnInState;
    }
}
