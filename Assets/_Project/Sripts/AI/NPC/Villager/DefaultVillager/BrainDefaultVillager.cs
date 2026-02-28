using System;
using UnityEngine;

public class BrainDefaultVillager : MonoBehaviour
{
    public AIManager RefAIManager {get; private set; }

    private void Awake()
    {
        RefAIManager = GetComponent<AIManager>();
    }
    private void Update()//Переключения состоянии
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) 
        {
            RefAIManager.Energy();//Сонливость
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            RefAIManager.Eat();//Кушать
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            RefAIManager.Sentiment(); //Настроение
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            RefAIManager.DefaultState(); //Дефолтное состояние
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            RefAIManager.EnergyLong(); //Долгий сон
        }
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            RefAIManager.Visibility(); //Наблюдение
        }
        if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            RefAIManager.Attack(); //Атака
        }
    }
}
