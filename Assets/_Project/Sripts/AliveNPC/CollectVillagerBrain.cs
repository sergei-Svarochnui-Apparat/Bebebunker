using System;
using EditorAttributes;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class CollectVillagerBrain : Brain
{
    protected NpcCollectBrainStateMachine stateMachine;

    // multiples
    [ReadOnly]
    [SerializeField] private float[] multiples = new float[3] { 1f, 1f, 1f };
    private float timer;
    
    private const int FEAR = 0;
    private const int AGGRO = 1;
    private const int INTEREST = 2;

    private int dominantIndex;
    
    

     public override void Awake()
    {
        base.Awake();
        stateMachine = new NpcCollectBrainStateMachine(this);
        
        multiples[0] = Random.Range(0.1f, 2f); // Страх
        multiples[1] = Random.Range(0.1f, 2f); // Агрессия
        multiples[2] = Random.Range(0.1f, 2f); // Интерес
        
        dominantIndex = FEAR;
        
        if (multiples[AGGRO] > multiples[dominantIndex])
            dominantIndex = AGGRO;
        
        if (multiples[INTEREST] > multiples[dominantIndex])
            dominantIndex = INTEREST;
        
    }

    private void Start()
    {
        stateMachine.Initialize(stateMachine.DefaultState);
        
        //AddParameters(10, 11, 10);

    }

    public void AddParameters(float addFear, float addAggression, float addInterest)
    {
        Fear = Mathf.Clamp(Fear + addFear * multiples[0], 0, MaxValue);
        Aggression = Mathf.Clamp(Aggression + addAggression * multiples[1], 0, MaxValue);
        Interest = Mathf.Clamp(Interest + addInterest * multiples[2], 0, MaxValue);
    }

    public void AddDominant(float value)
    {
        multiples[dominantIndex] += value;
    }
    public void MinusDominant(float value)
    {
        multiples[dominantIndex] -= value;
    }
    

    private void FixedUpdate()
    {
        stateMachine.Execute(); 
        
        if (aiManager.Sensor.IsVisionObj && Time.time >= timer && Aggression <= AggressionThreshold + 5)
        {
            AddParameters(1, 1, 0);
            timer = Time.time + 1;
        }
//        print(Fear + " " + Aggression + ", " + Interest);
    }

    public override void Decay()
    {
        Fear = Mathf.Clamp(Fear - Time.fixedDeltaTime, 0f, MaxValue);
        Aggression = Mathf.Clamp(Aggression - Time.fixedDeltaTime, 0f, MaxValue);
        Interest = Mathf.Clamp(Interest - Time.fixedDeltaTime, 0f, MaxValue);
        
    }


}
