using UnityEngine;
using UnityEngine.Serialization;

public class VillagerSpawner : MonoBehaviour
{
    
    [Header("Спавн обычных жителей")]
    public Villager DefVillager;    

    [Header("Спавн жителей-разведчиков")]
    public Villager ScoutVillager;
    
    [Header("Спавн жителей-охотников")]
    public Villager HunterVillager;
    
    [Header("Определяемые маршруты")]
    public Transform Base;
    public Transform BedDot;
    
    public int indexRequestBar = 0;
    public int indexRequestSentiment = 0;
    
    public StorageItems strItems;
    
    [Header("Менеджеры маршрутов")]
    [SerializeField] private BarManager barManager;
    [SerializeField] private BedManager bedManager;
    [SerializeField] private SentimentManager sentimentManager;
    [SerializeField] private TargetManager targetManager;
    [SerializeField] private ValuablesManager valuablesManager;
    
    private void Awake()
    {
        Base = gameObject.transform;
        strItems = gameObject.GetComponent<StorageItems>();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            var villager = Instantiate(DefVillager, transform.position, Quaternion.identity);
            
            villager.BedDot = BedDot; //у каждого нпс своя кровать
            
            if (DefVillager is CollectVillager collectVillager)
            {
                collectVillager.MyBase = Base;
                collectVillager.strItems = strItems;
            }

            if (DefVillager is Villager Villager)
            {
                Villager.DefDotNpc = targetManager.RequestTargetDots();
                Villager.EatDot = barManager.RequestBarDot(indexRequestBar);
                Villager.SentimentDot = sentimentManager.RequestSentimentDot(indexRequestSentiment);
            }
            print("Нажал пробел");
        }
    }
}
