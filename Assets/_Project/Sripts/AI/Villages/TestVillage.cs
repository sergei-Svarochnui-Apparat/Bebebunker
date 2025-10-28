using System.Collections.Generic;
using UnityEngine;
using System.Collections;

using Unity.VisualScripting;
using System.Linq;

public class TestVillage : AbstractVillage
{
    public BarManager barManager;
    
    //public Transform[] DefaultWalkingPoints; //������ Transform �� ���� �������
    public List<Transform> DefaultWalkingPointsList;
    //public Transform[] EatBarPoints;
    [Header("Настройка маршрутов")]
    public Transform[] TargetPath0;
    public Transform[] TargetPath1;
    public Transform[] TargetPath2;
    private List<List<Transform>> StageListTargetPath;
    [Header("Свободные кровати")]
    public List<Transform> listBeds;
    [Header("Занятые кровати")]
    public List<Transform> listBedsBusy;
    // [Header("Свободные места еды")]
    // public List<Transform> listEatPlace;
    // [Header("Занятые места еды")]
    // public List<Transform> listEatPlaceBusy;
    [Header("Свободные места настроении")]
    public List<Transform> listSentiments;
    [Header("Занятые места настроении")]
    public List<Transform> listSentimentsBusy;

    private void Awake()
    {
        StageListTargetPath = new List<List<Transform>>();
        DefaultWalkingPointsList = new List<Transform>();
        StageListTargetPath.Add(new List<Transform>(TargetPath0));
        StageListTargetPath.Add(new List<Transform>(TargetPath1));
        StageListTargetPath.Add(new List<Transform>(TargetPath2));
    }          
    public override Transform[] GetDots()
    {

        int random = Random.Range(0, StageListTargetPath.Count);
        print(StageListTargetPath.Count);
        if (StageListTargetPath.Count != 0)
        {
            DefaultWalkingPointsList = StageListTargetPath[random];

            //StageListTargetPath.RemoveAt(random);
        }
        else print("��� ��������� ���� �� ���������");

        //index %= DefaultWalkingPointsList.Count; 1..2...5.  1 % 5 = 1, 2 % 5 = 2 � �.
        
        return DefaultWalkingPointsList.ToArray();
    }

    public override Transform GetBeds(int indexBed)
    {

        Transform _transformDot = null; 
        if (listBeds.Count != 0)
        {
            _transformDot = listBeds[indexBed];
            listBedsBusy.Add(listBeds[indexBed]);
            listBeds.RemoveAt(indexBed);
        }
        else
        {
            return null;
            //StartCoroutine(WaitBeds());
        }
        return _transformDot;
    }
    public override void ReturnBeds(int a)
    {
        if (listBedsBusy.Count != 0)
        {
            listBeds.Add(listBedsBusy[a]);
            listBedsBusy.Remove(listBedsBusy[a]);
        }
        else
        {
            return;
        }
    }
    public override Transform GetBar(int indexBar)
    {

        // int random = Mathf.Max(0, listEatPlace.Count);
        // Transform _transformBar = null;
        // if (listEatPlace.Count != 0)
        // {
        //     _transformBar = listEatPlace[indexBar];
        //     listEatPlaceBusy.Add(listEatPlace[indexBar]);
        //     listEatPlace.RemoveAt(indexBar);
        // }
        // else
        // {
        //     return null;
        // }
        return barManager.RequestBarDot(indexBar);
    }
    public override void ReturnBar(int indexBar)
    {
        barManager.ReturnBarDot(indexBar);
        // if (listEatPlaceBusy.Count != 0)
        // {
        //     listEatPlace.Add(listEatPlaceBusy[g]);
        //     listEatPlaceBusy.Remove(listEatPlaceBusy[g]);
        // }
        // else 
        // {
        //     Debug.Log("ReturnBar");
        // }
    }
    public override Transform GetSentimentsPoint(int indexSentiment)
    {
        Transform sentimentPoint = null;
        if (listSentiments.Count != 0)
        {
            sentimentPoint = listSentiments[indexSentiment];
            listSentimentsBusy.Add(listSentiments[indexSentiment]);
            listSentiments.RemoveAt(indexSentiment);
        }
        else
        {
            return null;
        }
        return sentimentPoint;
    }
    public override void ReturnSentimentsPoint(int indexSentiment)
    {
        if (listSentimentsBusy.Count != 0)
        {
            listSentiments.Add(listSentimentsBusy[indexSentiment]);
            listSentimentsBusy.Remove(listSentimentsBusy[indexSentiment]);
        }
        else
        {
            Debug.Log("ReturnSentimentsPoint");
        }
    }
    //private IEnumerator WaitBeds()
    //{

    //    return null;
    //}
}
