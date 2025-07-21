using UnityEngine;

public class IdleWeaponState : IWeaponState
{
    private WeaponStateMachine _weaponStateMachine;
    public IdleWeaponState(WeaponStateMachine weaponStateMachine)
    {
        _weaponStateMachine = weaponStateMachine;
    }
    public void Enter()
    {
        _weaponStateMachine.MyAnimator.CrossFade("Idle",0.2f);
    }

    public void Execute()
    {

    }

    public void Exit()
    {

    }
}
