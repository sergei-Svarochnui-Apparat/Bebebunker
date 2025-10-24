using System;
using UnityEngine;

public class Billboard : MonoBehaviour
{
    [SerializeField] float refDist = 3f, refScale = 1f;
    [SerializeField] private Renderer _planeRenderer;
    [SerializeField] private Renderer _textRenderer;
    
    private Camera _mainCamera;
    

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

    public void Visible()
    {
        _planeRenderer.enabled = true;
        _textRenderer.enabled = true;
    }
    
    public void Invisible()
    {
        _planeRenderer.enabled = false;
        _textRenderer.enabled = false;
    }
}
