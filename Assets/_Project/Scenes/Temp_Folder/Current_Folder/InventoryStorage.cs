using Unity.VisualScripting;
using UnityEngine;

public class InventoryStorage : MonoBehaviour
{
    public Camera _camera;
    public GameObject[] _container;
    public int _containerIndex;
    private const int _slotInvetory = 4;
    [SerializeField] private float maxDistance;
    private void Start()
    {
        _container = new GameObject[_slotInvetory];
        _containerIndex = 0;
    }
    private void Update()
    {
        RaycastHit hit;
        if (Physics.Raycast(_camera.transform.position, _camera.transform.forward, out hit, maxDistance))
        {
            if(hit.collider.gameObject != null && hit.collider.tag == "Item")
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    _container.SetValue(hit.collider.gameObject, _containerIndex);
                    //Destroy(hit.collider.gameObject);
                    _containerIndex++;
                }
            }
        }
    }

}
