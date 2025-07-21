using UnityEngine;

public class WeaponStateMachine
{
    public IWeaponState CurrentState { get; private set; }
    public Animator MyAnimator { get; private set; }

    public IWeaponState ShowState;
    public IWeaponState HideState;
    public IWeaponState ReloadState;
    public IWeaponState Idle;
    public IWeaponState ShootState;

    public WeaponStateMachine()
    {
        ShowState = new ShowWeaponState(this);
        HideState = new HideWeaponState(this);
        ReloadState = new ReloadWeaponState(this);
        Idle = new IdleWeaponState(this);
        ShootState = new ShootWeaponState(this);
    }

    public void Initialize(IWeaponState weaponState, Animator animator)
    {
        MyAnimator = animator;
        CurrentState = weaponState;
        CurrentState.Enter();
    }

    public void TransitionTo(IWeaponState newState)
    {
        Debug.Log($"Переход из {CurrentState?.GetType().Name} в {newState.GetType().Name}");
        CurrentState.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }

    private void Execute()
    {
        CurrentState.Execute();
    }
}
