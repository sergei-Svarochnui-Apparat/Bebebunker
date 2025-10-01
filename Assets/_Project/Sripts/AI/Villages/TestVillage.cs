using UnityEngine;

public class TestVillage : AbstractVillage
{
    public Transform[] DefaultWalkingPoints;
    private int index = 0;
    
    public override Transform GetDots()
    {
        index %= DefaultWalkingPoints.Length;
        
        return DefaultWalkingPoints[index++];
    }
}
