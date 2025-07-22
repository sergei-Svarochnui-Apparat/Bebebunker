using System;
using UnityEngine;

public class ObjectInHandsManager : MonoBehaviour
{
    public static event Action<Item> OnSwitchWeapon;

  
    public ObjInHands[] _inventory;
    private ObjInHands[] _slots;
    private int _currentSlotNumber;
    private int _nextSlotNumber;
    private int SlotsCount = 4;
    private int ActiveGunInInventory = 3;

    private bool CanSwap;
    

    private void Awake()
    {
        //_inventory = new ObjInHands[SlotsCount];
        _slots = new ObjInHands[SlotsCount];
    }

    private void Start()
    {

        CanSwap = false;
        InitializeObjeсtInHands();
        if (_slots[_currentSlotNumber] is Weapon weapon)
        {
            weapon.OnSwapEnd += EndSwapSlot;
        }
        else if (_slots[_currentSlotNumber] == null)
        {
            _slots[_currentSlotNumber] = null;
        }
        InventoryStorage.OnSubjAnim += SubjectSlot;
    }
    public void SubjectSlot(Subject subject)
    {
        
        //_inventory.SetValue(null, 4);
        //InventoryStorage inventoryStr = new InventoryStorage();
        
        //if (_slots[3].gameObject != null)
        //{
        //    Destroy(_slots[3].gameObject);
        //}
            
            
        //    _slots[3] = Instantiate(subject.prefab.GetComponent<ObjInHands>(), transform, false);
            
        //    _inventory[3] = null;
        //    //subject.prefab = _slots[3].gameObject;
        //    _inventory[3] = subject.prefab.GetComponent<ObjInHands>();
    }
    private void InitializeObjeсtInHands()
    {
        print("Выполнилось хоть раз ?");
        for (int i = 0; i < ActiveGunInInventory; i++)
        {
            //if (_inventory[i] != null)
            _slots[i] = Instantiate(_inventory[i], transform, false);
            print(i);
        }

        for (int i = 1; i < ActiveGunInInventory; i++)
        {
            _slots[i].gameObject.SetActive(false);
        }

        _currentSlotNumber = 0;
        _nextSlotNumber = _currentSlotNumber;
        CanSwap = true;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) && CanSwap)
        {
            _nextSlotNumber = 0;
            if (_currentSlotNumber == _nextSlotNumber) return;
            StartSwapSlot();
        }
        if (Input.GetKeyDown(KeyCode.Alpha2) && CanSwap)
        {
            _nextSlotNumber = 1;
            if (_currentSlotNumber == _nextSlotNumber) return;
            StartSwapSlot();
        }
        if (Input.GetKeyDown(KeyCode.Alpha3) && CanSwap)
        {
            _nextSlotNumber = 2;
            if (_currentSlotNumber == _nextSlotNumber) return;
            StartSwapSlot(); 
        }
        if (Input.GetKeyDown(KeyCode.Alpha4) && CanSwap)
        {
            _nextSlotNumber = 3;
            if (_currentSlotNumber == _nextSlotNumber) return;
            StartSwapSlot();
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (_slots[_currentSlotNumber] is Weapon weapon && CanSwap)
            {
                weapon.Shoot();
            }
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (_slots[_currentSlotNumber] is Weapon weapon && CanSwap)
            {
                weapon.Reload();
            }
        }
    }

    public void StartSwapSlot()
    {
        CanSwap = false;

        if (_slots[_currentSlotNumber] is Weapon weapon)
        {
            weapon.StateMachine.TransitionTo(weapon.StateMachine.HideState);
        }
        else if (_slots[_currentSlotNumber] is AllSubject allSubject)
        {
            allSubject.StateMachine.TransitionTo(allSubject.StateMachine.HideState);
        }
    }

    public void EndSwapSlot()
    {
        foreach (var slot in _slots)
        {
            slot.gameObject.SetActive(false);
        }

        if (_slots[_currentSlotNumber] is Weapon curWeapon)
        {
            curWeapon.OnSwapEnd -= EndSwapSlot;
        }

        _currentSlotNumber = _nextSlotNumber;
        _slots[_currentSlotNumber].gameObject.SetActive(true);
        
        if (_slots[_currentSlotNumber] is Weapon weapon)
        {
            weapon.OnSwapEnd += EndSwapSlot;
            weapon.StateMachine.TransitionTo(weapon.StateMachine.ShowState);
            var ItemCur = weapon.WeapData;
            OnSwitchWeapon?.Invoke(ItemCur);
        }
        else if (_slots[_currentSlotNumber] is AllSubject allSubject)
        {
            allSubject.StateMachine.TransitionTo(allSubject.StateMachine.ShowState);
            print("Значит не is Weapon");
        }
        CanSwap = true;
    }
    public void OnDestroy()
    {
        InventoryStorage.OnSubjAnim -= SubjectSlot;
    }
}
