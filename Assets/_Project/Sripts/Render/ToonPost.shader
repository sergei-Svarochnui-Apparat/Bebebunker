Shader "Hidden/ToonPost"
{
    Properties
    {
        // Настройки, похожие на твой Custom/TOON_LIT
        _ShadowColor    ("Shadow Color", Color)         = (0,0,0,1)
        _ShadowStrength ("Shadow Strength", Range(0,1)) = 1.0
        _ToonThreshold  ("Toon Threshold", Range(0,1))  = 0.5
        _ToonEdgeWidth  ("Toon Edge Width", Range(0,0.5)) = 0.1

        // Доп. крутилка — сила пост-эффекта
        _ToonIntensity  ("Toon Intensity", Range(0,1))  = 1.0
    }

    HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _ShadowColor;
            float  _ShadowStrength;
            float  _ToonThreshold;
            float  _ToonEdgeWidth;
            float  _ToonIntensity;
        CBUFFER_END

        // Toon-пост: финальная картинка -> стилизуем тени
        float4 ToonFrag(Varyings input) : SV_Target
        {
            // финальный кадр со всеми тенями
            float3 col = SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, input.texcoord).rgb;

            // 1) яркость
            float lum = dot(col, float3(0.299, 0.587, 0.114)); // 0..1

            // 2) базовая маска тени вокруг порога (_ToonThreshold)
            float edge = max(_ToonEdgeWidth, 0.001);
            float rawShadowMask = 1.0 - smoothstep(_ToonThreshold - edge, _ToonThreshold + edge, lum);
            float rawLightMask  = 1.0 - rawShadowMask;

            // 3) глубина тьмы: чем ниже lum, тем сильнее тень
            float depthFactor   = saturate((_ToonThreshold - lum) / max(_ToonThreshold, 1e-3));
            float shadowAmount  = rawShadowMask * depthFactor * _ShadowStrength;

            // --- ТЕНИ: холодные / насыщенные ---
            float3 pureShadow = _ShadowColor.rgb;
            float3 coolTint = float3(0.85, 0.9, 1.1); // немного в холодный синий
            pureShadow *= coolTint;

            // чем сильнее shadowAmount, тем ближе к shadowBase
            float3 shadowColor = lerp(col, pureShadow, shadowAmount);

            // --- СВЕТ: тёплый / плашечный ---
            // оттенок (направление цвета)
            float3 litDir = (lum > 0.0) ? (col / max(lum, 1e-3)) : col;

            // две ступени света: средний и хайлайт
            float midLevel   = 0.6;
            float highLevel  = 1.0;
            float bandLum    = (lum < 0.7) ? midLevel : highLevel;

            // тёплый свет
            float3 warmTint = float3(1.05, 1.0, 0.9); // лёгкий жёлтый
            float3 bandLit  = litDir * bandLum * warmTint;

            // немного усиливаем насыщенность светлых участков
            float3 gray      = lum.xxx;
            float  satBoost  = 1.3;
            float3 stylizedLight = lerp(gray, bandLit, satBoost);

            // --- ХАЙЛАЙТЫ ---
            float highlightThreshold = 0.85;
            float highlightEdge      = 0.05;
            float highlightMask = smoothstep(highlightThreshold, highlightThreshold + highlightEdge, lum);

            float highlightBoost = 1.3;
            float3 highlightColor = stylizedLight * highlightBoost;

            // смесь обычного света и хайлайта
            float3 lightColor = lerp(stylizedLight, highlightColor, highlightMask);

            // --- СБОРКА TOON-ЦВЕТА ---
            float3 baseToon = rawShadowMask * shadowColor + rawLightMask * lightColor;

            // --- СМЕШИВАЕМ С ОРИГИНАЛОМ ПО ИНТЕНСИВНОСТИ ---
            float3 result = lerp(col, baseToon, _ToonIntensity);

            return float4(result, 1.0);
        }



        // PASS 1 — простая копия без изменений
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

        // Pass 0 — toon
        Pass
        {
            Name "ToonPost"
            HLSLPROGRAM
            #pragma vertex   Vert
            #pragma fragment ToonFrag
            ENDHLSL
        }

        // Pass 1 — copy
        Pass
        {
            Name "ToonCopy"
            HLSLPROGRAM
            #pragma vertex   Vert
            #pragma fragment CopyFrag
            ENDHLSL
        }
    }
}
