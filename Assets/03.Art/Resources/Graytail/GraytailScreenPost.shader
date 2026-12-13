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
                float _Bypass;
            CBUFFER_END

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
                float vig = smoothstep(0.30, 0.78, length(q));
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

                return half4(Grade(col, uv), 1.0);
            }
            ENDHLSL
        }
    }
}
