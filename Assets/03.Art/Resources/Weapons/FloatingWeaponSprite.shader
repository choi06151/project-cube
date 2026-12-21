// PROVISIONAL(확정 아님): X 일섬 시험용. 검·이펙트를 색 보정 없이 깊이 버퍼에 그리고, 알파 0 으로 플레이어 픽셀 표식을 남긴다.
Shader "CUBE/Weapons/FloatingWeaponSprite"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
        // 1 이면 모양만 쓰고 색은 통째로 정점색이다(검 테두리의 염력 기운).
        _Solid ("Solid Colour", Float) = 0
        // 4 = 지형에 가려짐(LEqual), 8 = 가려지지 않음(Always, 검 궤적).
        _ZTest ("Depth Test", Float) = 4
    }

    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "RenderPipeline" = "UniversalPipeline" "Queue" = "AlphaTest-9" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite On
            ZTest [_ZTest]
            Blend Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float _Solid;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color * unity_SpriteColor;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.color;
                clip(c.a - 0.5);
                return half4(_Solid > 0.5 ? input.color.rgb : c.rgb, 0.0);
            }
            ENDHLSL
        }
    }
}
