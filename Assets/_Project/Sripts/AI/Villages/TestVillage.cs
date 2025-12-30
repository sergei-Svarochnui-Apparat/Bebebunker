using UnityEngine;

public class TestVillage : AbstractVillage
{
    public BarManager barManager;
    public SentimentManager sentimentManager;
    public BedManager bedManager;
    public TargetManager targetManager;
    public ValuablesManager valuablesManager;
    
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
        bedManager.ReturnBedDot(indexBed);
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
        sentimentManager.ReturnSentimentDot(indexSentiment);
    }
    public override Transform[] GetValueblesDots()
    {
        return valuablesManager.RequestValuables();
    }
    public override void ReturnValueblesDots(int indexDot)
    {
        //valuablesManager.ReturnValuables(indexDot);
    }

    public override void TransferItems()
    {
        
    }
}
