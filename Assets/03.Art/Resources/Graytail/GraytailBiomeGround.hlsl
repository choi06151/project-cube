#ifndef CUBE_GRAYTAIL_BIOME_GROUND_INCLUDED
#define CUBE_GRAYTAIL_BIOME_GROUND_INCLUDED

// 군계별 지면 색 지대·빛 효과. VoxelDioramaGraytail.shader 의 재질 값(_VoxelStep, _MacroStrength) 선언 뒤에 include 한다.
// 각 함수는 그 군계의 전역 세기(_Gt<군계>Ground)가 0 이면 색을 그대로 돌려준다. 새 군계는 함수를 더하고 GtApplyBiomeGround 에 한 줄을 넣는다.
// plane = 면 위 좌표, pos = 월드 좌표, isTop = 윗면, plain = 소품 모드 재질(구역 바닥 포함).

half3 GtForestGround(half3 albedo, float2 plane, float3 pos, float3 faceUp, bool isTop, bool plain)
{
    // 숲 바닥 색 지대(_GtForestGround): 블록 칸 단위로 넓게 이끼 / 낙엽 쌓임 / 맨흙이 번갈아 깔리고, 구불구불한 맨흙 길이 가로지른다.
    // 경계는 칸마다 해시로 흔들어 도트로 끊는다. PROVISIONAL(확정 아님): 크기·색은 시안이다.
    if (_GtForestGround > 0.001 && isTop && !plain && _MacroStrength > 0.001)
    {
        float zoneCell = max(0.05, _VoxelStep);
        float2 zoneId = floor(plane / zoneCell);
        float2 zonePos = zoneId * zoneCell;
        float jitter = (GtHash21(zoneId * 1.91 + 4.7) - 0.5) * 0.10;
        float zone = GtValueNoise(zonePos * 0.085 + 31.0) * 0.65 + GtValueNoise(zonePos * 0.23 + 7.0) * 0.35 + jitter;
        half3 zoneTint = half3(1, 1, 1);
        if (zone < 0.40)
        {
            zoneTint = half3(0.70, 1.16, 0.72); // 이끼 낀 곳
        }
        else if (zone > 0.60)
        {
            zoneTint = half3(1.38, 0.82, 0.50); // 낙엽 쌓인 곳
        }

        float pathNoise = GtValueNoise(zonePos * 0.06 + 57.0) * 0.7 + GtValueNoise(zonePos * 0.17 + 13.0) * 0.3;
        float pathBand = abs(pathNoise - 0.5) + jitter * 0.25;
        if (pathBand < 0.06)
        {
            zoneTint = half3(1.45, 0.88, 0.58) * lerp(0.88, 1.0, GtHash21(zoneId * 0.77 + 2.2)); // 맨흙 길
        }

        albedo *= lerp(half3(1, 1, 1), zoneTint, saturate(_GtForestGround));
    }

    return albedo;
}

