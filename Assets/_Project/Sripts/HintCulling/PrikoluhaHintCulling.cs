using System;
using UnityEngine;

public class PrikoluhaHintCulling : AbstractHintCullingObj
{
    private Animator _animator;

    private void OnEnable()
    {
        _animator = GetComponent<Animator>();
    }

    bool _visible;
    public override void Interact(CullingGroupEvent e)
    {
        if (e.isVisible && !_visible)
        {
            _animator.CrossFade("idle", 0.05f);
            _visible = true;
        }
        else
        {
            
            _animator.CrossFade("Dance", 0.05f);
            _visible = false;
        }
    }
}
