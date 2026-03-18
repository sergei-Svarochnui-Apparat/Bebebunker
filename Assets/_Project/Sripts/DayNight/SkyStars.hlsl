#ifndef SKY_STARS_INCLUDED
#define SKY_STARS_INCLUDED
#include "SkyCommon.hlsl"

float StarField(
    float3 dir,
    float density,
    float threshold,
    float starSize,
    float twinkle,
    float t
)
{
    float3 p = dir * density;
    float3 cell = floor(p);
    float3 local = frac(p) - 0.5;

    float rnd = Hash13(cell);
    float star = step(threshold, rnd);

    float flicker = 1.0 + sin(t * (2.0 + frac(rnd * 17.0) * 8.0) + rnd * 20.0) * twinkle;
    float flare = pow(saturate(1.0 - length(local) * 2.0), starSize);

    return star * flare * flicker;
}

float3 ComputeStarsColor(
    float3 dir,
    float y,
    float nightFactor,
    float t,
    float starsDensity,
    float starsThreshold,
    float starsSize,
    float starTwinkle,
    float starsHorizonFade,
    float starsIntensity
)
{
    float stars = StarField(dir, starsDensity, starsThreshold, starsSize, starTwinkle, t);
    float starsHorizon = saturate((y + starsHorizonFade) / max(starsHorizonFade, 0.0001));
    stars *= starsHorizon * nightFactor;

    return float3(0.85, 0.90, 1.0) * stars * starsIntensity;
}

#endif