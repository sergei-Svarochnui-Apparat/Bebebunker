using System;
using UnityEngine;

public class Weapon : ObjInHands
{
    public Action OnSwapEnd;
    
    public WeaponStateMachine StateMachine { get; private set; }
    private Animator _animator;
    public Item WeapData;

    public void Awake()
    {
        StateMachine = new WeaponStateMachine();
        _animator = GetComponent<Animator>();
        StateMachine.Initialize(StateMachine.HideState, _animator);
    }

    private void Start()
    {
        
    }
    private void Update()
    {
        StateMachine.CurrentState?.Execute();
    }
    private void OnEnable()
    {
        
    }

    public void _EndSwap()
    {
        OnSwapEnd?.Invoke();
    }

    public void Shoot()
    {

        StateMachine.TransitionTo(StateMachine.ShootState);
        
    }
    public void Reload()
    {

        StateMachine.TransitionTo(StateMachine.ReloadState);
        
    }

}
