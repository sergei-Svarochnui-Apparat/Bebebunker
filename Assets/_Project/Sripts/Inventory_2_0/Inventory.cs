using System;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public int Counting => count;
    public int Capacity => capacity;
    public ObjectInHands ObjInHands => objectInHands;

    public static Action<Subject> OnSubjAnim;
    
    [SerializeField, Min(1)] private int capacity = 4;
    [SerializeField] private Subject[] slots;
    [SerializeField] private ObjectInHands objectInHands;
    
    private int count;
    public bool IsFull => count >= capacity;
    
    private void Awake()
    {
        slots = new Subject[capacity];
    }

    private void Start()
    {
        OnSubjAnim += OnPickup;
    }
    
    private void OnPickup(Subject s)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = s;
                count++;
                //Debug.Log($"[Inventory] + {s.NameSubj}  {count}/{Capacity}");
                break;
            }
        }

    }
    
    public void RemoveCurrentFromHands()
    {
        if (objectInHands == null) return;
        if (objectInHands.CurrentIndex < 0) return;

        int index = objectInHands.CurrentIndex;

        if (slots[index] != null)
        {
            slots[index] = null;
            count = Mathf.Max(0, count - 1);
            objectInHands.DeselectSlot();
        }
        InventoryAnimUI.RemoveSlot.Invoke();
    }
    
    public Subject Get(int index) => (index >= 0 && index < slots.Length) ? slots[index] : null;

    private void OnDestroy()
    {
        OnSubjAnim -= OnPickup;
    }

    private void Update()
    {
        if (!objectInHands) return;
        
        if (Input.GetKeyDown(KeyCode.Alpha1)) objectInHands.SelectSlot(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) objectInHands.SelectSlot(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) objectInHands.SelectSlot(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) objectInHands.SelectSlot(3);
    }
    
}
