#ifndef SKY_SUN_INCLUDED
#define SKY_SUN_INCLUDED
#include "SkyCommon.hlsl"

float SunIrregularRadius(
    float2 uv,
    float baseSize,
    float t,
    float ampScale,
    float sunBlobAmplitude,
    float sunWaveSpeed,
    float sunWaveFreqA,
    float sunWaveFreqB,
    float sunPulseAmount,
    float sunPulseSpeed
)
{
    float angle = atan2(uv.y, uv.x);

    float pulse =
        1.0 +
        sin(t * sunPulseSpeed) * sunPulseAmount +
        sin(t * (sunPulseSpeed * 1.73) + 1.9) * (sunPulseAmount * 0.45);

    float rot = angle - t * sunWaveSpeed;

    float sectorNoise = FBM(float3(
        cos(angle) * 2.1 + 3.7,
        sin(angle) * 2.1 - 5.2,
        t * 0.18
    ));

    float sectorMask = lerp(0.45, 1.0, smoothstep(0.25, 0.85, sectorNoise));

    float waveA = sin(rot * sunWaveFreqA + t * 0.55);
    float waveB = sin(rot * sunWaveFreqB - t * 0.31 + 1.7);
    float waveC = sin(rot * (sunWaveFreqA + sunWaveFreqB) * 0.35 + t * 0.22 - 0.8);

    float edgeWave = (waveA * 0.55 + waveB * 0.30 + waveC * 0.15) * sectorMask;

    float radialNoise = FBM(float3(
        float3(uv * (sunWaveFreqA * 0.85) + float2(4.2, -7.1), t * 0.28)
    )) - 0.5;

    float radius =
        baseSize *
        pulse *
        (1.0 + sunBlobAmplitude * ampScale * (edgeWave + radialNoise * 0.55));

    return max(radius, baseSize * 0.50);
}

float SunBlobMask(
    float3 dir,
    float3 sunDir,
    float baseSize,
    float softness,
    float t,
    float ampScale,
    float sunBlobAmplitude,
    float sunWaveSpeed,
    float sunWaveFreqA,
    float sunWaveFreqB,
    float sunPulseAmount,
    float sunPulseSpeed
)
{
    float2 uv = GetLocalUV(dir, sunDir);
    float r = length(uv);

    float radius = SunIrregularRadius(
        uv,
        baseSize,
        t,
        ampScale,
        sunBlobAmplitude,
        sunWaveSpeed,
        sunWaveFreqA,
        sunWaveFreqB,
        sunPulseAmount,
        sunPulseSpeed
    );

    return 1.0 - smoothstep(radius, radius + softness, r);
}

float3 ComputeSunColor(
    float3 dir,
    float3 sunDir,
    float sunHeight,
    float twilight,
    float sunsetFactor,
    float t,
    float3 sunColor,
    float3 sunsetColor,
    float sunSize,
    float sunSoftness,
    float sunIntensity,
    float sunHaloIntensity,
    float sunBlobAmplitude,
    float sunWaveSpeed,
    float sunWaveFreqA,
    float sunWaveFreqB,
    float sunPulseAmount,
    float sunPulseSpeed
)
{
    float sunMask = SunBlobMask(
        dir,
        sunDir,
        sunSize,
        sunSoftness,
        t,
        1.0,
        sunBlobAmplitude,
        sunWaveSpeed,
        sunWaveFreqA,
        sunWaveFreqB,
        sunPulseAmount,
        sunPulseSpeed
    );

    float sunHalo = SunBlobMask(
        dir,
        sunDir,
        sunSize * 4.8,
        sunSoftness * 10.0,
        t * 0.6,
        0.28,
        sunBlobAmplitude,
        sunWaveSpeed,
        sunWaveFreqA,
        sunWaveFreqB,
        sunPulseAmount,
        sunPulseSpeed
    );

    float sunOuterHalo = SunBlobMask(
        dir,
        sunDir,
        sunSize * 9.5,
        sunSoftness * 22.0,
        t * 0.4,
        0.16,
        sunBlobAmplitude,
        sunWaveSpeed,
        sunWaveFreqA,
        sunWaveFreqB,
        sunPulseAmount,
        sunPulseSpeed
    );

    float sunVisible = smoothstep(-0.02, 0.02, sunHeight);

    float3 sun = sunColor * sunMask * sunIntensity * sunVisible;
    float3 halo = sunColor * sunHalo * sunHaloIntensity * twilight * sunVisible;
    float3 warmGlow = sunsetColor * sunOuterHalo * 0.45 * sunsetFactor;

    return sun + halo + warmGlow;
}

#endif