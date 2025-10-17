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
        Transform _transformDot = listBeds[indexBed];
        if (listBeds != null)
        {

            listBedsBusy.Add(listBeds[indexBed]);
            listBeds.RemoveAt(indexBed);
        }
        else
        {
            //StartCoroutine(WaitBeds());
        }
        return _transformDot;
    }
    public override void ReturnBeds(int a)
    {
        listBeds.Add(listBedsBusy[a]);
        listBedsBusy.Remove(listBedsBusy[a]);
    }
    public override Transform GetBar(int indexBar)
    {

        //EatBarPoints
        return null;
    }
    //private IEnumerator WaitBeds()
    //{

    //    return null;
    //}
}
