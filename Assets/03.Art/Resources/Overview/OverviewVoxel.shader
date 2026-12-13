// 큐브 전체 화면의 지형 블록. 정점색(rgb = 블록 모서리 그늘 × 블록마다 조금 다른 밝기)을 바탕색에 곱하고,
// 하늘빛/땅빛 반구 조명과 태양으로 윗면·옆면·아랫면 밝기를 또렷이 나눠 블록 덩어리가 읽히게 한다.
// 정점색 알파 = 근처 발광 블록(용암·결정 맥)의 빛 번짐 정도(CubeTerrainRenderer.SpreadGlow). 둘레 면을 따뜻하게 밝힌다.
// 2026-12-13 큐브 전체 화면 3차: 태양 그림자를 드리우고 받는다(나무·건물·산이 땅에 그림자를 떨궈 입체가 읽히게).
// PROVISIONAL(확정 아님): 반구 조명 색과 세기, 번짐 색, 그림자 속 햇빛 잔량은 시험값이다(2026-12-13 큐브 전체 화면 2차: 땅빛을 낮추고 태양을 올려 대비를 키움).
Shader "CUBE/OverviewVoxel"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        [HDR] _EmissionColor ("Emission", Color) = (0, 0, 0, 0)
        _Sky ("Sky Ambient", Color) = (0.60, 0.63, 0.76, 1)
        _Ground ("Ground Ambient", Color) = (0.33, 0.31, 0.43, 1)
        _SunStrength ("Sun Strength", Float) = 0.95
        _GlowColor ("Glow Spill", Color) = (1.0, 0.48, 0.16, 1)
        _ShadowFloor ("Sun Left In Shadow", Range(0, 1)) = 0.12
        _FillColor ("Fill Light (opposite sun)", Color) = (0.30, 0.36, 0.58, 1)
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
            half4 _GlowColor;
            half _ShadowFloor;
            half4 _FillColor;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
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
                float3 positionWS : TEXCOORD1;
                half4 color : COLOR;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.color = input.color;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half3 normal = normalize(input.normalWS);
                Light sun = GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                half shadow = lerp(_ShadowFloor, 1.0h, sun.shadowAttenuation);
                half lambert = saturate(dot(normal, sun.direction)) * shadow;
                half3 ambient = lerp(_Ground.rgb, _Sky.rgb, normal.y * 0.5h + 0.5h);
                // 태양 반대편 옆면(예: 그늘진 화산 면)이 검게 묻히지 않게 차가운 보조광을 수평으로 반대쪽에서 비춘다.
                half3 fillDir = normalize(half3(-sun.direction.x, 0.35h, -sun.direction.z));
                half fill = saturate(dot(normal, fillDir));
                half3 lit = ambient + (sun.color * lambert * _SunStrength) + (_FillColor.rgb * fill);
                half3 surface = _BaseColor.rgb * input.color.rgb;
                half spill = input.color.a;
                half3 color = surface * (lit + (_GlowColor.rgb * spill * 1.6h)) + (_GlowColor.rgb * spill * 0.12h) + _EmissionColor.rgb;
                return half4(color, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;

            float4 vert(float4 positionOS : POSITION, float3 normalOS : NORMAL) : SV_POSITION
            {
                float3 positionWS = TransformObjectToWorld(positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(normalOS);
                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, _LightDirection));
            #if UNITY_REVERSED_Z
                positionCS.z = min(positionCS.z, UNITY_NEAR_CLIP_VALUE);
            #else
                positionCS.z = max(positionCS.z, UNITY_NEAR_CLIP_VALUE);
            #endif
                return positionCS;
            }

            half frag() : SV_Target
            {
                return 0;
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
