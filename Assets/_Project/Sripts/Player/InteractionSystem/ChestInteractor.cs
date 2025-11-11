using UnityEngine;

public class ChestInteractor : PressInteractor
{
    [SerializeField] private InChestProp[] propsToSpawn;
    [SerializeField] private GameObject[] valuables;
    public override void InteractTap()
    {
        InChestProp prop = Instantiate(propsToSpawn[Random.Range(0, propsToSpawn.Length)], transform.position, Quaternion.LookRotation(transform.forward));
        prop.CallInstantiate(valuables[Random.Range(0, valuables.Length)]);
    }
}
