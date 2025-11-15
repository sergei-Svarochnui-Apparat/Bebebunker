Shader "Custom/NewSurfaceShader"
{
    Properties
    {
        _BaseMap ("Base Map", 2D)   = "white" {}
        _BaseColor ("Base Color", Color) = (1,1,1,1)
        
        _ShadowColor   ("Shadow Color", Color) = (0,0,0,1)
        _ShadowStrength("Shadow Strength", Range(0,1)) = 1.0
        
        _ToonThreshold ("Toon Threshold", Range(0,1)) = 0.5
        _ToonEdgeWidth ("Toon Edge Width", Range(0,0.5)) = 0.1
    }
    SubShader
    {
        Tags
        {
            "RenderType"="Opaque"
            "Queue"="Geometry"
            "RenderPipeline"="UniversalRenderPipeline"
        }
        LOD 100
        
        Pass
        {
            Name "ForwardLit"
            Tags {"LightMode"="UniversalForward"}
            
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX
            #pragma multi_compile _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION; 
                float3 normalOS : NORMAL;  
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _ShadowColor;
                float  _ShadowStrength;
                float  _ToonThreshold;
                float  _ToonEdgeWidth;
            CBUFFER_END

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            Varyings vert (Attributes IN)
            {
                Varyings OUT;

                float3 positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionWS = positionWS;
                OUT.positionCS = TransformWorldToHClip(positionWS);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.uv = IN.uv;

                return OUT;
                
            }

            half3 ToonLight(Light light, half3 albedo, half3 normalWS)
            {
                half NdotL = saturate(dot(normalWS, light.direction));
                half lightTerm = NdotL * light.shadowAttenuation;
                
                half edge0 = saturate(_ToonThreshold - _ToonEdgeWidth);
                half edge1 = saturate(_ToonThreshold + _ToonEdgeWidth);

                half smoothMask = smoothstep(edge0, edge1, lightTerm);
                
                half3 litColor = albedo * light.color.rgb;
                half3 toonShadowColor = albedo * _ShadowColor.rgb;
                
                half shadowInfluence = _ShadowStrength; 
                half mixFactor = lerp(1.0h, smoothMask, shadowInfluence);
                
                return lerp(toonShadowColor, litColor, mixFactor);
            }

            half4 frag (Varyings IN) : SV_Target
            {
                half4 baseTex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv);
                half3 albedo  = baseTex.rgb * _BaseColor.rgb;

                half3 normalWS = normalize(IN.normalWS);

                half3 finalColor = 0;
                
                float4 shadowCoord = TransformWorldToShadowCoord(IN.positionWS);
                Light mainLight = GetMainLight(shadowCoord);
                finalColor += ToonLight(mainLight, albedo, normalWS);
                
                #ifdef _ADDITIONAL_LIGHTS
                uint addCount = GetAdditionalLightsCount();
                half4 shadowMask = half4(1, 1, 1, 1);
                for (uint i = 0u; i < addCount; i++)
                {
                    Light addLight = GetAdditionalLight(i, IN.positionWS, shadowMask);
                    finalColor += ToonLight(addLight, albedo, normalWS);
                }
                #endif
                
                return half4(finalColor, 1.0);
            }
            
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZWrite On
            ZTest LEqual
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment
            
            #pragma multi_compile_instancing
            
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"

            ENDHLSL
        }
    }
}