half3 GtSnowGround(half3 albedo, float2 plane, float3 pos, float3 faceUp, bool isTop, bool plain)
{
    // 설원 바닥(_GtSnowGround): 블록 칸 단위로 푸른 그늘 눈더미 / 밝은 가루눈 / 드러난 언 흙 얼룩이 넓게 번갈아 깔리고, 눈 위에 작은 반짝임이 깜빡인다.
    // 경계는 칸마다 해시로 흔들어 도트로 끊는다. PROVISIONAL(확정 아님): 크기·색은 시안이다.
    if (_GtSnowGround > 0.001 && isTop && !plain && _MacroStrength > 0.001)
    {
        float snowCell = max(0.05, _VoxelStep);
        float2 snowId = floor(plane / snowCell);
        float2 snowPos = snowId * snowCell;
        float snowJitter = (GtHash21(snowId * 1.73 + 8.3) - 0.5) * 0.12;
        float drift = GtValueNoise(snowPos * 0.09 + 71.0) * 0.65 + GtValueNoise(snowPos * 0.27 + 5.0) * 0.35 + snowJitter;
        half3 snowTint = half3(1, 1, 1);
        if (drift < 0.30)
        {
            snowTint = half3(0.93, 0.96, 1.03); // 옅은 푸른 그늘 눈더미(얼음처럼 보이지 않게 약하게)
        }
        else if (drift > 0.45)
        {
            snowTint = half3(1.12, 1.11, 1.06); // 바람에 쓸려 밝은 가루눈
        }

        float bare = GtValueNoise(snowPos * 0.12 + 133.0) * 0.7 + GtValueNoise(snowPos * 0.4 + 41.0) * 0.3 + snowJitter * 0.6;
        if (bare > 0.86)
        {
            snowTint = half3(0.86, 0.85, 0.85) * lerp(0.92, 1.04, GtHash21(snowId * 0.61 + 1.9)); // 드러난 언 흙(회색빛)
        }

        albedo *= lerp(half3(1, 1, 1), snowTint, saturate(_GtSnowGround));

        // 반짝임: 블록 칸을 8x8 도트로 나눠 드물게 한 도트가 시간에 따라 깜빡인다.
        float2 snowDot = floor(frac(plane / snowCell) * 8.0);
        float glintRoll = GtHash21(snowId * 2.91 + snowDot * 1.37 + 17.0);
        float glintPhase = frac(glintRoll * 7.0 + _Time.y * 0.35);
        float glint = step(0.985, glintRoll) * step(0.55, glintPhase);
        albedo += glint * 0.30 * saturate(_GtSnowGround);
    }

    // 설원 조명(_GtSnowGround): 눈의 옆면(그늘진 쪽)은 푸른 기를 더해 흰 윗면과 차갑게 대비시킨다. PROVISIONAL(확정 아님).
    if (_GtSnowGround > 0.001 && !isTop && !plain && _MacroStrength > 0.001)
    {
        albedo *= lerp(half3(1, 1, 1), half3(0.92, 0.95, 1.04), saturate(_GtSnowGround));
    }

    return albedo;
}

