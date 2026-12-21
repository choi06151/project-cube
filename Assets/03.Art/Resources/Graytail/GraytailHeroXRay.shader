// PROVISIONAL(확정 아님): 지상에서 앞 물체(지형·불투명 소품)에 가려진 플레이어 부분만 반투명하게 덧그리는 셰이더.
// 앞 물체가 반투명해진 것처럼 보인다. 동굴 안에서는 지형 원형 망점을 쓰므로 _GtHeroXRay 가 0 이다.
// 플레이어 스프라이트의 복제 렌더러(HeroDepthOcclusion)가 쓴다. 정렬 순서를 최댓값으로 둬 모든 불투명 물체 다음에 그린다.
Shader "CUBE/Comparison/GraytailHeroXRay"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }

        Pass
        {
            Name "HeroXRay"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite Off
            ZTest Greater
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGB

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
            CBUFFER_END

            static const float DepthSlack = 0.8; // PROVISIONAL(확정 아님): 이 거리(월드)보다 더 앞에 있는 것만 가림

            float4 _CubeHeroFlash;
            float _GtHeroXRay;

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
                float3 world = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(world);
                // 화면 위치는 그대로 두고 깊이만 카메라 쪽으로 당겨 비교한다. 몸 바로 앞의 동반 큐브·무기는 가림으로 치지 않는다.
                float4 nearer = TransformWorldToHClip(world + (normalize(GetCameraPositionWS() - world) * DepthSlack));
                output.positionCS.z = nearer.z / nearer.w * output.positionCS.w;
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.color = input.color * unity_SpriteColor;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.color;
                clip(min(c.a - 0.5, _GtHeroXRay - 0.001));
                return half4(lerp(c.rgb, _CubeHeroFlash.rgb, _CubeHeroFlash.a), _GtHeroXRay);
            }
            ENDHLSL
        }
    }
}
