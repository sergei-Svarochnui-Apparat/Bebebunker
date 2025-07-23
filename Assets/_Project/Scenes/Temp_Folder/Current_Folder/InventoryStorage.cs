using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InventoryStorage : MonoBehaviour
{

    public Camera _camera;
    public Subject[] subjects;
    private int _containerIndex;
    private const int _slotInvetory = 4;
    private bool isTake = true;
    [SerializeField] private LayerMask layerMaskInv;
    [SerializeField] private float maxDistance;
    [SerializeField] private GameObject UIPodbor;
    [SerializeField] private GameObject UIPodborTxt;
    public static event Action<Subject> OnSubjAnim;

    private void Awake()
    {
        subjects = new Subject[_slotInvetory];
        _containerIndex = 0;
    }
    private void Start()
    {
        UIPodbor.SetActive(false);

    }
    private void Update()
    {
        RaycastHit hit;
        if (Physics.Raycast(_camera.transform.position, _camera.transform.forward, out hit, maxDistance, layerMaskInv))
        {
            if(hit.collider.gameObject != null)
            {
            AllSubject allSubject1 = hit.collider.GetComponent<AllSubject>();
            UIPodbor.SetActive(true);
            TextMeshProUGUI dd = UIPodborTxt.GetComponent<TextMeshProUGUI>();
            dd.text = allSubject1.subjectData.NameSubj;
            if (Input.GetKeyDown(KeyCode.E))
                {
                    AllSubject allSubject = hit.collider.GetComponent<AllSubject>();
                    if (allSubject != null && isTake)
                    {
                        if (subjects.Length == _containerIndex) return;
                        subjects[_containerIndex] = allSubject.subjectData;
                        OnSubjAnim?.Invoke(allSubject.subjectData);
                        Destroy(hit.collider.gameObject);
                        _containerIndex++;
                        print(_containerIndex);
                        print(subjects.Length);
                    }

                }
            }
        }
        else
        {
            UIPodbor.SetActive(false);
        }
    }
}