half3 GtDesertGround(half3 albedo, float2 plane, float3 pos, float3 faceUp, bool isTop, bool plain)
{
    // 사막 바닥(_GtDesertGround): 블록 칸 단위로 밝은 모래 / 붉은 사암 / 굳은 점토 얼룩이 넓게 번갈아 깔리고, 바람결 모래 물결 줄무늬가 비스듬히 지나간다.
    // 경계는 칸마다 해시로 흔들어 도트로 끊는다. PROVISIONAL(확정 아님): 크기·색은 시안이다.
    if (_GtDesertGround > 0.001 && isTop && !plain && _MacroStrength > 0.001)
    {
        float sandCell = max(0.05, _VoxelStep);
        float2 sandId = floor(plane / sandCell);
        float2 sandPos = sandId * sandCell;
        float sandJitter = (GtHash21(sandId * 1.61 + 4.7) - 0.5) * 0.12;
        float dune = GtValueNoise(sandPos * 0.08 + 31.0) * 0.65 + GtValueNoise(sandPos * 0.25 + 9.0) * 0.35 + sandJitter;
        half3 sandTint = half3(1, 1, 1);
        if (dune < 0.36)
        {
            sandTint = half3(1.10, 0.93, 0.78); // 붉은 사암(밝게)
        }
        else if (dune > 0.64)
        {
            sandTint = half3(1.24, 1.17, 1.00); // 바람에 쓸린 밝은 모래
        }

        float clay = GtValueNoise(sandPos * 0.11 + 77.0) * 0.7 + GtValueNoise(sandPos * 0.37 + 19.0) * 0.3 + sandJitter * 0.6;
        if (clay > 0.80)
        {
            sandTint = half3(0.93, 0.85, 0.76) * lerp(0.94, 1.04, GtHash21(sandId * 0.53 + 2.3)); // 굳은 점토
        }

        // 모래 물결: 비스듬한 가로줄. 칸 두 개 폭마다 한 줄씩 살짝 어둡게, 줄 위치는 노이즈로 일렁인다.
        float ripplePhase = frac(((plane.x * 0.8) + (plane.y * 0.45)) / (sandCell * 2.0) + (dune * 2.2));
        float ripple = step(0.82, ripplePhase) * step(0.30, dune) * (1.0 - step(0.80, clay));
        sandTint *= 1.0 - (ripple * 0.05);

        albedo *= lerp(half3(1, 1, 1), sandTint, saturate(_GtDesertGround));

        // 모래 반짝임: 블록 칸을 8x8 도트로 나눠 드물게 한 도트가 깜빡인다(눈보다 따뜻하고 약하다).
        float2 sandDot = floor(frac(plane / sandCell) * 8.0);
        float sandGlintRoll = GtHash21(sandId * 2.37 + sandDot * 1.91 + 23.0);
        float sandGlint = step(0.988, sandGlintRoll) * step(0.5, frac(sandGlintRoll * 9.0 + _Time.y * 0.4));
        albedo += half3(1.0, 0.86, 0.60) * sandGlint * 0.32 * saturate(_GtDesertGround);
    }

    // 사막 조명(_GtDesertGround): 모래의 옆면(그늘진 쪽)은 붉은 갈색으로 깊게 눌러 낮 햇빛의 강한 명암 대비를 준다. PROVISIONAL(확정 아님).
    if (_GtDesertGround > 0.001 && !isTop && !plain && _MacroStrength > 0.001)
    {
        albedo *= lerp(half3(1, 1, 1), half3(0.93, 0.85, 0.79), saturate(_GtDesertGround));

        // 사암 절벽 줄무늬: 높이 칸마다 붉음·크림·주황이 층층이 번갈아 쌓인다(메사 지층). 층 두께는 칸마다 조금씩 다르다.
        float strataH = floor(dot(pos, faceUp) / max(0.05, _VoxelStep));
        float strataRoll = GtHash21(float2(strataH * 0.37, 5.1));
        half3 strataTint = strataRoll < 0.34 ? half3(1.06, 0.86, 0.74) : (strataRoll < 0.62 ? half3(1.10, 1.04, 0.90) : half3(1.0, 0.94, 0.84));
        albedo *= lerp(half3(1, 1, 1), strataTint, saturate(_GtDesertGround));
    }

    return albedo;
}

