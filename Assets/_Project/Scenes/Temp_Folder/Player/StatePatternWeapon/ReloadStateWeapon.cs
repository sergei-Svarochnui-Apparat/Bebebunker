using UnityEditor;
using UnityEngine;

public class ReloadStateWeapon : IStateWeapon
{
    private readonly AllWeapon Weapon;
    private float Timer;

    public ReloadStateWeapon(AllWeapon weapon)
    {
        Weapon = weapon;
    }

    public void Enter()
    {
        Timer = 0f;
        Weapon._Animator.Play("HumanArmature|Reload");
    }

    public void UpdateState()
    {
        Timer += Time.deltaTime;

        if (Timer >= 1.5f) 
        {
            Weapon.Ammo = Weapon.MaxAmmo;
            Weapon.ChangeState(new IdleStateWeapon(Weapon));
        }
    }

    public void Exit() { }
}
