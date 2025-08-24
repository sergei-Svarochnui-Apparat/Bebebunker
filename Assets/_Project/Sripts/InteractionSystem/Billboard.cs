using UnityEngine;

public class Billboard : MonoBehaviour
{
    [SerializeField] private UnityEngine.GameObject RotateObj;
    private Camera _mainCamera;
    private void Start()
    {
        _mainCamera = Camera.main;
    }

    private void Update()
    {
        if (_mainCamera == null) return;
        Quaternion lookRot = Quaternion.LookRotation(_mainCamera.transform.position - RotateObj.transform.position);
        RotateObj.transform.rotation = lookRot;
    }
}
