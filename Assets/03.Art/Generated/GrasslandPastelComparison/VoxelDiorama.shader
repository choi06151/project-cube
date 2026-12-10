// PROVISIONAL(확정 아님): 비교용 초원 한 구간을 위한 파스텔 복셀 디오라마 URP 셰이더(후보).
// 부드러운 파스텔 쿨 섀도, 복셀 턱 가장자리 하이라이트·접촉 음영(AO), 흙 옆면 상단 풀 처마 그림자, 완만한 고도 밝기 변화를 적용한다.
Shader "CUBE/Comparison/VoxelDiorama"
{
    Properties
    {
        _BaseMap ("Base Map", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        _HighlightTint ("Highlight Tint", Color) = (1.07, 1.04, 0.96, 1)
        _ShadowTint ("Shadow Tint", Color) = (0.60, 0.67, 0.85, 1)
        _VoxelStep ("Voxel Step World Size", Float) = 0.25
        _EdgeHighlight ("Top Edge Highlight", Range(0, 0.25)) = 0.0
        _SideOverhangAO ("Side Top Overhang AO", Range(0, 0.45)) = 0.26
        _SideBottomAO ("Side Bottom Contact AO", Range(0, 0.35)) = 0.14
        _BaseHeight ("Elevation Base Y", Float) = 191.0
        _HeightLift ("Elevation Warm Lift", Range(0, 0.25)) = 0.10
        _RimStrength ("Silhouette Rim Strength", Range(0, 0.3)) = 0.10
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half4 _HighlightTint;
                half4 _ShadowTint;
                float _VoxelStep;
                half _EdgeHighlight;
                half _SideOverhangAO;
                half _SideBottomAO;
                float _BaseHeight;
                half _HeightLift;
                half _RimStrength;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);
                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.normalWS = normInputs.normalWS;
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
                half3 albedo = tex.rgb * _BaseColor.rgb;

                float3 N = normalize(input.normalWS);
                float3 V = normalize(GetWorldSpaceViewDir(input.positionWS));

                // URP 메인 라이트 + 실시간 소프트 그림자
                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                Light mainLight = GetMainLight(shadowCoord);
                float ndl = dot(N, mainLight.direction);
                float halfLambert = ndl * 0.5 + 0.5;
                // 파스텔 툰-소프트 램프: 어두운 면이 탁해지지 않고 시원한 라벤더-블루 톤으로 떨어진다.
                float diffuseBand = smoothstep(0.30, 0.72, halfLambert);
                float shadowFactor = lerp(0.38, 1.0, mainLight.shadowAttenuation);
                float lit = saturate(diffuseBand * shadowFactor);

                half3 lightColor = lerp(_ShadowTint.rgb, _HighlightTint.rgb * mainLight.color.rgb, lit);

                // 복셀 격자 기반 미세 베벨 하이라이트 및 접촉 음영(AO)
                float stepSize = max(0.05, _VoxelStep);
                float3 cellFrac = frac(input.positionWS / stepSize);
                half voxelShade = 1.0;

                if (N.y > 0.5)
                {
                    // 윗면: 복셀 바깥 테두리에 은은한 햇빛 베벨 하이라이트
                    float edgeX = min(cellFrac.x, 1.0 - cellFrac.x);
                    float edgeZ = min(cellFrac.z, 1.0 - cellFrac.z);
                    float border = 1.0 - smoothstep(0.04, 0.16, min(edgeX, edgeZ));
                    voxelShade += border * _EdgeHighlight * lit;
                }
                else
                {
                    // 옆면: 위쪽 풀 처마 아래 접촉 음영 + 아래쪽 바닥 접촉 음영
                    float topLip = smoothstep(0.76, 0.98, cellFrac.y);
                    float bottomCrease = 1.0 - smoothstep(0.02, 0.22, cellFrac.y);
                    voxelShade *= (1.0 - topLip * _SideOverhangAO);
                    voxelShade *= (1.0 - bottomCrease * _SideBottomAO);
                    // X/Z 축 옆면 간 미세 명암 분리로 모서리 입체감 강화
                    half axisContrast = abs(N.x) > 0.5 ? 1.04 : 0.94;
                    voxelShade *= axisContrast;
                }

                // 언덕 능선 고도에 따른 완만한 따뜻한 밝기 리프트
                float heightT = saturate((input.positionWS.y - _BaseHeight) / 6.0);
                half3 heightTint = lerp(half3(0.98, 0.99, 1.01), half3(1.0 + _HeightLift, 1.0 + _HeightLift * 0.75, 1.0 + _HeightLift * 0.3), heightT);

                // 부드러운 실루엣 림 라이트(하늘 반사광 느낌)
                float rim = pow(1.0 - saturate(dot(N, V)), 3.0) * _RimStrength * (0.4 + 0.6 * lit);
                half3 rimColor = half3(0.86, 0.94, 1.0) * rim;

                half3 color = albedo * lightColor * voxelShade * heightTint + rimColor;
                return half4(color, 1.0);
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
            Cull Off

            HLSLPROGRAM
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings ShadowPassVertex(Attributes input)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, _LightDirection));
                #if UNITY_REVERSED_Z
                    output.positionCS.z = min(output.positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #else
                    output.positionCS.z = max(output.positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return output;
            }

            half4 ShadowPassFragment(Varyings input) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }
    }
}
