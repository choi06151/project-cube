// 층 외곽선용 마스크: 돌아가는 층의 지형은 1(흰색), 가림막 역할만 하는 다른 층은 0(검은색)으로 평평하게 칠한다.
// 전용 보조 카메라가 레이어 30 만 이 셰이더로 렌더 텍스처에 그리고, LayerOutline 셰이더가 그 윤곽을 읽는다.
Shader "CUBE/LayerMask"
{
    Properties
    {
        _Value ("Mask Value", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "Queue" = "Geometry" "RenderType" = "Opaque" }

        Pass
        {
            ZWrite On
            ZTest LEqual
            Cull Back

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _Value;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                return fixed4(_Value, _Value, _Value, 1.0);
            }
            ENDCG
        }
    }
}
