using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class TestVillage : AbstractVillage
{
    public BarManager barManager;
    public SentimentManager sentimentManager;
    public BedManager bedManager;
    public TargetManager targetManager;
    public override Transform[] GetDots()
    {
        return targetManager.RequestTargetDots();
    }

    public override Transform GetBeds(int indexBed)
    {
        return bedManager.RequestBedDot(indexBed);
    }
    public override void ReturnBeds(int indexBed)
    {
        bedManager.RequestBedDot(indexBed);
    }
    public override Transform GetBar(int indexBar)
    {
        return barManager.RequestBarDot(indexBar);
    }
    public override void ReturnBar(int indexBar)
    {
        barManager.ReturnBarDot(indexBar);
    }
    public override Transform GetSentimentsPoint(int indexSentiment)
    {
        return sentimentManager.RequestSentimentDot(indexSentiment);
    }
    public override void ReturnSentimentsPoint(int indexSentiment)
    {
        sentimentManager.RequestSentimentDot(indexSentiment);
    }
    //private IEnumerator WaitBeds()
    //{

    //    return null;
    //}
}
