#ifndef TOON_LIGHTING_SIMPLE_INCLUDED
#define TOON_LIGHTING_SIMPLE_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

// wrapper для Shader Graph: суффикс _float обязателен
void ToonMain_float(
    float3 worldPos,
    float3 worldNormal,
    float3 baseColor,
    float  steps,
    out float3 outColor)
{
    // получаем главный свет + тень
    float4 shadowCoord = TransformWorldToShadowCoord(worldPos);
    Light mainLight = GetMainLight(shadowCoord);

    float3 L = normalize(-mainLight.direction);
    float  shadowAtt = mainLight.shadowAttenuation; // 0..1
    float3 lightColor = mainLight.color;

    float3 N = normalize(worldNormal);
    float  ndl = saturate(dot(N, L));

    float  lit = ndl * shadowAtt;

    // ступеньки
    steps = max(steps, 1.0);
    float bands = floor(lit * steps) / steps;

    // минимальный коэффициент тени
    float minShadow = 0.2;
    float lightFactor = lerp(minShadow, 1.0, bands);

    outColor = baseColor * lightColor * lightFactor;
}

#endif // TOON_LIGHTING_SIMPLE_INCLUDED
