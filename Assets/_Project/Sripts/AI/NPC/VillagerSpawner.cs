using System;
using UnityEngine;
using UnityEngine.Serialization;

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
        for (int j = 0; j < CountVillager; j++)
        {
            var villager = Instantiate(DefVillager, transform.position, Quaternion.identity);
            
            villager.BedDot = bedManager.RequestBedDot(0); //у каждого нпс своя кровать 
            villager.Base = Base; //База тоже самое у всех нпс она есть // вот база для обычных жителей подж вопросом нахера им база сама по себе если они не будут складывать лут
            villager.DefDotNpc = targetManager.RequestTargetDots();
            villager.EatDot = barManager.RequestBarDot(0);
            villager.SentimentDot = sentimentManager.RequestSentimentDot(0);
        }
        for (int i = 0; i < CountScoutVillger; i++)
        {
            var scoutVillager = Instantiate(ScoutVillger, transform.position, Quaternion.identity);
            
        }
        for (int c = 0; c < CountHunterVillager; c++)
        {
            var  hunterVillager = Instantiate(HunterVillager, transform.position, Quaternion.identity);
            
        }
    }
    

    private void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            var villager = Instantiate(DefVillager, transform.position, Quaternion.identity);
            
            villager.BedDot = bedManager.RequestBedDot(0); //у каждого нпс своя кровать 
            villager.Base = Base; //База тоже самое у всех нпс она есть 
            if (DefVillager is CollectVillager collectVillager)
            {
                collectVillager.StrItems = strItems;
                collectVillager.PointsValuablesNpc = valuablesManager.RequestValuables();
            }

            if (DefVillager is Villager Villager)
            {
                
                Villager.DefDotNpc = targetManager.RequestTargetDots();
                Villager.EatDot = barManager.RequestBarDot(0);
                Villager.SentimentDot = sentimentManager.RequestSentimentDot(0);
            }
            print("Нажал пробел");
        }
    }
}
