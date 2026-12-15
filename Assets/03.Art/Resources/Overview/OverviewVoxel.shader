// 큐브 전체 화면의 지형 블록. 정점색(rgb = 블록 모서리 그늘 × 블록마다 조금 다른 밝기)을 바탕색에 곱하고,
// 하늘빛/땅빛 반구 조명과 태양으로 윗면·옆면·아랫면 밝기를 또렷이 나눠 블록 덩어리가 읽히게 한다.
// 정점색 알파 = 근처 발광 블록(용암·결정 맥)의 빛 번짐 정도(CubeTerrainRenderer.SpreadGlow). 둘레 면을 따뜻하게 밝힌다.
// 2026-12-13 큐브 전체 화면 3차: 태양 그림자를 드리우고 받는다(나무·건물·산이 땅에 그림자를 떨궈 입체가 읽히게).
// 2026-12-13 리팩터링: 팔레트 색은 재질이 아니라 정점 데이터로 받는다(TEXCOORD3 = 선형 색 + 표시, TEXCOORD4 = 강조 색).
// 표시 w: 1 = 물, 2 = 자체 발광(맥동). 재질은 일반·강조(_Highlight) 둘만 쓴다.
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
        _Water ("Is Water", Float) = 0
        _Pulse ("Emission Pulse", Float) = 0
        _Highlight ("Highlighted", Float) = 0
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
            half _Water;
            half _Pulse;
            half _Highlight;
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
                float4 palette : TEXCOORD3;
                float4 paletteHighlight : TEXCOORD4;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half3 normalWS : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 positionOS : TEXCOORD2;
                half4 color : COLOR;
                half4 palette : TEXCOORD3;
            };

            float Hash13(float3 p)
            {
                p = frac(p * 0.1031);
                p += dot(p, p.zyx + 31.32);
                return frac((p.x + p.y) * p.z);
            }

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionOS = input.positionOS.xyz;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.color = input.color;
                output.palette = half4(lerp(input.palette.rgb, input.paletteHighlight.rgb, _Highlight), input.palette.w);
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
                // 2026-12-15 면 위계: 윗면은 한 단 밝게, 옆·아랫면은 한 단 어둡게 눌러 시선이 윗면과 발광 구역으로 모이게 한다. PROVISIONAL(확정 아님).
                lit *= lerp(0.92h, 1.08h, saturate(normal.y));
                half3 paletteColor = input.palette.rgb;
                half isWater = fmod(input.palette.w + 0.25h, 2.0h) > 0.5h ? 1.0h : 0.0h;
                half isEmissive = input.palette.w > 1.5h ? 1.0h : 0.0h;
                half3 surface = _BaseColor.rgb * paletteColor * input.color.rgb;
                half pulse = max(_Pulse, isEmissive);
                // 재질마다 색을 넣던 때 발광색(_EmissionColor)은 감마 값 그대로 들어가 더 밝고 노랗게 보였다. 같은 모습을 유지한다.
                half3 emission = _EmissionColor.rgb + (LinearToSRGB(paletteColor) * isEmissive);

                // 2026-12-13 큐브 전체 화면 4차: 용암은 천천히 숨 쉬듯 밝아졌다 어두워지고(자리마다 위상이 다름), 번짐도 같이 따라간다.
                half breath = 1.0h + (pulse * 0.28h * sin((_Time.y * 1.7) + (input.positionOS.x * 9.0) + (input.positionOS.z * 7.0)));
                // 알파 1 은 "구름이 덮는 소품" 표시(CoverMark 패스)이고 번짐이 아니다.
                half spill = (input.color.a > 0.97h ? 0.0h : input.color.a) * (1.0h + (0.15h * sin((_Time.y * 1.7) + (input.positionOS.y * 8.0))));
                half3 color = surface * (lit + (_GlowColor.rgb * spill * 1.6h)) + (_GlowColor.rgb * spill * 0.12h) + (emission * breath);

                // 물: 하늘빛 반사(비스듬할수록), 태양 반사광, 반 블록 크기 도트가 반짝인다. PROVISIONAL(확정 아님): 세기·반짝임 빈도.
                if (max(_Water, isWater) > 0.5h)
                {
                    float3 viewDir = GetWorldSpaceNormalizeViewDir(input.positionWS);
                    half facing = saturate(dot(normal, viewDir));
                    color = lerp(color, _Sky.rgb * 0.9h, pow(1.0h - facing, 3.0h) * 0.45h);
                    half3 halfDir = normalize(sun.direction + viewDir);
                    color += sun.color * pow(saturate(dot(normal, halfDir)), 48.0h) * 0.5h * shadow;
                    float3 dotCell = floor(input.positionOS * 66.0);
                    float tick = floor((_Time.y * 1.5) + (Hash13(dotCell) * 8.0));
                    half sparkle = step(0.993, Hash13(dotCell + tick * 13.17));
                    color += sparkle * half3(0.85, 0.92, 1.0) * (0.35h + (0.65h * shadow));
                }
                return half4(color, 1);
            }
            ENDHLSL
        }

        // 구름이 덮는 소품(정점색 알파 1)의 화면 자리를 스텐실 1로 표시한다. 구름 셰이더가 그 자리에서는 깊이와 상관없이 구름을 그린다.
        // Forward 가 깊이를 쓴 뒤에 돌도록 UniversalForwardOnly 태그를 쓴다.
        Pass
        {
            Name "CoverMark"
            Tags { "LightMode" = "UniversalForwardOnly" }
            ZWrite Off
            ZTest LEqual
            ColorMask 0
            Offset -1, -1
            Stencil
            {
                Ref 1
                Comp Always
                Pass Replace
            }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            struct MarkAttributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
            };

            struct MarkVaryings
            {
                float4 positionCS : SV_POSITION;
                half mark : TEXCOORD0;
            };

            MarkVaryings vert(MarkAttributes input)
            {
                MarkVaryings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.mark = input.color.a;
                return output;
            }

            half4 frag(MarkVaryings input) : SV_Target
            {
                clip(input.mark - 0.97h);
                return 0;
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
