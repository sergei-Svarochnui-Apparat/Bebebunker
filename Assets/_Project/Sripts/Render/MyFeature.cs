using UnityEngine;
using UnityEngine.Rendering.Universal;

[System.Serializable]
public class MyFeature : ScriptableRendererFeature
{
    [System.Serializable]
    public class Settings
    {
        public RenderPassEvent passEvent = RenderPassEvent.AfterRendering;
        public Color clearColor = Color.red;
    }
    
    public Settings settings = new Settings();

    private MyCustomPass _pass;

    public override void Create()
    {
        _pass = new MyCustomPass(settings);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        _pass.UpdateSettings(settings);
        
        renderer.EnqueuePass(_pass);
    }
}