half3 GtVolcanoGround(half3 albedo, float2 plane, float3 pos, float3 faceUp, bool isTop, bool plain)
{
    // 화산 바닥(_GtVolcanoGround): 블록 칸 단위로 식은 잿빛 / 그을린 붉은 현무암 / 검은 유리질 얼룩이 번갈아 깔리고, 칸을 따라 불그림자 같은 용암 균열 줄이 이어진다.
    // 균열은 시간에 따라 천천히 맥동한다. 경계는 칸마다 해시로 흔들어 도트로 끊는다. PROVISIONAL(확정 아님): 크기·색·밝기는 시안이다.
    if (_GtVolcanoGround > 0.001 && isTop && !plain && _MacroStrength > 0.001)
    {
        float ashCell = max(0.05, _VoxelStep);
        float2 ashId = floor(plane / ashCell);
        float2 ashPos = ashId * ashCell;
        float ashJitter = (GtHash21(ashId * 1.47 + 6.1) - 0.5) * 0.12;
        float basalt = GtValueNoise(ashPos * 0.075 + 47.0) * 0.65 + GtValueNoise(ashPos * 0.24 + 13.0) * 0.35 + ashJitter;
        half3 ashTint = half3(1, 1, 1);
        if (basalt < 0.34)
        {
            ashTint = half3(1.14, 1.10, 1.14); // 식어 하얗게 된 화산재
        }
        else if (basalt > 0.66)
        {
            ashTint = half3(1.42, 0.86, 0.62); // 열기에 그을린 붉은 현무암
        }

        float glass = GtValueNoise(ashPos * 0.13 + 91.0) * 0.7 + GtValueNoise(ashPos * 0.41 + 29.0) * 0.3 + ashJitter * 0.6;
        if (glass > 0.80)
        {
            ashTint = half3(0.62, 0.60, 0.68) * lerp(0.92, 1.05, GtHash21(ashId * 0.59 + 3.1)); // 검은 유리질(흑요석 바닥)
        }

        albedo *= lerp(half3(1, 1, 1), ashTint, saturate(_GtVolcanoGround));

        // 용암 균열: 노이즈의 등고선 근처 좁은 띠. 칸 단위로 끊겨 블록 균열처럼 읽힌다. 두 겹을 겹쳐 갈래가 생긴다.
        float crackA = abs(GtValueNoise(ashPos * 0.11 + 211.0) - 0.5);
        float crackB = abs(GtValueNoise(ashPos * 0.19 + 307.0) - 0.5);
        float crack = step(crackA, 0.016) + step(crackB, 0.011) * step(0.45, basalt);
        crack = saturate(crack) * step(glass, 0.80);
        float pulse = 0.78 + 0.22 * sin(_Time.y * 1.6 + GtHash21(ashId * 0.83 + 5.5) * 6.2831);
        albedo += half3(1.15, 0.40, 0.06) * crack * pulse * 0.72 * saturate(_GtVolcanoGround);

        // 불티: 칸을 8x8 도트로 나눠 아주 드물게 한 도트가 깜빡인다.
        float2 emberDot = floor(frac(plane / ashCell) * 8.0);
        float emberRoll = GtHash21(ashId * 2.13 + emberDot * 1.57 + 41.0);
        float ember = step(0.99, emberRoll) * step(0.5, frac(emberRoll * 11.0 + _Time.y * 0.5));
        albedo += half3(1.0, 0.50, 0.14) * ember * 0.55 * saturate(_GtVolcanoGround);
    }

    // 화산 조명(_GtVolcanoGround): 옆면(그늘진 쪽)은 더 검고 붉게 눌러 윗면의 열기와 대비시키고, 높이 칸마다 드물게 식어 가는 불씨 줄이 비친다. PROVISIONAL(확정 아님).
    if (_GtVolcanoGround > 0.001 && !isTop && !plain && _MacroStrength > 0.001)
    {
        albedo *= lerp(half3(1, 1, 1), half3(0.78, 0.72, 0.76), saturate(_GtVolcanoGround));
        float seamH = floor(dot(pos, faceUp) / max(0.05, _VoxelStep));
        float seamRoll = GtHash21(float2(seamH * 0.41, 9.7));
        albedo += half3(1.0, 0.36, 0.06) * step(0.9, seamRoll) * 0.28 * saturate(_GtVolcanoGround);
    }

    return albedo;
}

