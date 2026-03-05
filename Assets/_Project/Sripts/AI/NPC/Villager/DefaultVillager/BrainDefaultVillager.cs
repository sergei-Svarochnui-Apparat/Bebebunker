using System;
using UnityEngine;

public class BrainDefaultVillager : MonoBehaviour
{
    public AIManager _refAIManager {get; private set; }

    private void Awake()
    {
        _refAIManager = GetComponent<AIManager>();
    }
    private void Update()//Переключения состоянии
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) 
        {
            _refAIManager.Energy();//Сонливость
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            _refAIManager.Eat();//Кушать
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            _refAIManager.Sentiment(); //Настроение
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            _refAIManager.DefaultState(); //Дефолтное состояние
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            _refAIManager.EnergyLong(); //Долгий сон
        }
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            _refAIManager.Visibility(); //Наблюдение
        }
        if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            _refAIManager.Attack(); //Атака
        }
    }
}
