using System;
using Unity.VisualScripting;
using UnityEngine;

public class InventoryStorage : MonoBehaviour
{

    public Camera _camera;
    public Subject[] subjects;
    private int _containerIndex;
    private const int _slotInvetory = 4;
    [SerializeField] private LayerMask layerMaskInv;
    [SerializeField] private float maxDistance;
    public static event Action<Subject> OnSubjAnim;

    private void Awake()
    {
        subjects = new Subject[_slotInvetory];
        _containerIndex = 0;
    }
    private void Start()
    {

    }
    private void Update()
    {
        RaycastHit hit;
        if (!Physics.Raycast(_camera.transform.position, _camera.transform.forward, out hit, maxDistance, layerMaskInv)) return;
            if(hit.collider.gameObject != null )
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    AllSubject allSubject = hit.collider.GetComponent<AllSubject>();
                    if (allSubject != null)
                    {
                        subjects[_containerIndex] = allSubject.subjectData;
                        OnSubjAnim?.Invoke(allSubject.subjectData);
                        _containerIndex++;
                        Destroy(hit.collider.gameObject);
                    }
                    else 
                    {

                    }
                }
            }

    }
}
