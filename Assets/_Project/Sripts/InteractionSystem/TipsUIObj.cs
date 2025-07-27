using UnityEngine;

public class TipsUIObj : MonoBehaviour
{
    [SerializeField] private GameObject BillBoard;

    private void Start()
    {
        BillBoard.SetActive(false);

    }
    private void Update()
    {

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            BillBoard.SetActive(true);
            print("work");
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            BillBoard.SetActive(false);
        }
    }
}
