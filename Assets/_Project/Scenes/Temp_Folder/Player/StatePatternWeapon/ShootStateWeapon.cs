using Unity.VisualScripting;
using UnityEngine;

public class ShootStateWeapon : IStateWeapon
{
    private readonly AllWeapon Weapon;
    private float Timer;

    public ShootStateWeapon(AllWeapon weapon)
    {
        Weapon = weapon;
    }

    public void Enter()
    {
        Timer = 0f;
        Weapon._Animator.Play("HumanArmature|Shoot");
    }

    public void UpdateState()
    {
        Timer += Time.deltaTime;

        if (Timer >= 0.3f)
        {
            Weapon.ChangeState(new IdleStateWeapon(Weapon));
        }
    }

    public void Exit() { }
}
