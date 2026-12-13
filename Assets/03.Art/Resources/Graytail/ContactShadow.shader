// 소품·건물 상자가 바닥에 닿는 곳의 접지 그림자. 바닥색에 곱해 어둡게 하고, 가장자리는 도트처럼 3단으로 끊는다.
Shader "CUBE/Comparison/ContactShadow"
{
    Properties
    {
        _Strength ("Center Darkness", Range(0, 1)) = 0.42
        _Softness ("Edge Width (uv)", Range(0.05, 0.5)) = 0.28
        _Pixels ("Pixel Steps Per Side", Float) = 10
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-50" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ContactShadow"
            Tags { "LightMode" = "UniversalForward" }
            Blend DstColor Zero
            ZWrite Off
            ZTest LEqual
            Cull Off
            Offset -1, -1

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "GraytailAtmosphere.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half _Strength;
                half _Softness;
                float _Pixels;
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
                float3 positionWS : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // 도트 칸으로 끊은 둥근 사각형 거리(0 = 가운데, 1 = 가장자리).
                float2 q = (floor(input.uv * _Pixels) + 0.5) / _Pixels;
                float2 d = abs(q - 0.5) * 2.0;
                float r = pow(pow(d.x, 4.0) + pow(d.y, 4.0), 0.25);
                float t = saturate((1.0 - r) / max(0.01, _Softness));
                float level = floor(t * 3.0 + 0.001) / 3.0;
                // 안개 속 바닥은 그림자도 같이 옅어진다.
                half k = 1.0 - _Strength * level * (1.0 - GtFogAmount(input.positionWS));
                return half4(k, k, k, 1);
            }
            ENDHLSL
        }
    }
}
