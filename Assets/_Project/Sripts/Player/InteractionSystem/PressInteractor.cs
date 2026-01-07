using UnityEngine;

public class PressInteractor : AbstractInteractor
{
    [Header("UI Prompt")]
    [SerializeField] private Billboard _billboard;
    [SerializeField] private ItemDefinition itemPrefab;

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
        PlayerInventory.Instance.AddItem(itemPrefab);
    }
}