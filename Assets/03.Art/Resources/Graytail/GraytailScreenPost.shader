// PROVISIONAL(확정 아님): 초원 시안 v3 의 화면 후처리. URP 볼륨 대신 풀스크린 블릿으로 틸트시프트 피사계 심도(화면 세로 거리 기반),
// 약한 블룸, 필름 같은 대비, 차가운 그림자·따뜻한 하이라이트, 비네트를 한 번에 적용한다. 3D 렌더러에 후처리 데이터가 없어도 동작한다.
Shader "CUBE/Comparison/GraytailScreenPost"
{
    Properties
    {
        _MainTex ("Source Texture", 2D) = "white" {}
        _FocusY ("Focus Line (viewport y)", Float) = 0.45
        _FocusBand ("Sharp Band Half Height", Float) = 0.16
        _FocusFall ("Blur Ramp Height", Float) = 0.34
        _BlurPixels ("Max Blur Radius (px at 720p)", Float) = 5
        _Vignette ("Vignette", Float) = 0.40
        _Contrast ("Contrast", Float) = 1.12
        _Saturation ("Saturation", Float) = 0.92
        _Exposure ("Exposure", Float) = 0.94
        _Bloom ("Bloom", Float) = 0.30
        // 이 밝기 위만 번진다. 무드 조명(F12)은 낮춰 국소 광원 둘레가 넓게 번진다.
        _BloomThreshold ("Bloom Threshold", Float) = 0.62
        _ShadowTone ("Shadow Tone", Color) = (0.90, 0.97, 1.08, 1)
        _HighlightTone ("Highlight Tone", Color) = (1.07, 1.00, 0.90, 1)
        // 태양 광선(빛줄기): xy = 화면에서 해가 있는 쪽(단위 벡터), z = 세기(0 = 끔), w = 줄기가 흐르는 속도. 색은 _ShaftColor. GraytailAtmosphereDriver.SetSun 이 넣는다.
        _Shaft ("Sun Shafts", Vector) = (0, 1, 0, 0.02)
        _ShaftColor ("Sun Shaft Color", Color) = (1, 0.92, 0.78, 1)
        // 1 = 후처리를 건너뛴 원본 화면(비교용).
        _Bypass ("Bypass", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            Name "GraytailScreenPost"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float4 _MainTex_TexelSize;

            CBUFFER_START(UnityPerMaterial)
                float _FocusY;
                float _FocusBand;
                float _FocusFall;
                float _BlurPixels;
                float _Vignette;
                float _Contrast;
                float _Saturation;
                float _Exposure;
                float _Bloom;
                float _BloomThreshold;
                half4 _ShadowTone;
                half4 _HighlightTone;
                float4 _Shaft;
                half4 _ShaftColor;
                float _Bypass;
            CBUFFER_END
            // 비에 젖은 정도(전역, WeatherView). 비 오는 날은 빛줄기를 지운다.
            float _GtWetness;
            // 사막 열기 아지랑이 세기(전역, GraytailAtmosphereDriver). 화면 위쪽(먼 곳)일수록 가로로 일렁인다.
            float _GtHeat;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            float3 Src(float2 uv)
            {
                return SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, saturate(uv)).rgb;
            }

            // 필름 같은 대비와 색 분리(감마 공간), 비네트.
            float3 Grade(float3 col, float2 uv)
            {
                float3 g = pow(max(col * _Exposure, 0.0), 1.0 / 2.2);
                g = (g - 0.5) * _Contrast + 0.5;
                float lum = dot(g, float3(0.299, 0.587, 0.114));
                g = lerp(lum.xxx, g, _Saturation);
                g *= lerp(_ShadowTone.rgb, _HighlightTone.rgb, smoothstep(0.18, 0.78, lum));
                col = pow(saturate(g), 2.2);

                float2 q = (uv - 0.5) * float2(1.0, 0.9);
                float vig = smoothstep(0.46, 0.80, length(q));
                return col * (1.0 - vig * _Vignette);
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                // 플레이어 픽셀(알파 0 표식)은 흐림·블룸만 건너뛰어 도트 선명도를 지킨다.
                // 색 보정까지 건너뛰면 무기·지형과 대비가 달라 플레이어만 뿌옇게 뜬다.
                half4 raw = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, saturate(uv));
                if (_Bypass > 0.5)
                {
                    return half4(raw.rgb, 1.0);
                }

                if (raw.a < 0.5)
                {
                    return half4(Grade(raw.rgb, uv), 1.0);
                }

                // 열기 아지랑이: 멀리(화면 위쪽)일수록 가로로 살짝 일렁인다. 플레이어 표식 픽셀은 위에서 이미 빠져나갔다. PROVISIONAL(확정 아님).
                uv.x += sin((uv.y * 110.0) + (_Time.y * 2.4)) * 0.0011 * _GtHeat * smoothstep(0.15, 0.75, uv.y);
                float3 center = Src(uv);

                // 틸트시프트: 초점선(플레이어)에서 화면 위·아래로 멀어질수록 흐려진다.
                float d = abs(uv.y - _FocusY);
                float t = smoothstep(_FocusBand, _FocusBand + _FocusFall, d);
                float radius = t * _BlurPixels * (_ScreenParams.y / 720.0);
                float3 col = center;
                if (radius > 0.25)
                {
                    float3 acc = 0;
                    const int taps = 16;
                    for (int i = 0; i < taps; i++)
                    {
                        float r = sqrt((i + 0.5) / taps) * radius;
                        float a = i * 2.39996;
                        acc += Src(uv + float2(cos(a), sin(a)) * r * _MainTex_TexelSize.xy);
                    }

                    col = lerp(center, acc / taps, saturate(t * 1.4));
                }

                // 약한 블룸: 넓게 번진 밝은 부분만 더한다.
                float3 wide = 0;
                const int bloomTaps = 8;
                for (int j = 0; j < bloomTaps; j++)
                {
                    float a = j * 0.785398;
                    wide += Src(uv + float2(cos(a), sin(a)) * 9.0 * _MainTex_TexelSize.xy);
                }

                wide /= bloomTaps;
                col += max(wide - _BloomThreshold, 0.0) * _Bloom * float3(1.0, 0.92, 0.80);

                // 태양 광선: 화면에서 해가 있는 쪽 가장자리에서 반대쪽으로 뻗는 부드러운 빛줄기 몇 가닥이 천천히 흐른다.
                // 줄기 폭은 몇 단계로 끊어(도트 그림처럼) 경계가 계단으로 읽힌다. 비 오는 날과 밤(세기 0)에는 없다.
                // PROVISIONAL(확정 아님): 줄기 수·폭·세기는 시험값이다.
                float shaftPower = _Shaft.z * (1.0 - saturate(_GtWetness * 1.6));
                if (shaftPower > 0.001)
                {
                    float aspect = _ScreenParams.x / _ScreenParams.y;
                    float2 sp = (uv - 0.5) * float2(aspect, 1.0);
                    float2 toSun = normalize(_Shaft.xy + 1e-4);
                    float along = dot(sp, toSun);
                    float across = dot(sp, float2(-toSun.y, toSun.x));
                    float drift = _Time.y * _Shaft.w;
                    float lane = floor((across + drift) * 7.0);
                    float lanePhase = frac((across + drift) * 7.0);
                    float h = frac(sin(lane * 12.9898 + 4.1414) * 43758.5453);
                    // 칸마다 켜지고 꺼지는 줄기(약 40%)와 줄기 안쪽이 밝은 부드러운 폭.
                    // 2026-12-15 사용자 제보(떨리고 시야를 가림): 계단 양자화와 깜박임을 없애 부드럽게 흘리고, 화면 중앙(플레이어 쪽)은 비운다.
                    float on = smoothstep(0.55, 0.70, h);
                    float soft = smoothstep(0.0, 0.5, lanePhase) * (1.0 - smoothstep(0.5, 1.0, lanePhase));
                    float reach = smoothstep(0.18, 0.80, along) * (1.0 - smoothstep(0.9, 1.7, along));
                    col += _ShaftColor.rgb * (on * soft * soft * reach * shaftPower);
                }

                return half4(Grade(col, uv), 1.0);
            }
            ENDHLSL
        }
    }
}
