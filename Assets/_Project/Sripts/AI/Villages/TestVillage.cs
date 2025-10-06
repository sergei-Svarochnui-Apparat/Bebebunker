using System.Collections.Generic;
using UnityEngine;


public class TestVillage : AbstractVillage
{
    public Transform[] DefaultWalkingPoints; //ћассив Transform то есть позиции
    public Transform[] EatBarPoints;
    //public Transform[,] EatBarPoints2;
    public List<Transform> listBeds;
    public List<Transform> listBedsBusy;

    //private int index = 0; 

    public override Transform GetDots(int index) //ƒелаем перегрузку метода.ѕолучаем номер точки
    {
        //EatBarPoints2[0][0].transform;
        print(index);
        index %= DefaultWalkingPoints.Length; //Ќачинаем с нулевой точки потом возращаем 1..2...5.  1 % 5 = 1 и т.д
        
        return DefaultWalkingPoints[index]; // об€зательно инкремент после возращени€ точки, а то к нулевой никогда не придЄм
    }
    public override Transform GetBeds(int indexBed)
    {

        Transform _transformDot = listBeds[indexBed];

        listBedsBusy.Add(listBeds[indexBed]);
        listBeds.RemoveAt(indexBed);

        //listBeds[index].add;

        return _transformDot;

    }
    public override Transform GetBar(int indexBar)
    {

        //EatBarPoints
        return null;
    }
}
