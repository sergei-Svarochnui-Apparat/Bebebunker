Shader "Custom/Simple-Dimple lit"
{
    Properties
    {
        [NoScaleOffset] _BaseMap ("Base Map", 2D)   = "white" {}
        _BaseColor  ("Base Color", Color) = (1,1,1,1)
        
        _ShadowColor    ("Shadow Color", Color) = (0,0,0,1)
        _ShadowStrength ("Shadow Strength", Range(0,1))   = 1.0
        
        [Normal] [NoScaleOffset] _NormalMap ("Normal Map", 2D) = "bump" {}
        _NormalScale ("Normal Scale", Range(0,2)) = 1.0

        _Cull ("Cull Mode", Float) = 2 // чтобы DepthNormals не ругался: 0 Off,1 Front,2 Back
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
            Tags { "LightMode"="UniversalForward" }
            
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex   vert
            #pragma fragment frag

            // --- ключевые ключевые слова освещения ---
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION; 
                float3 normalOS   : NORMAL;  
                float2 uv         : TEXCOORD0;
                float4 tangentOS  : TANGENT;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float2 uv         : TEXCOORD2;
                float3 tangentWS  : TEXCOORD3;
                float  tangentSign: TEXCOORD4;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _ShadowColor;
                float  _ShadowStrength;
                float  _NormalScale;
            CBUFFER_END

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            TEXTURE2D(_NormalMap);
            SAMPLER(sampler_NormalMap);

            Varyings vert (Attributes IN)
            {
                Varyings OUT;

                float3 positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionWS    = positionWS;
                OUT.positionCS    = TransformWorldToHClip(positionWS);

                OUT.normalWS   = TransformObjectToWorldNormal(IN.normalOS);
                OUT.tangentWS  = TransformObjectToWorldDir(IN.tangentOS.xyz);
                OUT.tangentSign = IN.tangentOS.w * GetOddNegativeScale();

                OUT.uv = IN.uv;
                
                return OUT;
            }

            // ---------- ГЛАВНЫЙ СВЕТ (без toon-порога) ----------
            float3 ShadeMain(Light light, float3 albedo, float3 normalWS)
            {
                float NdotL     = saturate(dot(normalWS, light.direction));

                // то, что раньше шло в smoothstep, оставляем как есть
                float lightTerm = NdotL * light.shadowAttenuation; // уже мягкая тень

                // лит и цветная тень – как раньше
                float3 litColor        = albedo * light.color.rgb;
                float3 shadowTintColor = albedo * _ShadowColor.rgb;

                float shadowInfluence = _ShadowStrength;

                // раньше: smoothMask через smoothstep(ToonThreshold, EdgeWidth)
                // теперь: просто используем сам lightTerm
                float smoothMask = lightTerm;

                float mixFactor = lerp(1.0, smoothMask, shadowInfluence);

                return lerp(shadowTintColor, litColor, mixFactor);
            }

            // ---------- ДОПОЛНИТЕЛЬНЫЕ СВЕТА (без toon-порога) ----------
            float3 ShadeAdditional(Light light, float3 albedo, float3 normalWS)
            {
                float NdotL = saturate(dot(normalWS, light.direction));

                // учитываем и N·L, и тень
                float lightTerm = NdotL * light.shadowAttenuation;

                float3 litColor        = albedo * light.color.rgb;
                float3 shadowTintColor = albedo * _ShadowColor.rgb;

                float shadowInfluence = _ShadowStrength;

                float smoothMask = lightTerm;
                float mixFactor  = lerp(1.0, smoothMask, shadowInfluence);

                float3 shaded = lerp(shadowTintColor, litColor, mixFactor);

                // расстояние только как аттенюатор яркости
                float attenuation = light.distanceAttenuation;

                return shaded * attenuation;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                // --------- Albedo ----------
                half4 baseTex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv);
                float3 albedo = baseTex.rgb * _BaseColor.rgb;
                
                // --------- Normal Map (TBN) ----------
                half4 normalTex = SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, IN.uv);
                half3 normalTS  = UnpackNormalScale(normalTex, _NormalScale);
                
                float3 T = normalize(IN.tangentWS);
                float3 N = normalize(IN.normalWS);
                float3 B = normalize(cross(N, T)) * IN.tangentSign;

                float3x3 TBN    = float3x3(T, B, N);
                float3 normalWS = normalize(mul(normalTS, TBN));

                float3 finalColor = 0;

                // --------- MAIN LIGHT ----------
                float4 shadowCoord = TransformWorldToShadowCoord(IN.positionWS);
                Light mainLight    = GetMainLight(shadowCoord);
                finalColor        += ShadeMain(mainLight, albedo, normalWS);

                // --------- ADDITIONAL LIGHTS ----------
            #if defined(_ADDITIONAL_LIGHTS)
                uint  addCount   = GetAdditionalLightsCount();
                half4 shadowMask = half4(1,1,1,1);
                for (uint i = 0u; i < addCount; i++)
                {
                    Light addLight = GetAdditionalLight(i, IN.positionWS, shadowMask);
                    finalColor    += ShadeAdditional(addLight, albedo, normalWS);
                }
            #endif
                
                return half4(finalColor, 1.0);
            }
            
            ENDHLSL
        }

        // ---------- SHADOW CASTER ----------
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }

            ZWrite On
            ZTest  LEqual
            ColorMask 0
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex   ShadowPassVertex
            #pragma fragment ShadowPassFragment
            
            #pragma multi_compile_instancing
            
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"

            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            ZWrite On
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 2.0

            #pragma vertex DepthNormalsVertex
            #pragma fragment DepthNormalsFragment

            #pragma shader_feature_local _ALPHATEST_ON
            #pragma shader_feature_local _NORMALMAP
            #pragma shader_feature_local _GLOSSINESS_FROM_BASE_ALPHA
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitDepthNormalsPass.hlsl"
            ENDHLSL
        }
    }
}
