Shader "Hidden/ToonPost"
{
    Properties
    {
        _ShadowColor ("Shadow Color", Color) = (0,0,0,1)
        _ShadowStrength ("Shadow Strength", Range(0,1)) = 1.0
        _ToonThreshold ("Toon Threshold", Range(0,1))  = 0.5
        _ToonEdgeWidth ("Toon Edge Width", Range(0,0.5)) = 0.1
        
        _ToonIntensity ("Toon Intensity", Range(0,1))  = 1.0
    }

    HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _ShadowColor;
            float _ShadowStrength;
            float _ToonThreshold;
            float _ToonEdgeWidth;
            float _ToonIntensity;
        CBUFFER_END
        
        float4 ToonFrag(Varyings input) : SV_Target
        {
            float3 col = SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, input.texcoord).rgb;
            
            float lum = dot(col, float3(0.299, 0.587, 0.114)); 
            
            float edge = max(_ToonEdgeWidth, 0.001);
            float rawShadowMask = 1.0 - smoothstep(_ToonThreshold - edge, _ToonThreshold + edge, lum);
            float rawLightMask  = 1.0 - rawShadowMask;
            
            float shadowAmount = saturate(rawShadowMask * _ShadowStrength * 2.0);
            
            float3 pureShadow = _ShadowColor.rgb;
            float3 coolTint = float3(0.85, 0.9, 1.1); 
            pureShadow *= coolTint;
            
            float3 shadowColor = lerp(col, pureShadow, shadowAmount);
            
            float3 litDir = (lum > 0.0) ? (col / max(lum, 1e-3)) : col;
            
            float midLevel = 0.6;
            float highLevel = 1.0;
            float bandLum = (lum < 0.7) ? midLevel : highLevel;
            
            float3 warmTint = float3(1.05, 1.0, 0.9); 
            float3 bandLit = litDir * bandLum * warmTint;
            
            float3 gray = lum.xxx;
            float  satBoost = 1.3;
            float3 stylizedLight = lerp(gray, bandLit, satBoost);
            
            float highlightThreshold = 0.85;
            float highlightEdge = 0.05;
            float highlightMask = smoothstep(highlightThreshold, highlightThreshold + highlightEdge, lum);

            float highlightBoost = 1.3;
            float3 highlightColor = stylizedLight * highlightBoost;
            
            float3 lightColor = lerp(stylizedLight, highlightColor, highlightMask);
            
            float3 baseToon = rawShadowMask * shadowColor + rawLightMask * lightColor;
            
            float3 result = lerp(col, baseToon, _ToonIntensity);

            return float4(result, 1.0);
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
