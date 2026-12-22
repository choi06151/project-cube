// PROVISIONAL(확정 아님): 픽셀 패스에서 플레이어 도트 스프라이트를 메인 패스(깊이 버퍼 포함)에 그리는 셰이더.
// 알파를 0 으로 써서 "플레이어 픽셀" 표식을 남긴다. 화면 후처리는 이 표식이 있는 픽셀을 픽셀화·보정 없이 그대로 통과시켜
// 원본 도트 선명도를 지킨다. 앞 물체(지형·불투명 나무·디더로 남은 망점)는 깊이 테스트로 정상적으로 플레이어를 가린다.
// 큐브 알파 컷아웃 후 깊이를 기록하므로, 뒤이어 그려지는 반투명 나무(수관·줄기)가 플레이어 위에 은은하게 겹친다.
Shader "CUBE/Comparison/GraytailHeroSprite"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
        // 카메라 쪽으로 이만큼 당겨 깊이만 계산한다(화면 위치는 그대로). 땅에 놓인 파츠 판이 앞 복셀에 가려 박혀 보이지 않게 한다.
        _DepthPull ("Depth Pull", Float) = 0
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "GraytailAtmosphere.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float _DepthPull;
            CBUFFER_END

            // 맞은 순간 물들일 색(알파 = 정도). 전투 코드가 정한다(CombatSession.PresentPlayer).
            float4 _CubeHeroFlash;

            // 배경과 톤 맞추기(PROVISIONAL(확정 아님)): 원본 도트는 그대로 두고, 지형이 곱하는 군계 햇빛색·그늘색을 같이 입힌다.
            // DioramaPreviewController.ApplyHeroTone 이 넣는다. _CubeHeroGradeOff = 1 이면 원본 색(전후 비교용).
            float4 _CubeHeroSunTint;
            float4 _CubeHeroShadeTint;
            float _CubeHeroGradeOff;

            // 1 이면 입체 조명·방향성 그림자를 끈다(전후 비교용).
            float _CubeHeroVolumeOff;

            static const float Saturation = 0.82;
            static const float SunAmount = 0.75;
            static const float ShadeAmount = 0.35;
            static const float RimStrength = 0.20;
            static const float OutlineSoften = 0.80;
            static const float FrameSize = 56.0;

            half3 Luma(half3 c) { return dot(c, half3(0.299, 0.587, 0.114)).xxx; }

            half3 GradeHero(half3 color, float2 uv)
            {
                half3 sun = _CubeHeroSunTint.rgb;
                half3 shade = _CubeHeroShadeTint.rgb;
                if (_CubeHeroGradeOff > 0.5 || dot(sun, half3(1, 1, 1)) < 0.01)
                {
                    return color;
                }

                // 검은 외곽선은 그늘색 기운의 어두운 선으로 바꿔 스티커처럼 뜨지 않게 한다.
                if (Luma(color).x < 0.02)
                {
                    return lerp(color, shade * sun * 0.07, OutlineSoften);
                }

                color = lerp(Luma(color), color, Saturation);

                // 위는 햇빛색, 발치는 그늘색 쪽으로 물든다(지형의 윗면·옆면 차이와 같은 방향).
                float2 size;
                _MainTex.GetDimensions(size.x, size.y);
                float upper = smoothstep(0.10, 0.50, frac(uv.y * size.y / FrameSize));
                half3 sunTint = lerp(half3(1, 1, 1), sun, SunAmount);
                // 입체 조명을 켜면 위아래 명암은 그쪽이 만든다.
                if (_CubeHeroVolumeOff < 0.5)
                {
                    return color * sunTint;
                }

                color *= lerp(sunTint * lerp(half3(1, 1, 1), shade, ShadeAmount), sunTint, upper);

                // 왼쪽 위(기본 광원) 가장자리에 햇빛 테두리. 외곽선 1px 바로 안쪽 픽셀을 잡는다.
                float2 step2 = 2.0 / size;
                float up = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(0.0, step2.y)).a;
                float left = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(-step2.x, 0.0)).a;
                if (up < 0.5 || left < 0.5)
                {
                    color += sun * (RimStrength * (0.12 + Luma(color).x));
                }

                return color;
            }

            // x = 도트가 있는 칸, y = 도트가 있고 검은 선도 아닌 칸.
            float2 Solid(float2 uv)
            {
                half4 c = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, uv, 0);
                float body = step(0.5, c.a);
                return float2(body, body * step(0.02, Luma(c.rgb).x));
            }

            // 노멀맵 에셋 없이 실루엣에서 만든 굴곡. x = 그림 오른쪽, y = 그림 위, z = 카메라 쪽.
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
                        // 안쪽 검은 선은 가장 좁은 반경에서만 가장자리로 친다. 넓은 반경까지 쓰면 옷이 얼룩진다.
                        float2 solid = Solid(uv + Dirs[d] * Radii[r] * texel);
                        bend += Dirs[d] * ((1.0 - (r == 0 ? solid.y : solid.x)) * Weights[r]);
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

            // 햇빛과 주변 광원을 3단으로 끊어 입힌다. 도트 원본에는 굽지 않는다.
            half3 LightVolume(half3 color, float2 uv, float3 positionWS)
            {
                if (Luma(color).x < 0.02)
                {
                    return color;
                }

                float3 n = VolumeNormal(uv);
                float3 right = UNITY_MATRIX_V[0].xyz;
                float3 up = UNITY_MATRIX_V[1].xyz;
                float3 toCamera = UNITY_MATRIX_V[2].xyz;
                float3 sun = GetMainLight().direction;

                // 해가 등 뒤에 있어도 몸이 통째로 어두워지지 않게 앞·위 성분에 하한을 둔다.
                float sunSide = dot(sun, right);
                float side = (sunSide >= 0.0 ? 1.0 : -1.0) * clamp(abs(sunSide), 0.45, 0.75);
                float3 key = normalize(float3(side, max(dot(sun, up), 0.45), max(dot(sun, toCamera), 0.5)));
                float facing = dot(n, key);

                half3 shade = _CubeHeroShadeTint.rgb;
                half3 lit = color;
                if (facing < 0.40)
                {
                    lit *= lerp(half3(1, 1, 1), shade, 0.6) * 0.55;
                }
                else if (facing > 0.72)
                {
                    lit = lit * 1.35 + _CubeHeroSunTint.rgb * 0.06;
                }

                // 랜턴·무드 조명: 가까운 쪽 면에만 그 빛깔이 맺힌다.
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
                    float3 local = normalize(float3(dot(dir, right), dot(dir, up), max(dot(dir, toCamera), 0.25)));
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
                // 시선 방향으로만 당기므로 화면에서 같은 픽셀에 남고 깊이만 앞선다.
                float3 pulledWS = output.positionWS + (normalize(_WorldSpaceCameraPos - output.positionWS) * _DepthPull);
                output.positionCS = TransformWorldToHClip(pulledWS);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                // SpriteRenderer.color(그늘·랜턴 조명, 피격 빨강)는 정점 색이 아니라 이 값으로 들어온다. 빼면 무기·손만 물들고 몸은 그대로다.
                output.color = input.color * unity_SpriteColor;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.color;
                clip(c.a - 0.5);
                half3 source = c.rgb;
                c.rgb = GradeHero(c.rgb, input.uv);
                if (_CubeHeroVolumeOff < 0.5 && _CubeHeroGradeOff < 0.5 && Luma(source).x >= 0.02)
                {
                    c.rgb = LightVolume(c.rgb, input.uv, input.positionWS);
                }
                return half4(lerp(c.rgb, _CubeHeroFlash.rgb, _CubeHeroFlash.a), 0.0);
            }
            ENDHLSL
        }
    }
}
