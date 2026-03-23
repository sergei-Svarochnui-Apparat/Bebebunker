using PlayerController;
using UnityEngine;

public class QuotaChestInteractor : AbstractInteractor
{
    [SerializeField] private Billboard _billboard;
    [SerializeField] private QuotaChest chest;

    private void Awake()
    {
        if (_billboard == null)
            _billboard = GetComponentInChildren<Billboard>();

        if (chest == null)
            chest = GetComponent<QuotaChest>();

        Deselect();
    }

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
        var player = FindFirstObjectByType<Player_v1>();
        if (player != null && chest != null)
            player.OpenQuotaChest(chest);
    }
}