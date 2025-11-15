using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;

public class BlueTintRendererFeature : ScriptableRendererFeature
{
    [Serializable]
    public class Settings
    {
        public Shader shader;
        public Color tintColor = new Color(0.2f, 0.2f, 2.0f, 1f); // Делаем эффект жёстко синим, чтобы точно было видно
        public RenderPassEvent injectionPoint = RenderPassEvent.BeforeRenderingPostProcessing;
    }

    [Header("Blue Tint Settings")]
    public Settings settings = new Settings();

    Material _material;
    BlueTintPass _pass;
    internal static readonly int TintColorId = Shader.PropertyToID("_TintColor");

    // ---------------- ВНУТРЕННИЙ PASS ----------------
    class BlueTintPass : ScriptableRenderPass
    {
        readonly BlueTintRendererFeature _feature;

        // описание промежуточной текстуры (как в официальном Desaturate примере)
        RenderTextureDescriptor _intermediateDescriptor;
        const string IntermediateTexName = "BlueTint_Intermediate";

        public BlueTintPass(BlueTintRendererFeature feature)
        {
            _feature = feature;

            _intermediateDescriptor = new RenderTextureDescriptor(
                Screen.width,
                Screen.height,
                RenderTextureFormat.Default,
                0
            );

            // классический injection-поинт берём из настроек
            renderPassEvent = feature.settings.injectionPoint;

            // говорим URP, что нам нужен цвет
            ConfigureInput(ScriptableRenderPassInput.Color);
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameContext)
        {
            // если материал не создан — выходим
            if (_feature._material == null)
                return;

            const string passName = "BlueTint RenderGraph Pass";

            // данные камеры и ресурсов кадра (по доке)
            UniversalCameraData cameraData = frameContext.Get<UniversalCameraData>();
            UniversalResourceData resourceData = frameContext.Get<UniversalResourceData>();

            // настраиваем дескриптор под текущий размер таргета камеры
            _intermediateDescriptor.width  = cameraData.cameraTargetDescriptor.width;
            _intermediateDescriptor.height = cameraData.cameraTargetDescriptor.height;
            _intermediateDescriptor.msaaSamples   = 1;
            _intermediateDescriptor.depthBufferBits = 0;

            // активный цвет камеры
            TextureHandle srcCamColor = resourceData.activeColorTexture;
            if (!srcCamColor.IsValid())
                return;

            // создаём временную текстуру в RenderGraph
            TextureHandle dst = UniversalRenderer.CreateRenderGraphTexture(
                renderGraph,
                _intermediateDescriptor,
                IntermediateTexName,
                false
            );

            // обновляем цвет в материале
            _feature._material.SetColor(TintColorId, _feature.settings.tintColor);

            // 1) камеру → временный RT с нашим BlueTint-материалом
            var blitToParams = new RenderGraphUtils.BlitMaterialParameters(
                srcCamColor,
                dst,
                _feature._material,
                0
            );
            renderGraph.AddBlitPass(blitToParams, passName);

            // 2) временный RT → обратно в камеру обычным Blitter-материалом
            var blitBackParams = new RenderGraphUtils.BlitMaterialParameters(
                dst,
                srcCamColor,
                Blitter.GetBlitMaterial(_intermediateDescriptor.dimension),
                0
            );
            renderGraph.AddBlitPass(blitBackParams, passName);
        }
    }

    // ---------------- ЖИЗНЕННЫЙ ЦИКЛ FEATURE ----------------

    public override void Create()
    {
        if (settings.shader == null)
        {
            Debug.LogError("BlueTintRendererFeature: назначь Shader в инспекторе.");
            return;
        }

        if (_material != null)
            CoreUtils.Destroy(_material);

        _material = CoreUtils.CreateEngineMaterial(settings.shader);
        _pass     = new BlueTintPass(this);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (_pass == null || _material == null)
            return;

        // только игровая камера, без SceneView
        if (renderingData.cameraData.cameraType != CameraType.Game)
            return;

        renderer.EnqueuePass(_pass);
    }

    protected override void Dispose(bool disposing)
    {
        if (_material != null)
        {
            CoreUtils.Destroy(_material);
            _material = null;
        }
    }
}
