using System;
using UnityEngine;

public class ObjectInHandsAllSubject : MonoBehaviour
{
    [SerializeField] private GameObject[] objectInHand;
    [SerializeField] private InventoryStorage invStr;
    private GameObject _currentSubjct;
    private GameObject _currentRamka;
    private int _currentSlotNumber = -1;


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
            Destroy(_currentSubjct);
            _currentSubjct = null;
            _currentRamka.SetActive(false);
            _currentRamka = null;
            _currentSlotNumber = -1;
            return;
        }

        if (_currentSubjct != null && _currentRamka != null)
        {
            Destroy(_currentSubjct);
            _currentRamka.SetActive(false);
        }
        _currentSubjct = Instantiate(invStr.subjects[CurrentSubj].prefab.gameObject, transform, false);
        _currentRamka = objectInHand[CurrentSubj];
        _currentRamka.SetActive(true);
        _currentSlotNumber = CurrentSubj;
    }
    private void Destroyl()
    {

    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            if (invStr.subjects[0] == null) return;
            ClickSomeOne(0);

        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            if (invStr.subjects[1] == null) return;
            ClickSomeOne(1);

        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            if (invStr.subjects[2] == null) return;
            ClickSomeOne(2);

        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            if (invStr.subjects[3] == null) return;
            ClickSomeOne(3);

        }
    }
}
