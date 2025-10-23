using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Camera _mainCamera;
    [SerializeField] float refDist = 3f, refScale = 1f;
    private void Start()
    {
        _mainCamera = Camera.main;
    }

    private void Update()
    {
        if (_mainCamera == null) return;
        var toCam = _mainCamera.transform.position - gameObject.transform.position;
        gameObject.transform.rotation = Quaternion.LookRotation(toCam, Vector3.up);
        
        float d = toCam.magnitude;
        gameObject.transform.localScale = Vector3.one * (refScale * d / refDist);
    }
}
