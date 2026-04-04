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
    [SerializeField] private float startLootFearPivot = 2000f;
    [SerializeField] private float addParamInterval = 0.2f;
    
    private float timer;
    
    private const int FEAR = 0;
    private const int AGGRO = 1;
    private const int INTEREST = 2;

    private NPC_Stats npc_stats;
    private int dominantIndex;
    private float lastHpFearModifier;
    private float lastInventoryFearModifier;
    private float lastInventoryAggroModifier;
    private float lootFearPivot;
    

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
        
        lootFearPivot = Random.Range(startLootFearPivot, startLootFearPivot + 1500);
    }

    private void Start()
    {
        stateMachine.Initialize(stateMachine.DefaultState);
        npc_stats = GetComponent<NPC_Stats>();
        
        npc_stats.OnHpChanged += HpChanged;
        npc_stats.OnInvValueChanged += InvValueChanged;
        aiManager.OnCompleteLooting += CompleteLooting;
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
        
        if (Time.time < timer)
            return;

        timer = Time.time + addParamInterval;
        
        if (aiManager.BestEnemy != null && Aggression <= AggressionThreshold + 5 && Fear <= FearThreshold + 5)
        {
            AddParameters(1f, 1f, 0f);
        }

        if (aiManager.BestValuable != null)
        {
            AddParameters(0f, 0f, 1f);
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
    }
    
    private void InvValueChanged()
    { 
        float value = Mathf.Max(0f, npc_stats.CurrentInventoryValue);
        float loot01 = Mathf.Clamp01(value / lootFearPivot);
        
        float newAggroModifier = 0f;
        float newFearModifier = 0f;
        
        if (loot01 < 0.7f)
        {
            newAggroModifier = loot01 * 0.8f;
        }
        else
        {
            float t = (loot01 - 0.7f) / 0.3f; 
            newFearModifier = t * 1.5f;
        }
        
        float aggroDelta = newAggroModifier - lastInventoryAggroModifier;
        float fearDelta = newFearModifier - lastInventoryFearModifier;
        
        multiples[AGGRO] += aggroDelta;
        multiples[FEAR] += fearDelta;
        
        lastInventoryAggroModifier = newAggroModifier;
        lastInventoryFearModifier = newFearModifier;
        
    }

    private void CompleteLooting()
    {
        Interest = 0;
        
        stateMachine.TransitionTo(stateMachine.RunState);
    }

    private void Update()
    {
    }

    private void OnDestroy()
    {
        npc_stats.OnHpChanged -= HpChanged;
        npc_stats.OnInvValueChanged -= InvValueChanged;
        aiManager.OnCompleteLooting -= CompleteLooting;
    }
}
