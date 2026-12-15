// 지형 메시를 한 번 더 그려서, 시작 칸 안에 있는 지면만 은은하게 밝힌다.
// 월드 좌표로 자르므로 층을 돌려도 빛은 제자리에 있고, 그 자리에 온 땅이 빛난다.
Shader "CUBE/StartGroundGlow"
{
    Properties
    {
        _Color ("Color", Color) = (1, 1, 1, 1)
        _Strength ("Strength", Range(0, 1)) = 0.45
        _Depth ("Depth", Float) = 0.3
    }

    SubShader
    {
        Tags { "Queue" = "Transparent-10" "RenderType" = "Transparent" "IgnoreProjector" = "True" }

        Pass
        {
            ZWrite Off
            ZTest LEqual
            Offset -1, -1
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            float _Strength;
            float _Depth;
            float4 _Center;
            float4 _Normal;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 world : TEXCOORD0;
            };

            v2f vert(appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.world = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 offset = i.world - _Center.xyz;
                float along = dot(offset, _Normal.xyz);
                float3 side = abs(offset - along * _Normal.xyz);
                float edge = max(side.x, max(side.y, side.z));

                // 칸 밖, 틈 안쪽 벽(edge = 0.5), 면에서 깊이 들어간 곳은 그리지 않는다.
                clip(0.499 - edge);
                clip(along - (0.5 - _Depth));

                // 디렉터 요청 2026-12-15: 바닥 전체가 아니라 테두리(칸 가장자리)에서만 빛이 오르도록, 가운데는 비우고 테두리 띠만 남긴다.
                // PROVISIONAL(확정 아님): 띠 폭(0.3~0.5)·세기.
                float rim = smoothstep(0.32, 0.49, edge);
                // 칸 옆벽은 아래로 갈수록 옅어져 테두리 선에서 솟는 느낌이 난다.
                float rise = smoothstep(0.15, 0.5, along);
                return fixed4(_Color.rgb, _Strength * 4.5 * rim * rise);
            }
            ENDCG
        }
    }
}
