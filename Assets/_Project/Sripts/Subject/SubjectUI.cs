using UnityEngine;

public class SubjectUI : MonoBehaviour
{
    [SerializeField] private GameObject UiPanelObj;
    [SerializeField] private GameObject UiDotObj;
    public Camera _camera;
    public LayerMask IntlayerMask;
    [SerializeField] private float MaxDistance;
    private void Start()
    {
        UiPanelObj.SetActive(false);
        UiDotObj.SetActive(false);

    }
    private void Update()
    {

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            UiDotObj.SetActive(true);
        }
    }
    private void OnTriggerStay(Collider other)
    {

        RaycastHit hit;
        if (Physics.Raycast(_camera.transform.position, _camera.transform.forward, out hit, MaxDistance, IntlayerMask))
        {
            if (hit.collider.gameObject.transform.parent.gameObject == this.gameObject)
            {
                UiPanelObj.SetActive(true);
                UiDotObj.SetActive(false);
            }

        }
        else
        {
            UiDotObj.SetActive(true);
            UiPanelObj.SetActive(false);
        }

    }
    private void OnTriggerExit(Collider other)
    {
        UiDotObj.SetActive(false);
        UiPanelObj.SetActive(false);
    }
}
