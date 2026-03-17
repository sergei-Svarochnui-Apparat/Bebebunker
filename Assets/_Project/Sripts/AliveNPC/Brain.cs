using System;
using UnityEngine;

[RequireComponent(typeof(AIManager), typeof(NewAiSensor))]
public abstract class Brain : MonoBehaviour
{
    [SerializeField] private int aggressionThreshold ;
    [SerializeField] private int fearThreshold;
    [SerializeField] private int interestThreshold;

    public int AggressionThreshold => aggressionThreshold;
    public int FearThreshold => fearThreshold;
    public int InterestThreshold => interestThreshold;
    
    public AIManager aiManager { get; private set; }
    public float Fear { get; set; }
    public float Aggression { get; set; }
    public float Interest { get; set; }
    public float Hunger { get; set; }

    public int MaxValue;

    public virtual void Awake()
    {
        aiManager = GetComponent<AIManager>();
    }

    public abstract void Decay();

}
