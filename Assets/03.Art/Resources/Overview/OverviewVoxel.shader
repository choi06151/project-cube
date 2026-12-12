// 큐브 전체 화면의 지형 블록. 정점색(rgb = 블록 모서리 그늘 × 블록마다 조금 다른 밝기)을 바탕색에 곱하고,
// 하늘빛/땅빛 반구 조명과 태양으로 윗면·옆면·아랫면 밝기를 또렷이 나눠 블록 덩어리가 읽히게 한다.
// PROVISIONAL(확정 아님): 반구 조명 색과 세기는 시험값이다.
Shader "CUBE/OverviewVoxel"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        [HDR] _EmissionColor ("Emission", Color) = (0, 0, 0, 0)
        _Sky ("Sky Ambient", Color) = (0.60, 0.63, 0.76, 1)
        _Ground ("Ground Ambient", Color) = (0.38, 0.35, 0.46, 1)
        _SunStrength ("Sun Strength", Float) = 0.85
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            half4 _EmissionColor;
            half4 _Sky;
            half4 _Ground;
            half _SunStrength;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half3 normalWS : TEXCOORD0;
                half4 color : COLOR;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.color = input.color;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half3 normal = normalize(input.normalWS);
                Light sun = GetMainLight();
                half lambert = saturate(dot(normal, sun.direction));
                half3 ambient = lerp(_Ground.rgb, _Sky.rgb, normal.y * 0.5h + 0.5h);
                half3 lit = ambient + (sun.color * lambert * _SunStrength);
                half3 color = _BaseColor.rgb * input.color.rgb * lit + _EmissionColor.rgb;
                return half4(color, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            float4 vert(float4 positionOS : POSITION) : SV_POSITION
            {
                return TransformObjectToHClip(positionOS.xyz);
            }

            half frag() : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }
    }
}
