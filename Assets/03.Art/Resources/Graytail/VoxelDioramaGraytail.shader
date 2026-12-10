// PROVISIONAL(확정 아님): 초원 시안 v3(Graytail 분위기) 지형·소품 셰이더(후보).
// 채도를 누른 어시 톤, 구름 그림자(큰 덩어리 햇빛/그늘), 국소 점광원 색온도 대비, 평지는 넓은 색면 + 절벽 꼭대기 다크 라인·처마 음영·벽 아랫선 접촉 AO.
// uv1 에 면 정보를 받는다: 옆면 (x=위에서 몇 번째 칸, y=바닥 위 몇 번째 칸), 윗면 (x=100+높은 이웃 마스크, y=낮은 이웃 마스크). x<0 이면 정보 없음.
Shader "CUBE/Comparison/VoxelDioramaGraytail"
{
    Properties
    {
        _BaseMap ("Base Map", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        _HighlightTint ("Sun Tint", Color) = (1.10, 0.99, 0.80, 1)
        _ShadowTint ("Shade Tint", Color) = (0.44, 0.50, 0.58, 1)
        _VoxelStep ("Voxel Step World Size", Float) = 0.5
        _EdgeHighlight ("Unused", Float) = 0
        _SideOverhangAO ("Overhang AO", Range(0, 1)) = 0.55
        _SideBottomAO ("Contact AO", Range(0, 1)) = 0.62
        _BaseHeight ("Elevation Base Y", Float) = 191.0
        _HeightLift ("Elevation Warm Lift", Range(0, 0.25)) = 0.04
        _RimStrength ("Rim", Range(0, 0.3)) = 0.0
        _PatchStrength ("Big Patch Variation", Range(0, 1)) = 0.0
        _LipStrength ("Top Lip Line", Range(0, 1)) = 0.0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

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
            #include "GraytailAtmosphere.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            // 큰 블록 시험(F11): 1이면 블록 경계선과 블록별 밝기 차이를 그린다. 전역 값이라 머티리얼과 무관. PROVISIONAL(확정 아님).
            float _GtBlockGrid;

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
                half _PatchStrength;
                half _LipStrength;
                // 이 재질이 입히는 큐브 면의 위쪽·오른쪽·앞쪽(월드 방향). 0 이면 +Y 면(위 = y, 평면 = x,z)으로 본다.
                float4 _GtFaceUp;
                float4 _GtFaceR;
                float4 _GtFaceF;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                float2 info : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float2 faceUv : TEXCOORD3;
                float2 info : TEXCOORD4;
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
                output.faceUv = input.uv;
                output.info = input.info;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
                half3 albedo = tex.rgb * _BaseColor.rgb;

                float3 N = normalize(input.normalWS);
                float3 faceUp = float3(0, 1, 0);
                float3 faceR = float3(1, 0, 0);
                float3 faceF = float3(0, 0, 1);
                if (dot(_GtFaceUp.xyz, _GtFaceUp.xyz) > 0.1)
                {
                    faceUp = _GtFaceUp.xyz;
                    faceR = _GtFaceR.xyz;
                    faceF = _GtFaceF.xyz;
                }

                bool isTop = dot(N, faceUp) > 0.5;
                bool hasInfo = input.info.x > -0.5;
                float3 pos = input.positionWS;
                // 면 평면 좌표(블록 격자·패치·구름 모양은 이 좌표로 그린다). +Y 면에서는 (x, z) 와 같다.
                float2 plane = float2(dot(pos, faceR), dot(pos, faceF));

                // 평지 내부: 월드 좌표의 큰 패치(도트 칸 단위로 끊긴 3단)로 색을 살짝 옮긴다. 체스판처럼 반복되지 않는다.
                if (isTop && _PatchStrength > 0.001)
                {
                    float2 snapped = floor(plane * 16.0) / 16.0;
                    float n = GtValueNoise(snapped * 0.085) * 0.7 + GtValueNoise(snapped * 0.31 + 3.7) * 0.3;
                    float level = floor(saturate(n) * 3.0) / 2.0;
                    half3 cool = half3(0.94, 0.98, 0.93);
                    half3 warm = half3(1.07, 1.02, 0.86);
                    albedo *= lerp(half3(1, 1, 1), lerp(cool, warm, level), _PatchStrength);
                }

                // 큰 블록 시험: 윗면은 월드 블록 칸(_VoxelStep)마다, 옆면은 면 UV 칸마다 어두운 경계선과 칸별 밝기 차이를 넣어 큐브로 읽히게 한다.
                if (_GtBlockGrid > 0.5)
                {
                    float2 g = isTop ? frac(plane / max(0.05, _VoxelStep)) : input.faceUv;
                    float2 cellId = isTop ? floor(plane / max(0.05, _VoxelStep)) : floor(input.faceUv * 1.0) + floor(plane / max(0.05, _VoxelStep)) + floor(dot(pos, faceUp) / max(0.05, _VoxelStep));
                    float edge = min(min(g.x, 1.0 - g.x), min(g.y, 1.0 - g.y));
                    float edgeLine = 1.0 - smoothstep(0.0, 0.07, edge);
                    float jitter = 0.94 + GtHash21(cellId * 1.37) * 0.12;
                    albedo *= jitter * (1.0 - edgeLine * 0.32);
                }

                // 햇빛 + 구름 그림자
                float4 shadowCoord = TransformWorldToShadowCoord(pos);
                Light mainLight = GetMainLight(shadowCoord);
                float ndl = dot(N, mainLight.direction);
                float halfLambert = ndl * 0.5 + 0.5;
                float diffuseBand = smoothstep(0.30, 0.72, halfLambert);
                float shadowFactor = lerp(0.35, 1.0, mainLight.shadowAttenuation);
                float cloud = GtCloudMask(pos);
                float sunShare = lerp(_GtCloudShade, 1.0, cloud);
                float lit = saturate(diffuseBand * shadowFactor * sunShare);
                half3 lightColor = lerp(_ShadowTint.rgb, _HighlightTint.rgb * mainLight.color.rgb, lit);

                half shade = 1.0;
                if (hasInfo)
                {
                    if (!isTop)
                    {
                        // 절벽 옆면: 윗모서리 처마 아래 짙은 음영 + 벽과 바닥이 만나는 접선의 접촉 AO(칸이 쌓여도 한 덩어리로 이어진다).
                        float yUp = input.faceUv.y;
                        float depthBelowTop = input.info.x + (1.0 - yUp);
                        float heightAboveFloor = input.info.y + yUp;
                        float overhang = exp(-depthBelowTop * 2.1) * _SideOverhangAO;
                        float crease = exp(-heightAboveFloor * 1.45) * _SideBottomAO;
                        shade *= (1.0 - overhang) * (1.0 - crease);
                    }
                    else if (input.info.x > 99.0)
                    {
                        int higher = (int)round(input.info.x - 100.0);
                        int lower = (int)round(input.info.y);
                        float cellSize = max(0.05, _VoxelStep);
                        float2 cell = frac(plane / cellSize);
                        // 높은 이웃(벽) 쪽 가장자리: 벽 밑 접촉 AO가 바닥으로 번진다.
                        float ao = 0.0;
                        if ((higher & 1) != 0) ao = max(ao, 1.0 - smoothstep(0.0, 1.0, 1.0 - cell.x));
                        if ((higher & 2) != 0) ao = max(ao, 1.0 - smoothstep(0.0, 1.0, cell.x));
                        if ((higher & 4) != 0) ao = max(ao, 1.0 - smoothstep(0.0, 1.0, 1.0 - cell.y));
                        if ((higher & 8) != 0) ao = max(ao, 1.0 - smoothstep(0.0, 1.0, cell.y));
                        shade *= 1.0 - ao * ao * _SideBottomAO * 0.85;

                        // 낮은 이웃(낭떠러지) 쪽 가장자리: 윗모서리의 어두운 한 줄 + 들쭉날쭉한 풀 처마 도트.
                        float2 texel = floor(plane * 16.0);
                        float jag = GtHash21(texel * 0.37);
                        float lip = 0.0;
                        float edgeWidth = 0.125 + jag * 0.2;
                        if ((lower & 1) != 0) lip = max(lip, step(1.0 - edgeWidth, cell.x));
                        if ((lower & 2) != 0) lip = max(lip, step(cell.x, edgeWidth));
                        if ((lower & 4) != 0) lip = max(lip, step(1.0 - edgeWidth, cell.y));
                        if ((lower & 8) != 0) lip = max(lip, step(cell.y, edgeWidth));
                        albedo = lerp(albedo, albedo * half3(0.50, 0.52, 0.42), lip * _LipStrength);
                    }
                }

                float heightT = saturate((dot(pos, faceUp) - _BaseHeight) / 6.0);
                half3 heightTint = lerp(half3(0.98, 0.99, 1.01), half3(1.0 + _HeightLift, 1.0 + _HeightLift * 0.75, 1.0 + _HeightLift * 0.3), heightT);

                half3 color = albedo * lightColor * shade * heightTint;
                // 국소 광원: 그늘 쪽 면에 따뜻한 주황빛이 번진다(색온도 대비).
                float3 warm = GtWarmLights(pos, N);
                color += albedo * warm * (0.55 + 0.45 * shade) + warm * 0.035;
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
