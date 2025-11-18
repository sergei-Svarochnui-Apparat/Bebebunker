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
        public Color shadowColor    = Color.black;
        [Range(0, 1f)] public float shadowStrength = 1.0f;
        [Range(0, 1f)] public float toonThreshold  = 0.5f;
        [Range(0, 0.5f)] public float toonEdgeWidth = 0.1f;
        [Range(0, 1f)] public float toonIntensity = 1.0f;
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

            // прокидываем настройки в материал
            _material.SetColor(_ShadowColorID,    _settings.shadowColor);
            _material.SetFloat(_ShadowStrengthID, _settings.shadowStrength);
            _material.SetFloat(_ToonThresholdID,  _settings.toonThreshold);
            _material.SetFloat(_ToonEdgeWidthID,  _settings.toonEdgeWidth);
            _material.SetFloat(_ToonIntensityID,  _settings.toonIntensity);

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
