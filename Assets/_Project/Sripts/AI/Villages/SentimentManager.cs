using UnityEngine;
using System.Collections.Generic;

public class SentimentManager : MonoBehaviour
{
    [Header("Расположение точек настроения")]
    public Transform[] DotsSentiments;

    public GameObject SentimentPrefab;

    public Transform SpawnSentiment(int numSentiments)
    {
        if (DotsSentiments.Length > numSentiments)
            return Instantiate(SentimentPrefab, DotsSentiments[numSentiments].position, Quaternion.identity).transform;
        return null;
    }
}
