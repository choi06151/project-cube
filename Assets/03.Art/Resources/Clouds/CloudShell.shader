// 큐브를 감싸는 한 겹의 이어진 구름. 무늬와 부풀림을 월드 좌표 노이즈로 만들어 모서리에서 끊기지 않고,
// 층을 돌려도 구름은 제자리에 있다. 시작 칸의 땅이 보이는 시선에 걸린 부분만 걷어낸다.
Shader "CUBE/CloudShell"
{
    Properties
    {
        _Color ("Light", Color) = (1, 1, 1, 1)
        _Shade ("Shade", Color) = (0.80, 0.86, 0.95, 1)
        _Opacity ("Opacity", Range(0, 1)) = 0.7
        _Thin ("Thin Opacity", Range(0, 1)) = 0.5
        _Cover ("Cloud Threshold (higher = sparser)", Range(0, 1)) = 0.46
        _Puff ("Puff Height", Float) = 0.09
        _Scale ("Noise Scale", Float) = 1.7
        _Drift ("Drift Speed", Float) = 0.05
        _Grain ("Pixels Per Unit", Float) = 28
    }

    SubShader
    {
        Tags { "Queue" = "Transparent+10" "RenderType" = "Transparent" "IgnoreProjector" = "True" }

        Pass
        {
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

                // 드문드문: 밀도가 문턱을 넘는 곳에만 덩어리로 끼고, 나머지는 완전히 비어 땅이 보인다.
                float patch = smoothstep(_Cover, _Cover + 0.1, density);
                if (patch <= 0.001)
                {
                    discard;
                }

                float puff = smoothstep(_Cover + 0.05, _Cover + 0.25, density);
                fixed3 color = lerp(_Shade.rgb, _Color.rgb, puff);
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
