using System;
using UnityEngine;

public class InventoryStrg : MonoBehaviour
{
    public Subject[] subjects;
    private int _containerIndex;
    private const int _slotInvetory = 4;
    private bool isTake = true;
    [SerializeField] private LayerMask layerMaskInv;

    public static event Action<Subject> OnSubjAnim;

    private void Awake()
    {
        subjects = new Subject[_slotInvetory];
        _containerIndex = 0;
    }
    private void Start()
    {

    }
    public void AddItem(Subject subject)
    {
        if (subjects.Length == _containerIndex) return;
        subjects[_containerIndex] = subject;
        OnSubjAnim?.Invoke(subject);
        _containerIndex++;
    }
    private void Update()
    {
    }
}
