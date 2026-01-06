using System;
using UnityEngine;
using UnityEngine.Serialization;
using System.Collections.Generic;
using NUnit.Framework;
using Unity.VisualScripting;

public class VillagerSpawner : MonoBehaviour
{
    
    [Header("Настройка спавнера")]
    public List<Villager> ListNpc; //Все наши НПС
    [Header("Количество НПС на каждый экземпляр")]
    public List<int> intNpc;
    
    [Header("Менеджеры маршрутов")]
    private BarManager barManager;
    private BedManager bedManager;
    private SentimentManager sentimentManager;
    private TargetManager targetManager;
    private ValuablesManager valuablesManager;
    
    [Header("Маршрут базы")]
    private Transform Base;
    
    [Header("Предметы базы")]
    private StorageItems strItems;
    
    private void Awake()
    {
        Base = gameObject.transform;
        strItems = gameObject.GetComponent<StorageItems>();
        barManager = gameObject.GetComponent<BarManager>();
        bedManager = gameObject.GetComponent<BedManager>();
        sentimentManager = gameObject.GetComponent<SentimentManager>();
        targetManager = gameObject.GetComponent<TargetManager>();
        valuablesManager = gameObject.GetComponent<ValuablesManager>();
        
    }
    private void Start()
    {
        for (int i = 0; i < ListNpc.Count; i++)
        {
            for (int j = 0; j < intNpc[i]; j++)
            {
                
                var villager = Instantiate(ListNpc[i], transform.position, Quaternion.identity);
                //villager.Base = Base; //База тоже самое у всех нпс она есть
                villager.BedDot = bedManager.RequestBedDot(0); //у каждого нпс своя кровать
                villager.DefDotNpc = targetManager.RequestTargetDots();
                villager.EatDot = barManager.RequestBarDot(0);
                villager.SentimentDot = sentimentManager.RequestSentimentDot(0);
                if (villager is CollectVillager collectVillager)//помучать макса вопросом про ListNpc[i] почему не стоит префаб из списка проверять а созданный объект!!!
                { 
                    collectVillager.PointsValuablesNpc = valuablesManager.RequestValuables();
                    collectVillager.Base = Base;
                    collectVillager.StrItems = strItems;
                }
            }
        }    
    }
    

    private void Update()
    {

    }
}
