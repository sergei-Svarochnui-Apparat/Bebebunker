using UnityEngine;
using UnityEngine.UIElements;

public class BackpackPresenter : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private InventoryGridUI gridUI; // можно оставить пустым

    private VisualElement itemsRoot;
    private bool _subscribed;

    // наведение/вращение
    private ItemInstance _hoverItem;
    private VisualElement _hoverView;
    private int _activeDrags;

    private void OnEnable()
    {
        if (gridUI == null) gridUI = GetComponent<InventoryGridUI>();
        if (gridUI == null) gridUI = FindObjectOfType<InventoryGridUI>(true);

        if (gridUI != null)
            gridUI.VisualLayoutChanged += Rebuild;

        var doc = gridUI ? gridUI.GetComponent<UIDocument>() : null;
        var rv  = doc ? doc.rootVisualElement : null;

        if (rv != null)
        {
            rv.schedule.Execute(() =>
            {
                ResolveItemsRoot();
                TrySubscribeBackpack();
                Rebuild();
            }).ExecuteLater(0);

            rv.RegisterCallback<KeyDownEvent>(OnKeyDown);
        }
        else
        {
            ResolveItemsRoot();
            TrySubscribeBackpack();
            Rebuild();
        }
    }

    private void OnDisable()
    {
        if (gridUI != null)
            gridUI.VisualLayoutChanged -= Rebuild;

        if (_subscribed && Backpack.Instance != null)
        {
            Backpack.Instance.Changed       -= Rebuild;
            Backpack.Instance.LayoutChanged -= Rebuild;
        }
        _subscribed = false;

        var doc = gridUI ? gridUI.GetComponent<UIDocument>() : null;
        var rv  = doc ? doc.rootVisualElement : null;
        if (rv != null) rv.UnregisterCallback<KeyDownEvent>(OnKeyDown);
    }

    private void Update()
    {
        if (_hoverItem != null && _activeDrags == 0 && Input.GetKeyDown(KeyCode.R))
            TryRotateHover();
    }

    private void OnKeyDown(KeyDownEvent e)
    {
        if (_hoverItem == null || _activeDrags != 0) return;
        if (e.keyCode == KeyCode.R)
        {
            TryRotateHover();
            e.StopPropagation();
        }
    }

    private void TryRotateHover()
    {
        var bp = Backpack.Instance ?? FindObjectOfType<Backpack>(true);
        if (bp == null) return;

        if (!bp.TryRotate(_hoverItem))
        {
            if (_hoverView != null)
            {
                var old = _hoverView.style.borderLeftColor;
                _hoverView.style.borderLeftColor = _hoverView.style.borderTopColor =
                _hoverView.style.borderRightColor = _hoverView.style.borderBottomColor =
                    new Color(1f, 0.3f, 0.3f, 0.9f);
                _hoverView.schedule.Execute(() =>
                {
                    _hoverView.style.borderLeftColor = _hoverView.style.borderTopColor =
                    _hoverView.style.borderRightColor = _hoverView.style.borderBottomColor = old;
                }).ExecuteLater(100);
            }
        }
        // при успехе Backpack.Changed вызовет Rebuild()
    }

    private void TrySubscribeBackpack()
    {
        if (_subscribed) return;
        var bp = Backpack.Instance ?? FindObjectOfType<Backpack>(true);
        if (bp != null)
        {
            bp.Changed       += Rebuild;
            bp.LayoutChanged += Rebuild;
            _subscribed = true;
        }
    }

    private void ResolveItemsRoot()
    {
        if (gridUI == null) return;
        if (!gridUI.EnsureReady()) return;

        itemsRoot = gridUI.ItemsRoot;
        if (itemsRoot == null)
            Debug.LogError("BackpackPresenter: ItemsRoot is null — проверь InventoryGridUI/UIDocument.");
    }

    // ===== Rebuild =====
    private void Rebuild()
    {
        if (itemsRoot == null || gridUI == null) return;
        var bp = Backpack.Instance ?? FindObjectOfType<Backpack>(true);
        if (bp == null) return;

        itemsRoot.Clear();

        foreach (var it in bp.items)
        {
            var view = CreateItemView(it);
            itemsRoot.Add(view);
            gridUI.PlaceElement(view, it.x, it.y, it.W, it.H);
            ApplyIconRotation(view, it);      // ВАЖНО: повернуть иконку по состоянию
            AttachHandlers(view, it);
        }
    }

    // ===== View =====
    private VisualElement CreateItemView(ItemInstance item)
    {
        // внешний тайл под сеточный размер
        var wrapper = new VisualElement { name = $"item_{item.def?.id ?? "unknown"}" };
        wrapper.style.position = Position.Absolute;

        wrapper.style.backgroundColor = new Color(1f, 1f, 1f, 0.03f);
        wrapper.style.borderLeftWidth = wrapper.style.borderTopWidth =
        wrapper.style.borderRightWidth = wrapper.style.borderBottomWidth = 1;
        var bc = new Color(1f, 1f, 1f, 0.20f);
        wrapper.style.borderLeftColor = wrapper.style.borderTopColor =
        wrapper.style.borderRightColor = wrapper.style.borderBottomColor = bc;

        // слой-контейнер под иконку (на весь тайл)
        var iconLayer = new VisualElement { name = "icon-layer" };
        iconLayer.style.position = Position.Absolute;
        iconLayer.style.left = 0; iconLayer.style.top = 0;
        iconLayer.style.width  = Length.Percent(100);
        iconLayer.style.height = Length.Percent(100);

        // сама иконка — центрируем и крутим вокруг центра
        var img = new Image { name = "icon", pickingMode = PickingMode.Ignore };
        img.scaleMode = ScaleMode.ScaleToFit;          // сохраняем пропорции
        img.style.position = Position.Absolute;
        img.style.left  = Length.Percent(50);
        img.style.top   = Length.Percent(50);
        img.style.translate = new Translate(
            new Length(-50, LengthUnit.Percent),
            new Length(-50, LengthUnit.Percent),
            0);
        img.style.width  = Length.Percent(100);
        img.style.height = Length.Percent(100);

        if (item.def && item.def.icon) img.sprite = item.def.icon;

        iconLayer.Add(img);
        wrapper.Add(iconLayer);

        wrapper.tooltip = item.def ? $"{item.def.id} [{item.W}×{item.H}]" : $"[{item.W}×{item.H}]";

        return wrapper;
    }

    private void ApplyIconRotation(VisualElement view, ItemInstance item)
    {
        var img = view.Q<Image>("icon");
        if (img == null) return;

        // вращаем ТОЛЬКО картинку вокруг её центра
        img.style.rotate = item.rotated
            ? new Rotate(new Angle(90f, AngleUnit.Degree))
            : new Rotate(new Angle(0f, AngleUnit.Degree));
    }

    // ===== Hover / Drag / Rotate Handlers =====
    private void AttachHandlers(VisualElement view, ItemInstance item)
    {
        view.RegisterCallback<PointerEnterEvent>(_ =>
        {
            _hoverItem = item;
            _hoverView = view;
        });
        view.RegisterCallback<PointerLeaveEvent>(_ =>
        {
            if (_hoverItem == item) { _hoverItem = null; _hoverView = null; }
        });

        // ПКМ — вращение
        view.RegisterCallback<PointerUpEvent>(e =>
        {
            if (e.button == 1 && _activeDrags == 0)
            {
                _hoverItem = item; _hoverView = view;
                TryRotateHover();
                e.StopPropagation();
            }
        });

        // drag
        int origX = item.x, origY = item.y;
        Vector2Int lastValid = new Vector2Int(item.x, item.y);
        bool hasValid = true;
        bool dragging = false;
        int pointerId = -1;

        Color borderOk   = new Color(1f, 1f, 1f, 0.20f);
        Color borderFail = new Color(1f, 0.3f, 0.3f, 0.9f);

        view.RegisterCallback<PointerDownEvent>(e =>
        {
            if (e.button != 0 || dragging) return;
            if (Backpack.Instance == null) return;

            dragging = true;
            pointerId = e.pointerId;
            view.CapturePointer(pointerId);
            _activeDrags++;

            view.BringToFront();
            view.style.opacity = 0.9f;

            var inst = (ItemInstance)view.userData ?? item;
            origX = inst.x; origY = inst.y;

            Backpack.Instance.FreeCellsForDrag(inst);
            e.StopPropagation();
        });

        view.RegisterCallback<PointerMoveEvent>(e =>
        {
            if (!dragging || Backpack.Instance == null) return;

            Vector2 local = gridUI.ItemsRoot.WorldToLocal(e.position);
            var cell = gridUI.LocalPointToCell(local);

            int maxX = Mathf.Max(0, gridUI.Columns - item.W);
            int maxY = Mathf.Max(0, gridUI.Rows    - item.H);
            cell.x = Mathf.Clamp(cell.x, 0, maxX);
            cell.y = Mathf.Clamp(cell.y, 0, maxY);

            bool ok = Backpack.Instance.CanPlaceRect(cell.x, cell.y, item.W, item.H);
            gridUI.PlaceElement(view, cell.x, cell.y, item.W, item.H);

            var c = ok ? borderOk : borderFail;
            view.style.borderLeftColor = view.style.borderTopColor =
            view.style.borderRightColor = view.style.borderBottomColor = c;

            if (ok) { lastValid = cell; hasValid = true; }

            e.StopPropagation();
        });

        view.RegisterCallback<PointerUpEvent>(e =>
        {
            if (!dragging || e.pointerId != pointerId) return;
            dragging = false;
            view.ReleasePointer(pointerId);
            _activeDrags = Mathf.Max(0, _activeDrags - 1);
            view.style.opacity = 1f;

            var inst = (ItemInstance)view.userData ?? item;

            if (Backpack.Instance != null)
            {
                bool placed = hasValid && Backpack.Instance.TryPlaceAt(inst, lastValid.x, lastValid.y);
                if (!placed)
                {
                    Backpack.Instance.TryPlaceAt(inst, origX, origY);
                }
            }

            e.StopPropagation();
        });

        view.userData = item;
    }
}
