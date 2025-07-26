using UnityEngine;

public class Billboard : MonoBehaviour
{
    [SerializeField] private GameObject RotateObj;

    //public bool canWork;
    

    private void Start()
    {
        
    }

    private void Update()
    {
        //if (!canWork) return;
        Quaternion lookRot = Quaternion.LookRotation(Camera.main.transform.position - RotateObj.transform.position);
        RotateObj.transform.rotation = lookRot;
    }
}
