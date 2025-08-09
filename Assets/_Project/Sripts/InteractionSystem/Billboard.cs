using UnityEngine;

public class Billboard : MonoBehaviour
{
    [SerializeField] private UnityEngine.GameObject RotateObj;
    private void Start()
    {
        
    }

    private void Update()
    {
        Quaternion lookRot = Quaternion.LookRotation(Camera.main.transform.position - RotateObj.transform.position);
        RotateObj.transform.rotation = lookRot;
    }
}
