using System;
using UnityEngine;

public class Zone : MonoBehaviour
{
    [SerializeField] private float addValue;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("NPC") && other.TryGetComponent(out CollectVillagerBrain brain) )
        {
            brain.AddDominant(addValue);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("NPC") && other.TryGetComponent(out CollectVillagerBrain brain) )
        {
            brain.MinusDominant(addValue);
        }
    }
}
