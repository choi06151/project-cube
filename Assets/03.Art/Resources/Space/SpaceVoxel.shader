// 우주 배경 속 복셀 행성·달. 정점색(rgb)이 바탕색이고, 빛은 화면 기준(왼쪽 위)에서 와서 카메라가 어느 쪽을 보든 같은 명암이 나온다.
// 명암은 네 단계로 끊어 큐브의 블록 느낌과 맞춘다. 가장자리에는 얇은 대기광(_RimColor)을 더한다. 그림자는 받지도 드리우지도 않는다.
// 2026-12-15 우주 배경 복셀 행성. 2026-12-15 2차: 멀리 있어 눈에 덜 띄도록 남색 안개(_Haze)로 가라앉힌다. PROVISIONAL(확정 아님): 빛 방향·단계·대기광·안개 세기.
Shader "CUBE/SpaceVoxel"
{
    Properties
    {
        _RimColor ("Atmosphere Rim", Color) = (0.6, 0.8, 1, 1)
        _RimStrength ("Rim Strength", Range(0, 1)) = 0.5
        _Dim ("Overall Brightness", Range(0, 1.5)) = 0.8
        _HazeColor ("Distance Haze", Color) = (0.07, 0.10, 0.26, 1)
        _HazeAmount ("Distance Haze Amount", Range(0, 1)) = 0.58
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _RimColor;
                half _RimStrength;
                half _Dim;
                half4 _HazeColor;
                half _HazeAmount;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half3 normalVS : TEXCOORD0;
                half4 color : COLOR;
                float phase : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.normalVS = (half3)mul((float3x3)UNITY_MATRIX_V, normalWS);
                output.color = input.color;
                // 물체 원점 기준 위상: 같은 물체의 신호등은 함께 깜빡이고 물체마다 어긋난다.
                float3 origin = float3(UNITY_MATRIX_M._m03, UNITY_MATRIX_M._m13, UNITY_MATRIX_M._m23);
                output.phase = frac(dot(origin, float3(0.173, 0.311, 0.127)));
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half3 n = normalize(input.normalVS);
                // 보기 공간의 +z 가 시청자 쪽이다. 왼쪽 위·앞에서 오는 빛.
                half3 lightDir = normalize(half3(-0.55, 0.62, 0.56));
                half lambert = saturate(dot(n, lightDir));
                half stepped = floor(lambert * 3.99) / 3.0;
                half3 color = input.color.rgb * lerp(0.30, 1.08, stepped);
                half rim = pow(saturate(1.0 - abs(n.z)), 2.0) * floor(lambert * 2.0 + 0.5) * _RimStrength;
                color += _RimColor.rgb * rim * 0.5;
                // 멀리 있는 느낌: 배경 남색 쪽으로 푹 가라앉혀 윤곽만 은은히 남긴다(공기 원근).
                color = lerp(color * _Dim, _HazeColor.rgb, _HazeAmount);

                // 정점색 알파: 1 = 일반, 0.2~0.5 = 은은히 빛나는 면, 0.2 미만 = 깜빡이는 신호등. 빛나는 면은 안개에 덜 묻힌다.
                half a = input.color.a;
                if (a < 0.5)
                {
                    half blink = a < 0.2 ? step(0.5, frac((_Time.y * 0.55) + input.phase)) : 1.0;
                    half glow = (a < 0.2 ? 1.4 : 0.8 + (0.2 * sin((_Time.y * 1.3) + (input.phase * 6.2832)))) * blink;
                    color = lerp(color, input.color.rgb * 1.5, saturate(glow) * 0.85);
                }

                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
}
