// PROVISIONAL(확정 아님): 비교용 초원 시안의 배경 렌더 느낌을 한 번 더 복셀·픽셀화하는 풀스크린 포스트 셰이더(후보).
// 화면 픽셀 격자 양자화 + 픽셀 단위 복셀 모서리 윤곽/상단 하이라이트 + 4x4 Bayer 디더링·파스텔 색 단계화를 적용한다.
Shader "CUBE/Comparison/VoxelScreenPost"
{
    Properties
    {
        _MainTex ("Source Texture", 2D) = "white" {}
        _PixelBlock ("Screen Pixel Block Size", Float) = 3.0
        _ColorSteps ("Pastel Color Steps", Float) = 20.0
        _DitherStrength ("Bayer Dither Strength", Range(0, 1)) = 0.35
        _OutlineThreshold ("Edge Threshold", Range(0.02, 0.35)) = 0.085
        _OutlineStrength ("Pastel Edge Strength", Range(0, 0.7)) = 0.32
        _OutlineColor ("Pastel Edge Tint", Color) = (0.34, 0.36, 0.50, 1)
        _EdgeRimStrength ("Top Edge Highlight", Range(0, 0.25)) = 0.08
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            Name "VoxelScreenPost"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float4 _MainTex_TexelSize;

            CBUFFER_START(UnityPerMaterial)
                float _PixelBlock;
                float _ColorSteps;
                half _DitherStrength;
                half _OutlineThreshold;
                half _OutlineStrength;
                half4 _OutlineColor;
                half _EdgeRimStrength;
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

            half Luma(half3 c)
            {
                return dot(c, half3(0.299, 0.587, 0.114));
            }

            half Bayer4x4(int2 p)
            {
                int x = p.x & 3;
                int y = p.y & 3;
                int idx = y * 4 + x;
                const half table[16] = {
                    0.0 / 16.0,  8.0 / 16.0,  2.0 / 16.0, 10.0 / 16.0,
                    12.0 / 16.0, 4.0 / 16.0, 14.0 / 16.0,  6.0 / 16.0,
                    3.0 / 16.0, 11.0 / 16.0,  1.0 / 16.0,  9.0 / 16.0,
                    15.0 / 16.0, 7.0 / 16.0, 13.0 / 16.0,  5.0 / 16.0
                };
                return table[idx] - 0.5;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // 플레이어 픽셀(알파 0 표식)은 픽셀화·보정 없이 그대로 통과시켜 원본 도트 선명도를 지킨다.
                half4 raw = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                if (raw.a < 0.5)
                {
                    return half4(raw.rgb, 1.0);
                }

                float block = max(1.0, _PixelBlock);
                float2 res = _MainTex_TexelSize.zw;
                float2 gridRes = floor(res / block);
                float2 cell = floor(input.uv * gridRes);
                float2 snappedUV = (cell + 0.5) / gridRes;
                float2 stepUV = 1.0 / gridRes;

                // 가상 복셀-픽셀 격자 중심과 상하좌우 이웃 표본
                half3 c  = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, snappedUV).rgb;
                half3 cL = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, snappedUV + float2(-stepUV.x, 0)).rgb;
                half3 cR = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, snappedUV + float2( stepUV.x, 0)).rgb;
                half3 cU = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, snappedUV + float2(0,  stepUV.y)).rgb;
                half3 cD = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, snappedUV + float2(0, -stepUV.y)).rgb;

                // 색상+명도 차이를 이용한 부드러운 파스텔 복셀 경계 윤곽선
                half dL = length(c - cL);
                half dR = length(c - cR);
                half dU = length(c - cU);
                half dD = length(c - cD);
                half maxDiff = max(max(dL, dR), max(dU, dD));

                half lC = Luma(c);
                half lU = Luma(cU);
                half lD = Luma(cD);

                // 위쪽이 더 밝고 아래쪽이 어두운 턱 상단 모서리에는 은은한 햇빛 픽셀 림
                half topRim = smoothstep(_OutlineThreshold, _OutlineThreshold * 2.2, lC - lD) * _EdgeRimStrength;
                // 경계가 뚜렷하고 현재 픽셀이 더 어두운 쪽(그림자/턱 안쪽)에 부드러운 라벤더-슬레이트 윤곽선
                half isDarkerSide = step(lC, max(max(Luma(cL), Luma(cR)), max(lU, lD)) - 0.02);
                half edgeMask = smoothstep(_OutlineThreshold, _OutlineThreshold * 2.5, maxDiff) * isDarkerSide;

                half3 shaded = lerp(c, c * _OutlineColor.rgb * 1.45, edgeMask * _OutlineStrength);
                shaded += half3(1.0, 0.98, 0.92) * topRim;

                // 4x4 Bayer 디더링 + 파스텔 색 단계 양자화
                half dither = Bayer4x4(int2(cell)) * (_DitherStrength / max(4.0, _ColorSteps));
                half3 quantized = floor((shaded + dither) * _ColorSteps + 0.5) / _ColorSteps;

                return half4(saturate(quantized), 1.0);
            }
            ENDHLSL
        }
    }
}
