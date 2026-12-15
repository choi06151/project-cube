// 탐험 화면의 패럴랙스 원경: 하늘색 위에 산 능선 두 겹과 구름 띠를 도트 격자로 그린다(디렉터 요청 2026-12-15, 개선 5).
// 화면 전체 사각형을 가장 먼저 그리고 지형이 그 위를 덮는다. 색은 호출한 쪽이 하늘색에서 파생해 넘기므로 시간대·군계·날씨를 그대로 따른다.
// 모양은 군계별 (높이, 뾰족함, 빈도, 구름) 값(_Ridge)으로 바뀐다. PROVISIONAL(확정 아님): 모든 수치는 시험값이다.
Shader "CUBE/DistantBackdrop"
{
    Properties
    {
        _PixelSize ("Screen Pixels Per Dot", Float) = 3
        _Sky ("Sky", Color) = (0.55, 0.63, 0.67, 1)
        _FarColor ("Far Ridge", Color) = (0.5, 0.58, 0.62, 1)
        _NearColor ("Near Ridge", Color) = (0.42, 0.5, 0.54, 1)
        _RimColor ("Ridge Rim Light", Color) = (0.7, 0.72, 0.7, 1)
        _CloudColor ("Cloud", Color) = (0.8, 0.84, 0.86, 1)
        _Ridge ("Height, Jagged, Frequency, Cloud", Vector) = (0.05, 0.3, 2, 0.5)
        _Scroll ("Scroll Far, Near, Cloud, Seed", Vector) = (0, 0, 0, 0)
        _Scroll2 ("Horizon (screen height fraction), -, -, -", Vector) = (0.8, 0, 0, 0)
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
            fixed4 _Sky;
            fixed4 _FarColor;
            fixed4 _NearColor;
            fixed4 _RimColor;
            fixed4 _CloudColor;
            float4 _Ridge;
            float4 _Scroll;
            float4 _Scroll2;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            // 정점이 곧 클립 좌표다. 렌더 텍스처에 그릴 때 뒤집히는 클립 y 는 _ProjectionParams.x 로 맞추고,
            // 모양 계산용 uv 는 화면 위쪽이 1 이 되게 정점에서 직접 만든다(SV_POSITION 의 위아래는 경로마다 달라 쓰지 않는다).
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = float4(v.vertex.x, v.vertex.y * _ProjectionParams.x, 0.5, 1.0);
                o.uv = (v.vertex.xy * 0.5) + 0.5;
                return o;
            }

            float hash11(float p)
            {
                p = frac(p * 0.1031);
                p *= p + 33.33;
                p *= p + p;
                return frac(p);
            }

            float valueNoise(float x)
            {
                float i = floor(x);
                float f = frac(x);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(hash11(i), hash11(i + 1.0), f);
            }

            // 능선 높이(0~1): 낮은 주파수 몸통 + 잔 굴곡. jag 가 클수록 뾰족한 봉우리 모양으로 접는다.
            float ridge(float x, float seed, float freq, float jag)
            {
                float n = valueNoise(x * freq + seed) * 0.58
                        + valueNoise(x * freq * 2.3 + seed * 1.7 + 11.0) * 0.28
                        + valueNoise(x * freq * 5.1 + seed * 2.9 + 23.0) * 0.14;
                float peak = 1.0 - abs(2.0 * n - 1.0);
                return lerp(n, peak, jag);
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // 도트 격자: 화면 높이를 1 로 둔 좌표(해상도와 무관한 모양).
                float2 dot2 = floor(i.uv * _ScreenParams.xy / max(1.0, _PixelSize));
                float2 q = dot2 * _PixelSize / _ScreenParams.y;
                float seed = _Scroll.w;

                float amp = _Ridge.x;
                float jag = _Ridge.y;
                float freq = _Ridge.z;
                float cloudAmount = _Ridge.w;

                float3 color = _Sky.rgb;

                // 구름 띠: 가로로 길게 늘인 값 노이즈를 세 단계로 끊는다.
                float cx = (q.x * _ScreenParams.y + _Scroll.z) / _ScreenParams.y;
                float horizon = _Scroll2.x;
                float band = q.y - lerp(horizon, 1.0, 0.62);
                float cloudNoise = valueNoise(cx * 3.0 + seed * 0.5) * 0.65 + valueNoise(cx * 8.0 + band * 14.0 + seed) * 0.35;
                float cloudBody = cloudNoise - 0.50 - abs(band) * 5.5 + cloudAmount * 0.45;
                float cloudStep = floor(saturate(cloudBody * 3.0) * 3.0) / 3.0;
                color = lerp(color, _CloudColor.rgb, cloudStep * 0.85);

                // 먼 능선, 가까운 능선.
                float farX = q.x + _Scroll.x / _ScreenParams.y;
                float nearX = q.x + _Scroll.y / _ScreenParams.y;
                float farTop = horizon + 0.035 + amp * 0.85 * ridge(farX, seed + 3.0, freq * 0.7, jag);
                float nearTop = horizon + 0.004 + amp * ridge(nearX, seed + 17.0, freq, jag);

                if (q.y < farTop)
                {
                    color = _FarColor.rgb;
                    // 능선 윗선 한 도트는 빛을 받아 밝다.
                    if (q.y > farTop - 1.6 * _PixelSize / _ScreenParams.y)
                    {
                        color = lerp(color, _RimColor.rgb, 0.35);
                    }
                }

                if (q.y < nearTop)
                {
                    color = _NearColor.rgb;
                    if (q.y > nearTop - 1.6 * _PixelSize / _ScreenParams.y)
                    {
                        color = lerp(color, _RimColor.rgb, 0.45);
                    }
                }

                return fixed4(color, 1.0);
            }
            ENDCG
        }
    }
}
