using System;
using UnityEngine;

public class InChestProp : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;

    public void CallInstantiate(GameObject obj)
    {
        Instantiate(obj, spawnPoint);
    }
    
}
