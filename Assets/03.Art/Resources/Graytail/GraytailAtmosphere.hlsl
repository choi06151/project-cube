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
// 그늘 들어올림(0 = 원래, 1 = 조정): 그늘의 바닥 밝기를 올려 밑동·풀·캐릭터가 그늘에서도 갈리게 한다. 전역 값이 없으면 0 이라 원래 모습이다.
float _GtShadeLift;
// 숲 수관 빛 얼룩 세기(0 = 없음, 1 = 숲). GraytailAtmosphereDriver 가 서 있는 군계로 넣는다.
float _GtDapple;
float _GtDesertGround; // 사막 바닥 색 지대·모래 물결 세기. 사막 가중치와 같다.
float _GtGrassGround; // 초원 바닥 색 지대·들꽃 점 세기. 초원 가중치와 같다.
float _GtMushroomGround; // 버섯숲 바닥 색 지대·균사 빛 세기. 버섯숲 가중치와 같다.
float _GtCrystalGround; // 수정 지대 바닥 색 지대·수정 맥 빛 세기. 수정 가중치와 같다.
float _GtVolcanoGround; // 화산 바닥 색 지대·용암 균열 빛 세기. 화산 가중치와 같다.
float _GtSnowGround; // 설원 바닥 색 지대·반짝임 세기. 설원 가중치와 같다.
float _GtForestGround; // 숲 바닥 색 지대(이끼·낙엽·맨흙 길) 세기. 숲 가중치와 같다.
// 비에 젖은 정도(WeatherView, 0~1).
float _GtWetness;
// 비가 지금 내리는가(0~1). 젖음과 달리 그치면 바로 0 으로 내려가 바닥 물 튀김을 멈춘다.
float _GtRainFall;

// 거리 안개. PROVISIONAL(확정 아님): 값은 DioramaPreviewController 가 군계 하늘색으로 넣는다.
// rgb = 안개 색(군계 하늘), a = 가장 먼 곳의 최대 농도
float4 _GtFogColor;
// xyz = 기준점(플레이어 발, 월드), w = 켜짐(1) / 꺼짐(0)
float4 _GtFogAnchor;
// x = 기준점보다 이만큼(월드) 멀어지면 시작, y = 최대 농도까지의 거리, z = 기준 높이보다 낮은 곳 추가 안개(골짜기), w = 그 높이 범위
float4 _GtFogParams;
// xyz = 서 있는 면의 위쪽(월드)
float4 _GtFogUp;

// 그늘 끝 색: 조금 밝고 덜 푸르게. 햇빛 쪽은 그대로라 열린 평지와의 밝기 차는 남는다.
half3 GtLiftShade(half3 shadeTint)
{
    return shadeTint * lerp(half3(1.0, 1.0, 1.0), half3(1.30, 1.27, 1.16), saturate(_GtShadeLift));
}
// 국소 광원(월드 위치 xyz, 반경 w)과 색(rgb = 색 x 세기). 랜턴(최대 4) 뒤에 무드 조명(F12) 광원이 붙는다.
// 이름 끝 12: 전역 배열 길이는 처음 넣은 길이로 굳어 에디터 세션 동안 바뀌지 않는다. 길이를 바꿀 때마다 이름도 바꾼다.
#define GT_MAX_LIGHTS 12
float4 _GtLightPos12[GT_MAX_LIGHTS];
float4 _GtLightCol12[GT_MAX_LIGHTS];
float _GtLightCount;

