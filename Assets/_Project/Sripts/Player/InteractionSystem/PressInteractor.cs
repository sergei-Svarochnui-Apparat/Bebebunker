using System;
using UnityEngine;

public class PressInteractor : AbstractInteractor
{
    private Billboard _billboard;
    private Transform _anchor;
    public GameObject hintRoot;

    private void Awake()
    {
        _billboard = gameObject.GetComponent<Billboard>();
    }

    private void Start()
    {
        _anchor = gameObject.transform;
        
        hintRoot.SetActive(false);
        HintCulling.Instance.Register(_anchor, hintRoot);
    }

    public override void Select()
    {
        print("Press Interactor");
    }

    public override void Deselect()
    {
        print("Deselect Interactor");
    }

    public override void Interact()
    {
        Debug.Log("<color=green>Взял Предмет</color>");
    }
}
