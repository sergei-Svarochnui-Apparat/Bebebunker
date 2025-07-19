using _Project.Scripts.Player.StatePattern;
using System;
using System.Xml;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public abstract class AllWeapon : MonoBehaviour
{
    
    [Header("Базовые настройки Pistol")]
    public int Ammo = 10;
    public int MaxAmmo = 30;
    public int Damage = 10;
    public Animator _Animator;
    public Camera _Camera;

    protected IStateWeapon CurrentState;

    protected virtual void Start()
    {
        CurrentState = new IdleStateWeapon(this);
        CurrentState.Enter();
    }
    protected virtual void Update()
    {
        CurrentState?.UpdateState();
        
    }
    public void ChangeState(IStateWeapon newState)
    {
        CurrentState?.Exit();
        CurrentState = newState;
        CurrentState?.Enter();
    }
    public abstract void Shoot();
    public abstract void Reload();
}
