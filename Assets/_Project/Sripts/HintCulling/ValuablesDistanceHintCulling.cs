using System;
using UnityEngine;

public class ValuablesDistanceHintCulling : AbstractHintCullingObj
{
    private Renderer _renderer;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
    }


    public override void Interact(CullingGroupEvent e)
    {
        _renderer.enabled = e.currentDistance == 0;
    }
}

