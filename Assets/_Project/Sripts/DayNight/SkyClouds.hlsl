#ifndef SKY_CLOUDS_INCLUDED
#define SKY_CLOUDS_INCLUDED
#include "SkyCommon.hlsl"

float ComputeCloudLayerMask(
    float3 dir,
    float skyT,
    float cloudScale,
    float cloudSpeed,
    float t
)
{
    float3 cloudDir = normalize(float3(
        dir.x * 1.07 + 0.17,
        dir.y * 0.58 + 0.31,
        dir.z * 1.11 - 0.23
    ));

    float3 cloudSample = cloudDir * cloudScale + float3(
        t * cloudSpeed,
        3.71,
        t * cloudSpeed * 0.73
    );

    float cloudNoise = FBM(cloudSample);
    float cloudMask = smoothstep(0.56, 0.78, cloudNoise) * (1.0 - skyT) * saturate(dir.y + 0.15);

    return cloudMask;
}

#endif