half3 GtCrystalGround(half3 albedo, float2 plane, float3 pos, float3 faceUp, bool isTop, bool plain)
{
    // 수정 지대 바닥(_GtCrystalGround): 블록 칸 단위로 자수정빛 보라 / 푸른 회색 암석 / 청록 광맥 얼룩이 번갈아 깔리고, 칸을 따라 은은히 빛나는 수정 맥 줄과 반짝이는 가루가 비친다.
    // 맥은 천천히 맥동하고 경계는 칸마다 해시로 흔들어 도트로 끊는다. PROVISIONAL(확정 아님): 크기·색·밝기는 시안이다.
    if (_GtCrystalGround > 0.001 && isTop && !plain && _MacroStrength > 0.001)
    {
        float gemCell = max(0.05, _VoxelStep);
        float2 gemId = floor(plane / gemCell);
        float2 gemPos = gemId * gemCell;
        float gemJitter = (GtHash21(gemId * 1.53 + 2.9) - 0.5) * 0.12;
        float vein = GtValueNoise(gemPos * 0.08 + 57.0) * 0.65 + GtValueNoise(gemPos * 0.26 + 17.0) * 0.35 + gemJitter;
        half3 gemTint = half3(1, 1, 1);
        if (vein < 0.34)
        {
            gemTint = half3(1.18, 0.92, 1.30); // 자수정빛 보라 암석
        }
        else if (vein > 0.66)
        {
            gemTint = half3(0.86, 1.06, 1.22); // 푸른 회색 암석
        }

        float teal = GtValueNoise(gemPos * 0.12 + 101.0) * 0.7 + GtValueNoise(gemPos * 0.4 + 33.0) * 0.3 + gemJitter * 0.6;
        if (teal > 0.80)
        {
            gemTint = half3(0.78, 1.28, 1.14) * lerp(0.94, 1.06, GtHash21(gemId * 0.57 + 4.3)); // 청록 광맥 얼룩
        }

        albedo *= lerp(half3(1, 1, 1), gemTint, saturate(_GtCrystalGround));

        // 수정 맥: 노이즈 등고선 근처 좁은 띠가 보라·청록으로 번갈아 빛난다. 칸 단위로 끊긴다.
        float lodeA = abs(GtValueNoise(gemPos * 0.10 + 241.0) - 0.5);
        float lodeB = abs(GtValueNoise(gemPos * 0.17 + 353.0) - 0.5);
        float lodeCyan = step(lodeB, 0.013) * step(0.40, vein);
        float lodeViolet = step(lodeA, 0.015);
        float gemPulse = 0.80 + 0.20 * sin(_Time.y * 1.3 + GtHash21(gemId * 0.79 + 8.1) * 6.2831);
        albedo += half3(0.62, 0.32, 1.0) * lodeViolet * gemPulse * 0.50 * saturate(_GtCrystalGround);
        albedo += half3(0.30, 0.95, 0.85) * lodeCyan * gemPulse * 0.50 * saturate(_GtCrystalGround);

        // 반짝이는 가루: 칸을 8x8 도트로 나눠 드물게 한 도트가 깜빡인다(보라·청록).
        float2 gemDot = floor(frac(plane / gemCell) * 8.0);
        float gemRoll = GtHash21(gemId * 2.07 + gemDot * 1.43 + 37.0);
        float gemGlint = step(0.985, gemRoll) * step(0.5, frac(gemRoll * 13.0 + _Time.y * 0.45));
        half3 gemGlintColor = frac(gemRoll * 91.0) < 0.5 ? half3(0.80, 0.60, 1.0) : half3(0.55, 1.0, 0.92);
        albedo += gemGlintColor * gemGlint * 0.55 * saturate(_GtCrystalGround);
    }

    // 수정 조명(_GtCrystalGround): 옆면(그늘진 쪽)은 짙은 남보라로 눌러 윗면의 빛나는 맥과 대비시킨다. PROVISIONAL(확정 아님).
    if (_GtCrystalGround > 0.001 && !isTop && !plain && _MacroStrength > 0.001)
    {
        albedo *= lerp(half3(1, 1, 1), half3(0.82, 0.80, 0.98), saturate(_GtCrystalGround));
        float gemSeamH = floor(dot(pos, faceUp) / max(0.05, _VoxelStep));
        float gemSeamRoll = GtHash21(float2(gemSeamH * 0.43, 3.9));
        albedo += half3(0.45, 0.30, 0.85) * step(0.88, gemSeamRoll) * 0.22 * saturate(_GtCrystalGround);
    }

    return albedo;
}

