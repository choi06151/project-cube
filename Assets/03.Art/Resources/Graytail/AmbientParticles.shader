// PROVISIONAL(확정 아님): 탐험 화면의 빗줄기와 군계별 떠다니는 입자(모래 먼지·포자·꽃가루·반짝이·눈송이·불티).
// 메시 하나에 입자 사각형을 모두 담고, 위치·흐름·감김은 정점 셰이더가 시간으로 계산한다(프레임마다 CPU 일 없음).
// 오브젝트 공간 = 서 있는 큐브 면의 좌표(원점은 월드 원점, 회전만 면 기준). _Anchor 둘레 상자 안에서 입자가 월드에 붙은 채 감긴다.
Shader "CUBE/Comparison/AmbientParticles"
{
    Properties
    {
        _Color ("Color", Color) = (1, 1, 1, 0.6)
        _ColorB ("Second Color", Color) = (1, 1, 1, 0.6)
        // x = 가로 반폭, y = 높이, z = 바닥에서 띄우는 높이
        _Area ("Area", Vector) = (14, 10, 0, 0)
        // 면 좌표계 속도(월드/초)
        _Velocity ("Velocity", Vector) = (0, -1, 0, 0)
        // 0 이면 카메라를 보는 정사각 점, 0 보다 크면 속도 방향으로 늘인 줄(월드 길이)
        _Length ("Streak Length", Float) = 0
        _Width ("Width", Float) = 0.0625
        // x = 흔들림 폭(월드), y = 흔들림 빠르기
        _Wobble ("Wobble", Vector) = (0, 0, 0, 0)
        // 0 = 늘 켜짐, 1 = 깜빡임이 강함
        _Twinkle ("Twinkle", Float) = 0
        // 보이는 입자 비율(0~1). 개수를 바꾸지 않고 밀도를 줄인다.
        _Density ("Density", Float) = 1
        _Anchor ("Anchor (face space)", Vector) = (0, 0, 0, 0)
        [HideInInspector] _SrcBlend ("Src Blend", Float) = 5
        [HideInInspector] _DstBlend ("Dst Blend", Float) = 10
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+10" }

        Pass
        {
            Name "AmbientParticles"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite Off
            ZTest LEqual
            Blend [_SrcBlend] [_DstBlend]
            // 화면 후처리가 알파 0 을 플레이어 표식으로 쓰므로 알파는 건드리지 않는다.
            ColorMask RGB

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "GraytailAtmosphere.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _ColorB;
                float4 _Area;
                float4 _Velocity;
                float _Length;
                float _Width;
                float4 _Wobble;
                float _Twinkle;
                float _Density;
                float4 _Anchor;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                // xy = 사각형 모서리(-0.5~0.5, 0~1)
                float2 corner : TEXCOORD0;
                // 입자마다 다른 난수 네 개
                float4 seed : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half4 color : COLOR;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                float4 r = input.seed;
                float t = _Time.y;
                float span = _Area.x * 2.0;
                float3 p = float3(r.x * span, r.y * _Area.y, r.z * span) + _Velocity.xyz * t;
                float wob = sin(t * _Wobble.y + r.w * 6.2832);
                p.x += wob * _Wobble.x;
                p.z += cos(t * _Wobble.y * 0.7 + r.w * 4.1) * _Wobble.x;

                // 기준점 둘레 상자 안으로 감는다. 입자는 월드에 붙어 있고 상자만 플레이어를 따라간다.
                float2 rel = frac((p.xz - _Anchor.xz) / span + 0.5) - 0.5;
                float3 local;
                local.xz = _Anchor.xz + rel * span;
                // 세로도 가로처럼 월드에 붙인다. 예전에는 기준점 높이에 그대로 얹어서 언덕을 오르내리면 입자 전체가 같이 위아래로 움직였다(사용자 제보 2026-12-15).
                float baseY = _Anchor.y + _Area.z;
                float relY = frac((p.y - baseY) / max(0.01, _Area.y));
                local.y = baseY + relY * _Area.y;

                float3 centerWS = TransformObjectToWorld(local);
                float3 viewDirWS = normalize(_WorldSpaceCameraPos.xyz - centerWS);
                if (unity_OrthoParams.w > 0.5)
                {
                    viewDirWS = -normalize(UNITY_MATRIX_V[2].xyz);
                }

                float3 posWS;
                if (_Length > 0.0)
                {
                    float3 dirWS = normalize(TransformObjectToWorldDir(_Velocity.xyz));
                    float3 side = normalize(cross(dirWS, viewDirWS));
                    posWS = centerWS - dirWS * (input.corner.y * _Length) + side * (input.corner.x * _Width);
                }
                else
                {
                    float3 right = UNITY_MATRIX_V[0].xyz;
                    float3 up = UNITY_MATRIX_V[1].xyz;
                    posWS = centerWS + right * (input.corner.x * _Width) + up * ((input.corner.y - 0.5) * _Width);
                }

                // 상자 가장자리·위아래 끝에서 서서히 사라져 감길 때 튀지 않는다. 밀도 밖 입자는 숨긴다.
                float edge = 1.0 - smoothstep(0.38, 0.5, max(abs(rel.x), abs(rel.y)));
                float h = relY;
                float ends = smoothstep(0.0, 0.08, h) * (1.0 - smoothstep(0.85, 1.0, h));
                float twinkle = lerp(1.0, step(0.45, frac(t * 0.9 + r.w * 7.3)) * 0.8 + 0.2, _Twinkle);
                float alive = step(r.w, _Density);
                half4 col = lerp(_Color, _ColorB, step(0.5, frac(r.w * 13.7)));
                col.a *= edge * ends * twinkle * alive;

                output.positionWS = posWS;
                output.positionCS = alive > 0.5 ? TransformWorldToHClip(posWS) : float4(0, 0, -2, 1);
                output.color = col;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 col = input.color;
                clip(col.a - 0.02);
                col.rgb = GtApplyFog(col.rgb, input.positionWS);
                return col;
            }
            ENDHLSL
        }
    }
}
