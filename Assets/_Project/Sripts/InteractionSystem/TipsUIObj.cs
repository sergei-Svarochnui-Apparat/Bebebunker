using UnityEngine;

public class TipsUIObj : MonoBehaviour
{
    [SerializeField] private GameObject _panelObj;
    [SerializeField] private GameObject _dotObj;

    private void Start()
    {
        _panelObj.SetActive(false);
        _dotObj.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
        _panelObj.SetActive(false);
        _dotObj.SetActive(true);
    }
    private void OnTriggerExit(Collider other)
    {
        _panelObj.SetActive(false);
        _dotObj.SetActive(false);
    }
}
