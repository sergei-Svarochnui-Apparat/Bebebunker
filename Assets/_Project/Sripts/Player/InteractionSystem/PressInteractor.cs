using System;
using UnityEngine;

public class PressInteractor : AbstractInteractor
{
    [SerializeField] private Billboard _billboard;
    

    private void Start()
    {
        Deselect();
    }

    public override void Select()
    {
        _billboard.Visible();
        _billboard.enabled = true;
    }

    public override void Deselect()
    {
        _billboard.Invisible();
        _billboard.enabled = false;
    }

    public override void Interact()
    {
        Debug.Log("<color=green>Взял Предмет</color>");
    }
}
