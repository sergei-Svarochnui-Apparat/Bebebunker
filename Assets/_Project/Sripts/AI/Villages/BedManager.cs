using System;
using UnityEngine;
using System.Collections.Generic;


public class BedManager : MonoBehaviour
{
    [Header("Свободные кровати")]
    public List<Transform> listBeds;
    [Header("Занятые кровати")]
    public List<Transform> listBedsBusy;
    [Header("Расположение кроватей")]
    public Transform[] listBedsDots;

    public GameObject Bed;

    
    
    void Awake()
    {
        
    }
    
    public Transform TestSpawn(int num)
    {
        // print(listBedsDots.Length);
        // print(num);
        if (listBedsDots.Length > num)
            return Instantiate(Bed, listBedsDots[num].position, Quaternion.Euler(-90,0,0)).transform; 
        
        return null;
    }
    
    public Transform RequestBedDot(int indexBed)
    {
        if (listBeds.Count == 0) return null;
        Transform bedDot = listBeds[indexBed];
        listBedsBusy.Add(listBeds[indexBed]);
        listBeds.RemoveAt(indexBed);
        
        return bedDot;
    }

    public void ReturnBedDot(int indexBed)
    {
        if (listBedsBusy.Count == 0) return;
        listBeds.Add(listBedsBusy[indexBed]);
        listBedsBusy.Remove(listBedsBusy[indexBed]);
    }
}
