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
            _refAIManager.();
        }
        if (Input.GetKeyDown(KeyCode.Alpha2)) 
        {
            _refAIManager.();
        }
        if (Input.GetKeyDown(KeyCode.Alpha3)) 
        {
            _refAIManager.();
        }
        if (Input.GetKeyDown(KeyCode.Alpha4)) 
        {
            _refAIManager.();
        }
        if (Input.GetKeyDown(KeyCode.Alpha5)) 
        {
            _refAIManager.FoldItem(); //Вернуться на базу и сложить вещи
        }
    }
}
