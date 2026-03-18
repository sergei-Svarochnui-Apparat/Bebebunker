using UnityEngine;

public class SkyboxCelestialBinder : MonoBehaviour
{
    [SerializeField] private Material skyboxMaterial;
    [SerializeField] private Light sunLight;
    [SerializeField] private Transform moonTransform;

    private static readonly int SunDirId = Shader.PropertyToID("_SunDir");
    private static readonly int MoonDirId = Shader.PropertyToID("_MoonDir");

    private void Start()
    {
        if (skyboxMaterial == null)
            skyboxMaterial = RenderSettings.skybox;

        Apply();
    }

    private void LateUpdate()
    {
        Apply();
    }

    private void Apply()
    {
        if (skyboxMaterial == null || sunLight == null)
            return;
        
        Vector3 sunDir = -sunLight.transform.forward;
        skyboxMaterial.SetVector(SunDirId, new Vector4(sunDir.x, sunDir.y, sunDir.z, 0f));

        if (moonTransform != null)
        {
            Vector3 moonDir = moonTransform.forward;
            skyboxMaterial.SetVector(MoonDirId, new Vector4(moonDir.x, moonDir.y, moonDir.z, 0f));
        }
        else
        {
            Vector3 moonDir = -sunDir;
            skyboxMaterial.SetVector(MoonDirId, new Vector4(moonDir.x, moonDir.y, moonDir.z, 0f));
        }
    }
}