// 무드 조명(F12, Graytail 비교 시안): 0 = 기존, 1 = 주변을 어둡게 누르고 국소 광원·모서리 하이라이트를 키운다.
// PROVISIONAL(확정 아님): 아래 계수는 모두 시험값이다.
float _GtMood;
// 동굴 진입 전환 정도(0 = 지상, 1 = 동굴 내부). 지상 구름 그림자·빗방울을 줄이고 지하 암부·점광원 대비와 절단면 색을 켠다. PROVISIONAL(확정 아님).
float _GtCave;
// 동굴 절단면·뒷면 채움용 군계 심층 암석 색(rgb)과 절단 테두리 강도(a). PROVISIONAL(확정 아님).
float4 _GtCutRockColor;
// 동굴 반투명 지붕 실루엣 색(rgb)과 최대 불투명도(a). PROVISIONAL(확정 아님).
float4 _GtRoofTint;
// 무드 조명 밝기 배율: x = 그늘(lit 0), y = 햇빛(lit 1). 군계마다 다르다(숲은 수관 그늘이 넓어 조금 밝게). GraytailAtmosphereDriver 가 넣는다.
float4 _GtMoodDim;
// 무드 바닥 잔무늬 군계 색(곱): A = 밝은 잎·결, B = 짙은 얼룩, C = 강조 도트(낙엽·불씨·포자 등). GraytailAtmosphereDriver 가 군계마다 넣는다.
float4 _GtDetailA;
float4 _GtDetailB;
float4 _GtDetailC;

// 무드 조명의 햇빛·그늘 밝기 배율. lit(0 = 그늘, 1 = 햇빛)에 따라 그늘을 더 깊게 누른다. 동굴 안에서는 무드 토글과 무관하게 지하 명암비를 유지한다.
half GtMoodDim(float lit)
{
    float mood = max(saturate(_GtMood), saturate(_GtCave) * 0.85);
    return lerp(1.0, lerp(_GtMoodDim.x, _GtMoodDim.y, saturate(lit)), mood);
}

// 무드 조명·동굴 내부에서 국소 광원 세기 배율.
half GtMoodLightBoost()
{
    float mood = max(saturate(_GtMood), saturate(_GtCave));
    return lerp(1.0, lerp(1.9, 2.25, saturate(_GtCave)), mood);
}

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
    float mask = smoothstep(_GtCloudParams.z, _GtCloudParams.w, n);
    if (_GtDapple > 0.001)
    {
        // 숲: 수관 틈으로 드는 빛 얼룩. 구름보다 잘고(월드 약 1.3 칸) 느리게 일렁이며, 얼룩 밖은 그늘이다.
        float2 d = snapped * 0.78 + float2(0.6, 0.3) * (_Time.y * 0.05);
        float dn = GtValueNoise(d) * 0.6 + GtValueNoise(d * 2.3 + 3.1) * 0.4;
        mask = min(mask, lerp(1.0, smoothstep(0.40, 0.58, dn), _GtDapple));
    }

    return mask;
}

// 국소 점광원들이 더하는 따뜻한 빛(rgb). normalWS 가 광원을 향할수록 강하다.
// 무드 조명 광원 그림자: 같은 자리에 둔 URP 점광원(GraytailLightShadows)의 그림자 감쇠. 그런 광원이 없거나 광원 키워드가 없는 셰이더면 1.
float GtLightShadow(float3 lightPos, float3 positionWS)
{
#if defined(_ADDITIONAL_LIGHTS) && defined(_ADDITIONAL_LIGHT_SHADOWS)
    uint lightCount = GetAdditionalLightsCount();
    for (uint j = 0u; j < lightCount; j++)
    {
        int index = GetPerObjectLightIndex(j);
        float3 urpPos = _AdditionalLightsPosition[index].xyz;
        float3 delta = urpPos - lightPos;
        if (dot(delta, delta) < 0.0025)
        {
            float shadow = AdditionalLightRealtimeShadow(index, positionWS, normalize(urpPos - positionWS));
            // 그림자 속도 완전히 검지 않게 바닥을 남긴다. PROVISIONAL(확정 아님).
            return lerp(0.12, 1.0, shadow);
        }
    }
#endif
    return 1.0;
}

