// PROVISIONAL(확정 아님): 픽셀 패스에서 플레이어 도트 스프라이트를 메인 패스(깊이 버퍼 포함)에 그리는 셰이더.
// 알파를 0 으로 써서 "플레이어 픽셀" 표식을 남긴다. 화면 후처리는 이 표식이 있는 픽셀을 픽셀화·보정 없이 그대로 통과시켜
// 원본 도트 선명도를 지킨다. 앞 물체(지형·불투명 나무·디더로 남은 망점)는 깊이 테스트로 정상적으로 플레이어를 가린다.
// 큐브 알파 컷아웃 후 깊이를 기록하므로, 뒤이어 그려지는 반투명 나무(수관·줄기)가 플레이어 위에 은은하게 겹친다.
Shader "CUBE/Comparison/GraytailHeroSprite"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
    }

    SubShader
    {
        // 불투명 지형(Geometry) 다음, 알파 컷아웃 빌보드(AlphaTest) 앞에서 그린다.
        Tags { "RenderType" = "TransparentCutout" "RenderPipeline" = "UniversalPipeline" "Queue" = "AlphaTest-10" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite On
            ZTest LEqual
            Blend Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
            CBUFFER_END

            // 맞은 순간 물들일 색(알파 = 정도). 전투 코드가 정한다(CombatSession.PresentPlayer).
            float4 _CubeHeroFlash;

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
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                // SpriteRenderer.color(그늘·랜턴 조명, 피격 빨강)는 정점 색이 아니라 이 값으로 들어온다. 빼면 무기·손만 물들고 몸은 그대로다.
                output.color = input.color * unity_SpriteColor;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.color;
                clip(c.a - 0.5);
                return half4(lerp(c.rgb, _CubeHeroFlash.rgb, _CubeHeroFlash.a), 0.0);
            }
            ENDHLSL
        }
    }
}
