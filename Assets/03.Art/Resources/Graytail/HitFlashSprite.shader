// PROVISIONAL(확정 아님): 맞은 순간 스프라이트를 한 색으로 물들인다(알파 = 물드는 정도, 도트 형태는 비쳐 보인다). URP 기본 스프라이트 셰이더와 같은 순서·블렌딩을 쓴다.
Shader "CUBE/HitFlashSprite"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
        _FlashColor ("Flash", Color) = (1,1,1,0.65)
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _FlashColor;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                // 좌우 뒤집기(flipX)는 정점이 아니라 이 값으로 들어온다.
                input.positionOS.xy *= unity_SpriteProps.xy;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv;
                output.color = input.color * unity_SpriteColor;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.color;
                return half4(lerp(c.rgb, _FlashColor.rgb, _FlashColor.a), c.a);
            }
            ENDHLSL
        }
    }
}
