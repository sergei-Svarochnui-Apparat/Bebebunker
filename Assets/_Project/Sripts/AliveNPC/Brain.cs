using System;
using UnityEngine;

[RequireComponent(typeof(AIManager), typeof(AISensor))]
public abstract class Brain : MonoBehaviour
{
    public AIManager aiManager { get; private set; }
    public float Fear { get; set; }
    public float Aggression { get; set; }
    public float Interest { get; set; }
    public float Hunger { get; set; }

    public int MaxValue;
    public int AggressionThreshold;

    public virtual void Awake()
    {
        aiManager = GetComponent<AIManager>();
    }

    public abstract void Decay();

}
