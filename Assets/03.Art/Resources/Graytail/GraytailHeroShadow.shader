// PROVISIONAL(확정 아님): 주인공 도트 실루엣을 햇빛 반대쪽 바닥에 눕혀 그리는 방향성 그림자.
// 바닥색에 곱한다. 발밑은 진하고 머리 쪽으로 갈수록 옅다. 바닥은 발 높이의 평면으로 본다.
Shader "CUBE/Comparison/GraytailHeroShadow"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-40" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "HeroShadow"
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "GraytailAtmosphere.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            float4 _ShadowPivot;   // 그림(빌보드)의 발 위치
            float4 _ShadowGround;  // 그림자가 놓일 바닥의 발 위치, w = 스프라이트 높이
            float4 _ShadowUp;      // 바닥의 위쪽, w = 진하기(높이 뜰수록 줄어든다)
            float _CubeHeroVolumeOff;

            static const float Strength = 0.55;
            static const float MinSunHeight = 0.55;
            static const float Lift = 0.04;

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
                float reach : TEXCOORD2;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 up = normalize(_ShadowUp.xyz);
                float3 rel = TransformObjectToWorld(input.positionOS.xyz) - _ShadowPivot.xyz;
                float height = dot(rel, up);

                float3 sun = GetMainLight().direction;
                float sunUp = dot(sun, up);
                float3 flatSun = sun - up * sunUp;
                float3 cast = -flatSun / max(sunUp, MinSunHeight);

                // 빌보드의 기울기를 그대로 눕히면 햇빛 방향에 따라 선처럼 눌린다. 폭은 늘 드리우는 방향에 직각으로 편다.
                float3 right = UNITY_MATRIX_V[0].xyz;
                float3 across = cross(up, cast);
                across = dot(across, across) > 0.0001 ? normalize(across) : right;
                across *= dot(across, right) < 0.0 ? -1.0 : 1.0;
                float3 side = across * dot(rel, right);

                float3 p = _ShadowGround.xyz + up * Lift + side * lerp(0.75, 1.0, _ShadowUp.w) + cast * max(height, 0.0);
                output.positionWS = p;
                output.positionCS = TransformWorldToHClip(p);
                output.uv = input.uv;
                output.reach = saturate(height / max(0.01, _ShadowGround.w));
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half a = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).a;
                clip(a - 0.5);
                // 도트 느낌이 유지되게 3단으로 끊는다.
                float far = floor(input.reach * 3.0) / 3.0;
                float k = Strength * (1.0 - 0.55 * far) * _ShadowUp.w * (1.0 - GtFogAmount(input.positionWS));
                k *= 1.0 - saturate(_CubeHeroVolumeOff);
                return half4(1.0 - k, 1.0 - k, 1.0 - k, 1);
            }
            ENDHLSL
        }
    }
}
