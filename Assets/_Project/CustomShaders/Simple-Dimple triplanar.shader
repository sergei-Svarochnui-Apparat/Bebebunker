Shader "Custom/Simple-Dimple lit TriplanarLayers Advanced"
{
    Properties
    {
        // ===================== LAYER 1 =====================
        [NoScaleOffset] _BaseMap      ("[L1] Base Map (Albedo)", 2D)   = "white" {}
        _BaseColor                     ("[L1] Base Color Tint", Color)  = (1,1,1,1)
        
        [Normal][NoScaleOffset] _NormalMap ("[L1] Normal Map", 2D)      = "bump" {}
        _NormalScale                     ("[L1] Normal Intensity", Range(0,2))  = 1.0

        [NoScaleOffset] _HeightMap      ("[L1] Height Map", 2D)         = "black" {}

        _Layer1Tiling   ("[L1] Triplanar Tiling Mul", Float)            = 1.0
        _Layer1Rotation ("[L1] Rotation (deg)", Range(0,360))           = 0.0

        // ===================== LAYER 2 =====================
        [NoScaleOffset] _BaseMap2     ("[L2] Base Map (Albedo)", 2D)    = "white" {}
        _BaseColor2                    ("[L2] Base Color Tint", Color)   = (1,1,1,1)
        
        [Normal][NoScaleOffset] _NormalMap2 ("[L2] Normal Map", 2D)     = "bump" {}
        _NormalScale2                   ("[L2] Normal Intensity", Range(0,2)) = 1.0

        [NoScaleOffset] _HeightMap2    ("[L2] Height Map", 2D)          = "black" {}

        _Layer2Tiling   ("[L2] Triplanar Tiling Mul", Float)            = 1.0
        _Layer2Rotation ("[L2] Rotation (deg)", Range(0,360))           = 0.0

        // ===================== LAYERS BLEND =====================
        _LayerBlend         ("[BLEND] Layer 2 Amount", Range(0,1))              = 0.0
        _LayerHeightBlend   ("[BLEND] Axis Height Influence (Safe)", Range(0,1))= 0.5

        // ===================== TRIPLANAR (GLOBAL) =====================
        _TriplanarScale      ("[TRIPLANAR] Base Tiling (World Scale)", Float)   = 1.0
        _TriplanarBlendSharp ("[TRIPLANAR] Axis Sharpness", Range(1,8))         = 2.0

        // ===================== FBM NOISE FOR LAYER 2 =====================
        _NoiseScale        ("[NOISE] Base Frequency (World)", Float)    = 1.0
        _NoiseOctaves      ("[NOISE] Octaves", Range(1,8))              = 4.0
        _NoisePersistence  ("[NOISE] Persistence (Gain)", Range(0,1))   = 0.5
        _NoiseLacunarity   ("[NOISE] Lacunarity", Range(1,4))           = 2.0
        _NoiseIntensity    ("[NOISE] Influence On L2", Range(0,1))      = 1.0

        // ===================== VERTICAL MOSS GROWTH (Y) =====================
        _GradMinY          ("[GRAD] Bottom World Y", Float)             = 0.0
        _GradMaxY          ("[GRAD] Top World Y", Float)                = 5.0
        _MossAmount        ("[GRAD] Moss Coverage (0=top line,1=full)", Range(0,1)) = 1.0

        // ===================== SHADOWS / TINT =====================
        _ShadowColor    ("[SHADOW] Color Tint", Color)      = (0,0,0,1)
        _ShadowStrength ("[SHADOW] Strength", Range(0,1))   = 1.0

        // ===================== OTHER =====================
        _Cull ("[OTHER] Cull Mode", Float) = 2 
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

            #define PI 3.14159265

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
                // Layer 1
                float4 _BaseColor;
                float  _NormalScale;
                float  _Layer1Tiling;
                float  _Layer1Rotation;

                // Layer 2
                float4 _BaseColor2;
                float  _NormalScale2;
                float  _Layer2Tiling;
                float  _Layer2Rotation;

                // Layer blend
                float  _LayerBlend;
                float  _LayerHeightBlend;

                // Triplanar
                float  _TriplanarScale;
                float  _TriplanarBlendSharp;

                // Noise (fBM)
                float  _NoiseScale;
                float  _NoiseIntensity;
                float  _NoiseOctaves;
                float  _NoisePersistence;
                float  _NoiseLacunarity;

                // Vertical moss growth
                float  _GradMinY;
                float  _GradMaxY;
                float  _MossAmount;

                // Shadow tint
                float4 _ShadowColor;
                float  _ShadowStrength;

                float  _Cull;
            CBUFFER_END

            // -------- TEXTURES --------
            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            TEXTURE2D(_NormalMap);
            SAMPLER(sampler_NormalMap);

            TEXTURE2D(_HeightMap);
            SAMPLER(sampler_HeightMap);

            TEXTURE2D(_BaseMap2);
            SAMPLER(sampler_BaseMap2);

            TEXTURE2D(_NormalMap2);
            SAMPLER(sampler_NormalMap2);

            TEXTURE2D(_HeightMap2);
            SAMPLER(sampler_HeightMap2);

            // =======================================
            // ВЕРШИНЫ
            // =======================================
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

            // =======================================
            // ОСВЕЩЕНИЕ
            // =======================================
            float3 ShadeMain(Light light, float3 albedo, float3 normalWS)
            {
                float NdotL     = saturate(dot(normalWS, light.direction));
                float lightTerm = NdotL * light.shadowAttenuation;

                float3 litColor        = albedo * light.color.rgb;
                float3 shadowTintColor = albedo * _ShadowColor.rgb;

                float shadowInfluence = _ShadowStrength;
                float smoothMask      = lightTerm;

                float mixFactor = lerp(1.0, smoothMask, shadowInfluence);

                return lerp(shadowTintColor, litColor, mixFactor);
            }

            float3 ShadeAdditional(Light light, float3 albedo, float3 normalWS)
            {
                float NdotL     = saturate(dot(normalWS, light.direction));
                float lightTerm = NdotL * light.shadowAttenuation;

                float3 litColor        = albedo * light.color.rgb;
                float3 shadowTintColor = albedo * _ShadowColor.rgb;

                float shadowInfluence = _ShadowStrength;
                float smoothMask      = lightTerm;
                float mixFactor       = lerp(1.0, smoothMask, shadowInfluence);

                float3 shaded = lerp(shadowTintColor, litColor, mixFactor);

                float attenuation = light.distanceAttenuation;

                return shaded * attenuation;
            }

            // =======================================
            // ТРИПЛАНАР
            // =======================================
            float3 GetTriplanarWeights(float3 n, float sharp)
            {
                float3 an = abs(n);
                float3 w  = pow(an, sharp);
                float sum = w.x + w.y + w.z + 1e-5;
                return w / sum;
            }

            float2 Rotate2D(float2 uv, float angleRad)
            {
                float s = sin(angleRad);
                float c = cos(angleRad);
                float2x2 m = float2x2(c, -s, s, c);
                return mul(m, uv);
            }

            void SampleTriplanarSet(
                float3 positionWS,
                float3 baseNormalWS,
                float  baseTriplanarScale,
                float  layerTiling,
                float  layerRotationDeg,
                float  normalScale,
                TEXTURE2D_PARAM(baseTex, baseSampler),
                TEXTURE2D_PARAM(normalTex, normalSampler),
                TEXTURE2D_PARAM(heightTex, heightSampler),
                float4 baseColor,
                out float3 outAlbedo,
                out float3 outNormalWS,
                out float  outHeight)
            {
                float3 nWS = normalize(baseNormalWS);
                float3 weights = GetTriplanarWeights(nWS, _TriplanarBlendSharp);

                float angleRad = layerRotationDeg * (PI / 180.0);
                float3 coord   = positionWS * (baseTriplanarScale * layerTiling);

                float2 uvX = coord.zy;
                float2 uvY = coord.xz;
                float2 uvZ = coord.xy;

                uvX = Rotate2D(uvX, angleRad);
                uvY = Rotate2D(uvY, angleRad);
                uvZ = Rotate2D(uvZ, angleRad);

                float3 colX = SAMPLE_TEXTURE2D(baseTex, baseSampler, uvX).rgb;
                float3 colY = SAMPLE_TEXTURE2D(baseTex, baseSampler, uvY).rgb;
                float3 colZ = SAMPLE_TEXTURE2D(baseTex, baseSampler, uvZ).rgb;

                float hX = SAMPLE_TEXTURE2D(heightTex, heightSampler, uvX).r;
                float hY = SAMPLE_TEXTURE2D(heightTex, heightSampler, uvY).r;
                float hZ = SAMPLE_TEXTURE2D(heightTex, heightSampler, uvZ).r;

                float3 h = float3(hX, hY, hZ);

                float3 hLerp = lerp(float3(1.0, 1.0, 1.0), h, _LayerHeightBlend);
                float3 wH    = weights * hLerp;
                float sumH   = wH.x + wH.y + wH.z + 1e-5;
                wH /= sumH;

                float3 albedo = colX * wH.x + colY * wH.y + colZ * wH.z;

                float3 nWSx, nWSy, nWSz;

                {
                    half4 nTex = SAMPLE_TEXTURE2D(normalTex, normalSampler, uvX);
                    half3 nTS  = UnpackNormalScale(nTex, normalScale);

                    float3 tX = float3(0,0,1);
                    float3 bX = float3(0,1,0);
                    float3 nX = float3(1,0,0);

                    float3x3 TBNx = float3x3(tX, bX, nX);
                    nWSx = normalize(mul(nTS, TBNx));
                }

                {
                    half4 nTex = SAMPLE_TEXTURE2D(normalTex, normalSampler, uvY);
                    half3 nTS  = UnpackNormalScale(nTex, normalScale);

                    float3 tY = float3(1,0,0);
                    float3 bY = float3(0,0,1);
                    float3 nY = float3(0,1,0);

                    float3x3 TBNy = float3x3(tY, bY, nY);
                    nWSy = normalize(mul(nTS, TBNy));
                }

                {
                    half4 nTex = SAMPLE_TEXTURE2D(normalTex, normalSampler, uvZ);
                    half3 nTS  = UnpackNormalScale(nTex, normalScale);

                    float3 tZ = float3(1,0,0);
                    float3 bZ = float3(0,1,0);
                    float3 nZ = float3(0,0,1);

                    float3x3 TBNz = float3x3(tZ, bZ, nZ);
                    nWSz = normalize(mul(nTS, TBNz));
                }

                float3 nBlend = normalize(nWSx * wH.x + nWSy * wH.y + nWSz * wH.z);

                outAlbedo   = albedo * baseColor.rgb;
                outNormalWS = nBlend;
                outHeight   = dot(h, wH);
            }

            // =======================================
            // NOISE (fBM)
            // =======================================
            float Hash(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1);
                p *= 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            float ValueNoise3D(float3 p)
            {
                float3 i = floor(p);
                float3 f = frac(p);

                float3 u = f * f * (3.0 - 2.0 * f);

                float n000 = Hash(i + float3(0,0,0));
                float n100 = Hash(i + float3(1,0,0));
                float n010 = Hash(i + float3(0,1,0));
                float n110 = Hash(i + float3(1,1,0));
                float n001 = Hash(i + float3(0,0,1));
                float n101 = Hash(i + float3(1,0,1));
                float n011 = Hash(i + float3(0,1,1));
                float n111 = Hash(i + float3(1,1,1));

                float nx00 = lerp(n000, n100, u.x);
                float nx10 = lerp(n010, n110, u.x);
                float nx01 = lerp(n001, n101, u.x);
                float nx11 = lerp(n011, n111, u.x);

                float nxy0 = lerp(nx00, nx10, u.y);
                float nxy1 = lerp(nx01, nx11, u.y);

                float nxyz = lerp(nxy0, nxy1, u.z);
                return nxyz;
            }

            float FBMNoise3D_Fractal(float3 p)
            {
                int   octaves = (int)_NoiseOctaves;
                octaves = clamp(octaves, 1, 8);

                float value = 0.0;
                float amp   = 1.0;
                float freq  = _NoiseScale;

                [unroll]
                for (int i = 0; i < 8; i++)
                {
                    if (i >= octaves) break;

                    value += ValueNoise3D(p * freq) * amp;
                    freq  *= _NoiseLacunarity;
                    amp   *= _NoisePersistence;
                }

                return saturate(value);
            }

            float ComputeNoiseMask(float3 positionWS)
            {
                return FBMNoise3D_Fractal(positionWS);
            }

            // =======================================
            // VERTICAL MOSS GROWTH (TOP → BOTTOM)
            // =======================================
            float ComputeMossGrowthMask(float3 positionWS)
            {
                float minY  = _GradMinY;
                float maxY  = _GradMaxY;
                float range = max(0.0001, maxY - minY);

                // 0 внизу, 1 наверху
                float t = saturate((positionWS.y - minY) / range);

                float g = saturate(_MossAmount); // "насколько далеко сполз мох"

                // сдвигаем точку, до которой мох дошёл вниз:
                // g = 0  -> мох только в узкой зоне возле верха
                // g = 1  -> плавный градиент 0..1 по всей высоте
                float x = (t - (1.0 - g)) / max(g, 0.0001);
                x = saturate(x);

                // сглаживаем, чтобы не было жёсткой границы
                float mask = smoothstep(0.0, 1.0, x);

                // сверху всегда сильнее, к низу мягко затухает
                return mask;
            }

            // =======================================
            // СЛОИ (TRIPLANAR)
            // =======================================
            void SampleLayer1(Varyings IN, out float3 albedo, out float3 normalWS, out float height)
            {
                SampleTriplanarSet(
                    IN.positionWS,
                    IN.normalWS,
                    _TriplanarScale,
                    _Layer1Tiling,
                    _Layer1Rotation,
                    _NormalScale,
                    TEXTURE2D_ARGS(_BaseMap,   sampler_BaseMap),
                    TEXTURE2D_ARGS(_NormalMap, sampler_NormalMap),
                    TEXTURE2D_ARGS(_HeightMap, sampler_HeightMap),
                    _BaseColor,
                    albedo, normalWS, height
                );
            }

            void SampleLayer2(Varyings IN, out float3 albedo, out float3 normalWS, out float height)
            {
                SampleTriplanarSet(
                    IN.positionWS,
                    IN.normalWS,
                    _TriplanarScale,
                    _Layer2Tiling,
                    _Layer2Rotation,
                    _NormalScale2,
                    TEXTURE2D_ARGS(_BaseMap2,   sampler_BaseMap2),
                    TEXTURE2D_ARGS(_NormalMap2, sampler_NormalMap2),
                    TEXTURE2D_ARGS(_HeightMap2, sampler_HeightMap2),
                    _BaseColor2,
                    albedo, normalWS, height
                );
            }

            // =======================================
            // FRAG
            // =======================================
            half4 frag (Varyings IN) : SV_Target
            {
                // --------- ДВА СЛОЯ ---------
                float3 albedo1, normal1; float height1;
                float3 albedo2, normal2; float height2;

                SampleLayer1(IN, albedo1, normal1, height1);
                SampleLayer2(IN, albedo2, normal2, height2);

                // --------- БАЗОВАЯ СМЕШИВАЛКА (slider + height) ---------
                float w2 = _LayerBlend;
                float w1 = 1.0 - w2;

                float hDiff  = (height2 - height1);    
                float hBlend = saturate(hDiff * (_LayerHeightBlend * 2.0));

                w2 = saturate(w2 + hBlend * (1.0 - w2));
                w1 = 1.0 - w2;

                // --------- NOISE * GROWTH ДЛЯ LAYER2 ---------
                float noiseMask  = ComputeNoiseMask(IN.positionWS);           // пятнистость
                float growthMask = ComputeMossGrowthMask(IN.positionWS);      // сверху вниз

                // шум регулируется _NoiseIntensity, рост — _MossAmount
                float maskNoise = lerp(1.0, noiseMask, _NoiseIntensity);
                float finalMask = maskNoise * growthMask;

                w2 *= finalMask;
                w2  = saturate(w2);
                w1  = 1.0 - w2;

                float3 albedo   = albedo1 * w1 + albedo2 * w2;
                float3 normalWS = normalize(normal1 * w1 + normal2 * w2);

                // выровнять с нормалью геометрии, чтобы не было инверсии света
                float3 geomN = normalize(IN.normalWS);
                if (dot(normalWS, geomN) < 0.0)
                {
                    normalWS = -normalWS;
                }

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
