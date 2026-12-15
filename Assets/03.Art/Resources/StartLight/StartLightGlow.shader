// 시작 빛 격자: 밝은 지형 위에서도 선이 읽히고 겹치는 곳은 빛나도록 premultiplied alpha 로 섞는다.
// _MaskHalf > 0 이면 월드의 한 칸(_MaskCenter, 면 방향 _MaskNormal, 반폭 _MaskHalf)의 테두리 자리를 지운다.
// 흰 격자 판은 이웃 슬롯끼리 같은 자리에 겹쳐 놓이므로, 노란 시작 오라와 겹치는 곳을 슬롯 단위로는 숨길 수 없어 화면 픽셀에서 지운다.
Shader "CUBE/StartLightGlow"
{
    Properties
    {
        _MainTex ("Sheet", 2D) = "white" {}
        _Intensity ("Intensity", Float) = 1.05
        _Cover ("Cover", Range(0, 1)) = 1
        _Tint ("Tint", Color) = (1, 1, 1, 1)
        _MaskCenter ("Mask Cell Center (world)", Vector) = (0, 0, 0, 0)
        _MaskNormal ("Mask Face Normal (world)", Vector) = (0, 1, 0, 0)
        _MaskHalf ("Mask Half Width (0 = off)", Float) = 0
        _Rim ("Bottom Fade (0 = off)", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
        Pass
        {
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _Intensity;
            float _Cover;
            fixed4 _Tint;
            float4 _MaskCenter;
            float4 _MaskNormal;
            float _MaskHalf;
            float _Rim;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 world : TEXCOORD1;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.world = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                if (_MaskHalf > 0.0)
                {
                    float3 d = i.world - _MaskCenter.xyz;
                    float height = dot(d, _MaskNormal.xyz);
                    float3 inPlane = d - (height * _MaskNormal.xyz);
                    float reach = max(abs(inPlane.x), max(abs(inPlane.y), abs(inPlane.z)));
                    // 칸 테두리 띠(반폭 ± 0.04) 위, 격자 판이 서 있는 높이(면에서 0.05~0.8) 안이면 지운다.
                    if (abs(reach - _MaskHalf) < 0.04 && height > 0.05 && height < 0.8)
                    {
                        discard;
                    }
                }

                fixed4 c = tex2D(_MainTex, i.uv * _MainTex_ST.xy + _MainTex_ST.zw);
                // 판 아래쪽(바닥 쪽)은 부드럽게 사라져, 빛이 바닥 전체가 아니라 테두리 선에서 솟는 느낌을 준다. (_Rim > 0 일 때만)
                c *= lerp(1.0, smoothstep(0.0, 0.45, i.uv.y), _Rim);
                // pixelfx 시트의 rgb 에는 sRGB 공간에서 alpha 가 곱해져 있다. 텍스처는 sRGB 변환 없이 읽고(임포트 설정),
                // 원래 색을 되돌린 뒤 Linear 로 바꿔 곱해야 흰 빛이 회색이 되지 않는다.
                float3 color = c.rgb / max(c.a, 0.004);
                #ifndef UNITY_COLORSPACE_GAMMA
                color = GammaToLinearSpace(color);
                #endif
                color *= _Tint.rgb;
                return fixed4(color * c.a * _Intensity, c.a * _Cover);
            }
            ENDCG
        }
    }
}
