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
        // 1 이면 플레이어 도트(GraytailHeroSprite)와 같은 군계 색 보정·3단 입체 조명을 입힌다(무기 본체 층만).
        _Lit ("Hero Lighting", Float) = 0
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../Graytail/GraytailAtmosphere.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float _Solid;
            float _Lit;

            // GraytailHeroSprite 와 같은 값·전역(DioramaPreviewController.ApplyHeroTone). PROVISIONAL(확정 아님).
            float4 _CubeHeroSunTint;
            float4 _CubeHeroShadeTint;
            float _CubeHeroGradeOff;
            float _CubeHeroVolumeOff;

            static const float Saturation = 0.82;
            static const float SunAmount = 0.75;
            static const float RimStrength = 0.20;

            half3 Luma(half3 c) { return dot(c, half3(0.299, 0.587, 0.114)).xxx; }

            float Solid(float2 uv)
            {
                return step(0.5, SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, uv, 0).a);
            }

            // 실루엣에서 만든 굴곡(노멀맵 없이). x = 그림 오른쪽, y = 그림 위, z = 카메라 쪽.
            float3 VolumeNormal(float2 uv)
            {
                float2 size;
                _MainTex.GetDimensions(size.x, size.y);
                float2 texel = 1.0 / size;
                static const float2 Dirs[8] =
                {
                    float2(1, 0), float2(0.707, 0.707), float2(0, 1), float2(-0.707, 0.707),
                    float2(-1, 0), float2(-0.707, -0.707), float2(0, -1), float2(0.707, -0.707)
                };
                static const float Radii[3] = { 1.5, 3.5, 6.5 };
                static const float Weights[3] = { 0.24, 0.36, 0.40 };
                float2 bend = 0.0;
                for (int r = 0; r < 3; r++)
                {
                    for (int d = 0; d < 8; d++)
                    {
                        bend += Dirs[d] * ((1.0 - Solid(uv + Dirs[d] * Radii[r] * texel)) * Weights[r]);
                    }
                }

                bend /= 1.6;
                float len = length(bend);
                if (len > 0.92)
                {
                    bend *= 0.92 / len;
                }

                return float3(bend, sqrt(saturate(1.0 - dot(bend, bend))));
            }

            half3 LitWeapon(half3 color, float2 uv, float3 positionWS)
            {
                half3 sun = _CubeHeroSunTint.rgb;
                half3 shade = _CubeHeroShadeTint.rgb;
                if (_CubeHeroGradeOff > 0.5 || dot(sun, half3(1, 1, 1)) < 0.01)
                {
                    return color;
                }

                color = lerp(Luma(color), color, Saturation);
                color *= lerp(half3(1, 1, 1), sun, SunAmount);
                if (_CubeHeroVolumeOff > 0.5)
                {
                    return color;
                }

                float2 size;
                _MainTex.GetDimensions(size.x, size.y);
                float2 step2 = 2.0 / size;
                float up = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(0.0, step2.y)).a;
                float left = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(-step2.x, 0.0)).a;
                if (up < 0.5 || left < 0.5)
                {
                    color += sun * (RimStrength * (0.12 + Luma(color).x));
                }

                float3 n = VolumeNormal(uv);
                float3 right = UNITY_MATRIX_V[0].xyz;
                float3 upV = UNITY_MATRIX_V[1].xyz;
                float3 toCamera = UNITY_MATRIX_V[2].xyz;
                float3 sunDir = GetMainLight().direction;
                float sunSide = dot(sunDir, right);
                float side = (sunSide >= 0.0 ? 1.0 : -1.0) * clamp(abs(sunSide), 0.45, 0.75);
                float3 key = normalize(float3(side, max(dot(sunDir, upV), 0.45), max(dot(sunDir, toCamera), 0.5)));
                float facing = dot(n, key);
                half3 lit = color;
                if (facing < 0.40)
                {
                    lit *= lerp(half3(1, 1, 1), shade, 0.6) * 0.55;
                }
                else if (facing > 0.72)
                {
                    lit = lit * 1.35 + sun * 0.06;
                }

                for (int i = 0; i < GT_MAX_LIGHTS; i++)
                {
                    if (i >= (int)_GtLightCount)
                    {
                        break;
                    }

                    float3 to = _GtLightPos12[i].xyz - positionWS;
                    float dist = length(to);
                    float falloff = saturate(1.0 - dist / max(0.01, _GtLightPos12[i].w));
                    float3 dir = to / max(0.001, dist);
                    float3 local = normalize(float3(dot(dir, right), dot(dir, upV), max(dot(dir, toCamera), 0.25)));
                    float band = step(0.45, dot(n, local)) * (step(0.05, falloff) * 0.5 + step(0.45, falloff) * 0.5);
                    lit += color * _GtLightCol12[i].rgb * band * 0.45;
                }

                return lit;
            }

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
                float3 positionWS : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color * unity_SpriteColor;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.color;
                clip(c.a - 0.5);
                half3 rgb = _Solid > 0.5 ? input.color.rgb : c.rgb;
                if (_Lit > 0.5 && _Solid < 0.5)
                {
                    rgb = LitWeapon(rgb, input.uv, input.positionWS);
                }

                return half4(rgb, 0.0);
            }
            ENDHLSL
        }
    }
}
