using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class MyCustomPass : ScriptableRenderPass
{
    class PassData
    {
        public Color clearColor;
    }
    
    private Color _clearColor;


    public MyCustomPass(MyFeature.Settings settings)
    {
        UpdateSettings(settings);
    }
    
    public void UpdateSettings(MyFeature.Settings settings)
    {
        _clearColor = settings.clearColor;
        renderPassEvent = settings.passEvent;  
    }

    public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameContext)
    {
        const string passName = "Fullscreen Clear Pass";

        // Регистрируем raster-пасс и создаём PassData
        using var builder = renderGraph.AddRasterRenderPass<PassData>(passName, out var passData);

        // Берём у URP ресурс "активный цветовой буфер" (текущий кадр)
        var urpRes = frameContext.Get<UniversalResourceData>();

        // Заполняем данные
        passData.clearColor = _clearColor;

        // Говорим: в этом пассе мы ПИШЕМ в активный цветовой буфер
        builder.SetRenderAttachment(urpRes.activeColorTexture, 0);

        // Определяем, какую функцию рендера вызвать
        builder.SetRenderFunc(static (PassData data, RasterGraphContext ctx) =>
        {
            // Здесь нет текстур, просто очищаем цветовой буфер
            // depthClear = false, colorClear = true
            ctx.cmd.ClearRenderTarget(
                clearDepth: false,
                clearColor: true,
                backgroundColor: data.clearColor
            );
        });
    }
    
}
