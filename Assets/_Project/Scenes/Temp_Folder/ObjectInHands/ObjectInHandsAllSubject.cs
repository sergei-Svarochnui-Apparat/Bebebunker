using System;
using UnityEngine;

public class ObjectInHandsAllSubject : MonoBehaviour
{
    public static event Action<Item> OnSwitchWeapon;
    [SerializeField] private InventoryStorage invStr;
    private GameObject currentSubjct;


    private int _currentSlotNumber = -1;
    private int _nextSlotNumber;
    private bool CanSwap = false;
    private bool ActiveSlot = false;

    private void Awake()
    {

    }
    private void Start()
    {
    }
    private void InitializeObjeñtInHands()
    {

    }
    private void ClickSomeOne(int CurrentSubj)
    {
        if (_currentSlotNumber == CurrentSubj)
        {
            Destroy(currentSubjct);
            currentSubjct = null;
            _currentSlotNumber = -1;
            return;
        }

        if (currentSubjct != null)
        {
            Destroy(currentSubjct);
        }

        currentSubjct = Instantiate(invStr.subjects[CurrentSubj].prefab.gameObject, transform, false);
        _currentSlotNumber = CurrentSubj;
    }
    private void Destroyl()
    {

    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ClickSomeOne(0);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {


            ClickSomeOne(1);

        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {


            ClickSomeOne(2);

        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {

            ClickSomeOne(3);
        }
    }
}
