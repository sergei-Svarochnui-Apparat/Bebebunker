using System;
using UnityEngine;

public class ObjectInHandsAllSubject : MonoBehaviour
{
    [SerializeField] private GameObject[] _framework;
    [SerializeField] private InventoryStorage invStr;
    public GameObject CurrentItemGO => _currentItemGO;
    public Subject CurrentSubject => _currentSubject;       

    private GameObject _currentItemGO;
    private GameObject _currentRamka;
    private Subject _currentSubject;                           
    private int _currentSlotNumber = -1;

    private void ClearCurrent()
    {
        if (_currentItemGO) Destroy(_currentItemGO);
        if (_currentRamka)  _currentRamka.SetActive(false);

        _currentItemGO = null;
        _currentRamka  = null;
        _currentSubject = null;
        _currentSlotNumber = -1;
    }

    private void ClickSomeOne(int slotIndex)
    {
        var subject = invStr.subjects[slotIndex];
        if (subject == null) return;

        if (_currentSlotNumber == slotIndex)
        {
            ClearCurrent();
            return;
        }

        ClearCurrent();

        _currentItemGO = Instantiate(subject.prefab, transform, false);
        _currentRamka  = _framework[slotIndex];
        _currentRamka.SetActive(true);

        _currentSubject = subject;                
        _currentSlotNumber = slotIndex;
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
