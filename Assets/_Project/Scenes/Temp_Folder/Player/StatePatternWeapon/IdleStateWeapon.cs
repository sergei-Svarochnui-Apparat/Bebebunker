using UnityEngine;

public class IdleStateWeapon : IStateWeapon
{
    private readonly AllWeapon Weapon;

    public IdleStateWeapon(AllWeapon weapon)
    {
        Weapon = weapon;
    }

    public void Enter()
    {
        Weapon._Animator.CrossFade("HumanArmature|Idle", 0.2f);
    }

    public void UpdateState()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            Weapon.Shoot();
        }
        else if (Input.GetKeyDown(KeyCode.R))
        {
            Weapon.Reload();
        }
    }

    public void Exit() { }
}
