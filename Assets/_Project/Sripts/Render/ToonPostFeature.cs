using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

public class ToonPostFeature : ScriptableRendererFeature
{
    [System.Serializable]
    public class ToonPostSettings
    {
        public RenderPassEvent renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;

        // Параметры, похожие на Custom/TOON_LIT
        [Header("Toon Light/Shadow")]
        public Color shadowColor    = Color.black;
        [Range(0, 1f)] public float shadowStrength = 1.0f;
        [Range(0, 1f)] public float toonThreshold  = 0.5f;
        [Range(0, 0.5f)] public float toonEdgeWidth = 0.1f;
        [Range(0, 1f)] public float toonIntensity = 1.0f;

        [Header("Depth & Contrast")]
        [Min(0.1f)] public float toonDepthMax = 50.0f;      // на какой дистанции toon ослабевает
        [Range(0.5f, 2f)] public float toonContrast = 1.2f; // S-кривая для toon-результата
        
        [Header("Depth Color Shift")]
        public Color depthTintNear  = Color.white;
        public Color depthTintFar   = new Color(0.8f, 0.9f, 1.1f, 1f);
        [Range(0f, 1f)] public float depthTintStrength = 0.5f;
    }

    class ToonPostPass : ScriptableRenderPass
    {
        private readonly Material         _material;
        private readonly ToonPostSettings _settings;

        // id параметров шейдера
        private static readonly int _ShadowColorID    = Shader.PropertyToID("_ShadowColor");
        private static readonly int _ShadowStrengthID = Shader.PropertyToID("_ShadowStrength");
        private static readonly int _ToonThresholdID  = Shader.PropertyToID("_ToonThreshold");
        private static readonly int _ToonEdgeWidthID  = Shader.PropertyToID("_ToonEdgeWidth");
        private static readonly int _ToonIntensityID  = Shader.PropertyToID("_ToonIntensity");
        private static readonly int _ToonDepthMaxID   = Shader.PropertyToID("_ToonDepthMax");
        private static readonly int _ToonContrastID   = Shader.PropertyToID("_ToonContrast");
        private static readonly int _DepthTintNearID     = Shader.PropertyToID("_DepthTintNear");
        private static readonly int _DepthTintFarID      = Shader.PropertyToID("_DepthTintFar");
        private static readonly int _DepthTintStrengthID = Shader.PropertyToID("_DepthTintStrength");

        const string k_ToonPassName  = "ToonPost_Toon";
        const string k_CopyPassName  = "ToonPost_CopyBack";
        const string k_TextureName   = "_ToonPostTex";
        

        public ToonPostPass(Material material, ToonPostSettings settings)
        {
            _material  = material;
            _settings  = settings;
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            if (_material == null)
                return;

            UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();

            // как в Blur — не трогаем прямой бэкбуфер
            if (resourceData.isActiveTargetBackBuffer)
                return;

            TextureHandle srcCamColor = resourceData.activeColorTexture;
            if (!srcCamColor.IsValid())
                return;

            var desc = srcCamColor.GetDescriptor(renderGraph);
            desc.name            = k_TextureName;
            desc.depthBufferBits = 0;

            TextureHandle dst = renderGraph.CreateTexture(desc);
            if (!dst.IsValid())
                return;

            // --- прокидываем настройки в материал ---
            _material.SetColor(_ShadowColorID,    _settings.shadowColor);
            _material.SetFloat(_ShadowStrengthID, _settings.shadowStrength);
            _material.SetFloat(_ToonThresholdID,  _settings.toonThreshold);
            _material.SetFloat(_ToonEdgeWidthID,  _settings.toonEdgeWidth);
            _material.SetFloat(_ToonIntensityID,  _settings.toonIntensity);

            _material.SetFloat(_ToonDepthMaxID,   _settings.toonDepthMax);
            _material.SetFloat(_ToonContrastID,   _settings.toonContrast);
            
            _material.SetColor(_DepthTintNearID,  _settings.depthTintNear);
            _material.SetColor(_DepthTintFarID,   _settings.depthTintFar);
            _material.SetFloat(_DepthTintStrengthID, _settings.depthTintStrength);

            // 1) toon-пост: cameraColor -> dst (pass 0)
            var toonParams = new RenderGraphUtils.BlitMaterialParameters(
                srcCamColor,
                dst,
                _material,
                0
            );
            renderGraph.AddBlitPass(toonParams, k_ToonPassName);

            // 2) копия обратно: dst -> cameraColor (pass 1)
            var copyParams = new RenderGraphUtils.BlitMaterialParameters(
                dst,
                srcCamColor,
                _material,
                1
            );
            renderGraph.AddBlitPass(copyParams, k_CopyPassName);
        }
    }

    public ToonPostSettings settings = new ToonPostSettings();

    [SerializeField] private Shader toonPostShader;

    private Material     _material;
    private ToonPostPass _pass;

    public override void Create()
    {
        if (toonPostShader == null)
            toonPostShader = Shader.Find("Hidden/ToonPost");

        if (toonPostShader == null)
        {
            Debug.LogError("ToonPostFeature: shader 'Hidden/ToonPost' not found");
            return;
        }

        _material = CoreUtils.CreateEngineMaterial(toonPostShader);
        _pass = new ToonPostPass(_material, settings)
        {
            renderPassEvent = settings.renderPassEvent
        };
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (_material == null || _pass == null)
            return;

        if (renderingData.cameraData.cameraType != CameraType.Game)
            return;

        renderer.EnqueuePass(_pass);
    }

    protected override void Dispose(bool disposing)
    {
        if (!disposing)
            return;

        if (_material != null)
        {
            CoreUtils.Destroy(_material);
            _material = null;
        }
    }
}
