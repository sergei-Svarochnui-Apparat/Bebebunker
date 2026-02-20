using System;
using UnityEngine;

public class Brain : MonoBehaviour
{
    private NpcBrainStateMachine _stateMachine;

    public float Fear {get; set;}
    public float Aggression {get; set;}
    public float Interest {get; set;}
    
    public int maxValue = 100;

    private void Awake()
    {
        _stateMachine = new NpcBrainStateMachine(this);
    }

    private void Start()
    {
        _stateMachine.Initialize(_stateMachine.DefaultState);
    }

    public void GetSound(CastSound obj, float addFear, float addAggression, float addInterest)
    {
        Fear = Mathf.Clamp(Fear + addFear, 0, maxValue);
        Aggression = Mathf.Clamp(Aggression + addAggression, 0, maxValue);
        Interest = Mathf.Clamp(Interest + addInterest, 0, maxValue);
        
    }

    private void FixedUpdate()
    {
        _stateMachine.Execute();
    }
}
