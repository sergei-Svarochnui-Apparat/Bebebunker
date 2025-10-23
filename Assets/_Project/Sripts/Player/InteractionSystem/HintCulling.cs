using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HintCulling : MonoBehaviour
{
    public static HintCulling Instance { get; private set; }

    public float showDistance = 4f;
    public float sphereRadius = 0.5f;
    public int capacity = 512;

    private Camera _cam;
    private CullingGroup _cg;
    private BoundingSphere[] _spheres;

    private readonly List<Transform> _anchors = new();
    private readonly List<GameObject> _hintRoots = new();
    private int _count;

    void Awake()
    {
        if (Instance && Instance != this) { Destroy(this); return; }
        Instance = this;
        _cam = Camera.main;
    }

    void OnEnable()
    {
        if (!_cam) _cam = Camera.main;

        _spheres = new BoundingSphere[Mathf.Max(1, capacity)];
        _cg = new CullingGroup { targetCamera = _cam };
        _cg.SetBoundingSpheres(_spheres);
        _cg.SetBoundingSphereCount(0);
        _cg.SetBoundingDistances(new float[] { showDistance });
        _cg.SetDistanceReferencePoint(_cam.transform);       // ★ дистанция считается от камеры
        _cg.onStateChanged += OnStateChanged;
    }

    void OnDisable()
    {
        if (_cg != null)
        {
            _cg.onStateChanged -= OnStateChanged;
            _cg.Dispose();
            _cg = null;
        }
        if (Instance == this) Instance = null;
    }

    void LateUpdate()
    {
        for (int i = 0; i < _count; i++)
        {
            var a = _anchors[i];
            if (a) _spheres[i].position = a.position;
        }
    }

    public void Register(Transform anchor, GameObject hintRoot)
    {
        int i = _count++;
        _anchors.Add(anchor);
        _hintRoots.Add(hintRoot);

        if (i >= _spheres.Length)
        {
            Array.Resize(ref _spheres, _spheres.Length * 2);
            _cg.SetBoundingSpheres(_spheres);
        }

        _spheres[i] = new BoundingSphere(anchor.position, sphereRadius);
        _cg.SetBoundingSphereCount(_count);

        if (hintRoot) hintRoot.SetActive(false);
    }

    void OnStateChanged(CullingGroupEvent e)
    {
        // ★ только дистанция: band 0 => ближе showDistance
        bool on = e.currentDistance == 0 & e.isVisible;
        var go = _hintRoots[e.index];
        if (go) go.SetActive(on);
    }

    // Gizmos: радиус у камеры + сферы объектов
    void OnDrawGizmos()
    {
        var cam = _cam ? _cam : Camera.main;
        if (cam)
        {
            Gizmos.color = new Color(0f, 0.6f, 1f, 0.35f);
            Gizmos.DrawWireSphere(cam.transform.position, showDistance);
        }
        Gizmos.color = Color.green;
        for (int i = 0; i < _anchors.Count; i++)
        {
            var a = _anchors[i];
            if (!a) continue;
            Gizmos.DrawWireSphere(a.position, sphereRadius);
            if (cam) Gizmos.DrawLine(a.position, cam.transform.position);
        }
    }
}
