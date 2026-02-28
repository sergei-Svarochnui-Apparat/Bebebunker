using System;
using UnityEngine;

public class BrainDefaultVillager : MonoBehaviour
{
    public AIManager RefAIManager;
    private void Awake()
    {
        
    }
    private void FixedUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) //Сначала чекаем статы
        {
            RefAIManager.Energy();
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            RefAIManager.Eat();
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            RefAIManager.Sentiment();
        }
    }
}
