using UnityEngine;

public class ReloadWeaponState : IWeaponState
{
    private WeaponStateMachine _weaponStateMachine;
    private float _Time;
    public ReloadWeaponState(WeaponStateMachine weaponStateMachine)
    {
        _weaponStateMachine = weaponStateMachine;
    }
    public void Enter()
    {
        _Time = 0;
        _weaponStateMachine.MyAnimator.Play("Reload");
    }

    public void Execute()
    {
        _Time += Time.deltaTime;
        if (_Time > 1.45f)
        {
            _weaponStateMachine.TransitionTo(_weaponStateMachine.Idle);
        }
    }

    public void Exit()
    {

    }
}
