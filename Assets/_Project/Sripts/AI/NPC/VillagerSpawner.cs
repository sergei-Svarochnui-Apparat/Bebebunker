using System;
using UnityEngine;
using UnityEngine.Serialization;
using System.Collections.Generic;
using NUnit.Framework;

public class VillagerSpawner : MonoBehaviour
{
    [Header("Житель-обычный")]
    public Villager DefVillager;
    public int CountVillager;
    [Header("Житель-разведчик")]
    public ScoutVillger ScoutVillger;
    public int CountScoutVillger;
    [Header("Житель-охотник")]
    public HunterVillager HunterVillager;
    public int CountHunterVillager;
    [Header("Житель-разведчик/охотник")] 
    public CollectVillager AbstractVillager;

    [Header("Настройка спавнера")]
    public List<Villager> ListNpc; //Все наши НПС
    
    public List<int> intNpc;
    
    [Header("Маршрут базы")]
    private Transform Base;
    
    [Header("Менеджеры маршрутов")]
    private BarManager barManager;
    private BedManager bedManager;
    private SentimentManager sentimentManager;
    private TargetManager targetManager;
    private ValuablesManager valuablesManager;
    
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
        //print(intNpc[0]);
        print(ListNpc.Count);
        
        for (int i = 0; i < ListNpc.Count; i++)
        {
            for (int j = 0; j < intNpc[i]; j++)
            {
                var villager = Instantiate(ListNpc[i], transform.position, Quaternion.identity);
                
                //villager.Base = Base; //База тоже самое у всех нпс она есть // вот база для обычных жителей под вопросом зачем им база сама по себе если они не будут складывать лут
                villager.BedDot = bedManager.RequestBedDot(0); //у каждого нпс своя кровать
                
                villager.DefDotNpc = targetManager.RequestTargetDots();
                villager.EatDot = barManager.RequestBarDot(0);
                villager.SentimentDot = sentimentManager.RequestSentimentDot(0);
                
                if (ListNpc[i] is CollectVillager collectVillager)
                { 
                    collectVillager.PointsValuablesNpc = valuablesManager.RequestValuables();
                    collectVillager.Base = Base;
                }
                
            }
            print(i);
        }
    }
    

    private void Update()
    {

    }
}
