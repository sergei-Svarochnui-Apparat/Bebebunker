using System;
using UnityEngine;

public abstract class AbstractHintCullingObj : MonoBehaviour
{
    private void Start()
    {
        HintCulling.Instance.Register(gameObject.transform, this);
    }

    public abstract void Interact(CullingGroupEvent e);
}
