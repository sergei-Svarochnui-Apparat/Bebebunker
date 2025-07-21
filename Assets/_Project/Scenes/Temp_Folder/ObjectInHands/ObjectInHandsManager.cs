using System;
using UnityEngine;

public class ObjectInHandsManager : MonoBehaviour
{
    public static event Action<Item> OnSwitchWeapon;

    const int SlotsCount = 4;
    
    public ObjInHands[] _inventory = new ObjInHands[SlotsCount];
    
    private ObjInHands[] _slots = new ObjInHands[SlotsCount];
    
    private int _currentSlotNumber;
    private int _nextSlotNumber;
    private bool CanSwap;
    

    private void Awake()
    {

    }

    private void Start()
    {

        CanSwap = false;
        InitializeObjeсtInHands();
        
        if (_slots[_currentSlotNumber] is Weapon weapon)
        {
            weapon.OnSwapEnd += EndSwapSlot;
        }
        //DynamicSlot();
        //ClearDynamicSlot();
        InventoryStorage.OnSubjAnim += SubjectSlot;
    }
    public void SubjectSlot(Subject subject)
    {
        //Destroy(_slots[3].gameObject);
        //_slots[3] = null;
        _inventory[3] = null;
        //subject.prefab = _slots[3].gameObject;
        _inventory[3] = subject.prefab.GetComponent<ObjInHands>();
    }
    private void InitializeObjeсtInHands()
    {
        for (int i = 0; i < SlotsCount; i++)
        {
            if (_inventory[i] != null)
            _slots[i] = Instantiate(_inventory[i], transform, false);
        }

        for (int i = 1; i < SlotsCount; i++)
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
        else
        {
            print("Значит не is Weapon");
        }
        CanSwap = true;
    }
    public void OnDestroy()
    {
        InventoryStorage.OnSubjAnim -= SubjectSlot;
    }
}
