// PROVISIONAL(확정 아님): 동굴 위 실제 지형의 반투명 지붕 실루엣 셰이더(PRD §1 "실제 지형은 유지한 채 위 지붕을 반투명 처리").
// 플레이어 + 마우스 조준 시야 캡슐 안쪽은 완전히 투명하게 비워 전투·단서 가독성을 확보하고,
// 외곽 둘레 지붕만 서 있는 군계 톤의 어두운 반투명 복셀 윤곽(20~30%)으로 남겨 산·언덕 아래에 들어와 있다는 공간감을 유지한다.
Shader "CUBE/Comparison/GraytailRoofGhost"
{
    Properties
    {
        _BaseColor ("Fallback Roof Color", Color) = (0.20, 0.24, 0.28, 0.26)
        _VoxelStep ("Voxel Step World Size", Float) = 0.5
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }

        Pass
        {
            Name "RoofGhost"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "GraytailAtmosphere.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _VoxelStep;
                float4 _GtFaceUp;
                float4 _GtFaceR;
                float4 _GtFaceF;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 pos = input.positionWS;
                float2 pixel = GtScreenPixel(pos);
                float2 heroPixel;
                float heroHeightPx;
                float radius = GtCaveRoofRadius(pixel, heroPixel, heroHeightPx);

                // 시야 캡슐 중심부(radius <= 1.0)는 완전히 비워 캐릭터·적·바닥 단서 위에 뿌연 막이 끼지 않게 한다.
                // 바깥 둘레로 갈수록 반투명 지붕 실루엣이 서서히 드러난다(Weird West / V Rising 방식).
                float outerLimit = max(1.45, _GtOccAim.w);
                float reveal = smoothstep(1.0, outerLimit, radius);
                if (reveal <= 0.005)
                {
                    discard;
                }

                float3 faceUp = dot(_GtFaceUp.xyz, _GtFaceUp.xyz) > 0.1 ? _GtFaceUp.xyz : float3(0, 1, 0);
                float3 faceR = dot(_GtFaceR.xyz, _GtFaceR.xyz) > 0.1 ? _GtFaceR.xyz : float3(1, 0, 0);
                float3 faceF = dot(_GtFaceF.xyz, _GtFaceF.xyz) > 0.1 ? _GtFaceF.xyz : float3(0, 0, 1);
                float stepSize = max(0.1, _VoxelStep);
                float2 plane = float2(dot(pos, faceR), dot(pos, faceF));
                float2 cell = floor(plane / stepSize);
                float2 inCell = frac(plane / stepSize);

                // 복셀 격자 윤곽과 높이 결을 아주 은은하게 넣어 평면 유리판이 아니라 위에 덮인 실제 지형 등고선으로 읽히게 한다.
                float edge = min(min(inCell.x, 1.0 - inCell.x), min(inCell.y, 1.0 - inCell.y));
                float gridLine = 1.0 - smoothstep(0.0, 0.09, edge);
                float patch = 0.90 + GtHash21(cell * 0.71 + 4.3) * 0.20;
                float aboveHero = saturate((dot(pos, faceUp) - _GtOccUp.w) / 8.0);

                half4 roofTint = _GtRoofTint.a > 0.001 ? _GtRoofTint : _BaseColor;
                half3 color = roofTint.rgb * patch * lerp(0.85, 1.12, aboveHero);
                color *= 1.0 - gridLine * 0.24;
                // 시야 캡슐 바로 바깥 테두리에 은은한 암석 단면 림을 두어 열린 천장 경계를 또렷하게 잡아 준다.
                float rim = (1.0 - smoothstep(1.05, 1.55, radius)) * reveal;
                color = lerp(color, color * 1.35 + half3(0.04, 0.05, 0.07), saturate(rim * 1.6));
                color = GtApplyFog(color, pos);

                half alpha = saturate(roofTint.a * reveal * (1.0 + gridLine * 0.18));
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}
