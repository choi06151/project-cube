// 큐브를 감싸는 한 겹의 이어진 구름. 무늬와 부풀림을 월드 좌표 노이즈로 만들어 모서리에서 끊기지 않고,
// 층을 돌려도 구름은 제자리에 있다. 시작 칸의 땅이 보이는 시선에 걸린 부분만 걷어낸다.
// 2026-12-13 큐브 전체 화면 2차: 지형이 더 읽히게 구름 양만 줄였다(_Cover 0.58 → 0.645). 3차: 구름 칸(_Grain 33)을 지형 블록(슬롯당 33 칸)과 같게. 큰 칸·부풀림 없음 안은 구멍 난 조각처럼 보여 버렸다. PROVISIONAL(확정 아님).
Shader "CUBE/CloudShell"
{
    Properties
    {
        _Color ("Light", Color) = (0.97, 0.98, 1, 1)
        _Shade ("Shade", Color) = (0.70, 0.76, 0.90, 1)
        _Opacity ("Opacity", Range(0, 1)) = 0.92
        _Thin ("Thin Opacity", Range(0, 1)) = 0.82
        _Cover ("Cloud Threshold (higher = sparser)", Range(0, 1)) = 0.645
        _Puff ("Puff Height", Float) = 0.12
        _Scale ("Noise Scale", Float) = 1.7
        _Drift ("Drift Speed", Float) = 0.05
        _Grain ("Pixels Per Unit", Float) = 33
        _ShadowColor ("Shadow Color", Color) = (0.08, 0.10, 0.22, 0.30)
        _ShadowShift ("Shadow Shift", Vector) = (0.07, -0.10, 0.05, 0)
        _ShadowDrop ("Shadow Drop", Float) = 0.045
        _Thickness ("Slab Thickness", Float) = 0.07
        _Side ("Side Color", Color) = (0.62, 0.68, 0.84, 1)
    }

    SubShader
    {
        Tags { "Queue" = "Transparent+10" "RenderType" = "Transparent" "IgnoreProjector" = "True" }

        // 구름 그림자: 구름보다 조금 낮게, 표면을 따라 비켜 깐 어두운 같은 무늬. 구름이 땅에 붙은 눈이 아니라 떠 있어 보이게 한다.
        Pass
        {
            Tags { "LightMode" = "SRPDefaultUnlit" }
            ZWrite Off
            ZTest LEqual
            Cull Back
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _Cover;
            float _Scale;
            float _Drift;
            float _Grain;
            float _ShadowDrop;
            float4 _ShadowShift;
            fixed4 _ShadowColor;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 world : TEXCOORD0;
                float3 normal : TEXCOORD1;
            };

            float hash(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1);
                p *= 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            float noise(float3 p)
            {
                float3 i = floor(p);
                float3 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(
                    lerp(lerp(hash(i), hash(i + float3(1, 0, 0)), f.x),
                         lerp(hash(i + float3(0, 1, 0)), hash(i + float3(1, 1, 0)), f.x), f.y),
                    lerp(lerp(hash(i + float3(0, 0, 1)), hash(i + float3(1, 0, 1)), f.x),
                         lerp(hash(i + float3(0, 1, 1)), hash(i + float3(1, 1, 1)), f.x), f.y),
                    f.z);
            }

            float cloud(float3 world)
            {
                float3 p = world * _Scale + _Time.y * _Drift * float3(1.0, 0.3, -0.7);
                return noise(p) * 0.65 + noise(p * 2.3 + 11.7) * 0.35;
            }

            v2f vert(appdata_base v)
            {
                v2f o;
                float3 world = mul(unity_ObjectToWorld, v.vertex).xyz;
                float3 normal = UnityObjectToWorldNormal(v.normal);
                world -= normal * _ShadowDrop;
                o.pos = mul(UNITY_MATRIX_VP, float4(world, 1.0));
                o.world = world;
                o.normal = normal;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // 그림자가 드리운 자리의 무늬는 해 반대쪽으로 비켜 있는 구름의 것이다(면을 따라서만 민다).
                float3 shift = _ShadowShift.xyz - dot(_ShadowShift.xyz, i.normal) * i.normal;
                float3 cell = (floor((i.world - shift) * _Grain) + 0.5) / _Grain;
                float density = cloud(cell);
                if (density < _Cover)
                {
                    discard;
                }

                return _ShadowColor;
            }
            ENDCG
        }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            ZWrite Off
            ZTest LEqual
            Cull Back
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            fixed4 _Shade;
            float _Opacity;
            float _Thin;
            float _Cover;
            float _Puff;
            float _Scale;
            float _Drift;
            float _Grain;
            float4 _Center;
            float4 _Normal;
            float _Thickness;
            fixed4 _Side;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 world : TEXCOORD0;
                float3 normal : TEXCOORD1;
            };

            float hash(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1);
                p *= 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            float noise(float3 p)
            {
                float3 i = floor(p);
                float3 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(
                    lerp(lerp(hash(i), hash(i + float3(1, 0, 0)), f.x),
                         lerp(hash(i + float3(0, 1, 0)), hash(i + float3(1, 1, 0)), f.x), f.y),
                    lerp(lerp(hash(i + float3(0, 0, 1)), hash(i + float3(1, 0, 1)), f.x),
                         lerp(hash(i + float3(0, 1, 1)), hash(i + float3(1, 1, 1)), f.x), f.y),
                    f.z);
            }

            float cloud(float3 world)
            {
                float3 p = world * _Scale + _Time.y * _Drift * float3(1.0, 0.3, -0.7);
                return noise(p) * 0.65 + noise(p * 2.3 + 11.7) * 0.35;
            }

            v2f vert(appdata_base v)
            {
                v2f o;
                float3 world = mul(unity_ObjectToWorld, v.vertex).xyz;
                float3 normal = UnityObjectToWorldNormal(v.normal);
                world += normal * (smoothstep(0.3, 0.75, cloud(world)) * _Puff);
                o.pos = mul(UNITY_MATRIX_VP, float4(world, 1.0));
                o.world = world;
                o.normal = normal;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // 도트 느낌: 무늬를 일정한 크기의 칸 단위로 읽는다.
                float3 cell = (floor(i.world * _Grain) + 0.5) / _Grain;
                float density = cloud(cell);

                // 두께: 윗면에 구름이 없으면 시선을 따라 판 두께만큼 안쪽을 짚어, 거기 구름이 있으면 판의 옆면으로 칠한다.
                float3 ray = unity_OrthoParams.w > 0.5 ? -UNITY_MATRIX_V[2].xyz : normalize(i.world - _WorldSpaceCameraPos);
                float sink = max(-dot(ray, i.normal), 0.55);
                float side = 0;
                if (density < _Cover)
                {
                    for (int k = 1; k <= 6; k++)
                    {
                        float3 inner = i.world + ray * (_Thickness * k / 6.0 / sink);
                        float3 innerCell = (floor(inner * _Grain) + 0.5) / _Grain;
                        float d = cloud(innerCell);
                        if (d >= _Cover)
                        {
                            density = d;
                            cell = innerCell;
                            side = 0.55 + 0.45 * (k / 6.0);
                            break;
                        }
                    }
                }

                // 드문드문: 밀도가 문턱을 넘는 곳에만 덩어리로 끼고, 나머지는 완전히 비어 땅이 보인다.
                // 가장자리를 좁게 잘라 번진 안개가 아니라 도트 덩어리로 보이게 한다.
                float patch = smoothstep(_Cover, _Cover + 0.02, density);
                if (patch <= 0.001)
                {
                    discard;
                }

                // 가장자리 한 띠는 그늘색, 안쪽은 밝은 색으로 두 단만 나눠 덩어리의 부피가 보이게 한다.
                float puff = step(_Cover + 0.05, density);
                fixed3 color = lerp(_Shade.rgb, _Color.rgb, puff);
                color = side > 0 ? _Side.rgb * (1.08 - 0.2 * side) : color;
                // 면마다 밝기를 조금 달리해 큐브 모양이 읽히게 한다.
                color *= 0.93 + 0.07 * saturate(i.normal.y) - 0.05 * saturate(-i.normal.x);
                float alpha = patch * lerp(_Thin, _Opacity, puff);

                // 시선이 시작 칸의 땅에 닿는 곳은 걷어낸다. 구름이 떠 있어도 구멍이 땅과 어긋나지 않는다.
                float3 view = unity_OrthoParams.w > 0.5
                    ? -UNITY_MATRIX_V[2].xyz
                    : normalize(cell - _WorldSpaceCameraPos);
                float facing = dot(view, _Normal.xyz);
                if (facing < -0.01)
                {
                    float travel = (dot(_Center.xyz, _Normal.xyz) + 0.42 - dot(cell, _Normal.xyz)) / facing;
                    float3 offset = cell + view * travel - _Center.xyz;
                    float3 side = abs(offset - dot(offset, _Normal.xyz) * _Normal.xyz);
                    float edge = max(side.x, max(side.y, side.z)) + (density - 0.5) * 0.1;
                    if (travel > -0.3)
                    {
                        // 칸 전체와 둘레 조금까지는 완전히 비우고, 그 밖에서 구름이 다시 낀다.
                        alpha *= smoothstep(0.58, 0.74, edge);
                    }
                }

                return fixed4(color, alpha);
            }
            ENDCG
        }
    }
}