half3 GtMushroomGround(half3 albedo, float2 plane, float3 pos, float3 faceUp, bool isTop, bool plain)
{
    // 버섯숲 바닥(_GtMushroomGround): 블록 칸 단위로 자줏빛 이끼 / 분홍 포자 이끼 / 청록 균사 얼룩이 번갈아 깔리고, 칸을 따라 은은히 빛나는 균사 줄과 포자 점이 비친다.
    // 균사는 천천히 맥동하고 경계는 칸마다 해시로 흔들어 도트로 끊는다. PROVISIONAL(확정 아님): 크기·색·밝기는 시안이다.
    if (_GtMushroomGround > 0.001 && isTop && _MacroStrength > 0.001)
    {
        float sporeCell = max(0.05, _VoxelStep);
        float2 sporeId = floor(plane / sporeCell);
        float2 sporePos = sporeId * sporeCell;
        float sporeJitter = (GtHash21(sporeId * 1.67 + 5.3) - 0.5) * 0.12;
        float mossNoise = GtValueNoise(sporePos * 0.08 + 63.0) * 0.65 + GtValueNoise(sporePos * 0.25 + 21.0) * 0.35 + sporeJitter;
        half3 mossTint = half3(1, 1, 1);
        if (mossNoise < 0.34)
        {
            mossTint = half3(0.93, 0.85, 1.05); // 깊은 자줏빛 이끼(진하게)
        }
        else if (mossNoise > 0.66)
        {
            mossTint = half3(1.10, 0.95, 1.02); // 분홍 포자 이끼
        }

        float mycelium = GtValueNoise(sporePos * 0.12 + 117.0) * 0.7 + GtValueNoise(sporePos * 0.4 + 43.0) * 0.3 + sporeJitter * 0.6;
        if (mycelium > 0.80)
        {
            mossTint = half3(0.72, 1.18, 1.10) * lerp(0.94, 1.06, GtHash21(sporeId * 0.63 + 6.1)); // 청록 균사 얼룩
        }

        albedo *= lerp(half3(1, 1, 1), mossTint, saturate(_GtMushroomGround));

        // 균사 줄: 노이즈 등고선 근처 좁은 띠가 청록·연분홍으로 빛난다. 칸 단위로 끊긴다.
        float threadA = abs(GtValueNoise(sporePos * 0.10 + 271.0) - 0.5);
        float threadB = abs(GtValueNoise(sporePos * 0.18 + 389.0) - 0.5);
        float threadTeal = step(threadA, 0.022);
        float threadPink = step(threadB, 0.016) * step(0.40, mossNoise);
        float sporePulse = 0.80 + 0.20 * sin(_Time.y * 1.1 + GtHash21(sporeId * 0.71 + 2.9) * 6.2831);
        albedo += half3(0.28, 1.0, 0.82) * threadTeal * sporePulse * 0.85 * saturate(_GtMushroomGround);
        albedo += half3(1.0, 0.55, 0.78) * threadPink * sporePulse * 0.75 * saturate(_GtMushroomGround);

        // 포자 점: 칸을 8x8 도트로 나눠 드물게 한 도트가 깜빡인다(연분홍·청록).
        float2 sporeDot = floor(frac(plane / sporeCell) * 8.0);
        float sporeRoll = GtHash21(sporeId * 2.19 + sporeDot * 1.31 + 53.0);
        float sporeGlint = step(0.984, sporeRoll) * step(0.5, frac(sporeRoll * 17.0 + _Time.y * 0.4));
        half3 sporeColor = frac(sporeRoll * 71.0) < 0.5 ? half3(1.0, 0.72, 0.86) : half3(0.62, 1.0, 0.90);
        albedo += sporeColor * sporeGlint * 0.85 * saturate(_GtMushroomGround);
    }

    // 버섯숲 조명(_GtMushroomGround): 옆면(그늘진 쪽)은 짙은 자주로 눌러 윗면 이끼의 밝은 분홍과 대비시킨다. PROVISIONAL(확정 아님).
    if (_GtMushroomGround > 0.001 && !isTop && !plain && _MacroStrength > 0.001)
    {
        albedo *= lerp(half3(1, 1, 1), half3(0.84, 0.74, 0.90), saturate(_GtMushroomGround));
        float sporeSeamH = floor(dot(pos, faceUp) / max(0.05, _VoxelStep));
        float sporeSeamRoll = GtHash21(float2(sporeSeamH * 0.47, 6.3));
        albedo += half3(0.30, 0.80, 0.70) * step(0.90, sporeSeamRoll) * 0.22 * saturate(_GtMushroomGround);
    }

    return albedo;
}

