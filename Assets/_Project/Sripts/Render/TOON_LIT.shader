Shader "Custom/SimpleLit_Fork"
{
    Properties
    {
        // БАЗА
        [MainColor]   _BaseColor ("Base Color", Color) = (1,1,1,1)
        [MainTexture] _BaseMap   ("Base Map (RGB) Smoothness (A)", 2D) = "white" {}

        _Cutoff       ("Alpha Cutoff", Range(0,1)) = 0.5

        // СПЕКУЛЯР
        _SpecColor    ("Specular Color", Color) = (0.5,0.5,0.5,0.5)
        _SpecGlossMap ("Specular Map", 2D)       = "white" {}
        [Enum(Specular Alpha,0,Albedo Alpha,1)]
        _SmoothnessSource ("Smoothness Source", Float) = 0.0
        [ToggleOff] _SpecularHighlights ("Specular Highlights", Float) = 1.0

        // НОРМАЛИ
        [HideInInspector] _BumpScale ("Normal Scale", Float) = 1.0
        [NoScaleOffset]   _BumpMap   ("Normal Map", 2D)     = "bump" {}

        // ЭМИССИЯ
        _EmissionColor ("Emission Color", Color) = (0,0,0,0)
        [NoScaleOffset]_EmissionMap ("Emission Map", 2D) = "white" {}

        // Служебное для URP GUI (Surface / Blend / ZWrite / Cull и т.п.)
        [HideInInspector] _Surface   ("__surface",  Float) = 0.0
        [HideInInspector] _Blend     ("__blend",    Float) = 0.0
        [HideInInspector] _AlphaClip ("__clip",     Float) = 0.0
        [HideInInspector] _SrcBlend  ("__src",      Float) = 1.0
        [HideInInspector] _DstBlend  ("__dst",      Float) = 0.0
        [HideInInspector] _ZWrite    ("__zw",       Float) = 1.0
        [HideInInspector] _Cull      ("__cull",     Float) = 2.0
        [ToggleOff]      _ReceiveShadows ("Receive Shadows", Float) = 1.0

        [HideInInspector] _QueueOffset ("Queue Offset", Float) = 0.0
        [HideInInspector] _Smoothness  ("Smoothness",   Float) = 0.5

        // Обратная совместимость/алиасы (можно не трогать)
        [HideInInspector] _MainTex         ("BaseMap",        2D)   = "white" {}
        [HideInInspector] _Color           ("Base Color",     Color)= (1,1,1,1)
        [HideInInspector] _Shininess       ("Shininess",      Float)= 0.0
        [HideInInspector] _GlossinessSource("Glossiness Src", Float)= 0.0
        [HideInInspector] _SpecSource      ("Spec Src",       Float)= 0.0
    }

    SubShader
    {
        Tags
        {
            // главное – указать UniversalPipeline и тип материала SimpleLit
            "RenderType"            = "Opaque"
            "RenderPipeline"        = "UniversalPipeline"
            "IgnoreProjector"       = "True"
            "UniversalMaterialType" = "SimpleLit"
        }

        LOD 300

        // ================== ForwardLit ==================
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            // Состояние – из скрытых свойств, как у стандартного Simple Lit
            Blend  [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            Cull   [_Cull]

            HLSLPROGRAM
            #pragma target 2.0

            // Вершинный/фрагментный шейдеры – те же, что у Simple Lit
            #pragma vertex   LitPassVertexSimple
            #pragma fragment LitPassFragmentSimple

            // --- Material keywords ---
            #pragma shader_feature_local _ALPHATEST_ON
            #pragma shader_feature_local _ALPHAPREMULTIPLY_ON
            #pragma shader_feature_local _ _SPECGLOSSMAP _SPECULAR_COLOR
            #pragma shader_feature_local _GLOSSINESS_FROM_BASE_ALPHA
            #pragma shader_feature_local _NORMALMAP
            #pragma shader_feature_local _EMISSION
            #pragma shader_feature_local _RECEIVE_SHADOWS_OFF

            // --- Lighting keywords (URP) ---
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ _MIXED_LIGHTING_SUBTRACTIVE

            // Lightmaps + fog
            #pragma multi_compile _ DIRLIGHTMAP_COMBINED
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile_fog

            // Instancing
            #pragma multi_compile_instancing

            // В Simple Lit не используется масштаб нормалей (чтобы совпасть с URP)
            #define BUMP_SCALE_NOT_SUPPORTED 1

            // Вся логика – в этих include'ах URP
            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitForwardPass.hlsl"
            ENDHLSL
        }

        // ================== ShadowCaster ==================
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZWrite On
            ZTest LEqual
            Cull   [_Cull]

            HLSLPROGRAM
            #pragma target 2.0

            #pragma vertex   ShadowPassVertex
            #pragma fragment ShadowPassFragment

            #pragma shader_feature_local _ALPHATEST_ON
            #pragma shader_feature_local _GLOSSINESS_FROM_BASE_ALPHA
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            ENDHLSL
        }

        // ================== DepthOnly ==================
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }

            ZWrite On
            ColorMask 0
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 2.0

            #pragma vertex   DepthOnlyVertex
            #pragma fragment DepthOnlyFragment

            #pragma shader_feature_local _ALPHATEST_ON
            #pragma shader_feature_local _GLOSSINESS_FROM_BASE_ALPHA
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
            ENDHLSL
        }

        // ================== DepthNormals (для SSAO и т.п.) ==================
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            ZWrite On
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 2.0

            #pragma vertex   DepthNormalsVertex
            #pragma fragment DepthNormalsFragment

            #pragma shader_feature_local _ALPHATEST_ON
            #pragma shader_feature_local _NORMALMAP
            #pragma shader_feature_local _GLOSSINESS_FROM_BASE_ALPHA
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitDepthNormalsPass.hlsl"
            ENDHLSL
        }

        // ================== Meta (Lightmapping) ==================
        Pass
        {
            Name "Meta"
            Tags { "LightMode" = "Meta" }

            Cull Off

            HLSLPROGRAM
            #pragma target 2.0

            #pragma vertex   UniversalVertexMeta
            #pragma fragment UniversalFragmentMetaSimple

            #pragma shader_feature_local _EMISSION
            #pragma shader_feature_local _SPECGLOSSMAP

            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitMetaPass.hlsl"
            ENDHLSL
        }

        // ================== Universal2D ==================
        Pass
        {
            Name "Universal2D"
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #pragma target 2.0

            #pragma vertex   vert
            #pragma fragment frag

            #pragma shader_feature_local _ALPHATEST_ON
            #pragma shader_feature_local _ALPHAPREMULTIPLY_ON

            #include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/Utils/Universal2D.hlsl"
            ENDHLSL
        }
    }

    Fallback "Hidden/Universal Render Pipeline/FallbackError"

    // Даёт тот же инспектор, что у стандартного Simple Lit
    CustomEditor "UnityEditor.Rendering.Universal.ShaderGUI.SimpleLitShader"
}
