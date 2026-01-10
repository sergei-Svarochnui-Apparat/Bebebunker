using System;
using UnityEngine;
using System.Collections.Generic;


public class BedManager : MonoBehaviour
{
    [Header("Расположение кроватей")]
    public Transform[] listBedsDots;
    public GameObject Bed;
    
    public Transform SpawnBeds(int num)
    {
        // print(listBedsDots.Length);
        // print(num);
        if (listBedsDots.Length > num)
            return Instantiate(Bed, listBedsDots[num].position, Quaternion.Euler(-90,0,0)).transform; 
        return null;
    }
}
