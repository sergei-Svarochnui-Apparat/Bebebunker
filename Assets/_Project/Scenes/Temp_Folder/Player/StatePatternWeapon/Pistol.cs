using _Project.Scripts.Player.StatePattern;
using System.Collections;
using UnityEditor;
using UnityEngine;
using static UnityEngine.InputSystem.LowLevel.InputStateHistory;

public class Pistol : AllWeapon
{
    public override void Shoot()
    {
        if (Ammo <= 0)
            return;

        Ammo--;

        ChangeState(new ShootStateWeapon(this));

        RaycastHit hit;
        if (Physics.Raycast(_Camera.transform.position, _Camera.transform.forward, out hit, 100f))
        {
            var target = hit.collider.GetComponent<Target>();
            target?.TakeDamage(Damage);
        }
    }

    public override void Reload()
    {
        ChangeState(new ReloadStateWeapon(this));
    }
}
