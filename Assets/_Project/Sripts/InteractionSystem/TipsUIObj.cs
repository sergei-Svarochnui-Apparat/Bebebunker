using UnityEngine;

public class TipsUIObj : MonoBehaviour
{
    [SerializeField] private UnityEngine.GameObject _panelObj;
    [SerializeField] private UnityEngine.GameObject _dotObj;
    [SerializeField] private UnityEngine.GameObject _billBoard;

    private void Start()
    {
        _panelObj.SetActive(false);
        _dotObj.SetActive(false);
        _billBoard.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
        _panelObj.SetActive(false);
        _billBoard.SetActive(true);
        _dotObj.SetActive(true);

    }
    private void OnTriggerExit(Collider other)
    {
        _panelObj.SetActive(false);
        _dotObj.SetActive(false);
        _billBoard.SetActive(false);
    }
}