half3 GtGrassGround(half3 albedo, float2 plane, float3 pos, float3 faceUp, bool isTop, bool plain)
{
    // 초원 바닥(_GtGrassGround): 블록 칸 단위로 싱그러운 연두 / 햇볕에 마른 금빛 풀 / 짙은 토끼풀 얼룩이 번갈아 깔리고, 들꽃이 핀 자리에 분홍·흰·노랑·보라 점이 드문드문 박힌다.
    // 경계는 칸마다 해시로 흔들어 도트로 끊는다. PROVISIONAL(확정 아님): 크기·색·밀도는 시안이다.
    if (_GtGrassGround > 0.001 && isTop && !plain && _MacroStrength > 0.001)
    {
        float leaCell = max(0.05, _VoxelStep);
        float2 leaId = floor(plane / leaCell);
        float2 leaPos = leaId * leaCell;
        float leaJitter = (GtHash21(leaId * 1.59 + 3.7) - 0.5) * 0.12;
        float leaNoise = GtValueNoise(leaPos * 0.07 + 83.0) * 0.65 + GtValueNoise(leaPos * 0.22 + 27.0) * 0.35 + leaJitter;
        half3 leaTint = half3(1, 1, 1);
        if (leaNoise < 0.34)
        {
            leaTint = half3(0.90, 1.08, 0.88); // 싱그러운 연두
        }
        else if (leaNoise > 0.68)
        {
            leaTint = half3(1.16, 1.06, 0.80); // 햇볕에 마른 금빛 풀
        }

        float clover = GtValueNoise(leaPos * 0.11 + 131.0) * 0.7 + GtValueNoise(leaPos * 0.37 + 47.0) * 0.3 + leaJitter * 0.6;
        if (clover > 0.80)
        {
            leaTint = half3(0.82, 0.98, 0.86) * lerp(0.94, 1.05, GtHash21(leaId * 0.61 + 5.3)); // 짙은 토끼풀
        }

        albedo *= lerp(half3(1, 1, 1), leaTint, saturate(_GtGrassGround));

        // 들꽃 점: 꽃밭 지대(노이즈 높은 곳)에서만, 칸을 8x8 도트로 나눠 드물게 한 도트가 핀다.
        float flowerField = step(0.58, GtValueNoise(leaPos * 0.09 + 211.0));
        float2 leaDot = floor(frac(plane / leaCell) * 8.0);
        float leaRoll = GtHash21(leaId * 2.03 + leaDot * 1.37 + 61.0);
        float bloom = step(0.955, leaRoll) * flowerField;
        half3 bloomColor = leaRoll < 0.97 ? half3(1.0, 0.70, 0.80) : (leaRoll < 0.98 ? half3(1.0, 0.96, 0.86) : (leaRoll < 0.99 ? half3(1.0, 0.86, 0.35) : half3(0.78, 0.66, 1.0)));
        albedo = lerp(albedo, bloomColor, bloom * 0.9 * saturate(_GtGrassGround));
    }

    return albedo;
}

half3 GtApplyBiomeGround(half3 albedo, float2 plane, float3 pos, float3 faceUp, bool isTop, bool plain)
{
    albedo = GtForestGround(albedo, plane, pos, faceUp, isTop, plain);
    albedo = GtSnowGround(albedo, plane, pos, faceUp, isTop, plain);
    albedo = GtDesertGround(albedo, plane, pos, faceUp, isTop, plain);
    albedo = GtVolcanoGround(albedo, plane, pos, faceUp, isTop, plain);
    albedo = GtCrystalGround(albedo, plane, pos, faceUp, isTop, plain);
    albedo = GtMushroomGround(albedo, plane, pos, faceUp, isTop, plain);
    albedo = GtGrassGround(albedo, plane, pos, faceUp, isTop, plain);
    return albedo;
}

#endif
