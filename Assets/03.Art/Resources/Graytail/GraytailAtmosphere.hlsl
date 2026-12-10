// PROVISIONAL(확정 아님): 초원 시안 v3(Graytail 분위기) 공용 대기·조명 함수.
// 지형 셰이더와 빌보드 셰이더가 같은 구름 그림자·국소 광원을 보도록 한곳에 둔다. 값은 DioramaPreviewController 가 전역으로 넣는다.
#ifndef GRAYTAIL_ATMOSPHERE_INCLUDED
#define GRAYTAIL_ATMOSPHERE_INCLUDED

// x = 구름 한 칸 크기의 역수(월드 1당), y = 흐르는 속도, z = 그림자 문턱 아래, w = 햇빛 문턱 위
float4 _GtCloudParams;
// 구름이 흘러가는 방향(월드 x, z)
float4 _GtCloudDir;
// 구름이 깔리는 평면의 두 축(월드 방향). 서 있는 큐브 면의 접선 두 방향이라 어느 면에서도 같은 구름이 평평하게 흐른다.
float4 _GtCloudAxisU;
float4 _GtCloudAxisV;
// 구름 그림자 안의 햇빛 비율(0 = 완전한 그늘)
float _GtCloudShade;
// 국소 광원(월드 위치 xyz, 반경 w)과 색(rgb = 색 x 세기)
float4 _GtLightPos[4];
float4 _GtLightCol[4];
float _GtLightCount;

float GtHash21(float2 p)
{
    p = frac(p * float2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return frac(p.x * p.y);
}

float GtValueNoise(float2 p)
{
    float2 i = floor(p);
    float2 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = GtHash21(i);
    float b = GtHash21(i + float2(1.0, 0.0));
    float c = GtHash21(i + float2(0.0, 1.0));
    float d = GtHash21(i + float2(1.0, 1.0));
    return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
}

// 1 = 햇빛이 꽂히는 곳, 0 = 구름 그림자. 도트 한 칸(월드 1/16) 단위로 끊어 경계도 픽셀로 읽히게 한다.
float GtCloudMask(float3 positionWS)
{
    float2 plane = positionWS.xz;
    if (dot(_GtCloudAxisU.xyz, _GtCloudAxisU.xyz) > 0.1)
    {
        plane = float2(dot(positionWS, _GtCloudAxisU.xyz), dot(positionWS, _GtCloudAxisV.xyz));
    }

    float2 snapped = floor(plane * 16.0) / 16.0;
    float2 q = snapped * _GtCloudParams.x + _GtCloudDir.xy * (_Time.y * _GtCloudParams.y);
    float n = GtValueNoise(q) * 0.65 + GtValueNoise(q * 2.13 + 7.3) * 0.35;
    return smoothstep(_GtCloudParams.z, _GtCloudParams.w, n);
}

// 국소 점광원들이 더하는 따뜻한 빛(rgb). normalWS 가 광원을 향할수록 강하다.
float3 GtWarmLights(float3 positionWS, float3 normalWS)
{
    float3 sum = 0;
    for (int i = 0; i < 4; i++)
    {
        if (i >= (int)_GtLightCount)
        {
            break;
        }

        float3 toLight = _GtLightPos[i].xyz - positionWS;
        float dist = max(0.001, length(toLight));
        float falloff = saturate(1.0 - dist / max(0.01, _GtLightPos[i].w));
        falloff *= falloff;
        float facing = saturate(dot(normalWS, toLight / dist) * 0.55 + 0.45);
        sum += _GtLightCol[i].rgb * falloff * facing;
    }

    return sum;
}

float GtBayer4(float2 pixel)
{
    int2 p = (int2)fmod(pixel, 4.0);
    const float m[16] = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
    return (m[p.y * 4 + p.x] + 0.5) / 16.0;
}

#endif
