using UnityEngine;

public class PressInteractor : AbstractInteractor
{
    [Header("UI Prompt")]
    [SerializeField] private Billboard _billboard;

    [Header("Pickup")]
    [SerializeField] private ItemDef itemDef;
    [Tooltip("Что уничтожать после подбора. Пусто = этот GameObject")]

    private void Awake() => Deselect();

    public override void Select()   { if (_billboard) { _billboard.enabled = true;  _billboard.Visible(); } }
    public override void Deselect() { if (_billboard) { _billboard.Invisible();     _billboard.enabled = false; } }

    public override void InteractTap()
    {
        if (itemDef == null)
        {
            Debug.LogWarning($"[{name}] PressInteractor: ItemDef not set.");
            return;
        }

        var bp = Backpack.Instance;
        if (bp == null)
        {
            Debug.LogError("Backpack.Instance is null — добавь Backpack в сцену.");
            return;
        }

        if (bp.TryAdd(itemDef, out var _))
        {
            Debug.Log($"Picked up: {itemDef.id}");
            //Destroy(gameObject); // предмет из мира убираем
        }
        else
        {
            Debug.Log("Рюкзак заполнен или нет подходящего места под предмет.");
        }
    }
}