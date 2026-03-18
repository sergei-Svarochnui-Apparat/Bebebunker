Shader "Custom/MinimalProceduralSkybox"
{
    Properties
    {
        [Header(Arcane Sky Palette)]
        _ZenithColor ("Day Zenith", Color) = (0.18, 0.33, 0.68, 1)
        _HorizonColor ("Day Horizon", Color) = (0.92, 0.78, 0.56, 1)
        _GroundColor ("Ground", Color) = (0.12, 0.11, 0.14, 1)

        _NightZenithColor ("Night Zenith", Color) = (0.03, 0.04, 0.10, 1)
        _NightHorizonColor ("Night Horizon", Color) = (0.14, 0.10, 0.22, 1)
        _SunsetColor ("Sunset Glow", Color) = (1.00, 0.48, 0.20, 1)
        _TwilightColor ("Twilight Tint", Color) = (0.40, 0.20, 0.45, 1)

        [Header(Atmosphere)]
        _AtmosphereThickness ("Atmosphere Thickness", Range(0.1, 5.0)) = 1.4
        _HorizonSoftness ("Horizon Softness", Range(0.01, 2.0)) = 0.35
        _Exposure ("Exposure", Range(0.1, 8.0)) = 1.1

        [Header(Painterly)]
        _PainterlyNoiseScale ("Painterly Noise Scale", Range(1.0, 40.0)) = 10.0
        _PainterlyNoiseStrength ("Painterly Noise Strength", Range(0.0, 0.3)) = 0.06
        _Banding ("Stylized Banding", Range(0.0, 1.0)) = 0.18

        [Header(Sun)]
        _SunColor ("Sun Color", Color) = (1.00, 0.92, 0.75, 1)
        _SunSize ("Sun Size", Range(0.0005, 0.1)) = 0.02
        _SunSoftness ("Sun Softness", Range(0.0001, 0.1)) = 0.01
        _SunIntensity ("Sun Intensity", Range(0.0, 20.0)) = 4.8
        _SunHaloIntensity ("Sun Halo Intensity", Range(0.0, 5.0)) = 1.0
        _SunBlobAmplitude ("Sun Blob Amplitude", Range(0.0, 0.8)) = 0.14
        _SunWaveSpeed ("Sun Wave Speed", Range(0.0, 4.0)) = 0.9
        _SunWaveFreqA ("Sun Wave Freq A", Range(2.0, 24.0)) = 8.0
        _SunWaveFreqB ("Sun Wave Freq B", Range(2.0, 24.0)) = 13.0
        _SunPulseAmount ("Sun Pulse Amount", Range(0.0, 0.4)) = 0.07
        _SunPulseSpeed ("Sun Pulse Speed", Range(0.0, 6.0)) = 1.3

        [Header(Moon)]
        _MoonTex ("Moon Texture", 2D) = "white" {}
        _MoonColor ("Moon Color", Color) = (0.75, 0.82, 1.0, 1)
        _MoonSize ("Moon Size", Range(0.0005, 0.12)) = 0.03
        _MoonSoftness ("Moon Softness", Range(0.0001, 0.1)) = 0.008
        _MoonIntensity ("Moon Intensity", Range(0.0, 10.0)) = 1.4
        _MoonTexStrength ("Moon Texture Strength", Range(0.0, 1.0)) = 1.0
        _MoonBlobAmplitude ("Moon Blob Amplitude", Range(0.0, 0.8)) = 0.16
        _MoonWaveSpeed ("Moon Wave Speed", Range(0.0, 4.0)) = 0.45
        _MoonWaveFreqA ("Moon Wave Freq A", Range(2.0, 32.0)) = 11.0
        _MoonWaveFreqB ("Moon Wave Freq B", Range(2.0, 32.0)) = 18.0
        _MoonSharpness ("Moon Sharpness", Range(0.5, 4.0)) = 2.2
        _MoonPulseAmount ("Moon Pulse Amount", Range(0.0, 0.3)) = 0.03
        _MoonPulseSpeed ("Moon Pulse Speed", Range(0.0, 6.0)) = 0.75

        [Header(Stars)]
        _StarsIntensity ("Stars Intensity", Range(0.0, 5.0)) = 0.85
        _StarsDensity ("Stars Density", Range(50.0, 800.0)) = 260.0
        _StarsThreshold ("Stars Threshold", Range(0.90, 0.9999)) = 0.992
        _StarsSize ("Stars Size", Range(2.0, 30.0)) = 14.0
        _StarsHorizonFade ("Stars Horizon Fade", Range(0.0, 1.0)) = 0.35
        _StarTwinkle ("Star Twinkle", Range(0.0, 2.0)) = 0.35

        [Header(Cloud Haze)]
        _CloudColor ("Cloud Haze Color", Color) = (0.95, 0.70, 0.55, 1)
        _CloudStrength ("Cloud Haze Strength", Range(0.0, 1.0)) = 0.22
        _CloudScale ("Cloud Scale", Range(1.0, 30.0)) = 8.0
        _CloudSpeed ("Cloud Speed", Range(0.0, 1.0)) = 0.03

        [Header(Meridians)]
        _MeridianCount ("Meridian Count", Range(2, 64)) = 14
        _MeridianWidth ("Meridian Width", Range(0.001, 0.1)) = 0.010
        _MeridianSoftness ("Meridian Softness", Range(0.001, 0.08)) = 0.006
        _MeridianOpacity ("Meridian Opacity", Range(0.0, 1.0)) = 0.90
        _MeridianCoreStrength ("Meridian Core Strength", Range(0.0, 2.0)) = 1.15
        _MeridianGlowStrength ("Meridian Glow Strength", Range(0.0, 2.0)) = 0.35
        _MeridianCornerBlend ("Meridian Corner Blend", Range(0.01, 0.45)) = 0.08
        _MeridianCornerThicknessBoost ("Meridian Corner Thickness Boost", Range(0.0, 1.5)) = 0.30

        _MeridianTopFadeStart ("Meridian Top Fade Start", Range(-1.0, 1.0)) = 0.55
        _MeridianTopFadeEnd ("Meridian Top Fade End", Range(-1.0, 1.0)) = 0.92
        _MeridianBottomFadeStart ("Meridian Bottom Fade Start", Range(-1.0, 1.0)) = -0.02
        _MeridianBottomFadeEnd ("Meridian Bottom Fade End", Range(-1.0, 1.0)) = 0.08

        _MeridianSegmentCount ("Meridian Segment Count", Range(4, 40)) = 18
        _MeridianAngularity ("Meridian Angularity", Range(0.0, 0.25)) = 0.055
        _MeridianMotion ("Meridian Motion", Range(0.0, 0.08)) = 0.010
        _MeridianMotionSpeed ("Meridian Motion Speed", Range(0.0, 3.0)) = 0.35

        _MeridianColorA ("Meridian Color A", Color) = (0.60, 1.00, 0.95, 1.0)
        _MeridianColorB ("Meridian Color B", Color) = (0.80, 0.65, 1.00, 1.0)
        _MeridianColorC ("Meridian Color C", Color) = (0.55, 0.95, 0.78, 1.0)
        _MeridianColorFlowScale ("Meridian Color Flow Scale", Range(1.0, 20.0)) = 9.0
        _MeridianColorFlowSpeed ("Meridian Color Flow Speed", Range(0.0, 3.0)) = 0.45
        _MeridianSpacingJitter ("Meridian Spacing Jitter", Range(0.0, 0.48)) = 0.26
        _MeridianCornerSharpness ("Meridian Corner Sharpness", Range(0.001, 0.04)) = 0.008
        _MeridianBendStrength ("Meridian Bend Strength", Range(0.0, 2.5)) = 1.75
        _MeridianWidthVariation ("Meridian Width Variation", Range(0.0, 2.5)) = 1.10
        _MeridianWidthBlobSize ("Meridian Width Blob Size", Range(0.02, 0.22)) = 0.075
        _MeridianWidthTaper ("Meridian Width Taper", Range(0.0, 1.5)) = 0.45
        _MeridianWidthTransition ("Meridian Width Transition", Range(0.001, 0.06)) = 0.014

        [HideInInspector] _SunDir ("Sun Direction", Vector) = (0, 1, 0, 0)
        [HideInInspector] _MoonDir ("Moon Direction", Vector) = (0, -1, 0, 0)
    }

    SubShader
    {
        Tags
        {
            "Queue"="Background"
            "RenderType"="Background"
            "PreviewType"="Skybox"
        }

        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            #define SKY_PI 3.14159265359

            fixed4 _ZenithColor;
            fixed4 _HorizonColor;
            fixed4 _GroundColor;
            fixed4 _NightZenithColor;
            fixed4 _NightHorizonColor;
            fixed4 _SunsetColor;
            fixed4 _TwilightColor;

            float _AtmosphereThickness;
            float _HorizonSoftness;
            float _Exposure;

            float _PainterlyNoiseScale;
            float _PainterlyNoiseStrength;
            float _Banding;

            fixed4 _SunColor;
            float _SunSize;
            float _SunSoftness;
            float _SunIntensity;
            float _SunHaloIntensity;
            float _SunBlobAmplitude;
            float _SunWaveSpeed;
            float _SunWaveFreqA;
            float _SunWaveFreqB;
            float _SunPulseAmount;
            float _SunPulseSpeed;

            sampler2D _MoonTex;
            fixed4 _MoonColor;
            float _MoonSize;
            float _MoonSoftness;
            float _MoonIntensity;
            float _MoonTexStrength;
            float _MoonBlobAmplitude;
            float _MoonWaveSpeed;
            float _MoonWaveFreqA;
            float _MoonWaveFreqB;
            float _MoonSharpness;
            float _MoonPulseAmount;
            float _MoonPulseSpeed;
            float _MeridianSpacingJitter;
            float _MeridianCornerSharpness;
            float _MeridianBendStrength;

            float _StarsIntensity;
            float _StarsDensity;
            float _StarsThreshold;
            float _StarsSize;
            float _StarsHorizonFade;
            float _StarTwinkle;

            fixed4 _CloudColor;
            float _CloudStrength;
            float _CloudScale;
            float _CloudSpeed;

            float _MeridianCount;
            float _MeridianWidth;
            float _MeridianSoftness;
            float _MeridianOpacity;
            float _MeridianCoreStrength;
            float _MeridianGlowStrength;
            float _MeridianCornerBlend;
            float _MeridianCornerThicknessBoost;

            float _MeridianTopFadeStart;
            float _MeridianTopFadeEnd;
            float _MeridianBottomFadeStart;
            float _MeridianBottomFadeEnd;

            float _MeridianSegmentCount;
            float _MeridianAngularity;
            float _MeridianMotion;
            float _MeridianMotionSpeed;

            fixed4 _MeridianColorA;
            fixed4 _MeridianColorB;
            fixed4 _MeridianColorC;
            float _MeridianColorFlowScale;
            float _MeridianColorFlowSpeed;
            float _MeridianWidthVariation;
            float _MeridianWidthTransition;
            float _MeridianWidthBlobSize;
            float _MeridianWidthTaper;

            float4 _SunDir;
            float4 _MoonDir;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 viewDir : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.viewDir = normalize(mul((float3x3)unity_ObjectToWorld, v.vertex.xyz));
                return o;
            }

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

            float SunIrregularRadius(float2 uv, float baseSize, float t, float ampScale)
            {
                float angle = atan2(uv.y, uv.x);

                float pulse =
                    1.0 +
                    sin(t * _SunPulseSpeed) * _SunPulseAmount +
                    sin(t * (_SunPulseSpeed * 1.73) + 1.9) * (_SunPulseAmount * 0.45);

                float rot = angle - t * _SunWaveSpeed;

                float sectorNoise = FBM(float3(
                    cos(angle) * 2.1 + 3.7,
                    sin(angle) * 2.1 - 5.2,
                    t * 0.18
                ));

                float sectorMask = lerp(0.45, 1.0, smoothstep(0.25, 0.85, sectorNoise));

                float waveA = sin(rot * _SunWaveFreqA + t * 0.55);
                float waveB = sin(rot * _SunWaveFreqB - t * 0.31 + 1.7);
                float waveC = sin(rot * (_SunWaveFreqA + _SunWaveFreqB) * 0.35 + t * 0.22 - 0.8);

                float edgeWave = (waveA * 0.55 + waveB * 0.30 + waveC * 0.15) * sectorMask;

                float radialNoise = FBM(float3(
                    uv * (_SunWaveFreqA * 0.85) + float2(4.2, -7.1),
                    t * 0.28
                )) - 0.5;

                float radius =
                    baseSize *
                    pulse *
                    (1.0 + _SunBlobAmplitude * ampScale * (edgeWave + radialNoise * 0.55));

                return max(radius, baseSize * 0.50);
            }

            float SunBlobMask(float3 dir, float3 sunDir, float baseSize, float softness, float t, float ampScale)
            {
                float2 uv = GetLocalUV(dir, sunDir);
                float r = length(uv);
                float radius = SunIrregularRadius(uv, baseSize, t, ampScale);
                return 1.0 - smoothstep(radius, radius + softness, r);
            }

            float MoonIrregularRadius(float2 uv, float baseSize, float t, float ampScale)
            {
                float angle = atan2(uv.y, uv.x);

                float pulse =
                    1.0 +
                    sin(t * _MoonPulseSpeed + 0.5) * _MoonPulseAmount +
                    sin(t * (_MoonPulseSpeed * 1.61) - 0.9) * (_MoonPulseAmount * 0.35);

                float rot = angle + t * _MoonWaveSpeed;

                float sectorNoise = FBM(float3(
                    cos(angle) * 3.1 - 1.4,
                    sin(angle) * 3.1 + 2.9,
                    t * 0.15
                ));

                float sectorMask = lerp(0.55, 1.15, smoothstep(0.2, 0.85, sectorNoise));

                float waveA = SignedPow(sin(rot * _MoonWaveFreqA + t * 0.23), _MoonSharpness);
                float waveB = SignedPow(sin(rot * _MoonWaveFreqB - t * 0.17 + 0.8), _MoonSharpness * 1.10);
                float waveC = SignedPow(sin(rot * (_MoonWaveFreqA + _MoonWaveFreqB) * 0.43 + t * 0.11 - 1.2), max(1.0, _MoonSharpness * 0.9));

                float edgeWave = (waveA * 0.50 + waveB * 0.35 + waveC * 0.15) * sectorMask;

                float radialNoise = (FBM(float3(
                    uv * (_MoonWaveFreqA * 1.15) + float2(-3.4, 5.6),
                    t * 0.20
                )) - 0.5) * 2.0;

                radialNoise = SignedPow(radialNoise, max(1.0, _MoonSharpness * 0.8)) * 0.35;

                float radius =
                    baseSize *
                    pulse *
                    (1.0 + _MoonBlobAmplitude * ampScale * (edgeWave + radialNoise));

                return max(radius, baseSize * 0.38);
            }

            float StarField(float3 dir, float density, float threshold, float starSize, float twinkle)
            {
                float3 p = dir * density;
                float3 cell = floor(p);
                float3 local = frac(p) - 0.5;

                float rnd = Hash13(cell);
                float star = step(threshold, rnd);

                float flicker = 1.0 + sin(_Time.y * (2.0 + frac(rnd * 17.0) * 8.0) + rnd * 20.0) * twinkle;
                float flare = pow(saturate(1.0 - length(local) * 2.0), starSize);

                return star * flare * flicker;
            }

            float ComputeCloudLayerMask(float3 dir, float skyT)
            {
                float3 cloudDir = normalize(float3(
                    dir.x * 1.07 + 0.17,
                    dir.y * 0.58 + 0.31,
                    dir.z * 1.11 - 0.23
                ));

                float3 cloudSample = cloudDir * _CloudScale + float3(
                    _Time.y * _CloudSpeed,
                    3.71,
                    _Time.y * _CloudSpeed * 0.73
                );

                float cloudNoise = FBM(cloudSample);
                float cloudMask = smoothstep(0.56, 0.78, cloudNoise) * (1.0 - skyT) * saturate(dir.y + 0.15);

                return cloudMask;
            }

            float MeridianNodeOffset(float lineId, float nodeId, float t)
            {
                float baseRnd = Hash13(float3(lineId * 0.173, nodeId * 0.347, 4.123));
                float baseOffset = (baseRnd - 0.5) * 2.0 * _MeridianAngularity;

                float motionRnd = Hash13(float3(lineId * 0.271, nodeId * 0.619, 8.713));
                float motion = sin(t * _MeridianMotionSpeed + motionRnd * 6.2831853) * _MeridianMotion;

                return baseOffset + motion;
            }

            float MeridianWidthMul(float lineId, float nodeId)
            {
                float rnd = Hash13(float3(lineId * 0.151, nodeId * 0.731, 2.37));
                return lerp(0.75, 1.35, rnd);
            }

void GetMeridianLineShape(float stableLineId, float y01, float t, out float centerOffset, out float cornerMask, out float widthMul)
{
    centerOffset = 0.0;
    cornerMask = 0.0;

    float segCount = max(4.0, _MeridianSegmentCount);
    float sharpWidth = max(0.0015, _MeridianCornerSharpness);
    float timePhase = t * _MeridianMotionSpeed;

    // -----------------------------
    // ФОРМА ЛИНИИ
    // -----------------------------
    centerOffset += (Hash13(float3(stableLineId * 0.137, 1.71, 6.21)) - 0.5) * _MeridianAngularity * 0.30;

    [loop]
    for (int s = 1; s < 40; s++)
    {
        if (s >= (int)segCount)
            break;

        float sf = (float)s / segCount;

        float posRnd = Hash13(float3(stableLineId * 0.41 + 3.1, sf * 8.13, 7.7));
        float posJitter = (posRnd - 0.5) * (1.0 / segCount) * 1.25;

        float bendPos = saturate(
            sf +
            posJitter +
            sin(timePhase * 0.45 + stableLineId * 0.29 + sf * 12.0) * _MeridianMotion * 0.18
        );

        float activeRnd = Hash13(float3(stableLineId * 0.83 + 1.1, s * 1.37, 2.17));
        float active = step(0.22, activeRnd);

        float dirRnd = Hash13(float3(stableLineId * 0.29 + 9.1, s * 1.91, 4.7));
        float bendDir = dirRnd < 0.5 ? -1.0 : 1.0;

        float ampRnd = pow(Hash13(float3(stableLineId * 0.53 + 6.4, s * 0.71, 8.8)), 0.65);
        float bendAmp = lerp(0.70, 1.90, ampRnd) * _MeridianAngularity * _MeridianBendStrength;

        float stepMask = smoothstep(bendPos - sharpWidth, bendPos + sharpWidth, y01);
        centerOffset += active * bendDir * bendAmp * stepMask;

        float localCorner = 1.0 - smoothstep(sharpWidth * 0.8, sharpWidth * 4.0, abs(y01 - bendPos));
        cornerMask = max(cornerMask, active * localCorner);
    }

    float plateau = floor(y01 * segCount) / segCount;
    centerOffset += sin(plateau * 17.0 + stableLineId * 0.77 + timePhase * 0.4) * _MeridianMotion * 0.05;

    // -----------------------------
    // ТОЛЩИНА ЛИНИИ
    // -----------------------------

    // базовая толщина конкретной линии
    float baseWidth = lerp(0.42, 0.95, Hash13(float3(stableLineId * 0.151, 2.37, 0.0)));

    // общий taper по высоте:
    // снизу чуть жирнее, кверху уже
    float topBottomTaper = lerp(
        1.0 + _MeridianWidthTaper,
        1.0 - _MeridianWidthTaper * 0.55,
        smoothstep(0.0, 1.0, y01)
    );

    // локальные "раздутия" по длине линии — это главное отличие от прошлой версии
    float blobWidth = 0.0;

    [unroll]
    for (int b = 0; b < 5; b++)
    {
        float fb = (float)b;

        float blobPos = lerp(
            0.08, 0.94,
            Hash13(float3(stableLineId * 0.91 + 2.7, fb * 1.73, 5.9))
        );

        float blobRadius = lerp(
            _MeridianWidthBlobSize * 0.55,
            _MeridianWidthBlobSize * 1.55,
            Hash13(float3(stableLineId * 0.37 + 8.2, fb * 0.93, 1.4))
        );

        float blobStrength = lerp(
            0.35, 1.55,
            Hash13(float3(stableLineId * 0.63 + 4.1, fb * 1.31, 7.2))
        );

        float blobMask = 1.0 - smoothstep(
            blobRadius,
            blobRadius * 1.75,
            abs(y01 - blobPos)
        );

        blobWidth += blobMask * blobStrength;
    }

    // лёгкая ступенчатая модуляция, чтобы между blob-ами линия не была мёртвой
    float bandPhase = y01 * (segCount * 1.35) + stableLineId * 1.17;
    float bandMask = 0.5 + 0.5 * sin(bandPhase);
    bandMask = lerp(0.80, 1.18, pow(bandMask, 1.15));

    // чуть-чуть живого шума вдоль линии
    float microWidth =
        (FBM(float3(stableLineId * 0.53 + 1.7, y01 * 5.5, t * 0.06)) - 0.5) *
        0.18;

    widthMul =
        baseWidth * topBottomTaper * bandMask +
        blobWidth * _MeridianWidthVariation +
        microWidth;

    widthMul = max(0.18, widthMul);

    // углы можно дополнительно утолщать
    widthMul *= 1.0 + cornerMask * _MeridianCornerThicknessBoost * 0.22;
}

void ComputeMeridianData(float3 dir, float t, out float coreMask, out float glowMask, out float3 lineColor)
{
    dir = normalize(dir);

    float longitude = atan2(dir.x, dir.z);
    float lon01 = longitude / (2.0 * SKY_PI) + 0.5;
    float y01 = saturate(dir.y * 0.5 + 0.5);

    float grid = lon01 * _MeridianCount;
    float baseId = floor(grid);

    float bestDelta = 9999.0;
    float bestLineId = 0.0;
    float bestCornerMask = 0.0;
    float bestWidthMul = 1.0;

    // проверяем соседние линии, потому что расстояние между ними теперь неравномерное
    [unroll]
    for (int n = -2; n <= 2; n++)
    {
        float rawLineId = baseId + n;

        float stableLineId = rawLineId;
        if (stableLineId < 0.0) stableLineId += _MeridianCount;
        if (stableLineId >= _MeridianCount) stableLineId -= _MeridianCount;

        // нерегулярная дистанция между линиями
        float spacingRndA = Hash13(float3(stableLineId * 0.197, 7.13, 1.93));
        float spacingRndB = Hash13(float3(stableLineId * 0.611, 5.11, 9.30));
        float clusterRnd  = Hash13(float3(stableLineId * 0.411, 2.17, 6.83));

        float spacingShift = (spacingRndA - 0.5) * 2.0 * _MeridianSpacingJitter;

        // иногда соседние линии подтягиваются ближе друг к другу
        float clusterDir = spacingRndB < 0.5 ? -1.0 : 1.0;
        float clusterAmt = step(0.72, clusterRnd) * lerp(0.10, 0.32, clusterRnd) * _MeridianSpacingJitter;
        spacingShift += clusterDir * clusterAmt;

        spacingShift = clamp(spacingShift, -0.46, 0.46);

        float centerOffset;
        float cornerMask;
        float widthMul;
        GetMeridianLineShape(stableLineId, y01, t, centerOffset, cornerMask, widthMul);

        float candidateCenter = rawLineId + 0.5 + spacingShift + centerOffset;
        float delta = abs(grid - candidateCenter);

        if (delta < bestDelta)
        {
            bestDelta = delta;
            bestLineId = stableLineId;
            bestCornerMask = cornerMask;
            bestWidthMul = widthMul;
        }
    }

    float lineWidth =
        _MeridianWidth *
        bestWidthMul *
        (1.0 + bestCornerMask * _MeridianCornerThicknessBoost);

    float coreSoftness = max(_MeridianSoftness * 0.45, lineWidth * 0.12);
    float glowSoftness = max(_MeridianSoftness * 1.15, lineWidth * 0.34);

    coreMask = 1.0 - smoothstep(lineWidth, lineWidth + coreSoftness, bestDelta);
    glowMask = 1.0 - smoothstep(lineWidth * 1.85, lineWidth * 1.85 + glowSoftness, bestDelta);

    float phase1 = y01 * _MeridianColorFlowScale - t * _MeridianColorFlowSpeed + bestLineId * 0.41;
    float phase2 = y01 * (_MeridianColorFlowScale * 0.63) + t * (_MeridianColorFlowSpeed * 0.73) + bestLineId * 0.89 + 1.7;
    float phase3 = y01 * (_MeridianColorFlowScale * 1.21) - t * (_MeridianColorFlowSpeed * 0.51) + bestLineId * 0.23 + 4.2;

    float w1 = 0.5 + 0.5 * sin(phase1);
    float w2 = 0.5 + 0.5 * sin(phase2);
    float w3 = 0.5 + 0.5 * sin(phase3);

    float3 aurora =
        _MeridianColorA.rgb * w1 +
        _MeridianColorB.rgb * w2 +
        _MeridianColorC.rgb * w3;

    aurora /= max(w1 + w2 + w3, 0.0001);

    float shimmer = 0.84 + 0.16 * sin(phase1 * 1.55 + phase2 * 0.95);
    lineColor = saturate(aurora * shimmer);
}

            fixed4 frag(v2f i) : SV_Target
            {
                float3 dir = normalize(i.viewDir);
                float y = dir.y;

                float3 sunDir = normalize(_SunDir.xyz);
                float3 moonDir = normalize(_MoonDir.xyz);

                float sunHeight = sunDir.y;
                float moonHeight = moonDir.y;

                float dayFactor = smoothstep(-0.08, 0.10, sunHeight);
                float nightFactor = 1.0 - dayFactor;
                float twilight = 1.0 - smoothstep(0.02, 0.18, abs(sunHeight));

                float skyBase = saturate(y * 0.5 + 0.5);

                float3 painterSample = dir * _PainterlyNoiseScale + float3(17.3, 9.1, -4.7);
                painterSample += float3(_Time.y * 0.01, _Time.y * 0.02, _Time.y * 0.013);

                float painterNoise = FBM(painterSample);
                skyBase += (painterNoise - 0.5) * _PainterlyNoiseStrength;
                skyBase = saturate(skyBase);

                float skyT = pow(skyBase, 1.0 / max(_AtmosphereThickness, 0.001));
                skyT = StylizeBand(skyT, _Banding);

                float3 daySky = lerp(_HorizonColor.rgb, _ZenithColor.rgb, skyT);
                float3 nightSky = lerp(_NightHorizonColor.rgb, _NightZenithColor.rgb, skyT);
                float3 twilightSky = lerp(nightSky, _TwilightColor.rgb, (1.0 - skyT) * twilight);
                float3 skyColor = lerp(twilightSky, daySky, dayFactor);

                float sunsetHeight = 1.0 - smoothstep(0.02, 0.14, abs(sunHeight));
                float sunsetHorizon = (1.0 - skyT) * smoothstep(-0.05, 0.35, y);
                float sunsetFactor = sunsetHeight * sunsetHorizon;

                skyColor = lerp(skyColor, _SunsetColor.rgb, sunsetFactor * 0.75);

                float cloudMask = ComputeCloudLayerMask(dir, skyT);
                float3 cloudCol = lerp(_TwilightColor.rgb, _CloudColor.rgb, dayFactor);
                skyColor = lerp(skyColor, cloudCol, cloudMask * _CloudStrength);

                float horizonBlend = smoothstep(-_HorizonSoftness, _HorizonSoftness, y);
                float3 baseColor = lerp(_GroundColor.rgb, skyColor, horizonBlend);

                float sunTime = _Time.y;

                float sunMask = SunBlobMask(
                    dir,
                    sunDir,
                    _SunSize,
                    _SunSoftness,
                    sunTime,
                    1.0
                );

                float sunHalo = SunBlobMask(
                    dir,
                    sunDir,
                    _SunSize * 4.8,
                    _SunSoftness * 10.0,
                    sunTime * 0.6,
                    0.28
                );

                float sunOuterHalo = SunBlobMask(
                    dir,
                    sunDir,
                    _SunSize * 9.5,
                    _SunSoftness * 22.0,
                    sunTime * 0.4,
                    0.16
                );

                float sunVisible = smoothstep(-0.02, 0.02, sunHeight);

                float3 sun = _SunColor.rgb * sunMask * _SunIntensity * sunVisible;
                float3 halo = _SunColor.rgb * sunHalo * _SunHaloIntensity * twilight * sunVisible;
                float3 warmGlow = _SunsetColor.rgb * sunOuterHalo * 0.45 * sunsetFactor;

                float moonTime = _Time.y;
                float2 moonLocal = GetLocalUV(dir, moonDir);
                float moonRadius = MoonIrregularRadius(moonLocal, _MoonSize, moonTime, 1.0);
                float moonMask = 1.0 - smoothstep(moonRadius, moonRadius + _MoonSoftness, length(moonLocal));

                float2 moonUV = BuildMoonUV(moonLocal, moonRadius);
                fixed4 moonSample = tex2D(_MoonTex, moonUV);

                float3 moonTexColor = lerp(float3(1,1,1), moonSample.rgb, _MoonTexStrength);
                float moonAlpha = lerp(1.0, moonSample.a, _MoonTexStrength);

                float moonVisible = smoothstep(-0.02, 0.02, moonHeight);
                float moonRiseFactor = smoothstep(-0.03, 0.18, moonHeight);

                float3 moon =
                    _MoonColor.rgb *
                    moonTexColor *
                    moonMask *
                    moonAlpha *
                    _MoonIntensity *
                    nightFactor *
                    moonVisible *
                    moonRiseFactor;

                float stars = StarField(dir, _StarsDensity, _StarsThreshold, _StarsSize, _StarTwinkle);
                float starsHorizon = saturate((y + _StarsHorizonFade) / max(_StarsHorizonFade, 0.0001));
                stars *= starsHorizon * nightFactor;

                float3 starsColor = float3(0.85, 0.90, 1.0) * stars * _StarsIntensity;

                float3 col = baseColor + sun + halo + warmGlow + moon + starsColor;

                float meridianCore;
                float meridianGlow;
                float3 meridianColor;
                ComputeMeridianData(dir, _Time.y, meridianCore, meridianGlow, meridianColor);

                float meridianBottomFade = smoothstep(_MeridianBottomFadeStart, _MeridianBottomFadeEnd, dir.y);
                float meridianTopFade = 1.0 - smoothstep(_MeridianTopFadeStart, _MeridianTopFadeEnd, dir.y);
                float meridianFade = saturate(meridianBottomFade * meridianTopFade);

                float meridianOverlay = saturate(
                    meridianCore * _MeridianCoreStrength +
                    meridianGlow * _MeridianGlowStrength
                ) * meridianFade * _MeridianOpacity;

                float3 meridianFinalColor = lerp(meridianColor, float3(1.0, 1.0, 1.0), meridianCore * 0.35);
                col = lerp(col, meridianFinalColor, meridianOverlay);

                float dither = (Hash13(dir * 173.137) - 0.5) / 255.0;
                col += dither;

                col *= _Exposure;

                return float4(saturate(col), 1.0);
            }
            ENDHLSL
        }
    }

    FallBack Off
}