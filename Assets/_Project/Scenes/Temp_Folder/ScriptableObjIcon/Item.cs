using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "ScriptableObj" )]
public class Item : ScriptableObject
{
    public Sprite IconWeap;

    public string NameWeapon;
    public int AmmoForShoot;
    public int AmmoForQuantity;
    public int DamageGun;
    public int CurrentIco;
    public UnityEngine.GameObject gameObjectP;
}
