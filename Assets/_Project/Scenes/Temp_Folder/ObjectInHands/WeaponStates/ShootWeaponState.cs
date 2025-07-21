using UnityEngine;

public class ShootWeaponState : IWeaponState
{
    private WeaponStateMachine _weaponStateMachine;
    private float _Time;
    public ShootWeaponState(WeaponStateMachine weaponStateMachine)
    {
        _weaponStateMachine = weaponStateMachine;
    }
    public void Enter()
    {
        _Time = 0;
        _weaponStateMachine.MyAnimator.Play("Shoot");
    }

    public void Execute()
    {
        _Time += Time.deltaTime;
        if (_Time > 1f)
        {
            _weaponStateMachine.TransitionTo(_weaponStateMachine.Idle);
        }
    }

    public void Exit()
    {

    }
}
