using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class BarManager : MonoBehaviour
{
    [Header("Расположение точек еды")]
    public Transform[] DotsBars;
    public GameObject BarPrefab;

    public Transform SpawnBars(int numBars)
    {
        if(DotsBars.Length > numBars)
            return Instantiate(BarPrefab, DotsBars[numBars].position, Quaternion.identity).transform;
        return null;
    }
}
