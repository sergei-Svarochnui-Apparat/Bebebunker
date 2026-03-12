#ifndef SKY_COMMON_INCLUDED
#define SKY_COMMON_INCLUDED

float Hash11(float n)
{
    return frac(sin(n) * 43758.5453123);
}

float Hash13(float3 p)
{
    p = frac(p * 0.1031);
    p += dot(p, p.yzx + 33.33);
    return frac((p.x + p.y) * p.z);
}

float Noise3D(float3 x)
{
    float3 p = floor(x);
    float3 f = frac(x);
    f = f * f * (3.0 - 2.0 * f);

    float n = p.x + p.y * 57.0 + 113.0 * p.z;

    float res = lerp(
        lerp(
            lerp(Hash11(n + 0.0),   Hash11(n + 1.0),   f.x),
            lerp(Hash11(n + 57.0),  Hash11(n + 58.0),  f.x),
            f.y
        ),
        lerp(
            lerp(Hash11(n + 113.0), Hash11(n + 114.0), f.x),
            lerp(Hash11(n + 170.0), Hash11(n + 171.0), f.x),
            f.y
        ),
        f.z
    );

    return res;
}

float FBM(float3 p)
{
    float v = 0.0;
    float a = 0.5;

    [unroll]
    for (int i = 0; i < 4; i++)
    {
        v += Noise3D(p) * a;
        p *= 2.0;
        a *= 0.5;
    }

    return v;
}

void BuildBasis(float3 forward, out float3 right, out float3 up)
{
    float3 refUp = abs(forward.y) > 0.99 ? float3(0, 0, 1) : float3(0, 1, 0);
    right = normalize(cross(refUp, forward));
    up = normalize(cross(forward, right));
}

float2 GetLocalUV(float3 dir, float3 centerDir)
{
    float3 right, up;
    BuildBasis(centerDir, right, up);
    return float2(dot(dir, right), dot(dir, up));
}

float2 BuildMoonUV(float2 local, float radius)
{
    return local / max(radius, 0.0001) * 0.5 + 0.5;
}

float StylizeBand(float value, float amount)
{
    float steps = lerp(64.0, 6.0, amount);
    return floor(value * steps) / steps;
}

float SignedPow(float v, float p)
{
    return sign(v) * pow(abs(v), max(p, 0.001));
}

// SKY_MERIDIANS_INCLUDED
float ComputeMeridianMask(float3 dir, float count, float width)
{
    // Азимут от -PI до +PI вокруг вертикали Y
    float phi = atan2(dir.x, dir.z);
    
    // Ширина одного сектора в радианах
    float sectorWidth = 6.28318530718 / count;
    
    // Индекс текущей полосы (целочисленное деление)
    int bandIndex = floor((phi + 3.141592653589793) / sectorWidth);
    
    // Остаточный угол внутри текущего сектора (нормализованный к ширине сектора)
    float localAngle = (phi - bandIndex * sectorWidth + 3.141592653589793);
    localAngle = localAngle / sectorWidth; // now in range [0, 1] inside sector
    
    // Убираем края полос (парабольное затухание)
    float bandTaper = 1.0 - pow(localAngle, 3.0) * smoothstep(0, 1, count);
    
    return saturate(bandTaper * width);
}

// Обновляем ComputeMeridianMask для использования с учётом gap (интервала между линиями)
float ComputeMeridianMaskWithGap(float3 dir, float count, float width, float gap)
{
    // Азимут от -PI до +PI вокруг вертикали Y
    float phi = atan2(dir.x, dir.z);
    
    // Ширина одного сектора в радианах (с учётом промежутка)
    float totalStripWidth = (6.28318530718 / count) * width;
    float sectorWidth = 6.28318530718 / count; // полная ширина сектора
    
    // Индекс текущей полосы
    int bandIndex = floor((phi + 3.141592653589793) / sectorWidth);
    
    // Остаточный угол внутри текущего сектора (нормализованный)
    float localAngle = (phi - bandIndex * sectorWidth + 3.141592653589793);
    localAngle = localAngle / sectorWidth;
    
    // Затухание к краям полос
    float bandTaper = 1.0 - pow(localAngle, 2.5) * smoothstep(0, 1, count);
    
    return saturate(bandTaper * width);
}

#endif
