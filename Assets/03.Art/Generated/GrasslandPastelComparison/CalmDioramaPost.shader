// PROVISIONAL(확정 아님): 세련되고 차분한 미니어처 3D 디오라마용 풀스크린 후처리 셰이더(후보).
// 은은한 미니어처 틸트시프트(상·하단 초점 흐림), 부드러운 하이라이트 블룸, 차분한 필르믹 파스텔 톤매핑과 비네팅을 적용한다.
Shader "CUBE/Comparison/CalmDioramaPost"
{
    Properties
    {
        _MainTex ("Source Texture", 2D) = "white" {}
        _FocusY ("Tilt-Shift Focus Y", Range(0, 1)) = 0.48
        _FocusBand ("Sharp Focus Band", Range(0.05, 0.5)) = 0.24
        _BlurRadius ("Max Tilt-Shift Blur", Range(0, 4)) = 1.6
        _BloomStrength ("Soft Pastel Bloom", Range(0, 0.35)) = 0.14
        _Saturation ("Calm Saturation", Range(0.5, 1.2)) = 0.88
        _VignetteStrength ("Soft Vignette", Range(0, 0.35)) = 0.12
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            Name "CalmDioramaPost"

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
                float _BlurRadius;
                half _BloomStrength;
                half _Saturation;
                half _VignetteStrength;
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

            half3 SampleSoft(float2 uv, float radius)
            {
                float2 t = _MainTex_TexelSize.xy * radius;
                half3 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv).rgb * 0.28;
                c += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2( t.x,  0.0)).rgb * 0.11;
                c += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(-t.x,  0.0)).rgb * 0.11;
                c += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2( 0.0,  t.y)).rgb * 0.11;
                c += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2( 0.0, -t.y)).rgb * 0.11;
                c += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2( t.x,  t.y) * 0.85).rgb * 0.07;
                c += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(-t.x,  t.y) * 0.85).rgb * 0.07;
                c += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2( t.x, -t.y) * 0.85).rgb * 0.07;
                c += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(-t.x, -t.y) * 0.85).rgb * 0.07;
                return c;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                half3 sharp = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv).rgb;

                // 미니어처 틸트시프트: 캐릭터가 있는 화면 중앙대는 또렷하고, 아주 멀거나 가까운 가장자리만 은은히 부드럽게
                float distFromBand = max(0.0, abs(uv.y - _FocusY) - _FocusBand);
                float blurT = smoothstep(0.0, 0.35, distFromBand);
                half3 blurred = SampleSoft(uv, max(0.5, blurT * _BlurRadius));
                half3 col = lerp(sharp, blurred, blurT * 0.72);

                // 부드러운 크리미 하이라이트 블룸
                half3 glowSample = SampleSoft(uv, 3.8);
                half glowLuma = dot(glowSample, half3(0.299, 0.587, 0.114));
                half bloomMask = smoothstep(0.68, 0.98, glowLuma);
                col += glowSample * bloomMask * _BloomStrength;

                // 차분한 채도 정돈 + 부드러운 필르믹 대비(어두운 곳은 살짝 들어올리고, 하이라이트는 실키하게)
                half luma = dot(col, half3(0.299, 0.587, 0.114));
                col = lerp(half3(luma, luma, luma), col, _Saturation);
                col = col * half3(1.01, 1.00, 0.985);
                col = lerp(half3(0.04, 0.05, 0.07), half3(0.98, 0.975, 0.96), col);

                // 아주 은은한 따뜻한 외곽 비네팅
                float2 centered = (uv - 0.5) * float2(1.15, 1.0);
                float vig = 1.0 - smoothstep(0.38, 0.88, length(centered)) * _VignetteStrength;
                col *= vig;

                return half4(saturate(col), 1.0);
            }
            ENDHLSL
        }
    }
}
