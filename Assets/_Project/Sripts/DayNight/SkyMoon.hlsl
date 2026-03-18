#ifndef SKY_MOON_INCLUDED
#define SKY_MOON_INCLUDED
#include "SkyCommon.hlsl"

float MoonIrregularRadius(
    float2 uv,
    float baseSize,
    float t,
    float ampScale,
    float moonBlobAmplitude,
    float moonWaveSpeed,
    float moonWaveFreqA,
    float moonWaveFreqB,
    float moonSharpness,
    float moonPulseAmount,
    float moonPulseSpeed
)
{
    float angle = atan2(uv.y, uv.x);

    float pulse =
        1.0 +
        sin(t * moonPulseSpeed + 0.5) * moonPulseAmount +
        sin(t * (moonPulseSpeed * 1.61) - 0.9) * (moonPulseAmount * 0.35);

    float rot = angle + t * moonWaveSpeed;

    float sectorNoise = FBM(float3(
        cos(angle) * 3.1 - 1.4,
        sin(angle) * 3.1 + 2.9,
        t * 0.15
    ));

    float sectorMask = lerp(0.55, 1.15, smoothstep(0.2, 0.85, sectorNoise));

    float waveA = SignedPow(sin(rot * moonWaveFreqA + t * 0.23), moonSharpness);
    float waveB = SignedPow(sin(rot * moonWaveFreqB - t * 0.17 + 0.8), moonSharpness * 1.10);
    float waveC = SignedPow(
        sin(rot * (moonWaveFreqA + moonWaveFreqB) * 0.43 + t * 0.11 - 1.2),
        max(1.0, moonSharpness * 0.9)
    );

    float edgeWave = (waveA * 0.50 + waveB * 0.35 + waveC * 0.15) * sectorMask;

    float radialNoise = (FBM(float3(
        float3(uv * (moonWaveFreqA * 1.15) + float2(-3.4, 5.6), t * 0.20)
    )) - 0.5) * 2.0;

    radialNoise = SignedPow(radialNoise, max(1.0, moonSharpness * 0.8)) * 0.35;

    float radius =
        baseSize *
        pulse *
        (1.0 + moonBlobAmplitude * ampScale * (edgeWave + radialNoise));

    return max(radius, baseSize * 0.38);
}

float3 ComputeMoonColor(
    float3 dir,
    float3 moonDir,
    float moonHeight,
    float nightFactor,
    float t,
    float3 moonColor,
    float moonSize,
    float moonSoftness,
    float moonIntensity,
    float moonTexStrength,
    float moonBlobAmplitude,
    float moonWaveSpeed,
    float moonWaveFreqA,
    float moonWaveFreqB,
    float moonSharpness,
    float moonPulseAmount,
    float moonPulseSpeed
)
{
    float2 moonLocal = GetLocalUV(dir, moonDir);

    float moonRadius = MoonIrregularRadius(
        moonLocal,
        moonSize,
        t,
        1.0,
        moonBlobAmplitude,
        moonWaveSpeed,
        moonWaveFreqA,
        moonWaveFreqB,
        moonSharpness,
        moonPulseAmount,
        moonPulseSpeed
    );

    float moonMask = 1.0 - smoothstep(moonRadius, moonRadius + moonSoftness, length(moonLocal));
    float moonVisible = smoothstep(-0.02, 0.02, moonHeight);
    float moonRiseFactor = smoothstep(-0.03, 0.18, moonHeight);

    // moonTexStrength здесь оставлен в сигнатуре специально,
    // чтобы совпадать с вызовом из основного shader-файла.
    float reserve = moonTexStrength * 0.0;

    return moonColor * moonMask * moonIntensity * nightFactor * moonVisible * moonRiseFactor + reserve.xxx;
}

#endif