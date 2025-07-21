using UnityEngine;

public class HideWeaponState : IWeaponState
{
    private WeaponStateMachine _weaponStateMachine;
    public HideWeaponState(WeaponStateMachine weaponStateMachine)
    {
        _weaponStateMachine = weaponStateMachine;
    }
    
    public void Enter()
    {
        _weaponStateMachine.MyAnimator.CrossFade("Hide", 0.2f);
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        
    }
}
