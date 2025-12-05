using System;
using UnityEngine;

public class CollectVillagerSpawner : MonoBehaviour
{
    public Villager DefVillager;
    public Transform Base;
    public StorageItems strItems;
    public Transform bedDot;
    private void Awake()
    {
        Base = gameObject.transform;
        strItems = gameObject.GetComponent<StorageItems>();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            var villager = Instantiate(DefVillager, transform.position, Quaternion.identity);
            villager.MyBedDot = bedDot;
            if (DefVillager is CollectVillager collectVillager)
            {
                collectVillager.MyBase = Base;
                collectVillager.strItems = strItems;
            }
            print("Нажал пробел");
        }
    }
}
