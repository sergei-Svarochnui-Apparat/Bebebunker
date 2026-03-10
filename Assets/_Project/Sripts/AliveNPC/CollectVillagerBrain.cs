using System;
using EditorAttributes;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(NPC_Stats))]
public class CollectVillagerBrain : Brain
{
    protected NpcCollectBrainStateMachine stateMachine;

    // multiples
    [ReadOnly]
    [SerializeField] private float[] multiples = new float[3] { 1f, 1f, 1f };
    [SerializeField] private float hpFearStrength = 1.5f;
    [SerializeField] private float inventoryFearStrength = 1.2f;
    [SerializeField] private float inventoryValueScale = 100f;
    [SerializeField] private float lootFearPivot = 2000f;
    [SerializeField] private float lootFearExponent = 0.5f;
    
    private float timer;
    
    private const int FEAR = 0;
    private const int AGGRO = 1;
    private const int INTEREST = 2;

    private NPC_Stats npc_stats;
    private int dominantIndex;
    private float lastHpFearModifier;
    private float lastInventoryFearModifier;


    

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
        npc_stats = GetComponent<NPC_Stats>();
        npc_stats.OnHpChanged += HpChanged;
        npc_stats.OnInvValueChanged += InvValueChanged;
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
        //print(Fear + " " + Aggression + ", " + Interest);
        
    }

    public override void Decay()
    {
        Fear = Mathf.Clamp(Fear - Time.fixedDeltaTime, 0f, MaxValue);
        Aggression = Mathf.Clamp(Aggression - Time.fixedDeltaTime, 0f, MaxValue);
        Interest = Mathf.Clamp(Interest - Time.fixedDeltaTime, 0f, MaxValue);
        
    }

    private void HpChanged()
    {
        float hp01 = Mathf.Clamp01(npc_stats.CurrentHp / npc_stats.MaxHp);
        float lowHp01 = 1f - hp01;


        float newHpFearModifier = Mathf.Pow(lowHp01, 2f) * hpFearStrength;

        float delta = newHpFearModifier - lastHpFearModifier;

        multiples[FEAR] += delta;
        lastHpFearModifier = newHpFearModifier;
        print("work");
    }
    
    private void InvValueChanged()
    {
        float value = Mathf.Max(0f, npc_stats.CurrentInventoryValue);

        float normalizedLoot = value / lootFearPivot;
        float newInventoryFearModifier = inventoryFearStrength * Mathf.Pow(normalizedLoot, lootFearExponent);

        float delta = newInventoryFearModifier - lastInventoryFearModifier;

        multiples[FEAR] += delta;
        lastInventoryFearModifier = newInventoryFearModifier;
    }

    private void OnDestroy()
    {
        npc_stats.OnHpChanged -= HpChanged;
        npc_stats.OnInvValueChanged -= InvValueChanged;
    }
}
