Shader "Custom/ToonLitURP_AdvancedTex"
{
    Properties
    {
        [MainTexture] _BaseMap    ("Base Map", 2D)           = "white" {}
        [MainColor]   _BaseColor  ("Base Color", Color)      = (1,1,1,1)

        _Steps        ("Steps", Range(1,16))                 = 3
        _MinShadow    ("Min Shadow", Range(0,1))             = 0.2
        _MaxLight     ("Max Light", Range(0,2))              = 1.0
        _Ambient      ("Ambient", Range(0,1))                = 0.1
        _UseLightColor("Use Light Color (0-1)", Range(0,1))  = 1.0

        // Цвет теней (умножается на альбедо в теневой области)
        _ShadowColor  ("Shadow Tint", Color)                 = (0,0,0,1)

        // Растушёвка ГРАНИЦЫ тени (переход тень → свет).
        // 0 = жёсткая граница, 1 = широкая мягкая граница.
        _ShadowFeather("Shadow Feather", Range(0,1))         = 0.15

        _RimColor     ("Rim Color", Color)                   = (1,1,1,1)
        _RimPower     ("Rim Power", Range(0.5,8))            = 3.0
        _RimIntensity ("Rim Intensity", Range(0,3))          = 0.0

        [Toggle(_NORMALMAP)] _NormalMapToggle("Use Normal Map", Float) = 0
        _NormalMap   ("Normal Map", 2D)                      = "bump" {}
        _NormalScale ("Normal Scale", Range(0,2))            = 1.0

        _EmissionColor ("Emission Color", Color)             = (0,0,0,0)
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType"     = "Opaque"
            "Queue"          = "Geometry"
        }

        Pass
        {
            Name "ForwardToon"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM

            #pragma vertex   Vert
            #pragma fragment Frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma shader_feature _NORMALMAP

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float4 tangentOS  : TANGENT;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS  : SV_POSITION;
                float2 uv           : TEXCOORD0;
                float3 worldNormal  : TEXCOORD1;
                float4 shadowCoords : TEXCOORD2;
                float3 worldPos     : TEXCOORD3;
                float3 tangentWS    : TEXCOORD4;
                float3 bitangentWS  : TEXCOORD5;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float  _Steps;
                float  _MinShadow;
                float  _MaxLight;
                float  _Ambient;
                float  _UseLightColor;
                float4 _ShadowColor;
                float  _ShadowFeather;

                float4 _RimColor;
                float  _RimPower;
                float  _RimIntensity;
                float  _NormalScale;
                float4 _EmissionColor;
            CBUFFER_END

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            TEXTURE2D(_NormalMap);
            SAMPLER(sampler_NormalMap);

            Varyings Vert (Attributes IN)
            {
                Varyings OUT;

                VertexPositionInputs posInputs  = GetVertexPositionInputs(IN.positionOS);
                VertexNormalInputs   normInputs = GetVertexNormalInputs(IN.normalOS, IN.tangentOS);

                OUT.positionHCS  = posInputs.positionCS;
                OUT.worldPos     = posInputs.positionWS;
                OUT.worldNormal  = normInputs.normalWS;
                OUT.tangentWS    = normInputs.tangentWS;
                OUT.bitangentWS  = normInputs.bitangentWS;
                OUT.shadowCoords = GetShadowCoord(posInputs);
                OUT.uv           = IN.uv;

                return OUT;
            }

            half4 Frag (Varyings IN) : SV_Target
            {
                // базовый цвет
                half3 baseTex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv).rgb;
                half3 albedo  = baseTex * (half3)_BaseColor.rgb;

                // нормаль
                half3 N = normalize((half3)IN.worldNormal);

            #if defined(_NORMALMAP)
                half3 tnormal = UnpackNormalScale(
                    SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, IN.uv),
                    _NormalScale
                );
                half3 worldNormal =
                    (half3)IN.tangentWS   * tnormal.x +
                    (half3)IN.bitangentWS * tnormal.y +
                    (half3)IN.worldNormal * tnormal.z;

                N = normalize(worldNormal);
            #endif

                // тени + свет
                half  shadow    = MainLightRealtimeShadow(IN.shadowCoords);
                Light mainLight = GetMainLight();

                half3 L   = normalize((half3)mainLight.direction);
                half  ndl = saturate(dot(N, L));

                // сырая освещённость с учётом shadow map
                half litRaw = ndl * shadow; // 0..1

                // ---------- TOON СТУПЕНИ (яркость) ----------

                half steps = max((half)_Steps, (half)1.0);
                half banded = floor(litRaw * steps) / steps; // 0, 1/steps, 2/steps...

                // Диапазон яркости от тени к свету
                half lightFactor = lerp((half)_MinShadow, (half)_MaxLight, banded);

                // Цвет света (смесь белого и цвета источника)
                half useLight    = saturate((half)_UseLightColor);
                half3 lightColor = lerp((half3)1.0, (half3)mainLight.color, useLight);

                // ---------- ЦВЕТ ТЕНЕЙ + РАСТУШЁВКА ГРАНИЦЫ ----------

                // albedo, умноженный на ShadowColor — тон в глубокой тени
                half3 shadowTinted = albedo * (half3)_ShadowColor.rgb;

                // Порог между тенью и светом по litRaw:
                // считаем, что "первая ступень" — это граница тени
                half shadowEdge = 1.0h / steps;

                // ширина растушёвки в пространстве litRaw
                half featherWidth = saturate((half)_ShadowFeather) * shadowEdge;

                // shadowMask:
                //  0  -> глубокая тень (ниже shadowEdge - featherWidth)
                //  0..1 -> мягкий переход
                //  1  -> полностью освещённая область (выше shadowEdge + featherWidth)
                half shadowMask = smoothstep(
                    shadowEdge - featherWidth,
                    shadowEdge + featherWidth,
                    litRaw
                );

                // Здесь мы именно "растушёвываем" границу:
                // в глубокой тени baseTint ≈ shadowTinted,
                // в свете baseTint ≈ albedo,
                // на границе — плавный переход
                half3 baseTint = lerp(shadowTinted, albedo, shadowMask);

                // базовый свет с учётом цвета источника и яркости ступени
                half3 baseLit = baseTint * lightColor * lightFactor;

                // ambient-подсветка
                baseLit += albedo * (half)_Ambient;

                // rim-light
                half3 viewDir = normalize((half3)GetWorldSpaceViewDir(IN.worldPos));
                half  rim     = pow(1.0h - saturate(dot(N, viewDir)), (half)_RimPower);
                half3 rimCol  = (half3)_RimColor.rgb * rim * (half)_RimIntensity;

                // простая эмиссия без текстурной карты
                half3 emission = (half3)_EmissionColor.rgb;

                half3 finalCol = baseLit + rimCol + emission;

                return half4(finalCol, _BaseColor.a);
            }

            ENDHLSL
        }

        // объект по-прежнему отбрасывает тени через стандартный ShadowCaster URP
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }

    FallBack Off
}
