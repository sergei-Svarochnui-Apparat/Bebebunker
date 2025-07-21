using System;
using UnityEngine;

public class ObjInHands : MonoBehaviour
{
    public Animator MyAnimator { get; private set; }

    private void Awake()
    {
        if (TryGetComponent(out Animator animator))
        {
            MyAnimator = animator;
        }
    }
    
}