float3 GtWarmLights(float3 positionWS, float3 normalWS)
{
    float3 sum = 0;
    for (int i = 0; i < GT_MAX_LIGHTS; i++)
    {
        if (i >= (int)_GtLightCount)
        {
            break;
        }

        float3 toLight = _GtLightPos12[i].xyz - positionWS;
        float dist = max(0.001, length(toLight));
        float falloff = saturate(1.0 - dist / max(0.01, _GtLightPos12[i].w));
        // 무드 조명·동굴 내부는 빛 웅덩이가 넓고 부드럽게 보이도록 제곱 감쇠를 조금 푼다.
        float softPool = max(saturate(_GtMood), saturate(_GtCave));
        falloff = lerp(falloff * falloff, pow(falloff, 1.35), softPool);
        float facing = saturate(dot(normalWS, toLight / dist) * 0.55 + 0.45);
        sum += _GtLightCol12[i].rgb * falloff * facing * GtLightShadow(_GtLightPos12[i].xyz, positionWS);
    }

    // 무드 조명·동굴: 광원이 겹치거나 밝은 상자 바로 곁에서 하얗게 날아가지 않도록 세기를 부드럽게 누른다(낮은 세기는 거의 그대로).
    float compress = max(saturate(_GtMood), saturate(_GtCave));
    return lerp(sum, sum / (1.0 + sum * 0.42), compress);
}

float GtBayer4(float2 pixel)
{
    int2 p = (int2)fmod(pixel, 4.0);
    const float m[16] = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
    return (m[p.y * 4 + p.x] + 0.5) / 16.0;
}

// 0 = 맑음, 1 = 안개 색. 카메라 시선 방향으로 기준점보다 먼 곳과 기준 높이보다 낮은 골짜기가 흐려진다.
// 단으로 끊으면 평지에 가로 띠가 생겨 부드러운 그라데이션으로 둔다.
float GtFogAmount(float3 positionWS)
{
    if (_GtFogAnchor.w < 0.5)
    {
        return 0.0;
    }

    float depth = -TransformWorldToView(positionWS).z;
    float anchorDepth = -TransformWorldToView(_GtFogAnchor.xyz).z;
    float far = saturate((depth - anchorDepth - _GtFogParams.x) / max(0.01, _GtFogParams.y));
    far = far * far * (3.0 - 2.0 * far);
    float below = dot(_GtFogAnchor.xyz - positionWS, _GtFogUp.xyz);
    float valley = saturate(below / max(0.01, _GtFogParams.w)) * _GtFogParams.z;
    return saturate(far + valley * (1.0 - far)) * _GtFogColor.a;
}

// 하늘 그라데이션용 해: xyz = 해 쪽 방향(월드, 단위), w = 세기(0 = 꺼짐). 안개(=하늘색)가 해 쪽에서 해 색으로 환해진다.
float4 _GtSunDirWS;
// 해 색(rgb, 시간대 색조가 곱해진 값).
float4 _GtSunColorWS;

// 안개가 녹아드는 하늘색: 기본 안개 색에 ① 높이 그라데이션(기준보다 높은 쪽이 서늘하고 깊어진다) ② 해 방향 산란(해 쪽을 볼수록 해 색으로 환하다)을 더한다.
// 시간대(TimeOfDayLook)가 해 색·고도·세기를 바꾸므로 아침·노을·밤이 따로 설계 없이 달라진다. PROVISIONAL(확정 아님): 계수는 시험값이다.
half3 GtSkyFogColor(float3 positionWS)
{
    half3 sky = _GtFogColor.rgb;
    float outdoor = 1.0 - saturate(_GtCave);
    float height = dot(positionWS - _GtFogAnchor.xyz, _GtFogUp.xyz);
    sky *= lerp(half3(1, 1, 1), half3(0.86, 0.94, 1.10), saturate(height / 8.0) * outdoor);
    if (_GtSunDirWS.w > 0.001 && outdoor > 0.001)
    {
        float3 view = normalize(positionWS - _WorldSpaceCameraPos.xyz);
        float toSun = saturate(dot(view, _GtSunDirWS.xyz));
        float glow = pow(toSun, 3.0) * 0.55 + pow(toSun, 12.0) * 0.55;
        sky += _GtSunColorWS.rgb * glow * (_GtSunDirWS.w * outdoor);
    }

    return sky;
}

