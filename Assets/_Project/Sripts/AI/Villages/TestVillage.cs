using System.Collections.Generic;
using UnityEngine;
using System.Collections;

using Unity.VisualScripting;
using System.Linq;

public class TestVillage : AbstractVillage //Только позиициииии
{
    //public Transform[] DefaultWalkingPoints; //Массив Transform то есть позиции
    public List<Transform> DefaultWalkingPointsList;
    //public Transform[] EatBarPoints;
    [Header("Настройка маршрутов")]
    public Transform[] TargetPath0;
    public Transform[] TargetPath1;
    public Transform[] TargetPath2;
    private List<List<Transform>> StageListTargetPath;
    [Header("Настройка кроватей")]
    public List<Transform> listBeds;
    [Header("Кровати которые заняты")]
    public List<Transform> listBedsBusy;
    [Header("Настройка столовки")]
    public List<Transform> listEatPlace;
    [Header("Занятые места в столовке")]
    public List<Transform> listEatPlaceBusy;
    [Header("Настройка настроения")]
    public List<Transform> listSentiments;
    [Header("Занятые места настрояния")]
    public List<Transform> listSentimentsBusy;

    private void Awake() //Пришлось сделать awake т.к если СДЕЛАТЬ СТАРТ. Метод GetDots() вызывается ДО выполнения Start() и get dots скажем так не успевал взять там точки и всё 
    {
        StageListTargetPath = new List<List<Transform>>();
        DefaultWalkingPointsList = new List<Transform>();
        StageListTargetPath.Add(new List<Transform>(TargetPath0));
        StageListTargetPath.Add(new List<Transform>(TargetPath1));
        StageListTargetPath.Add(new List<Transform>(TargetPath2));
    }          
    public override Transform[] GetDots() //Делаем перегрузку метода.Получаем номер точки
    {

        int random = Random.Range(0, StageListTargetPath.Count);
        print(StageListTargetPath.Count);
        if (StageListTargetPath.Count != 0)
        {
            DefaultWalkingPointsList = StageListTargetPath[random];

            //StageListTargetPath.RemoveAt(random); //Незнаю нужно ли убирать маршрут
        }
        else print("Нет маршрутов надо бы поставить");

        //index %= DefaultWalkingPointsList.Count; //Начинаем с нулевой точки потом возращаем 1..2...5.  1 % 5 = 1, 2 % 5 = 2 и т.
        //Делается это для того чтобы нельзя было заити за границу списка или массива
        return DefaultWalkingPointsList.ToArray(); // обязательно инкремент после возращения точки, а то к нулевой никогда не придём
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
        int random = Mathf.Max(0, listEatPlace.Count);
        Transform _transformBar = null;
        if (listEatPlace.Count != 0)
        {
            _transformBar = listEatPlace[indexBar];
            listEatPlaceBusy.Add(listEatPlace[indexBar]);
            listEatPlace.RemoveAt(indexBar);
        }
        else
        {
            return null;
        }
        return _transformBar;
    }
    public override void ReturnBar(int g)
    {
        if (listEatPlaceBusy.Count != 0)
        {
            listEatPlace.Add(listEatPlaceBusy[g]);
            listEatPlaceBusy.Remove(listEatPlaceBusy[g]);
        }
        else 
        {
            Debug.Log("ReturnBar");
        }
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
