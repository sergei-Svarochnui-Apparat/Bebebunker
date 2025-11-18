Shader "Hidden/ToonPost"
{
    Properties
    {
        _ShadowColor    ("Shadow Color", Color)           = (0,0,0,1)
        _ShadowStrength ("Shadow Strength", Range(0,1))   = 1.0
        _ToonThreshold  ("Toon Threshold", Range(0,1))    = 0.5
        _ToonEdgeWidth  ("Toon Edge Width", Range(0,0.5)) = 0.1

        _ToonIntensity  ("Toon Intensity", Range(0,1))    = 1.0

        // Новые крутилки
        _ToonDepthMax   ("Toon Max Distance", Float)      = 50.0   // насколько далеко действует максимум тона
        _ToonContrast   ("Toon Contrast", Range(0.5,2))   = 1.2    // S-кривая для toon-результата
        
        _DepthTintNear  ("Depth Tint Near", Color)        = (1,1,1,1)
        _DepthTintFar   ("Depth Tint Far",  Color)        = (0.8,0.9,1.1,1)
        _DepthTintStrength ("Depth Tint Strength", Range(0,1)) = 0.5
    }

    HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _ShadowColor;
            float  _ShadowStrength;
            float  _ToonThreshold;
            float  _ToonEdgeWidth;
            float  _ToonIntensity;

            float  _ToonDepthMax;
            float  _ToonContrast;

            float4 _DepthTintNear;
            float4 _DepthTintFar;
            float  _DepthTintStrength;
        CBUFFER_END

        float4 ToonFrag(Varyings input) : SV_Target
        {
            float3 col = SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, input.texcoord).rgb;
            

            float lum = dot(col, float3(0.299, 0.587, 0.114));

            float edge = max(_ToonEdgeWidth, 0.001);
            float rawShadowMask = 1.0 - smoothstep(_ToonThreshold - edge,
                                                   _ToonThreshold + edge,
                                                   lum);
            float rawLightMask  = 1.0 - rawShadowMask;

            float shadowAmount = saturate(rawShadowMask * _ShadowStrength * 2.0);

            float3 pureShadow = _ShadowColor.rgb;
            float3 coolTint   = float3(0.85, 0.9, 1.1);
            pureShadow *= coolTint;

            float3 shadowColor = lerp(col, pureShadow, shadowAmount);

            float3 litDir = (lum > 0.0) ? (col / max(lum, 1e-3)) : col;

            float midLevel  = 0.6;
            float highLevel = 1.0;
            float bandLum   = (lum < 0.7) ? midLevel : highLevel;

            float3 warmTint = float3(1.05, 1.0, 0.9);
            float3 bandLit  = litDir * bandLum * warmTint;

            float3 gray     = lum.xxx;
            float  satBoost = 1.3;
            float3 stylizedLight = lerp(gray, bandLit, satBoost);

            float highlightThreshold = 0.85;
            float highlightEdge      = 0.05;
            float highlightMask = smoothstep(highlightThreshold,
                                             highlightThreshold + highlightEdge,
                                             lum);

            float highlightBoost = 1.3;
            float3 highlightColor = stylizedLight * highlightBoost;

            float3 lightColor = lerp(stylizedLight, highlightColor, highlightMask);

            float3 baseToon = rawShadowMask * shadowColor + rawLightMask * lightColor;

            // --- 1.3. КОНТРАСТ / GAMMA FIX ДЛЯ TOON-ЦВЕТА ---

            float3 toonCol = baseToon;

            // считаем яркость toon-результата
            float lt = dot(toonCol, float3(0.299, 0.587, 0.114));
            float mid = 0.5;
            float c   = _ToonContrast;               

            float ltC = saturate((lt - mid) * c + mid);
            
            float3 dir = (lt > 1e-3) ? (toonCol / lt) : toonCol;
            toonCol = dir * ltC;

            // --- 1.1. DEPTH-AWARE TOON ---

            // читаем глубину сцены
            float rawDepth    = SampleSceneDepth(input.texcoord);
            float linearDepth = LinearEyeDepth(rawDepth, _ZBufferParams);

            // 0 = близко, 1 = дальше ToonDepthMax
            float depth01 = saturate(linearDepth / max(_ToonDepthMax, 0.001));

            // ближе к камере — сильнее toon, дальше — слабее
            float depthIntensity = lerp(1.0, 0.5, depth01);

            float finalIntensity = _ToonIntensity * depthIntensity;

            // финальный микс: оригинал ↔ toon
            float3 result = lerp(col, toonCol, finalIntensity);
            float3 depthTint = lerp(_DepthTintNear.rgb, _DepthTintFar.rgb, depth01);
            float3 tinted = result * depthTint;
            float3 finalColor = lerp(result, tinted, _DepthTintStrength);
            return float4(finalColor, 1.0);
        }

        float4 CopyFrag(Varyings input) : SV_Target
        {
            float3 col = SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, input.texcoord).rgb;
            return float4(col, 1);
        }
    ENDHLSL

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalRenderPipeline" }
        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Name "ToonPost"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment ToonFrag
            ENDHLSL
        }

        Pass
        {
            Name "ToonCopy"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment CopyFrag
            ENDHLSL
        }
    }
}
