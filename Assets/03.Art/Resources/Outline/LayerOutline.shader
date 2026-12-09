// 돌아가는 층의 외곽선: 화면 전체를 덮는 사각형이 마스크 텍스처(층 = 1, 그 밖 = 0)를 읽어 층 바로 바깥 픽셀에 선을 긋는다.
// 도트 격자(_PixelSize 화면 픽셀 = 1도트)에 맞춰 읽어서 선이 복셀 지형처럼 네모난 도트로 이어지고, 안쪽 선 한 겹 + 바깥 빛 한 겹으로 이뤄진다.
// 마스크에는 다른 층도 검게 그려져 있어 층이 다른 층 뒤로 숨는 곳에서는 선도 끊긴다.
Shader "CUBE/LayerOutline"
{
    Properties
    {
        _MaskTex ("Mask", 2D) = "black" {}
        _PixelSize ("Screen Pixels Per Dot", Float) = 3
        _Line ("Line Color", Color) = (0.80, 0.97, 1.0, 1)
        _Shimmer ("Shimmer Color", Color) = (1.0, 1.0, 1.0, 1)
        _Glow ("Glow Color", Color) = (0.28, 0.66, 1.0, 1)
        _GlowAlpha ("Glow Alpha", Range(0, 1)) = 0.5
        _ShimmerSpeed ("Shimmer Speed", Float) = 2.2
    }

    SubShader
    {
        Tags { "Queue" = "Transparent+20" "RenderType" = "Transparent" "IgnoreProjector" = "True" }

        Pass
        {
            ZWrite Off
            ZTest Always
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MaskTex;
            float _PixelSize;
            fixed4 _Line;
            fixed4 _Shimmer;
            fixed4 _Glow;
            float _GlowAlpha;
            float _ShimmerSpeed;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            // 정점이 곧 클립 좌표다. 렌더 텍스처로 그릴 때는 투영이 뒤집히므로 _ProjectionParams.x 로 맞춘다(화면 캡처도 같은 경로).
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = float4(v.vertex.x, v.vertex.y * _ProjectionParams.x, 0.5, 1.0);
                o.uv = (v.vertex.xy * 0.5) + 0.5;
                return o;
            }

            float maskAt(float2 cell, float2 offset)
            {
                float2 uv = ((cell + offset + 0.5) * _PixelSize) / _ScreenParams.xy;
                return tex2D(_MaskTex, uv).r;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 cell = floor((i.uv * _ScreenParams.xy) / max(_PixelSize, 1.0));
                if (maskAt(cell, float2(0, 0)) > 0.5)
                {
                    discard;
                }

                // 안쪽 선: 한 도트 안에 층이 있으면(8방향).
                float near = 0.0;
                for (int y = -1; y <= 1; y++)
                {
                    for (int x = -1; x <= 1; x++)
                    {
                        near = max(near, maskAt(cell, float2(x, y)));
                    }
                }

                // 바깥 빛: 두 도트 안에 층이 있으면(둘레 16칸).
                float far = 0.0;
                for (int k = -2; k <= 2; k++)
                {
                    far = max(far, maskAt(cell, float2(k, -2)));
                    far = max(far, maskAt(cell, float2(k, 2)));
                    far = max(far, maskAt(cell, float2(-2, k)));
                    far = max(far, maskAt(cell, float2(2, k)));
                }

                if (near > 0.5)
                {
                    // 선을 따라 밝은 점이 흘러가는 반짝임. 도트 좌표로 계산해 계단 모양을 유지한다.
                    float wave = 0.5 + (0.5 * sin((_Time.y * _ShimmerSpeed) - ((cell.x + cell.y) * 0.09)));
                    wave = floor(wave * 3.0 + 0.5) / 3.0;
                    return fixed4(lerp(_Line.rgb, _Shimmer.rgb, wave * 0.75), 1.0);
                }

                if (far > 0.5)
                {
                    return fixed4(_Glow.rgb, _GlowAlpha);
                }

                discard;
                return fixed4(0, 0, 0, 0);
            }
            ENDCG
        }
    }
}