// 대기 원근: 멀수록 채도가 빠지고(공기 중 먼지) 서늘한 푸른 기가 돌며, 마지막에 하늘색(GtSkyFogColor)으로 녹아든다.
// PROVISIONAL(확정 아님): 채도 감소 0.55 배·푸른 기 계수는 시험값이다.
half3 GtApplyFog(half3 color, float3 positionWS)
{
    float amount = GtFogAmount(positionWS);
    if (amount <= 0.0005)
    {
        return color;
    }

    half lum = dot(color, half3(0.299, 0.587, 0.114));
    float dust = saturate(amount * 1.8);
    color = lerp(color, lum.xxx, dust * 0.55);
    color *= lerp(half3(1, 1, 1), half3(0.93, 0.98, 1.07), dust);
    return lerp(color, GtSkyFogColor(positionWS), amount);
}

// ── 플레이어 주변 지형 컷아웃(원형 Bayer 도트 망점) ──
// PROVISIONAL(확정 아님): 반경·여유값은 DioramaPreviewController 가 전역으로 넣는 시험값이다.
// xyz = 플레이어 몸통 중심(월드), w = 플레이어 키의 절반(월드)
float4 _GtOccHeroWS;
// xyz = 서 있는 면의 위쪽(월드 단위 벡터), w = 발 높이(위쪽 축 기준)
float4 _GtOccUp;
// x = 완전히 열리는 타원의 가로 반폭(플레이어 키 배수), y = 망점이 끝나는 바깥 경계(열린 타원 = 1 대비 배율),
// z = 플레이어보다 이만큼(월드) 이상 카메라에 가까워야 가리는 앞 물체로 본다, w = 발 높이에서 이 안쪽의 윗면은 바닥으로 보고 뚫지 않는다
float4 _GtOccParams;
// x = 망점 한 칸의 월드 크기(도트 격자와 맞춘다), y = 켜짐(1) / 꺼짐(0), z = 옆면(벽)을 뚫기 시작하는 발 위 높이(월드)
float4 _GtOccDot;
// x = 열린 원 바깥 "반투명 띠"에서 남기는 픽셀 비율(0~1, 망점으로 반투명처럼 보인다), y = 반투명 띠가 끝나는 바깥 경계(열린 타원 = 1 대비 배율, 0 이면 반투명 띠 없음)
float4 _GtOccGhost;
// 구현 브랜치 병합 잔여: GraytailRoofGhost 전용. 이를 채우던 C#(HeroDepthOcclusion 조준 오프셋)은 병합 때 지형구현 쪽을 따라 제거해 값은 항상 0이다(미사용).
float4 _GtOccAim;

float2 GtScreenPixel(float3 positionWS)
{
    float4 screen = ComputeScreenPos(TransformWorldToHClip(positionWS));
    return screen.xy / screen.w * _ScreenParams.xy;
}

// 반투명 지붕(GraytailRoofGhost) 전용 넓은 시야 캡슐: 플레이어 화면 중심에서 마우스 조준 오프셋(_GtOccAim.xy)까지 넓게 열어 전투·방 단서 시야를 확보한다.
float GtCaveRoofRadius(float2 pixel, out float2 heroPixel, out float heroHeightPx)
{
    float3 up = _GtOccUp.xyz;
    heroPixel = GtScreenPixel(_GtOccHeroWS.xyz);
    float2 headPixel = GtScreenPixel(_GtOccHeroWS.xyz + up * _GtOccHeroWS.w);
    float2 feetPixel = GtScreenPixel(_GtOccHeroWS.xyz - up * _GtOccHeroWS.w);
    heroHeightPx = max(1.0, length(headPixel - feetPixel));
    float2 screenUp = (headPixel - feetPixel) / heroHeightPx;
    float2 screenRight = float2(screenUp.y, -screenUp.x);
    float2 rel = (pixel - heroPixel) / heroHeightPx;

    float2 aim = _GtOccAim.xy;
    float aimLenSq = dot(aim, aim);
    float segT = aimLenSq > 0.0001 ? saturate(dot(rel, aim) / aimLenSq) : 0.0;
    float2 delta = rel - aim * segT;

    float halfWidth = max(1.0, _GtOccAim.z);
    float along = dot(delta, screenUp);
    float side = abs(dot(delta, screenRight));
    float vertical = along >= 0.0 ? along / (0.6 + halfWidth * 0.55) : along / (halfWidth * 0.65);
    return length(float2(side / halfWidth, vertical));
}

