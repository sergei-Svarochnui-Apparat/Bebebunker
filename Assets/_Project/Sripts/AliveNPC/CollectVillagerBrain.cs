using System;
using EditorAttributes;
using Unity.VisualScripting;
using UnityEngine;

public class CollectVillagerBrain : Brain
{
    protected NpcCollectBrainStateMachine stateMachine;

    // multiples
    [Range(1, 2)] public int fearMultiple = 1;
    [Range(1, 2)] public int aggressiveMultiple = 1;
    [Range(1, 2)] public int interestMultiple = 1;

    private float timer;
    

     public override void Awake()
    {
        base.Awake();
        stateMachine = new NpcCollectBrainStateMachine(this);
        AddParameters(10, 11, 10);
    }

    private void Start()
    {
        stateMachine.Initialize(stateMachine.DefaultState);
    }

    public void AddParameters(float addFear, float addAggression, float addInterest)
    {
        Fear = Mathf.Clamp(Fear + addFear * fearMultiple, 0, MaxValue);
        Aggression = Mathf.Clamp(Aggression + addAggression * aggressiveMultiple, 0, MaxValue);
        Interest = Mathf.Clamp(Interest + addInterest * interestMultiple, 0, MaxValue);
        
    }
    

    private void FixedUpdate()
    {
        stateMachine.Execute(); 
        print(Aggression);
        
        if (aiManager.Sensor.IsVisionObj && Time.time >= timer && Aggression <= AggressionThreshold + 5)
        {
            AddParameters(0, 1, 0);
            timer = Time.time + 1;
        }
    }

    public override void Decay()
    {
        Fear = Mathf.Clamp(Fear - Time.fixedDeltaTime, 0f, MaxValue);
        Aggression = Mathf.Clamp(Aggression - Time.fixedDeltaTime, 0f, MaxValue);
        Interest = Mathf.Clamp(Interest - Time.fixedDeltaTime, 0f, MaxValue);
        
    }


}
