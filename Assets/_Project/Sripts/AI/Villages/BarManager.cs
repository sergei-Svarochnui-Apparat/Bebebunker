using System.Collections.Generic;
using UnityEngine;

public class BarManager : MonoBehaviour
{
    [Header("Свободные места еды")]
    public List<Transform> listEatPlace;
    [Header("Занятые места еды")]
    public List<Transform> listEatPlaceBusy;
    
    

    public Transform RequestBarDot(int indexDot)
    {
        if (listEatPlace.Count == 0) return null;
        //int random = Mathf.Max(0, listEatPlace.Count);
        Transform barDot = listEatPlace[indexDot];
        listEatPlaceBusy.Add(listEatPlace[indexDot]);
        listEatPlace.RemoveAt(indexDot);
        
        return barDot;
    }

    public void ReturnBarDot(int indexDot)
    {
        if (listEatPlaceBusy.Count == 0) return;
        listEatPlace.Add(listEatPlaceBusy[indexDot]);
        listEatPlaceBusy.Remove(listEatPlaceBusy[indexDot]);
    }
}
