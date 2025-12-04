using System;
using UnityEngine;

public class CollectVillagerSpawner : MonoBehaviour
{
    public CollectVillager CollectVillger;
    public Transform Base;
    private void Awake()
    {
        Base = gameObject.transform;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            var kek = Instantiate(CollectVillger, transform.position, Quaternion.identity);
            kek.MyBase = Base;
            print("Нажал пробел");
        }
    }
}
