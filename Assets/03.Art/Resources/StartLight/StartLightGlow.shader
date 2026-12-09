// 시작 빛 격자: 밝은 지형 위에서도 선이 읽히고 겹치는 곳은 빛나도록 premultiplied alpha 로 섞는다.
Shader "CUBE/StartLightGlow"
{
    Properties
    {
        _MainTex ("Sheet", 2D) = "white" {}
        _Intensity ("Intensity", Float) = 1.05
        _Cover ("Cover", Range(0, 1)) = 1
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
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _Intensity;
            float _Cover;

            fixed4 frag(v2f_img i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv * _MainTex_ST.xy + _MainTex_ST.zw);
                // pixelfx 시트의 rgb 에는 sRGB 공간에서 alpha 가 곱해져 있다. 텍스처는 sRGB 변환 없이 읽고(임포트 설정),
                // 원래 색을 되돌린 뒤 Linear 로 바꿔 곱해야 흰 빛이 회색이 되지 않는다.
                float3 color = c.rgb / max(c.a, 0.004);
                #ifndef UNITY_COLORSPACE_GAMMA
                color = GammaToLinearSpace(color);
                #endif
                return fixed4(color * c.a * _Intensity, c.a * _Cover);
            }
            ENDCG
        }
    }
}
