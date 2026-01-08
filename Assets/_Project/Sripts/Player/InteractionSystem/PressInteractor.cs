using UnityEngine;

public class PressInteractor : AbstractInteractor
{
    [Header("UI Prompt")]
    [SerializeField] private Billboard _billboard;
    [SerializeField] private Valuables item;

    private void Awake() => Deselect();

    public override void Select()
    {
        if (_billboard)
        {
            _billboard.enabled = true;  
            _billboard.Visible(); 
        }
    }

    public override void Deselect()
    {
        if (_billboard)
        {
            _billboard.Invisible(); 
            _billboard.enabled = false; 
        }
    }

    public override void InteractTap()
    {
        PlayerInventory_2.Instance.TakeItem(item);
    }
}