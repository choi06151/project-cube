// PROVISIONAL(확정 아님): 세련되고 차분한 3D 미니어처 디오라마 느낌의 비교용 초원 URP 셰이더(후보).
// 부드러운 반구광·높은 파스텔 그림자 톤·벨벳 같은 잔디 프레넬·은은한 단차 접촉 음영·원거리 대기 원근을 적용한다.
Shader "CUBE/Comparison/VoxelDioramaCalm"
{
    Properties
    {
        _BaseMap ("Base Map", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        _HighlightTint ("Highlight Tint", Color) = (1.03, 1.00, 0.94, 1)
        _ShadowTint ("Calm Shadow Tint", Color) = (0.74, 0.79, 0.89, 1)
        _SkyBounce ("Sky Bounce Tint", Color) = (0.86, 0.92, 0.98, 1)
        _VoxelStep ("Voxel Step World Size", Float) = 0.25
        _SideOverhangAO ("Soft Overhang AO", Range(0, 0.3)) = 0.13
        _SideBottomAO ("Soft Bottom AO", Range(0, 0.25)) = 0.08
        _BaseHeight ("Elevation Base Y", Float) = 191.0
        _HeightLift ("Elevation Warm Lift", Range(0, 0.2)) = 0.06
        _VelvetSheen ("Grass Velvet Sheen", Range(0, 0.25)) = 0.09
        _MistColor ("Calm Aerial Mist", Color) = (0.82, 0.90, 0.96, 1)
        _MistStrength ("Mist Strength", Range(0, 0.35)) = 0.14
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
                half4 _SkyBounce;
                float _VoxelStep;
                half _SideOverhangAO;
                half _SideBottomAO;
                float _BaseHeight;
                half _HeightLift;
                half _VelvetSheen;
                half4 _MistColor;
                half _MistStrength;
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
                float3 viewVec = GetWorldSpaceViewDir(input.positionWS);
                float camDist = length(viewVec);
                float3 V = viewVec / max(camDist, 0.0001);

                // 부드러운 Half-Lambert + 높은 파스텔 그림자 톤(탁함 없이 차분하고 정돈된 입체감)
                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                Light mainLight = GetMainLight(shadowCoord);
                float ndl = dot(N, mainLight.direction);
                float wrapDiffuse = saturate((ndl + 0.55) / 1.55);
                float softShadow = lerp(0.62, 1.0, mainLight.shadowAttenuation);
                float lit = smoothstep(0.08, 0.92, wrapDiffuse) * softShadow;

                // 반구형 하늘 반사광으로 어두운 면을 부드럽게 감싼다.
                float skyFactor = saturate(N.y * 0.5 + 0.5);
                half3 shadowColor = lerp(_ShadowTint.rgb, _SkyBounce.rgb, skyFactor * 0.45);
                half3 lightColor = lerp(shadowColor, _HighlightTint.rgb * mainLight.color.rgb, lit);

                // 단차 옆면에만 아주 은은한 처마·바닥 접촉 음영(거친 선 없이 정돈된 조각 느낌)
                float stepSize = max(0.05, _VoxelStep);
                float fracY = frac(input.positionWS.y / stepSize);
                half ao = 1.0;
                half3 sheen = half3(0.0, 0.0, 0.0);

                if (N.y > 0.5)
                {
                    // 잔디 윗면: 미니어처 플록/벨벳 질감의 은은한 하늘빛 광택
                    float fresnel = pow(1.0 - saturate(dot(N, V)), 2.5);
                    sheen = _SkyBounce.rgb * fresnel * _VelvetSheen * (0.45 + 0.55 * lit);
                }
                else
                {
                    float topLip = smoothstep(0.68, 0.99, fracY);
                    float bottomCrease = 1.0 - smoothstep(0.01, 0.28, fracY);
                    ao *= (1.0 - topLip * _SideOverhangAO);
                    ao *= (1.0 - bottomCrease * _SideBottomAO);
                    // X/Z 옆면 간 아주 부드러운 명암 차
                    ao *= abs(N.x) > 0.5 ? 1.02 : 0.96;
                }

                // 완만한 고도 밝기 변화
                float heightT = saturate((input.positionWS.y - _BaseHeight) / 7.0);
                half3 heightTint = lerp(half3(0.99, 0.995, 1.005), half3(1.0 + _HeightLift, 1.0 + _HeightLift * 0.85, 1.0 + _HeightLift * 0.55), heightT);

                half3 color = albedo * lightColor * ao * heightTint + sheen;

                // 차분한 원거리 대기 원근(능선 뒤쪽을 부드럽게 정리)
                float mist = smoothstep(22.0, 48.0, camDist) * _MistStrength;
                color = lerp(color, _MistColor.rgb, mist);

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