// 카메라와 플레이어 사이에 서 있는 기둥·앞벽 픽셀만 플레이어 몸 둘레로 깔끔하게 도트 망점으로 비운다.
// 동굴 천장은 이미 CaveMap·GraytailRoofGhost 가 걷어내므로, 옆벽까지 넓게 뚫어 망점 얼룩이나 빈 구멍이 생기지 않게 몸 둘레에만 적용한다.
void GtOcclusionCutout(float3 positionWS, float3 normalWS, float cutEnabled)
{
    if (_GtOccDot.y < 0.5 || cutEnabled < 0.5)
    {
        return;
    }

    float fragmentDepth = -TransformWorldToView(positionWS).z;
    float heroDepth = -TransformWorldToView(_GtOccHeroWS.xyz).z;
    if (fragmentDepth > heroDepth - _GtOccParams.z)
    {
        return;
    }

    float3 up = _GtOccUp.xyz;
    bool isTop = dot(normalWS, up) > 0.5;
    float aboveFeet = dot(positionWS, up) - _GtOccUp.w;
    if (aboveFeet < (isTop ? _GtOccParams.w : _GtOccDot.z))
    {
        return;
    }

    float2 heroPixel = GtScreenPixel(_GtOccHeroWS.xyz);
    float2 pixel = GtScreenPixel(positionWS);
    float2 headPixel = GtScreenPixel(_GtOccHeroWS.xyz + up * _GtOccHeroWS.w);
    float2 feetPixel = GtScreenPixel(_GtOccHeroWS.xyz - up * _GtOccHeroWS.w);
    float heroHeightPx = max(1.0, length(headPixel - feetPixel));
    float2 screenUp = (headPixel - feetPixel) / heroHeightPx;
    float2 rel = (pixel - heroPixel) / heroHeightPx;
    float along = dot(rel, screenUp);
    float side = abs(rel.x * screenUp.y - rel.y * screenUp.x);
    float vertical = along >= 0.0 ? along / (0.5 + _GtOccParams.x * 0.5) : along / 0.62;
    float radius = length(float2(side / _GtOccParams.x, vertical));
    // 지하(굴 지붕 아래)에서 카메라→플레이어 시선을 실제로 가리는 지형은 망점 없이 안 보이게 한다. 시선 밖 지형은 그대로 둔다(디렉터 2026-12-16).
    // 야외(구덩이 포함)는 이 함수가 꺼져 있고 캐릭터를 반투명하게 비춘다. _GtOccDot.w 를 켜면 예전 망점 띠 방식으로 돌아간다.
    if (_GtOccDot.w < 0.5)
    {
        clip(radius - 1.0);
        return;
    }

    // 경계 망점 띠는 좁게: 넓으면 열린 곳이 점무늬로 흐려 보인다.
    float t = smoothstep(1.0, _GtOccParams.y, radius);
    // 열린 원 밖에서도 플레이어를 가리는 앞 지형은 반투명 망점으로 비춘다: 원 안은 0(안 보임) → 띠는 ghost 비율 → 바깥 경계 너머는 1(그대로).
    if (_GtOccGhost.y > _GtOccParams.y)
    {
        t = lerp(t * _GtOccGhost.x, 1.0, smoothstep(_GtOccGhost.y, _GtOccGhost.y * 1.3, radius));
    }

    if (t >= 0.999)
    {
        return;
    }

    float3 camRight = normalize(UNITY_MATRIX_V[0].xyz);
    float pxPerUnit = length(GtScreenPixel(_GtOccHeroWS.xyz + camRight) - heroPixel);
    float dotPx = max(1.0, round(pxPerUnit * _GtOccDot.x));
    clip(t - GtBayer4(floor(pixel / dotPx)));
}

#endif
