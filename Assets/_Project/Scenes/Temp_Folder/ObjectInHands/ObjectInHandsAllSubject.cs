using System;
using UnityEngine;

public class ObjectInHandsAllSubject : MonoBehaviour
{
    public static event Action<Item> OnSwitchWeapon;

    private int InventorySlot = 3;
    public Subject[] subjects;
    private int _currentSlotNumber;
    private int _nextSlotNumber;
    private bool CanSwap;

    private void Awake()
    {
        subjects = new Subject[InventorySlot];
    }
    private void Start()
    {
        
    }
    private void InitializeObjeñtInHands()
    {
        for (int i = 0; i < InventorySlot; i++)
        {

        }
        //for (int i = 1; i < InventorySlot; i++)
        //{
        //    subjects[i].gameObject.SetActive(false);
        //}
    }
    private void Update()
    {
        
    }

}
