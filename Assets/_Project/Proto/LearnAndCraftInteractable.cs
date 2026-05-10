using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class LearnAndCraftInteractable : AbstractSimpleInteractor
{
    public static LearnAndCraftInteractable Instance { get; private set; }
    private const string HintMessage = "Нажми на E";
    [SerializeField] private CraftRecipeDatabase recipeDatabase;
    [SerializeField] private float holdDuration = 1f;

    private VisualElement panel, inputA, inputB, output, discoveredRoot, tabsRoot, craftTabRoot;
    private Label status;
    private Button actionButton, tabCraft, tabKnown;
    private ItemData a, b, outItem;
    private float holdTimer;
    private bool holding;
    private readonly HashSet<CraftRecipeDatabase.Recipe> learned = new();
    private VisualElement draggedIcon;
    private VisualElement dragSourceSlot;
    private ItemData dragItem;
    private bool isDragging;
    private VisualElement holdFill;

    public override void Select(){ if(HUD.Instance!=null) HUD.Instance.ShowMessage(HintMessage); }
    public override void Deselect(){ if(HUD.Instance!=null) HUD.Instance.HideMessage(HintMessage); }
    private void Awake(){ Instance = this; }
    private void OnDestroy(){ if(Instance==this) Instance=null; }
    private void OnEnable(){ ProtoPlayerController.OnInventoryStateChanged += OnInventoryStateChanged; }
    private void OnDisable(){ ProtoPlayerController.OnInventoryStateChanged -= OnInventoryStateChanged; }
    public override bool Interact(){ EnsureUI(); panel.style.display = DisplayStyle.Flex; ProtoPlayerController.ForceInventoryOpen(true); return true; }

    private void Update(){ }

    private void EnsureUI(){ var uiDocument = ResolveUiDocument(); if(uiDocument==null) return; var root=uiDocument.rootVisualElement; if(panel!=null) return; panel=new VisualElement(); panel.style.position=Position.Absolute; panel.style.left=200; panel.style.top=120; panel.style.width=560; panel.style.backgroundColor=new Color(.1f,.1f,.1f,.95f); panel.style.paddingLeft=12; panel.style.paddingTop=12; panel.style.paddingBottom=12; panel.style.paddingRight=12;
        tabsRoot=new VisualElement(); tabsRoot.style.flexDirection=FlexDirection.Row;
        tabCraft=new Button(()=>ShowTab(true)){text="Крафт"}; tabKnown=new Button(()=>ShowTab(false)){text="Открытые"}; tabsRoot.Add(tabCraft); tabsRoot.Add(tabKnown);
        craftTabRoot=new VisualElement();
        var slots=new VisualElement(); slots.style.flexDirection=FlexDirection.Row;
        inputA=CreateSlot("A", i=>a=i); inputB=CreateSlot("B", i=>b=i); output=CreateSlot("R", null);
        var plus = new Label("+"); plus.style.color=Color.white; plus.style.unityFontStyleAndWeight = FontStyle.Bold; plus.style.marginTop=34; plus.style.marginRight=6;
        var eq = new Label("="); eq.style.color=Color.white; eq.style.unityFontStyleAndWeight = FontStyle.Bold; eq.style.marginTop=34; eq.style.marginRight=6;
        slots.Add(inputA); slots.Add(plus); slots.Add(inputB); slots.Add(eq); slots.Add(output);
        actionButton=new Button(CompleteAction); actionButton.text="Изучить"; actionButton.style.position=Position.Relative;
        holdFill = new VisualElement(); holdFill.pickingMode=PickingMode.Ignore; holdFill.style.position=Position.Absolute; holdFill.style.left=0; holdFill.style.top=0; holdFill.style.bottom=0; holdFill.style.width=0; holdFill.style.backgroundColor=new Color(0.2f,0.8f,0.3f,0.45f); actionButton.Add(holdFill);
        status=new Label(); status.style.color = Color.white; discoveredRoot=new VisualElement();
        craftTabRoot.Add(slots); craftTabRoot.Add(actionButton); craftTabRoot.Add(status);
        panel.Add(tabsRoot); panel.Add(craftTabRoot); panel.Add(discoveredRoot); root.Add(panel); ShowTab(true); Refresh(); }

    private VisualElement CreateSlot(string n, System.Action<ItemData> onSet){ var s=new VisualElement(); s.name=n; s.style.width=90; s.style.height=90; s.style.marginRight=6; s.style.backgroundColor=new Color(.2f,.2f,.2f,1); s.RegisterCallback<PointerDownEvent>(evt=>OnSlotPointerDown(evt,s,onSet)); s.RegisterCallback<PointerUpEvent>(evt=>OnSlotPointerUp(evt,s,onSet)); return s; }
    private UIDocument ResolveUiDocument(){ if(SimpleGridInventoryUI.Instance!=null) return SimpleGridInventoryUI.Instance.GetComponent<UIDocument>(); return FindObjectOfType<UIDocument>(); }
    private void OnSlotPointerDown(PointerDownEvent evt, VisualElement slot, System.Action<ItemData> onSet){ var existing=GetItemForSlot(slot); if(existing!=null){ dragSourceSlot=slot; dragItem=existing; isDragging=true; draggedIcon=CreateIcon(existing); draggedIcon.style.position=Position.Absolute; draggedIcon.style.left=evt.position.x - 25f; draggedIcon.style.top=evt.position.y - 25f; draggedIcon.pickingMode=PickingMode.Ignore; var r=ResolveUiDocument()?.rootVisualElement; if(r!=null){ r.Add(draggedIcon); r.RegisterCallback<PointerUpEvent>(OnRootPointerUp); r.RegisterCallback<PointerMoveEvent>(OnRootPointerMove); } return;} var picked=SimpleGridInventoryUI.Instance!=null?SimpleGridInventoryUI.Instance.TakeFirstItemForCraft():null; if(picked==null)return; onSet?.Invoke(picked); SetSlotIcon(slot,picked); Refresh(); }
    private void OnSlotPointerUp(PointerUpEvent evt, VisualElement targetSlot, System.Action<ItemData> onSet){ }
    private void OnRootPointerUp(PointerUpEvent evt){ if(!isDragging) return; var target = GetSlotUnder(evt.position); if(target!=null){ var sourceItem=dragItem; ClearSlot(dragSourceSlot); SetItemForSlot(target, sourceItem);} else if(SimpleGridInventoryUI.Instance!=null && dragItem!=null){ if(SimpleGridInventoryUI.Instance.TryAddItem(dragItem,1)) ClearSlot(dragSourceSlot); } EndDrag(); Refresh(); }
    private VisualElement GetSlotUnder(Vector2 worldPos){ if(inputA.worldBound.Contains(worldPos)) return inputA; if(inputB.worldBound.Contains(worldPos)) return inputB; if(output.worldBound.Contains(worldPos)) return output; return null; }
    private void EndDrag(){ var r=ResolveUiDocument()?.rootVisualElement; if(r!=null){ r.UnregisterCallback<PointerUpEvent>(OnRootPointerUp); r.UnregisterCallback<PointerMoveEvent>(OnRootPointerMove);} if(draggedIcon!=null) draggedIcon.RemoveFromHierarchy(); draggedIcon=null; dragSourceSlot=null; dragItem=null; isDragging=false; }
    private ItemData GetItemForSlot(VisualElement slot){ if(slot==inputA) return a; if(slot==inputB) return b; if(slot==output) return outItem; return null; }
    private void ClearSlot(VisualElement slot){ SetItemForSlot(slot,null); }
    private void SetItemForSlot(VisualElement slot, ItemData data){ if(slot==inputA) a=data; else if(slot==inputB) b=data; else if(slot==output) outItem=data; SetSlotIcon(slot,data); }
    private void StartHold(){ }
    private void CancelHold(){ }
    private void CompleteAction(){ CancelHold(); if(recipeDatabase==null||a==null||b==null){status.text="Заполните 2 ячейки";return;} if(!recipeDatabase.TryFindRecipe(a,b,out var r)){status.text="Такого крафта нет"; return;} bool isLearned=learned.Contains(r); if(!isLearned){ learned.Add(r); status.text="Рецепт изучен"; RefreshKnown(); } else { status.text="Скрафчено"; } outItem=r.output; SetSlotIcon(output,outItem); a=null; b=null; SetSlotIcon(inputA,null); SetSlotIcon(inputB,null); Refresh(); }
    private void Refresh(){ bool hasInputs = a!=null && b!=null; actionButton.SetEnabled(hasInputs); if(!hasInputs){actionButton.text="Изучить";return;} if(recipeDatabase==null||!recipeDatabase.TryFindRecipe(a,b,out var r)){actionButton.text="Изучить"; status.text=""; return;} actionButton.text=learned.Contains(r)?"Крафт":"Изучить"; }
    private void RefreshKnown(){ discoveredRoot.Clear(); foreach(var r in learned){ var row=new VisualElement(); row.style.flexDirection=FlexDirection.Row; row.style.paddingLeft=6; row.style.paddingRight=6; row.style.paddingTop=4; row.style.paddingBottom=4; row.style.marginBottom=4; row.style.borderTopWidth=1; row.style.borderRightWidth=1; row.style.borderBottomWidth=1; row.style.borderLeftWidth=1; row.style.borderTopColor=Color.white; row.style.borderRightColor=Color.white; row.style.borderBottomColor=Color.white; row.style.borderLeftColor=Color.white; row.Add(CreateIcon(r.inputA)); var plus = new Label("+"); plus.style.color=Color.white; plus.style.marginTop=16; plus.style.marginLeft=4; plus.style.marginRight=4; row.Add(plus); row.Add(CreateIcon(r.inputB)); var eq = new Label("="); eq.style.color=Color.white; eq.style.marginTop=16; eq.style.marginLeft=4; eq.style.marginRight=4; row.Add(eq); row.Add(CreateIcon(r.output)); discoveredRoot.Add(row);} }
    private VisualElement CreateIcon(ItemData d){ var v=new VisualElement(); v.style.width=50; v.style.height=50; if(d!=null&&d.icon!=null)v.style.backgroundImage=new StyleBackground(d.icon); return v; }
    private void SetSlotIcon(VisualElement slot, ItemData d){ if(d!=null&&d.icon!=null) slot.style.backgroundImage = new StyleBackground(d.icon); else slot.style.backgroundImage = new StyleBackground(); }
    private void ShowTab(bool craft){ craftTabRoot.style.display = craft ? DisplayStyle.Flex : DisplayStyle.None; discoveredRoot.style.display=craft?DisplayStyle.None:DisplayStyle.Flex; }
    private void OnInventoryStateChanged(bool isOpen){ if(panel==null) return; if(!isOpen) panel.style.display = DisplayStyle.None; }

    public bool IsCraftOpen => panel != null && panel.style.display != DisplayStyle.None;
    public bool TryPlaceFromInventory(ItemData item)
    {
        if (!IsCraftOpen || item == null) return false;
        if (a == null) { a = item; SetSlotIcon(inputA, item); Refresh(); return true; }
        if (b == null) { b = item; SetSlotIcon(inputB, item); Refresh(); return true; }
        return false;
    }
    private void OnRootPointerMove(PointerMoveEvent evt){ if(!isDragging || draggedIcon==null) return; draggedIcon.style.left = evt.position.x - 25f; draggedIcon.style.top = evt.position.y - 25f; }
}
