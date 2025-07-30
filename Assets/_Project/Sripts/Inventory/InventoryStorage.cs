using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InventoryStorage : MonoBehaviour
{
    public Subject[] subjects;
    public int _containerIndex;
    private const int _slotInvetory = 4;
    bool _hasInventory;

    public static event Action<Subject> OnSubjAnim;
    private void Awake()
    {
        subjects = new Subject[_slotInvetory];
        _containerIndex = 0;
    }
    private void Start()
    {
        TestInteractable.OnSubjAnim += AddItem;
    }
    public void AddItem(Subject _subject, UnityEngine.GameObject thisObj)
    {
        if (subjects.Length == _containerIndex)return;
        subjects[_containerIndex] = _subject;
        Destroy(thisObj.gameObject);
        _containerIndex++;
    }

    private void OnDestroy()
    {
        TestInteractable.OnSubjAnim -= AddItem;
    }
}
