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
    void Awake()
    {
        //for (int i = 0; )
        //var 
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
