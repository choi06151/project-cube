// PROVISIONAL(확정 아님): 초원 시안 v3 2D 도트 빌보드(나뭇잎 층·수풀·들꽃) 셰이더. 알파 컷아웃 + 깊이 기록이라 3D 줄기·바위와 앞뒤가 맞고
// 같은 구름 그림자·국소 광원을 받는다. 버텍스 색 알파는 디더 페이드(플레이어를 가릴 때)에 쓴다.
Shader "CUBE/Comparison/GraytailBillboard"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
        _SunTint ("Sun Tint", Color) = (1.08, 0.99, 0.82, 1)
        _ShadeTint ("Shade Tint", Color) = (0.50, 0.56, 0.66, 1)
        // 나무 통째 반투명: 코드가 만든 사본 재질만 쓴다. _FadeBlend 1 = _FadeAlpha 로 섞는다(디더 없음).
        // 스프라이트 색(버텍스 알파)은 이미 올라간 값이 갱신되지 않을 때가 있어 농도로 쓰지 않는다.
        _FadeAlpha ("Fade Alpha", Range(0, 1)) = 1
        [HideInInspector] _FadeBlend ("Fade Blend", Float) = 0
        [HideInInspector] _SrcBlend ("Src Blend", Float) = 1
        [HideInInspector] _DstBlend ("Dst Blend", Float) = 0
        [HideInInspector] _ZWrite ("ZWrite", Float) = 1
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
        [HideInInspector] _OffsetFactor ("Offset Factor", Float) = 0
        [HideInInspector] _OffsetUnits ("Offset Units", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "RenderPipeline" = "UniversalPipeline" "Queue" = "AlphaTest" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            ColorMask [_ColorMask]
            Offset [_OffsetFactor], [_OffsetUnits]

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "GraytailAtmosphere.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4 _SunTint;
                half4 _ShadeTint;
                half _FadeBlend;
                half _FadeAlpha;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float2 uv : TEXCOORD1;
                float4 color : COLOR;
                float4 screenPos : TEXCOORD2;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.color = input.color;
                output.screenPos = ComputeScreenPos(posInputs.positionCS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                clip(tex.a - 0.5);
                float2 pixel = input.screenPos.xy / input.screenPos.w * _ScreenParams.xy;
                if (_FadeBlend < 0.5)
                {
                    clip(input.color.a - GtBayer4(pixel));
                }

                float3 pos = input.positionWS;
                float cloud = GtCloudMask(pos);
                half3 light = lerp(GtLiftShade(_ShadeTint.rgb), _SunTint.rgb, lerp(_GtCloudShade, 1.0, cloud));
                half3 color = tex.rgb * input.color.rgb * light;
                float3 warm = GtWarmLights(pos, float3(0, 0.6, 0.8));
                color += tex.rgb * warm * 0.9 + warm * 0.03;
                color = GtApplyFog(color, pos);
                return half4(color, _FadeBlend > 0.5 ? _FadeAlpha : 1.0);
            }
            ENDHLSL
        }
    }
}
