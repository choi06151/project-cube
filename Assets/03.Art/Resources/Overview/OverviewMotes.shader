// 큐브 전체 화면의 떠다니는 작은 입자. 사각형 하나가 입자 하나이고, 위치와 움직임은 전부 여기서 계산한다.
// uv0 = (모서리 x, 모서리 y, 위상 0~1, 종류), uv1.x = 크기, normal = 지면 위 방향(오브젝트 좌표).
// 종류: 0 불씨(떠올라 사라짐), 1 포자(느리게 떠다님), 2 눈송이(내려옴), 3 반딧불·꽃가루(깜빡임), 4 수정 반짝임(짧은 반짝), 5 모래먼지(옆으로 흐름).
// 2026-12-15 큐브 화면 "살아 있는 요소". 같은 날 구름(지면 위 약 0.05) 아래에 머물도록 높이를 낮추고 은은하게 줄였다(디렉터: 구름 위에 떠서 혼잡하다). PROVISIONAL(확정 아님): 색·속도·크기는 시험값이다. 색은 HDR 값이라 블룸을 받는다.
Shader "CUBE/OverviewMotes"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }

        Pass
        {
            Name "Motes"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite Off
            ZTest LEqual
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 corner : TEXCOORD0;
                float4 info : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
            };

            Varyings vert(Attributes input)
            {
                float phase = input.corner.z;
                int kind = (int)(input.corner.w + 0.5);
                float t = frac((_Time.y * 0.18) + phase);
                float3 up = input.normalOS;
                float3 axisA = normalize(cross(up, abs(up.y) > 0.9 ? float3(1, 0, 0) : float3(0, 1, 0)));
                float3 axisB = cross(up, axisA);
                float wave = (_Time.y * 0.7) + (phase * 31.0);

                float rise = 0.0;
                float side = 0.0;
                float sideB = 0.0;
                float alpha = 1.0;
                half3 color = half3(1, 1, 1);
                if (kind == 0)
                {
                    rise = 0.008 + (t * 0.035);
                    side = sin(wave * 2.1) * 0.008 * t;
                    sideB = cos(wave * 1.7) * 0.008 * t;
                    alpha = (1.0 - t) * smoothstep(0.0, 0.08, t) * (0.7 + (0.3 * sin(_Time.y * 22.0 + phase * 40.0)));
                    color = half3(1.0, 0.38, 0.08) * 1.1;
                }
                else if (kind == 1)
                {
                    rise = 0.01 + (t * 0.03);
                    side = sin(wave) * 0.02;
                    sideB = cos(wave * 0.8) * 0.02;
                    alpha = sin(t * 3.14159) * 0.9;
                    color = half3(0.95, 0.6, 0.9) * 1.3;
                }
                else if (kind == 2)
                {
                    rise = 0.045 - (t * 0.04);
                    side = sin(wave * 1.3) * 0.012;
                    sideB = cos(wave) * 0.012;
                    alpha = smoothstep(0.0, 0.1, t) * smoothstep(1.0, 0.85, t);
                    color = half3(1.0, 1.0, 1.0) * 1.15;
                }
                else if (kind == 3)
                {
                    rise = 0.02 + (0.015 * sin(wave * 0.9));
                    side = sin(wave * 0.7) * 0.025;
                    sideB = cos(wave * 0.5) * 0.025;
                    float blink = pow(saturate(sin((_Time.y * 1.6) + (phase * 50.0)) * 0.5 + 0.5), 3.0);
                    alpha = blink;
                    color = half3(1.0, 0.95, 0.45) * 1.9;
                }
                else if (kind == 4)
                {
                    rise = 0.01 + (0.015 * phase);
                    float blink = pow(saturate(sin((_Time.y * 2.2) + (phase * 70.0)) * 0.5 + 0.5), 10.0);
                    alpha = blink;
                    color = half3(0.8, 0.72, 1.0) * 2.4;
                }
                else
                {
                    rise = 0.01 + (t * 0.02);
                    side = (t - 0.5) * 0.16;
                    sideB = sin(wave) * 0.015;
                    alpha = sin(t * 3.14159) * 0.55;
                    color = half3(0.92, 0.76, 0.52) * 0.9;
                }

                float3 center = input.positionOS.xyz + (up * rise) + (axisA * side) + (axisB * sideB);
                float3 worldCenter = TransformObjectToWorld(center);
                float3 right = UNITY_MATRIX_V[0].xyz;
                float3 cameraUp = UNITY_MATRIX_V[1].xyz;
                float size = input.info.x;
                float3 world = worldCenter + (((right * input.corner.x) + (cameraUp * input.corner.y)) * size);

                Varyings output;
                output.positionCS = TransformWorldToHClip(world);
                output.color = half4(color, alpha * 0.7);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                return input.color;
            }
            ENDHLSL
        }
    }
}
