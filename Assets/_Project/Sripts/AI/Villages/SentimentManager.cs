using UnityEngine;
using System.Collections.Generic;

public class SentimentManager : MonoBehaviour
{
    [Header("Свободные места настроении")]
    public List<Transform> listSentiments;
    [Header("Занятые места настроении")]
    public List<Transform> listSentimentsBusy;

    public Transform RequestSentimentDot(int indexSent)
    {
        if (listSentiments.Count == 0) return null;
        Transform sentimentDot = listSentiments[indexSent];
        sentimentDot = listSentiments[indexSent];
        listSentimentsBusy.Add(listSentiments[indexSent]);
        listSentiments.RemoveAt(indexSent);
        
        return sentimentDot;
    }

    public void ReturnSentimentDot(int indexSent)
    {
        if(listSentimentsBusy.Count == 0) return;
        listSentiments.Add(listSentimentsBusy[indexSent]);
        listSentimentsBusy.Remove(listSentimentsBusy[indexSent]);
    }
}
