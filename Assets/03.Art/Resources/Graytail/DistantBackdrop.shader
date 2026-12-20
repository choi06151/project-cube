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
            float _Trees;
            float _Mesa;
            float _Cones;
            float _Spires;
            float _Caps;
            float _Meadow;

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

            // 전나무 한 줄의 높이: 칸마다 폭·키가 다르고 일부는 비어 있다. 층층이 접힌 삼각형으로 계단 가지를 흉내 낸다.
            float firTree(float x, float cellW, float minH, float maxH, float seedOffset)
            {
                float cellId = floor(x / cellW);
                float rnd = hash11(cellId + seedOffset);
                if (rnd < 0.18)
                {
                    return 0.0;
                }

                float f = frac(x / cellW);
                float tri = 1.0 - abs(2.0 * f - 1.0);
                float tiered = floor(tri * 4.0 + 0.5) / 4.0;
                return lerp(minH, maxH, hash11(cellId * 1.7 + seedOffset + 9.0)) * tiered;
            }

            // 사암 메사 한 줄의 높이: 칸마다 폭·키가 다르고 비어 있기도 하다. 윗면이 평평하고 옆이 가파르며 3단 줄무늬로 끊는다.
            float mesaTop(float x, float cellW, float minH, float maxH, float seedOffset)
            {
                float cellId = floor(x / cellW);
                float rnd = hash11(cellId + seedOffset);
                if (rnd < 0.5)
                {
                    return 0.0;
                }

                float f = abs(2.0 * frac(x / cellW) - 1.0);
                float shoulder = 1.0 - smoothstep(0.52, 0.80, f);
                float h = lerp(minH, maxH, hash11(cellId * 1.3 + seedOffset + 4.0)) * shoulder;
                return floor(h / 0.012 + 0.5) * 0.012;
            }

            // 화산 원뿔 한 줄의 높이와 칸 안 위치(0~1, 가운데가 꼭대기): 칸마다 크기가 다르고 절반쯤은 비어 있다. 층층이 끊은 삼각형 산자락.
            float coneTop(float x, float cellW, float minH, float maxH, float seedOffset, out float center)
            {
                float cellId = floor(x / cellW);
                float rnd = hash11(cellId + seedOffset);
                float f = frac(x / cellW);
                center = 1.0 - abs(2.0 * f - 1.0);
                if (rnd < 0.45)
                {
                    return 0.0;
                }

                float h = lerp(minH, maxH, hash11(cellId * 1.9 + seedOffset + 6.0)) * pow(center, 0.85);
                return floor(h / 0.008 + 0.5) * 0.008;
            }

            // 수정 첨탑 한 줄의 높이와 칸 안 위치(0~1, 가운데가 꼭대기): 가늘고 뾰족한 결정 기둥. 칸마다 키가 다르고 일부는 비어 있다.
            float spireTop(float x, float cellW, float minH, float maxH, float seedOffset, out float center)
            {
                float cellId = floor(x / cellW);
                float rnd = hash11(cellId + seedOffset);
                float f = frac(x / cellW);
                center = 1.0 - abs(2.0 * f - 1.0);
                if (rnd < 0.40)
                {
                    return 0.0;
                }

                float h = lerp(minH, maxH, hash11(cellId * 2.3 + seedOffset + 3.0)) * pow(center, 1.6);
                return floor(h / 0.008 + 0.5) * 0.008;
            }

            // 거대 버섯 한 줄: yRel(능선 위 높이)이 줄기면 1, 갓이면 2, 비었으면 0. 칸마다 키·갓 폭이 다르고 일부는 비어 있다. 갓은 둥근 지붕을 도트로 끊는다.
            float mushroomShape(float x, float yRel, float cellW, float minH, float maxH, float seedOffset)
            {
                float cellId = floor(x / cellW);
                if (hash11(cellId + seedOffset) < 0.40)
                {
                    return 0.0;
                }

                float dx = abs(frac(x / cellW) - 0.5);
                float h = lerp(minH, maxH, hash11(cellId * 1.7 + seedOffset + 5.0));
                float capH = h * 0.38;
                float stemTop = h - capH;
                float capHalf = lerp(0.30, 0.46, hash11(cellId * 2.9 + seedOffset + 1.0));
                if (yRel < stemTop && dx < 0.045)
                {
                    return 1.0;
                }

                float dome = sqrt(saturate(1.0 - (dx * dx) / (capHalf * capHalf)));
                if (yRel >= stemTop - 0.004 && yRel < stemTop + (capH * dome) && dx < capHalf)
                {
                    return 2.0;
                }

                return 0.0;
            }

            // 둥근 나무 한 줄의 높이: 칸마다 폭·키가 다르고 일부는 비어 있다. 둥근 지붕 모양을 도트로 끊는다.
            float roundTreeTop(float x, float cellW, float minH, float maxH, float seedOffset)
            {
                float cellId = floor(x / cellW);
                if (hash11(cellId + seedOffset) < 0.30)
                {
                    return 0.0;
                }

                float dx = abs(2.0 * frac(x / cellW) - 1.0);
                float h = lerp(minH, maxH, hash11(cellId * 1.9 + seedOffset + 7.0)) * sqrt(saturate(1.0 - dx * dx));
                return floor(h / 0.008 + 0.5) * 0.008;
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

                // 침엽수 띠(_Trees): 가까운 능선 위에 뒷줄(크고 옅음)·앞줄(작고 짙음) 전나무 실루엣이 불규칙하게 선다. 폭·키·빈 자리는 그루마다 해시로 다르다. PROVISIONAL(확정 아님).
                if (_Trees > 0.001)
                {
                    float backH = firTree(nearX, 0.085, 0.030, 0.055, seed + 5.0) * _Trees;
                    if (q.y >= nearTop - 0.002 && q.y < nearTop + backH)
                    {
                        color = lerp(_NearColor.rgb, float3(0.0, 0.0, 0.0), 0.16);
                    }

                    float frontH = firTree(nearX + 0.02, 0.048, 0.012, 0.032, seed + 31.0) * _Trees;
                    if (q.y >= nearTop - 0.002 && q.y < nearTop + frontH)
                    {
                        color = lerp(_NearColor.rgb, float3(0.0, 0.0, 0.0), 0.34);
                    }
                }

                // 사막 바깥 땅(_Mesa): 지형 밖 평면을 단색 대신 모래색으로 칠한다. 지평선 쪽은 하늘빛 아지랑이에 묻히고, 가까울수록 진하며 칸마다 물결 줄무늬가 일렁인다. PROVISIONAL(확정 아님).
                if (_Mesa > 0.001 && q.y < nearTop - 0.002)
                {
                    float depth = saturate((nearTop - q.y) / 0.45);
                    float band = floor((nearTop - q.y) * 34.0);
                    float wave = valueNoise(nearX * 2.4 + band * 1.7 + seed) - 0.5;
                    float stripe = step(0.62, frac((q.y * 34.0) + (wave * 3.0) + hash11(band + seed) * 2.0));
                    float3 sand = _Sky.rgb * float3(1.02, 0.88, 0.66);
                    sand *= 1.0 - (stripe * 0.07) - (depth * 0.10);
                    sand = lerp(sand, _Sky.rgb, (1.0 - depth) * 0.45);
                    color = lerp(color, sand, saturate(_Mesa));
                }

                // 사막 메사(_Mesa): 가까운 능선 위로 평평한 사암 탑이 솟는다. 뒷줄은 옅고 앞줄은 붉고 짙다. PROVISIONAL(확정 아님).
                if (_Mesa > 0.001)
                {
                    float mesaBack = mesaTop(nearX * 0.8, 0.30, 0.022, 0.05, seed + 8.0) * _Mesa;
                    if (q.y >= nearTop - 0.002 && q.y < nearTop + mesaBack)
                    {
                        color = lerp(_NearColor.rgb, float3(0.62, 0.34, 0.22), 0.40);
                    }

                    float mesaFront = mesaTop(nearX + 0.1, 0.17, 0.012, 0.03, seed + 40.0) * _Mesa;
                    if (q.y >= nearTop - 0.002 && q.y < nearTop + mesaFront)
                    {
                        float stripe = step(0.5, frac((q.y - nearTop) / 0.016));
                        color = lerp(_NearColor.rgb, float3(0.52, 0.26, 0.16), 0.52 + (stripe * 0.12));
                    }
                }

                // 화산 바깥 땅(_Cones): 지형 밖 평면을 검은 화산재색으로 칠하고, 가로 줄무늬 사이로 식어 가는 불빛이 드문드문 비친다. 지평선 쪽은 붉은 연기에 묻힌다. PROVISIONAL(확정 아님).
                if (_Cones > 0.001 && q.y < nearTop - 0.002)
                {
                    float depth = saturate((nearTop - q.y) / 0.45);
                    float ashBand = floor((nearTop - q.y) * 30.0);
                    float ashWave = valueNoise(nearX * 2.0 + ashBand * 1.9 + seed) - 0.5;
                    float ashStripe = step(0.66, frac((q.y * 30.0) + (ashWave * 3.0) + hash11(ashBand + seed) * 2.0));
                    float3 ash = _NearColor.rgb * float3(0.62, 0.52, 0.52);
                    ash *= 1.0 - (ashStripe * 0.18);
                    float vein = step(0.965, hash11(floor((nearX * 9.0) + ashBand * 3.1) + ashBand * 7.0 + seed)) * step(0.4, ashStripe + (1.0 - depth));
                    ash = lerp(ash, float3(0.95, 0.36, 0.08), vein * 0.75 * depth);
                    ash = lerp(ash, _Sky.rgb, (1.0 - depth) * 0.40);
                    color = lerp(color, ash, saturate(_Cones));
                }

                // 화산 원뿔(_Cones): 가까운 능선 위로 검붉은 화산이 솟고, 꼭대기 분화구는 주황빛으로 타며 한 줄기 용암이 흘러내린다. 뒷줄은 옅고 크다. PROVISIONAL(확정 아님).
                if (_Cones > 0.001)
                {
                    float coneCenterBack;
                    float coneBack = coneTop(nearX * 0.7, 0.55, 0.10, 0.19, seed + 12.0, coneCenterBack) * _Cones;
                    if (q.y >= nearTop - 0.002 && q.y < nearTop + coneBack)
                    {
                        color = lerp(_NearColor.rgb, float3(0.10, 0.06, 0.07), 0.62);
                    }

                    float coneCenter;
                    float coneFront = coneTop(nearX + 0.15, 0.30, 0.07, 0.14, seed + 44.0, coneCenter) * _Cones;
                    if (q.y >= nearTop - 0.002 && q.y < nearTop + coneFront)
                    {
                        float fromTop = (nearTop + coneFront) - q.y;
                        color = lerp(_NearColor.rgb, float3(0.04, 0.025, 0.03), 0.85);
                        // 분화구: 꼭대기에서 한 줄 아래까지 주황빛. 깜빡인다.
                        float crater = step(fromTop, 0.016) * step(0.88, coneCenter);
                        float flick = 0.8 + 0.2 * sin(_Time.y * 2.1 + seed * 3.0 + floor(nearX * 9.0));
                        color = lerp(color, float3(1.0, 0.46, 0.10) * flick, crater * 0.95);
                        // 흘러내린 용암 줄기: 가운데 가까운 좁은 띠가 꼭대기에서 산자락으로.
                        float stream = step(abs(coneCenter - 0.96), 0.020) * step(fromTop, 0.028) * step(0.010, fromTop);
                        color = lerp(color, float3(0.92, 0.34, 0.07), stream * 0.8);
                    }
                }

                // 수정 바깥 땅(_Spires): 지형 밖 평면을 짙은 남보라로 칠하고, 가로 줄무늬 사이로 보라·청록 반짝임이 드문드문 비친다. 지평선 쪽은 하늘빛에 묻힌다. PROVISIONAL(확정 아님).
                if (_Spires > 0.001 && q.y < nearTop - 0.002)
                {
                    float depth = saturate((nearTop - q.y) / 0.45);
                    float gemBand = floor((nearTop - q.y) * 30.0);
                    float gemWave = valueNoise(nearX * 2.2 + gemBand * 1.7 + seed) - 0.5;
                    float gemStripe = step(0.66, frac((q.y * 30.0) + (gemWave * 3.0) + hash11(gemBand + seed) * 2.0));
                    float3 gem = _NearColor.rgb * float3(0.78, 0.70, 1.0);
                    gem *= 1.0 - (gemStripe * 0.14);
                    float sparkle = step(0.972, hash11(floor((nearX * 11.0) + gemBand * 3.7) + gemBand * 5.0 + seed)) * step(0.35, depth);
                    float3 sparkleColor = hash11(gemBand * 1.3 + floor(nearX * 11.0)) < 0.5 ? float3(0.70, 0.50, 1.0) : float3(0.45, 0.95, 0.85);
                    gem = lerp(gem, sparkleColor, sparkle * 0.7);
                    gem = lerp(gem, _Sky.rgb, (1.0 - depth) * 0.40);
                    color = lerp(color, gem, saturate(_Spires));
                }

                // 수정 첨탑(_Spires): 가까운 능선 위로 가늘고 뾰족한 보라·청록 결정 기둥이 솟는다. 뒷줄은 옅고 크며 앞줄은 짙고 윗끝이 반짝인다. PROVISIONAL(확정 아님).
                if (_Spires > 0.001)
                {
                    float spireCenterBack;
                    float spireBack = spireTop(nearX * 0.7, 0.20, 0.05, 0.12, seed + 21.0, spireCenterBack) * _Spires;
                    if (q.y >= nearTop - 0.002 && q.y < nearTop + spireBack)
                    {
                        color = lerp(_NearColor.rgb, float3(0.46, 0.36, 0.70), 0.50);
                    }

                    float spireCenter;
                    float spireFront = spireTop(nearX + 0.07, 0.11, 0.03, 0.085, seed + 53.0, spireCenter) * _Spires;
                    if (q.y >= nearTop - 0.002 && q.y < nearTop + spireFront)
                    {
                        float fromTop = (nearTop + spireFront) - q.y;
                        bool teal = hash11(floor((nearX + 0.07) / 0.11) + seed) < 0.35;
                        float3 body = teal ? float3(0.24, 0.52, 0.52) : float3(0.38, 0.24, 0.62);
                        color = lerp(_NearColor.rgb, body, 0.72);
                        float tip = step(fromTop, 0.012);
                        float twinkle = 0.75 + 0.25 * sin(_Time.y * 2.4 + seed + floor((nearX + 0.07) / 0.11) * 1.7);
                        color = lerp(color, (teal ? float3(0.62, 1.0, 0.92) : float3(0.82, 0.66, 1.0)) * twinkle, tip * 0.9);
                    }
                }

                // 버섯숲 바깥 땅(_Caps): 지형 밖 평면을 자줏빛 이끼색으로 칠하고, 가로 줄무늬 사이로 분홍·청록 포자빛이 드문드문 비친다. 지평선 쪽은 하늘빛에 묻힌다. PROVISIONAL(확정 아님).
                if (_Caps > 0.001 && q.y < nearTop - 0.002)
                {
                    float depth = saturate((nearTop - q.y) / 0.45);
                    float sporeBand = floor((nearTop - q.y) * 30.0);
                    float sporeWave = valueNoise(nearX * 2.1 + sporeBand * 1.8 + seed) - 0.5;
                    float sporeStripe = step(0.66, frac((q.y * 30.0) + (sporeWave * 3.0) + hash11(sporeBand + seed) * 2.0));
                    float3 moss = _NearColor.rgb * float3(0.86, 0.72, 0.92);
                    moss *= 1.0 - (sporeStripe * 0.12);
                    float spark = step(0.972, hash11(floor((nearX * 11.0) + sporeBand * 3.3) + sporeBand * 5.0 + seed)) * step(0.35, depth);
                    float3 sparkColor = hash11(sporeBand * 1.1 + floor(nearX * 11.0)) < 0.5 ? float3(1.0, 0.70, 0.86) : float3(0.55, 1.0, 0.88);
                    moss = lerp(moss, sparkColor, spark * 0.7);
                    moss = lerp(moss, _Sky.rgb, (1.0 - depth) * 0.40);
                    color = lerp(color, moss, saturate(_Caps));
                }

                // 거대 버섯(_Caps): 가까운 능선 위로 둥근 갓을 인 버섯이 솟는다. 뒷줄은 옅고 크며 앞줄은 짙고 갓 밑에 청록 불빛이 비친다. PROVISIONAL(확정 아님).
                if (_Caps > 0.001 && q.y >= nearTop - 0.002)
                {
                    float capBack = mushroomShape(nearX * 0.7, q.y - nearTop, 0.34, 0.05, 0.11, seed + 27.0);
                    if (capBack > 0.5)
                    {
                        color = lerp(_NearColor.rgb, capBack > 1.5 ? float3(0.78, 0.50, 0.68) : float3(0.66, 0.50, 0.60), 0.45) * _Caps + color * (1.0 - _Caps);
                    }

                    float capFrontCell = floor((nearX + 0.11) / 0.20);
                    float capFront = mushroomShape(nearX + 0.11, q.y - nearTop, 0.20, 0.03, 0.075, seed + 61.0);
                    if (capFront > 0.5)
                    {
                        float3 capColor = hash11(capFrontCell + seed) < 0.5 ? float3(0.86, 0.46, 0.60) : float3(0.62, 0.38, 0.72);
                        float3 shroom = capFront > 1.5 ? lerp(_NearColor.rgb, capColor, 0.70) : lerp(_NearColor.rgb, float3(0.80, 0.66, 0.70), 0.55);
                        float glow = step(0.5, hash11(capFrontCell * 3.1 + seed)) * step(abs(q.y - nearTop - 0.012), 0.004) * step(1.5, capFront);
                        shroom = lerp(shroom, float3(0.50, 1.0, 0.88) * (0.8 + 0.2 * sin(_Time.y * 1.8 + capFrontCell)), glow * 0.8);
                        color = lerp(color, shroom, saturate(_Caps));
                    }
                }

                // 초원 바깥 땅(_Meadow): 지형 밖 평면을 풀빛으로 칠한다. 가로 줄무늬가 밭이랑처럼 번갈아 깔리고 군데군데 금빛 줄이 섞이며 지평선 쪽은 하늘빛에 묻힌다. PROVISIONAL(확정 아님).
                if (_Meadow > 0.001 && q.y < nearTop - 0.002)
                {
                    float depth = saturate((nearTop - q.y) / 0.45);
                    float leaBand = floor((nearTop - q.y) * 28.0);
                    float leaWave = valueNoise(nearX * 2.0 + leaBand * 1.7 + seed) - 0.5;
                    float leaStripe = step(0.60, frac((q.y * 28.0) + (leaWave * 3.0) + hash11(leaBand + seed) * 2.0));
                    float gold = step(0.78, hash11(leaBand * 1.3 + seed));
                    float3 meadow = lerp(float3(0.30, 0.46, 0.24), float3(0.54, 0.50, 0.22), gold) * lerp(0.82, 1.08, _NearColor.g);
                    meadow *= 1.0 - (leaStripe * 0.10);
                    meadow = lerp(meadow, _Sky.rgb, (1.0 - depth) * 0.45);
                    color = lerp(color, meadow, saturate(_Meadow));
                }

                // 초원 먼 숲(_Meadow): 가까운 능선 위로 둥근 나무 두 줄이 선다. 뒷줄은 옅고 앞줄은 짙은 풀빛이며 가끔 붉은 지붕 풍차 대신 작은 노란 꽃나무가 섞인다. PROVISIONAL(확정 아님).
                if (_Meadow > 0.001 && q.y >= nearTop - 0.002)
                {
                    float treeBack = roundTreeTop(nearX * 0.8, 0.16, 0.03, 0.07, seed + 33.0) * _Meadow;
                    if (q.y < nearTop + treeBack)
                    {
                        color = lerp(color, float3(0.26, 0.38, 0.24), 0.65 * _Meadow);
                    }

                    float treeFrontCell = floor((nearX + 0.05) / 0.09);
                    float treeFront = roundTreeTop(nearX + 0.05, 0.09, 0.015, 0.04, seed + 71.0) * _Meadow;
                    if (q.y < nearTop + treeFront)
                    {
                        float3 leaf = hash11(treeFrontCell + seed) < 0.15 ? float3(0.86, 0.72, 0.30) : float3(0.14, 0.26, 0.15);
                        color = lerp(color, leaf, 0.85 * _Meadow);
                    }
                }

                return fixed4(color, 1.0);
            }
            ENDCG
        }
    }
}
