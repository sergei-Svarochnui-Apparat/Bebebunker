using System;
using UnityEngine;
using UnityEngine.AI;

public class tESTpOS : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform pos;
    public void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        agent.SetDestination(pos.position);
    }
}
