using UnityEngine;
using System;
using Random = UnityEngine.Random;

public class NPC_Stats : MonoBehaviour
{
    public event Action OnHpChanged;
    public event Action OnInvValueChanged;
    public float MaxHp = 100f;
    public float currentHp = 0;
    public float CurrentHp {get; private set;}
    public float CurrentInventoryValue {get; private set;}

    public void SetHp(float value)
    {
        float newHp = Mathf.Clamp(value, 0f, MaxHp);
        
        if (Mathf.Approximately(newHp, CurrentHp)) 
            return;
        
        CurrentHp = newHp;
        OnHpChanged?.Invoke();
        
        currentHp = CurrentHp;  
    }
    
    public void SetInventoryValue(float value)
    {
        float newValue = Mathf.Max(0f, value);

        if (Mathf.Approximately(newValue, CurrentInventoryValue))
            return;

        CurrentInventoryValue = newValue;
        OnInvValueChanged?.Invoke();
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SetHp(Random.Range(0f, MaxHp));
        }
    }
    
}
