using UnityEngine;

public class ShowWeaponState : IWeaponState
{
    private WeaponStateMachine _weaponStateMachine;
    public ShowWeaponState(WeaponStateMachine weaponStateMachine)
    {
        _weaponStateMachine = weaponStateMachine;
    }
    
    public void Enter()
    {
        _weaponStateMachine.MyAnimator.CrossFade("Show", 0.2f);
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        
    }
}
