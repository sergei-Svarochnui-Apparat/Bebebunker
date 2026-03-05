using UnityEngine;

public class BrainCollectVillager : MonoBehaviour
{
    public AIManager _refAIManager { get; private set; }
    private void Awake()
    {
        _refAIManager = GetComponent<AIManager>();
    }
    private void Update()//Переключения состоянии
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) 
        {
            _refAIManager.VisionAttack(); //атака
        }
        if (Input.GetKeyDown(KeyCode.Alpha2)) 
        {
            _refAIManager.DefaultState(); //дефолт-это луттинг 
        }
        if (Input.GetKeyDown(KeyCode.Alpha3)) 
        {
            _refAIManager.EnergyLong(); //Долгий сон
        }
        if (Input.GetKeyDown(KeyCode.Alpha4)) 
        {
            _refAIManager.FoldItem(); //Вернуться на базу и сложить вещи
        }
    }
}
