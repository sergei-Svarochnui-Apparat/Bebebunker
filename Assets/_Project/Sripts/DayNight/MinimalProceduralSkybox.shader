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

        [Header(Moon)]
        _MoonTex ("Moon Texture", 2D) = "white" {}
        _MoonColor ("Moon Color", Color) = (0.75, 0.82, 1.0, 1)
        _MoonSize ("Moon Size", Range(0.0005, 0.12)) = 0.03
        _MoonSoftness ("Moon Softness", Range(0.0001, 0.1)) = 0.01
        _MoonIntensity ("Moon Intensity", Range(0.0, 10.0)) = 1.4
        _MoonTexStrength ("Moon Texture Strength", Range(0.0, 1.0)) = 1.0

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

        [Header(Anomaly)]
        _AnomalyLineColor ("Anomaly Line Color", Color) = (0.96, 0.98, 1.0, 1)
        _AnomalyGlowColor ("Anomaly Glow Color", Color) = (0.62, 0.74, 1.0, 1)
        _AnomalyAccentColor ("Anomaly Accent Color", Color) = (1.0, 0.78, 0.38, 1)
        _AnomalyRadius ("Anomaly Radius", Range(0.05, 1.2)) = 0.52
        _AnomalyCoreRadius ("Anomaly Core Radius", Range(0.01, 0.8)) = 0.18
        _AnomalyLineScale ("Anomaly Line Scale", Range(4.0, 40.0)) = 14.0
        _AnomalyLineWidth ("Anomaly Line Width", Range(0.01, 0.45)) = 0.11
        _AnomalyDistort ("Anomaly Distort", Range(0.0, 3.0)) = 0.85
        _AnomalyIntensity ("Anomaly Intensity", Range(0.0, 5.0)) = 1.15
        _AnomalyPulse ("Anomaly Pulse", Range(0.0, 2.0)) = 0.35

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

            sampler2D _MoonTex;
            fixed4 _MoonColor;
            float _MoonSize;
            float _MoonSoftness;
            float _MoonIntensity;
            float _MoonTexStrength;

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

            fixed4 _AnomalyLineColor;
            fixed4 _AnomalyGlowColor;
            fixed4 _AnomalyAccentColor;
            float _AnomalyRadius;
            float _AnomalyCoreRadius;
            float _AnomalyLineScale;
            float _AnomalyLineWidth;
            float _AnomalyDistort;
            float _AnomalyIntensity;
            float _AnomalyPulse;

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

            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 345.45));
                p += dot(p, p + 34.345);
                return frac(p.x * p.y);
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

                for (int i = 0; i < 4; i++)
                {
                    v += Noise3D(p) * a;
                    p *= 2.0;
                    a *= 0.5;
                }

                return v;
            }

            float SoftDisc(float3 dir, float3 discDir, float size, float softness)
            {
                float d = distance(dir, discDir);
                return 1.0 - smoothstep(size, size + softness, d);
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

            float2 BuildMoonUV(float3 dir, float3 moonDir, float moonSize)
            {
                float2 local = GetLocalUV(dir, moonDir);
                return local / moonSize * 0.5 + 0.5;
            }

            float StylizeBand(float value, float amount)
            {
                float steps = lerp(64.0, 6.0, amount);
                return floor(value * steps) / steps;
            }

            float IsoLine(float field, float width)
            {
                float aa = max(fwidth(field), 0.001);
                return 1.0 - smoothstep(width, width + aa, abs(frac(field) - 0.5));
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 dir = normalize(i.viewDir);
                float y = dir.y;

                float3 sunDir = normalize(_SunDir.xyz);
                float3 moonDir = normalize(_MoonDir.xyz);
                float3 anomalyDir = float3(0.0, 1.0, 0.0);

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
                float cloudMask = smoothstep(0.56, 0.78, cloudNoise) * (1.0 - skyT) * saturate(y + 0.15);

                float3 cloudCol = lerp(_TwilightColor.rgb, _CloudColor.rgb, dayFactor);
                skyColor = lerp(skyColor, cloudCol, cloudMask * _CloudStrength);

                float horizonBlend = smoothstep(-_HorizonSoftness, _HorizonSoftness, y);
                float3 baseColor = lerp(_GroundColor.rgb, skyColor, horizonBlend);

                // =========================================================
                // ANOMALY: 4D overlay / white contour-circuit lines in zenith
                // =========================================================
                float2 anomalyUV = GetLocalUV(dir, anomalyDir);
                float anomalyR = length(anomalyUV);

                float anomalyMask = 1.0 - smoothstep(_AnomalyCoreRadius, _AnomalyRadius, anomalyR);
                float anomalyOuter = 1.0 - smoothstep(_AnomalyRadius * 0.72, _AnomalyRadius, anomalyR);
                float anomalyCore = 1.0 - smoothstep(_AnomalyCoreRadius * 0.65, _AnomalyCoreRadius, anomalyR);

                float t = _Time.y * 0.16;

                float2 aBase = anomalyUV * _AnomalyLineScale;

                float2 aWarp = float2(
                    FBM(float3(aBase * 0.22 + float2(12.1, -4.3), t * 0.70)),
                    FBM(float3(aBase.yx * 0.25 + float2(-7.8, 18.6), t * 0.63))
                ) - 0.5;

                float2 a = aBase + aWarp * (_AnomalyDistort * 4.0);

                float fieldA = a.y + FBM(float3(a * 0.35 + 5.0, t)) * 1.8 + anomalyR * 8.0;
                float fieldB = a.x * 0.65 - a.y * 0.35 + FBM(float3(a * 0.28 - 9.0, t * 0.8)) * 1.6;

                float lineA = IsoLine(fieldA, _AnomalyLineWidth);
                float lineB = IsoLine(fieldB, _AnomalyLineWidth * 0.78);

                float circuitLines = max(lineA, lineB * 0.75);

                float2 nodeGridUV = a * 0.35;
                float2 nodeCell = floor(nodeGridUV);
                float2 nodeLocal = frac(nodeGridUV) - 0.5;
                float nodeRnd = Hash21(nodeCell + 17.4);
                float nodeMask = step(0.72, nodeRnd);
                float node = (1.0 - smoothstep(0.05, 0.12, length(nodeLocal))) * nodeMask;

                float pulse = 1.0 + sin(_Time.y * (1.3 + _AnomalyPulse) + anomalyR * 18.0) * (_AnomalyPulse * 0.18);

                // слегка затемняем центр, чтобы аномалия читалась
                baseColor = lerp(baseColor, baseColor * 0.76 + _TwilightColor.rgb * 0.06, anomalyMask * 0.28);

                float3 anomalyGlow =
                    _AnomalyGlowColor.rgb *
                    (anomalyOuter * (0.35 + anomalyCore * 0.55)) *
                    (0.55 + twilight * 0.25) *
                    _AnomalyIntensity;

                float3 anomalyLines =
                    _AnomalyLineColor.rgb *
                    circuitLines *
                    anomalyMask *
                    pulse *
                    _AnomalyIntensity;

                float3 anomalyNodes =
                    _AnomalyAccentColor.rgb *
                    node *
                    anomalyMask *
                    0.65 *
                    _AnomalyIntensity;

                float3 anomalyColor = anomalyGlow + anomalyLines + anomalyNodes;

                // Sun
                float sunMask = SoftDisc(dir, sunDir, _SunSize, _SunSoftness);
                float sunHalo = SoftDisc(dir, sunDir, _SunSize * 8.0, _SunSoftness * 12.0);
                float sunOuterHalo = SoftDisc(dir, sunDir, _SunSize * 16.0, _SunSoftness * 26.0);

                float sunVisible = smoothstep(-0.02, 0.02, sunHeight);

                float3 sun = _SunColor.rgb * sunMask * _SunIntensity * sunVisible;
                float3 halo = _SunColor.rgb * sunHalo * _SunHaloIntensity * twilight * sunVisible;
                float3 warmGlow = _SunsetColor.rgb * sunOuterHalo * 0.55 * sunsetFactor;

                // Moon
                float moonMask = SoftDisc(dir, moonDir, _MoonSize, _MoonSoftness);
                float2 moonUV = BuildMoonUV(dir, moonDir, _MoonSize);
                fixed4 moonSample = tex2D(_MoonTex, moonUV);

                float3 moonTexColor = lerp(float3(1,1,1), moonSample.rgb, _MoonTexStrength);
                float moonAlpha = lerp(1.0, moonSample.a, _MoonTexStrength);

                float moonVisible = smoothstep(-0.02, 0.02, moonHeight);
                float moonRiseFactor = smoothstep(-0.03, 0.18, moonHeight);

                float3 moon = _MoonColor.rgb * moonTexColor * moonMask * moonAlpha * _MoonIntensity * nightFactor * moonVisible * moonRiseFactor;

                // Stars
                float stars = StarField(dir, _StarsDensity, _StarsThreshold, _StarsSize, _StarTwinkle);
                float starsHorizon = saturate((y + _StarsHorizonFade) / max(_StarsHorizonFade, 0.0001));
                stars *= starsHorizon * nightFactor;

                // внутри аномалии звёзды приглушаем
                stars *= (1.0 - anomalyMask * 0.65);

                float3 starsColor = float3(0.85, 0.90, 1.0) * stars * _StarsIntensity;

                float3 col = baseColor + anomalyColor + sun + halo + warmGlow + moon + starsColor;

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