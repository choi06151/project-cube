// 큐브 화면의 우주 배경. 화면 전체를 덮는 사각형을 깊이와 상관없이 가장 먼저 그린다(직교 카메라라 스카이박스를 쓰지 않는다).
// 2026-12-13 큐브 전체 화면 3차: 성운·별을 줄여 큐브가 주인공이 되게(PROVISIONAL(확정 아님)).
// 2026-12-15 세련되게 다듬기: 덩어리진 보라 구름 대신 비스듬한 은하 띠 하나 + 정렬 디더(Bayer)로 끊은 부드러운 그라데이션.
// 별은 띠 안에서 더 촘촘하고, 대기광은 계단 띠 없이 디더로 이어진다. PROVISIONAL(확정 아님): 색·띠 각도·폭·세기.
// 도트 격자(_PixelSize 화면 픽셀 = 1도트)에 맞춘 별 세 겹 + 계단식으로 끊어 낸 성운 + 가장자리 어둡힘. 월드 좌표를 읽지 않아 큐브를 돌려도 제자리다.
Shader "CUBE/SpaceBackdrop"
{
    Properties
    {
        _PixelSize ("Screen Pixels Per Dot", Float) = 3
        _Deep ("Deep Space", Color) = (0.010, 0.014, 0.042, 1)
        _Mid ("Horizon Glow", Color) = (0.038, 0.050, 0.130, 1)
        _NebulaA ("Nebula A", Color) = (0.30, 0.20, 0.56, 1)
        _NebulaB ("Nebula B", Color) = (0.12, 0.46, 0.60, 1)
        _NebulaStrength ("Nebula Strength", Range(0, 1)) = 0.13
        _StarDensity ("Star Density", Range(0, 1)) = 0.42
        _Twinkle ("Twinkle Speed", Float) = 1.4
        _Drift ("Nebula Drift", Float) = 0.004
        _HaloColor ("Cube Halo", Color) = (0.20, 0.34, 0.66, 1)
        _HaloRadius ("Cube Halo Radius (screen height)", Float) = 0.42
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "IgnoreProjector" = "True" "PreviewType" = "Plane" }

        Pass
        {
            ZWrite Off
            ZTest Always
            Cull Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _PixelSize;
            fixed4 _Deep;
            fixed4 _Mid;
            fixed4 _NebulaA;
            fixed4 _NebulaB;
            float _NebulaStrength;
            float _StarDensity;
            float _Twinkle;
            float _Drift;
            fixed4 _HaloColor;
            float _HaloRadius;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            // 정점이 곧 클립 좌표(-1~1)다. 깊이는 어느 플랫폼에서나 유효한 값이면 되고 ZTest Always 라 겹침에 영향이 없다.
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = float4(v.vertex.x, v.vertex.y, 0.5, 1.0);
                o.uv = (v.vertex.xy * 0.5) + 0.5;
                return o;
            }

            float hash11(float2 p)
            {
                float3 p3 = frac(float3(p.x, p.y, p.x) * 0.1031);
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.x + p3.y) * p3.z);
            }

            float2 hash22(float2 p)
            {
                float3 p3 = frac(float3(p.x, p.y, p.x) * float3(0.1031, 0.1030, 0.0973));
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.xx + p3.yz) * p3.zy);
            }

            float valueNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - (2.0 * f));
                float a = hash11(i);
                float b = hash11(i + float2(1, 0));
                float c = hash11(i + float2(0, 1));
                float d = hash11(i + float2(1, 1));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float fbm(float2 p)
            {
                float sum = 0.0;
                float amplitude = 0.5;
                for (int octave = 0; octave < 4; octave++)
                {
                    sum += valueNoise(p) * amplitude;
                    p = (p * 2.03) + 17.0;
                    amplitude *= 0.5;
                }

                return sum;
            }

            // 4×4 정렬 디더 문턱(0~1). 도트 격자 좌표로 찍어 계단 띠 대신 점묘로 이어지는 그라데이션을 만든다.
            float bayer4(float2 p)
            {
                int2 i = int2(fmod(p, 4.0));
                const float m[16] = { 0.0, 8.0, 2.0, 10.0, 12.0, 4.0, 14.0, 6.0, 3.0, 11.0, 1.0, 9.0, 15.0, 7.0, 13.0, 5.0 };
                return (m[(i.y * 4) + i.x] + 0.5) / 16.0;
            }

            float ditherQuantize(float v, float levels, float2 dotPos)
            {
                return saturate(floor((v * levels) + bayer4(dotPos)) / levels);
            }

            // 한 겹의 별. cell 도트 크기의 칸마다 확률적으로 도트 하나를 찍고, 밝은 별은 십자로 번진다.
            float starLayer(float2 dotPos, float cell, float density, float speed, float seed, bool glint)
            {
                float2 id = floor(dotPos / cell);
                float2 h = hash22(id + seed);
                if (h.x > density)
                {
                    return 0.0;
                }

                float2 spot = 1.0 + floor(hash22(id + seed + 7.7) * (cell - 2.0));
                float2 local = dotPos - (id * cell) - spot;
                float hit = (abs(local.x) < 0.5 && abs(local.y) < 0.5) ? 1.0 : 0.0;
                float arm = (abs(local.x) + abs(local.y) < 1.5 && hit < 0.5) ? 1.0 : 0.0;
                float phase = (_Time.y * _Twinkle * speed) + (h.y * 40.0);
                float blink = 0.55 + (0.45 * sin(phase));
                // 깜빡임을 두세 단계로 끊어 도트답게 한다.
                blink = floor(blink * 3.0 + 0.5) / 3.0;
                float strength = lerp(0.45, 1.0, hash11(id + seed + 3.3));
                return ((hit * strength * blink) + (glint ? arm * 0.32 * blink * strength : 0.0));
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 screen = i.uv * _ScreenParams.xy;
                float2 dotPos = floor(screen / max(_PixelSize, 1.0));
                float2 dotRes = _ScreenParams.xy / max(_PixelSize, 1.0);
                float2 uv = dotPos / dotRes;

                // 바탕: 위쪽은 깊은 남색, 아래쪽으로 갈수록 은은한 보랏빛.
                float3 color = lerp(_Mid.rgb, _Deep.rgb, smoothstep(0.0, 1.0, uv.y));

                // 은하 띠: 화면을 비스듬히 가로지르는 먼지 띠 하나(가운데 청록, 가장자리 보라). 큐브 중심에서 살짝 비껴 있어 바깥에서 또렷이 보인다.
                float2 p = (uv - 0.5) * float2(_ScreenParams.x / _ScreenParams.y, 1.0);
                const float2 bandAxis = float2(0.88, 0.47);
                float across = dot(p, float2(-bandAxis.y, bandAxis.x)) - 0.20;
                float along = dot(p, bandAxis);
                float band = exp(-across * across * 22.0);
                float2 np = (float2(along, across) * 5.5) + float2(_Time.y * _Drift, 0.0);
                float wisp = fbm(np + float2(3.1, 1.7));
                float core = fbm((np * 1.9) + float2(11.5, 6.2));
                float cloud = band * smoothstep(0.30, 0.78, wisp);
                float ambient = 0.10 * smoothstep(0.50, 0.85, fbm((dotPos * 0.008) + float2(30.0, 4.0)));
                float density = ditherQuantize(saturate((cloud * 1.25) + ambient), 6.0, dotPos);
                float3 nebulaColor = lerp(_NebulaA.rgb, _NebulaB.rgb, smoothstep(0.35, 0.85, band * core * 1.6));
                color += nebulaColor * density * _NebulaStrength;

                // 별: 먼 별(촘촘·희미) → 중간 → 가까운 별(드물고 밝고 십자로 번짐). 은하 띠 안에서는 더 촘촘하다.
                float starBoost = 1.0 + (band * 1.2);
                float far = starLayer(dotPos, 6.0, 0.50 * _StarDensity * starBoost, 0.6, 1.0, false);
                float mid = starLayer(dotPos, 12.0, 0.42 * _StarDensity * starBoost, 1.0, 5.0, false);
                float near = starLayer(dotPos, 36.0, 0.26 * _StarDensity, 1.6, 9.0, true);
                float3 tint = lerp(float3(0.70, 0.84, 1.0), float3(1.0, 0.92, 0.76), hash11(floor(dotPos / 36.0) + 2.0));
                color += float3(0.50, 0.60, 0.90) * far * 0.50;
                color += float3(0.82, 0.90, 1.0) * mid * 0.75;
                color += tint * near * 0.90;

                // 큐브 둘레 대기광: 계단 띠 대신 디더로 매끈하게 이어지는 은은한 푸른 빛. 큐브가 우주에 떠 있는 행성처럼 보이게 한다.
                float haloDistance = length(p) / max(_HaloRadius, 0.01);
                float halo = saturate(1.0 - ((haloDistance - 0.85) / 0.95));
                halo = ditherQuantize(pow(halo, 2.1), 12.0, dotPos);
                // 2026-12-15 큐브 실루엣 분리: 후광을 한 단 키우고 약 8초 주기로 ±7% 숨 쉬게 한다. PROVISIONAL(확정 아님).
                float breathe = 1.0 + (0.07 * sin(_Time.y * 0.8));
                color += _HaloColor.rgb * halo * 0.48 * breathe;

                // 가장자리를 눌러 큐브가 화면 가운데서 돋보이게 한다.
                float2 centered = i.uv - 0.5;
                float vignette = 1.0 - (smoothstep(0.60, 1.05, length(centered * float2(1.0, 1.15))) * 0.62);
                color *= vignette;
                return fixed4(saturate(color), 1.0);
            }
            ENDCG
        }
    }
}
