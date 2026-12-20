// PROVISIONAL(확정 아님): 초원 시안 v3(Graytail 분위기) 지형·소품 셰이더(후보).
// 채도를 누른 어시 톤, 구름 그림자(큰 덩어리 햇빛/그늘), 국소 점광원 색온도 대비, 평지는 넓은 색면 + 절벽 꼭대기 다크 라인·처마 음영·벽 아랫선 접촉 AO.
// uv1 에 면 정보를 받는다: 옆면 (x=위에서 몇 번째 칸, y=바닥 위 몇 번째 칸), 윗면 (x=100+높은 이웃 마스크, y=낮은 이웃 마스크). x<0 이면 정보 없음.
Shader "CUBE/Comparison/VoxelDioramaGraytail"
{
    Properties
    {
        _BaseMap ("Base Map", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        _HighlightTint ("Sun Tint", Color) = (1.10, 0.99, 0.80, 1)
        _ShadowTint ("Shade Tint", Color) = (0.44, 0.50, 0.58, 1)
        _VoxelStep ("Voxel Step World Size", Float) = 0.5
        _EdgeHighlight ("Unused", Float) = 0
        _SideOverhangAO ("Overhang AO", Range(0, 1)) = 0.55
        _SideBottomAO ("Contact AO", Range(0, 1)) = 0.62
        _BaseHeight ("Elevation Base Y", Float) = 191.0
        _HeightLift ("Elevation Warm Lift", Range(0, 0.25)) = 0.04
        // 지면 높이 색(기준 높이보다 낮으면 어둡고 서늘·촉촉, 높으면 밝고 따뜻)과 낭떠러지 쪽 가장자리 풀→흙 번짐. 바닥 윗면(_MacroStrength 가 켜진 재질)에만 적용. 0 이면 끈다.
        // PROVISIONAL(확정 아님): 세기·범위는 시험값이다.
        _ReliefStrength ("Relief Tint", Range(0, 1)) = 0.7
        _SlopeBlend ("Slope Edge Soil Blend", Range(0, 1)) = 0.6
        _RimStrength ("Rim", Range(0, 0.3)) = 0.0
        _PatchStrength ("Big Patch Variation", Range(0, 1)) = 0.0
        _LipStrength ("Top Lip Line", Range(0, 1)) = 0.0
        // 바닥 색 얼룩(블록 칸 단위): 넓은 밝은 무늬와 짙은 흙·이끼 무늬. 군계마다 색이 다르다. 0 이면 끈다.
        _MacroStrength ("Macro Ground Patch", Range(0, 1)) = 0.0
        _MacroLight ("Macro Light Tint", Color) = (1, 1, 1, 1)
        _MacroDark ("Macro Dark Tint", Color) = (1, 1, 1, 1)
        // 초원 장소(uv2: x 나무 그늘, y 턱 아래, z 빈터)의 바닥색. 비중이 0 인 면은 바뀌지 않는다.
        _PlaceSoil ("Shade Soil", Color) = (0.49, 0.40, 0.29, 1)
        _PlaceLeafA ("Leaf Litter Ochre", Color) = (0.56, 0.42, 0.24, 1)
        _PlaceLeafB ("Leaf Litter Brown", Color) = (0.36, 0.28, 0.20, 1)
        // 초원 턱 구간(uv3)의 벽·디딤면 색.
        _LedgeGrass ("Ledge Grass", Color) = (0.43, 0.51, 0.30, 1)
        _LedgeSoil ("Ledge Soil", Color) = (0.47, 0.37, 0.26, 1)
        _LedgeStone ("Ledge Stone", Color) = (0.56, 0.55, 0.53, 1)
        // 플레이어 주변 컷아웃(1 = 적용). 나무 메시는 통째 반투명 경로를 쓰므로 0 으로 둔다.
        _OccCut ("Player Cutout", Float) = 1
        // 나무 통째 반투명: 코드가 만든 사본 재질만 쓴다(Blend·깊이·색 마스크). 기본값은 불투명 한 패스.
        _FadeAlpha ("Fade Alpha", Range(0, 1)) = 1
        // 소품 모드(1): 메시 uv 대신 월드 좌표로 잔무늬를 깔고 uv1~3 지형 정보(언덕 벽·풀밭·AO)를 무시한다. 단색 상자·기본 큐브용.
        _PlainProp ("Plain Prop", Float) = 0
        // 면 uv(0~1) 가장자리를 어둡게 해 상자 모서리를 읽히게 한다. 면마다 uv 가 0~1 인 기본 큐브에만 쓴다.
        _EdgeLine ("Face Edge Line", Range(0, 1)) = 0
        // 결정 광택(0 = 무광). 햇빛 반사 점(2단으로 끊은 도트 하이라이트) + 흐린 날에도 보이는 가장자리 하늘빛 반사.
        _Gloss ("Crystal Gloss", Range(0, 1)) = 0
        _GlossSky ("Gloss Sky Color", Color) = (0.86, 0.92, 1.0, 1)
        // 수면 물결·반짝임·물가 거품 세기(0 = 끔, 비교용).
        _WaterLife ("Water Life", Range(0, 1)) = 1
        // 1 = 수면 재질(소품 모드여도 물결을 그린다). DetailWorld 가 물 재질에만 켠다.
        _WaterMat ("Water Surface Material", Float) = 0
        // 1 = 동굴 절단면 캡(걷어낸 천장·벽 단면을 어두운 심층 암석으로 마감).
        _CutCap ("Cutaway Cap Mode", Float) = 0
        [HideInInspector] _SrcBlend ("Src Blend", Float) = 1
        [HideInInspector] _DstBlend ("Dst Blend", Float) = 0
        [HideInInspector] _ZWrite ("ZWrite", Float) = 1
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
        [HideInInspector] _OffsetFactor ("Offset Factor", Float) = 0
        [HideInInspector] _OffsetUnits ("Offset Units", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            ColorMask [_ColorMask]
            Offset [_OffsetFactor], [_OffsetUnits]

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _SHADOWS_SOFT
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "GraytailAtmosphere.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            // 큰 블록 시험(F11): 1이면 블록 경계선과 블록별 밝기 차이를 그린다. 전역 값이라 머티리얼과 무관. PROVISIONAL(확정 아님).
            float _GtBlockGrid;
            // 블록(복셀 칸)마다 명도·색조를 4단계로 살짝 흔드는 전역 세기(GraytailAtmosphereDriver 가 넣는다). 0 이면 끈다. PROVISIONAL(확정 아님).
            float _GtCellVar;
            // 소품 모드 잔무늬(전역): 바닥 텍스처와 같은 도트 크기가 되도록 코드가 한 번 정한다. 재질마다 두지 않아 먼저 만든 재질도 따라간다.
            TEXTURE2D(_GtPropGrain);
            SAMPLER(sampler_GtPropGrain);
            float _GtPropTile;

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half4 _HighlightTint;
                half4 _ShadowTint;
                float _VoxelStep;
                half _EdgeHighlight;
                half _SideOverhangAO;
                half _SideBottomAO;
                float _BaseHeight;
                half _HeightLift;
                half _RimStrength;
                half _PatchStrength;
                half _LipStrength;
                half _ReliefStrength;
                half _SlopeBlend;
                half _MacroStrength;
                half4 _MacroLight;
                half4 _MacroDark;
                half4 _PlaceSoil;
                half4 _PlaceLeafA;
                half4 _PlaceLeafB;
                half4 _LedgeGrass;
                half4 _LedgeSoil;
                half4 _LedgeStone;
                float _OccCut;
                half _FadeAlpha;
                half _PlainProp;
                half _EdgeLine;
                half _Gloss;
                half4 _GlossSky;
                half _WaterLife;
                half _WaterMat;
                half _CutCap;
                // 이 재질이 입히는 큐브 면의 위쪽·오른쪽·앞쪽(월드 방향). 0 이면 +Y 면(위 = y, 평면 = x,z)으로 본다.
                float4 _GtFaceUp;
                float4 _GtFaceR;
                float4 _GtFaceF;
            CBUFFER_END

            // 복셀 정점 AO(메시 정점 색 r: 1 = 열림, 0 = 가장 어두움)가 색을 누르는 전역 세기(GraytailAtmosphereDriver 가 넣는다). 0 이면 끈다.
            // 정점 색이 없는 메시는 흰색(1)이라 영향이 없다. PROVISIONAL(확정 아님): 세기는 시험값이다.
            float _GtVertexAO;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                float2 info : TEXCOORD1;
                float3 place : TEXCOORD2;
                float3 ledge : TEXCOORD3;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float2 faceUv : TEXCOORD3;
                float2 info : TEXCOORD4;
                float3 place : TEXCOORD5;
                float3 ledge : TEXCOORD6;
                half vertexAO : TEXCOORD7;
            };

            // 턱 구간 문턱. MeadowLedges.SoilFrom / StoneFrom 과 같은 값이다.
            #define LEDGE_SOIL_FROM 0.48
            #define LEDGE_STONE_FROM 0.61

            // 흙에 박힌 돌 무늬(7x5 도트 칸, 한 줄씩 어긋남). rgb = 색, a = 돌인가. up 은 위쪽 도트 방향 좌표.
            half4 LedgeStones(float2 texel)
            {
                float row = floor(texel.y / 5.0);
                float2 cell = float2(floor((texel.x + GtHash21(float2(row, 4.7)) * 7.0) / 7.0), row);
                float2 at = float2(texel.x + GtHash21(float2(row, 4.7)) * 7.0 - cell.x * 7.0, texel.y - row * 5.0);
                float roll = GtHash21(cell * 0.83 + 6.1);
                float wide = 4.0 + floor(roll * 3.0);
                bool inside = at.x >= 0.0 && at.x < wide && at.y < 4.0;
                bool corner = (at.x < 1.0 || at.x >= wide - 1.0) && (at.y < 1.0 || at.y >= 3.0);
                float light = at.y >= 3.0 ? 1.18 : at.y < 1.0 ? 0.74 : 0.92 + roll * 0.14;
                return half4(_LedgeStone.rgb * light, roll < 0.78 && inside && !corner ? 1.0 : 0.0);
            }

            // 턱 디딤면: 흙·돌 구간만 흙이 드러난다. 돌 무늬는 벽에만 그린다(디딤면에 밝은 점이 있으면 줍는 드롭으로 보인다). 잔디 구간은 윗면 그대로라 세 줄 계단이 한 비탈로 이어져 보인다.
            half3 ApplyLedgeTread(half3 albedo, float3 ledge, float2 plane)
            {
                float2 texel = floor(plane * 16.0);
                float2 snapped = texel / 16.0;
                float clump = GtValueNoise(snapped * 1.5 + 31.0) * 0.7 + GtValueNoise(snapped * 4.1 + 5.0) * 0.3 - 0.5;
                float grain = GtHash21(texel * 0.67 + 8.3) - 0.5;
                float segment = ledge.y + clump * 0.14 + grain * 0.03;
                float bare = ledge.x * ledge.z + clump * 1.5 + grain * 0.18;
                if (segment < LEDGE_SOIL_FROM || bare < 1.02)
                {
                    return albedo;
                }

                half3 soil = lerp(_LedgeSoil.rgb, albedo, 0.18) * (0.95 + 0.10 * step(0.0, clump));
                soil *= grain > 0.44 ? 0.80 : 1.0;
                return soil;
            }

            // 턱 벽: 잔디 구간은 풀이 길게 넘어오고, 흙 구간은 층이 보이고, 돌 구간은 돌이 박힌다. 높은 벽은 변화 세기(z)만큼 흙 쪽으로 눌린다.
            half3 ApplyLedgeWall(half3 tint, float3 ledge, float along, float faceY)
            {
                float a = floor(along * 16.0);
                float depth = (round(ledge.x) - 2.0) * 8.0 + floor((1.0 - faceY) * 8.0);
                float clump = GtValueNoise(float2(a / 16.0 * 2.1, 17.0)) - 0.5;
                float tooth = GtHash21(float2(floor(a / 2.0), 3.1));
                float segment = lerp(0.5, ledge.y + clump * 0.14, saturate(ledge.z));
                bool grassy = segment < LEDGE_SOIL_FROM;
                // 여러 단이 겹친 비탈은 벽이 윗면보다 확실히 어두워야 디딜 단이 읽힌다. 낮은 턱에서만 벽을 밝힌다.
                float wallLight = lerp(0.52, 1.14, saturate((ledge.z - 0.35) / 0.65));
                // 흙·돌 구간은 풀 테두리를 군데군데만 남겨 윗변의 짙은 선이 턱 전체로 이어지지 않게 한다.
                float drape = grassy ? 4.0 + floor(tooth * 5.0) : clump > 0.12 ? 1.0 + floor(tooth * 3.0) : 0.0;
                if (depth < drape)
                {
                    half3 grass = _LedgeGrass.rgb * (depth < 1.0 ? 1.18 : 1.0) * wallLight;
                    return tint * (depth >= drape - 1.0 ? grass * 0.82 : grass);
                }

                float band = GtHash21(float2(floor(a / 5.0), floor(depth / 2.0)) * 0.71);
                // 벽은 대개 그늘이라 그대로 두면 흙도 풀도 검은 한 줄로 뭉친다. 흙 명도를 올려 구간이 갈리게 한다.
                half3 soil = _LedgeSoil.rgb * 1.3 * wallLight * (band > 0.72 ? 1.12 : band < 0.25 ? 0.86 : 1.0);
                soil *= depth < drape + 1.0 ? 0.76 : 1.0;
                if (segment >= LEDGE_STONE_FROM)
                {
                    half4 stone = LedgeStones(float2(a, 400.0 - depth));
                    soil = lerp(soil, stone.rgb * 1.3, stone.a);
                }

                return tint * soil;
            }

            // 초원 장소 바닥: 빈터는 완만히 밝아지고, 턱 아래는 짙은 풀, 나무 밑은 흙·낙엽이다. 경계는 도트 단위로 들쭉날쭉하게 끊는다.
            half3 ApplyMeadowPlace(half3 albedo, float3 place, float2 plane)
            {
                float2 texel = floor(plane * 16.0);
                float2 snapped = texel / 16.0;
                float clump = GtValueNoise(snapped * 1.3 + 11.3) - 0.5;
                float grain = GtHash21(texel * 0.73 + 5.1) - 0.5;

                // 빈터: 8~12 월드에 걸쳐 밝고 마른 풀색으로 천천히 바뀌고, 무리 진 곳에만 2도트 잔디 잎이 선다.
                float open = saturate(place.z);
                float drift = GtValueNoise(snapped * 0.16 + 9.0);
                albedo *= lerp(half3(1, 1, 1), half3(1.16, 1.08, 0.88), open * (0.25 + 0.75 * drift));
                float2 bladeCell = floor(texel / float2(5.0, 4.0));
                float2 bladeAt = texel - bladeCell * float2(5.0, 4.0);
                float bladeRoll = GtHash21(bladeCell * 0.57 + 3.3);
                float turf = GtValueNoise(snapped * 0.45 + 21.0);
                if (bladeAt.x < 1.0 && bladeAt.y < 2.0 && bladeRoll < saturate((turf - 0.42) * 2.2) * 0.75)
                {
                    albedo *= bladeAt.y < 1.0 ? half3(0.84, 0.88, 0.82) : half3(1.13, 1.12, 1.02);
                }

                float foot = place.y > 0.02 ? place.y + clump * 0.5 + grain * 0.22 : 0.0;
                half3 lush = albedo * half3(0.60, 0.80, 0.62);
                albedo = lerp(albedo, lush, foot > 0.55 ? 1.0 : foot > 0.30 ? 0.45 : 0.0);

                float shade = place.x > 0.02 ? place.x + clump * 0.42 + grain * 0.20 : 0.0;
                albedo *= shade > 0.24 ? half3(0.86, 0.86, 0.80) : half3(1, 1, 1);
                if (shade > 0.50)
                {
                    half3 soil = _PlaceSoil.rgb * (0.95 + 0.10 * step(0.0, clump));
                    // 낙엽: 3x2 도트 칸 일부에만 한 잎. 흙과 명도를 가깝게 두어 작은 드롭과 겨루지 않게 한다.
                    float2 leafCell = floor(texel / float2(3.0, 2.0));
                    float leaf = GtHash21(leafCell * 0.61 + 2.7);
                    float2 inCell = texel - leafCell * float2(3.0, 2.0);
                    bool leafDot = inCell.x < 2.0 && inCell.y < (leaf > 0.95 ? 2.0 : 1.0);
                    if (leafDot && leaf > 0.87)
                    {
                        soil = leaf > 0.935 ? _PlaceLeafA.rgb : _PlaceLeafB.rgb;
                    }

                    albedo = soil;
                }

                return albedo;
            }

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);
                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.normalWS = normInputs.normalWS;
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.faceUv = input.uv;
                output.info = input.info;
                output.place = input.place;
                output.ledge = input.ledge;
                output.vertexAO = input.color.r;
                return output;
            }

            // 바닥 얼룩의 짙은 무늬 노이즈(위 얼룩과 같은 값)가 문턱 아래면 웅덩이 칸.
            float PuddleAt(float2 cellIdx, float cellStep, float cut)
            {
                float2 cell = (cellIdx + 0.5) * cellStep;
                float nB = GtValueNoise(cell * 0.12 + 19.1) * 0.7 + GtValueNoise(cell * 0.41 + 2.9) * 0.3;
                return step(nB, cut);
            }

            // 호수 바닥(정점 표식 info.y = -0.3): 위에 물이 얹혀 있으니 푸른 기운을 띠고, 물 면의 빛무늬(카우스틱)가 천천히 일렁인다.
            // PROVISIONAL(확정 아님): 색·세기·크기는 시험값이다.
            half3 ApplyLakeBed(half3 color, float2 plane, float lit)
            {
                float tc = _Time.y;
                float2 cp = floor(plane * 7.0);
                float c1 = sin(cp.x * 0.83 + tc * 0.9 + sin(cp.y * 0.61 + tc * 0.6) * 1.7);
                float c2 = sin(cp.y * 0.97 - tc * 0.7 + sin(cp.x * 0.53 - tc * 0.45) * 1.5);
                float caustic = step(1.45, c1 + c2);
                color = lerp(color, color * half3(0.80, 0.94, 1.0), 0.55 * _WaterLife);
                color += half3(0.50, 0.72, 0.78) * caustic * 0.30 * lit * _WaterLife;

                return color;
            }

            // 해안선 거품: 땅과 맞닿은 가장자리(shoreMask 비트)를 따라 이어지는 띠. shoreMask 가 0 이면 칸 전체에 흩뿌린 거품.
            half3 ApplyShoreFoam(half3 color, float2 plane, float2 wp, float t, float lit, int shoreMask)
            {
                float surge = 0.5 + 0.5 * sin(t * 1.3 + wp.x * 0.31 + wp.y * 0.23);
                float n = GtHash21(wp * 0.8 + floor(t * 1.5) * 0.31);
                // 거품은 물결 조각보다 촘촘하고 순백에 가깝게 해 해안선을 따라 띠로 읽히게 한다. 밀려올 때(surge↑) 더 많다.
                float foam = step(0.50 - 0.28 * surge, n);
                if (shoreMask != 0)
                {
                    // 해안선을 따라 이어지는 거품 띠: 땅과 맞닿은 가장자리에서 한 줄로 밀려왔다 빠지고, 바깥에 얇은 잔줄이 뒤따른다. 도트 단위로 끊는다.
                    float2 sc = frac(plane / max(0.05, _VoxelStep));
                    float d = 1.0;
                    if ((shoreMask & 1) != 0) d = min(d, 1.0 - sc.x);
                    if ((shoreMask & 2) != 0) d = min(d, sc.x);
                    if ((shoreMask & 4) != 0) d = min(d, 1.0 - sc.y);
                    if ((shoreMask & 8) != 0) d = min(d, sc.y);
                    d = floor(d * 16.0) / 16.0;
                    float reach = 0.14 + 0.16 * surge;
                    float jagLine = (GtHash21(floor(plane * 16.0) * 0.53) - 0.5) * 0.10;
                    float band = step(d, reach + jagLine);
                    float trail = step(abs(d - (reach + 0.20)), 0.04) * step(0.45, n);
                    foam = max(band, trail * 0.8);
                }
                return lerp(color, half3(0.97, 0.99, 1.0) * (0.80 + 0.20 * lit), foam * 0.92 * _WaterLife);
            }

            // 땅·징검돌·수련잎 반사 도장: 땅과 맞닿은 물 칸에 그 땅의 뒤집힌 그림자를 어둡게 깐다. 물결에 따라 가장자리가 도트 단위로 일렁여 그림처럼 읽힌다.
            // PROVISIONAL(확정 아님): 길이·어둡기는 시험값이다.
            half3 ApplyShoreReflection(half3 color, float2 plane, float2 wp, float t, int shoreMask)
            {
                if (shoreMask == 0)
                {
                    return color;
                }

                float2 sc = frac(plane / max(0.05, _VoxelStep));
                float d = 1.0;
                if ((shoreMask & 1) != 0) d = min(d, 1.0 - sc.x);
                if ((shoreMask & 2) != 0) d = min(d, sc.x);
                if ((shoreMask & 4) != 0) d = min(d, 1.0 - sc.y);
                if ((shoreMask & 8) != 0) d = min(d, sc.y);
                d = floor(d * 8.0) / 8.0;
                float wobble = sin(wp.x * 1.1 + wp.y * 0.8 + t * 1.3) * 0.5 + 0.5;
                float stamp = step(d, 0.75 - 0.30 * wobble);
                return color * (1.0 - stamp * 0.20 * _WaterLife);
            }

            // 호수 물 면: 수심 색·알파, 너울, 하늘·해 반사, 반짝임, 해안 거품. outAlpha 는 수심에 따라 바뀐다.
            half3 ApplyLakeSurface(half3 color, inout float outAlpha, float2 info, float2 plane, float3 pos, float3 faceUp, float lit, Light mainLight)
            {
                // 수심 표식(info.y = 0 ~ 0.4): 물가는 맑고 투명하게, 깊을수록 짙은 푸른색에 덜 비치게 한다.
                float depthT = saturate(info.y / 0.4);
                color = lerp(color, color * half3(0.58, 0.78, 0.98), depthT * 0.85 * _WaterLife);
                outAlpha = lerp(_FadeAlpha * 0.72, min(1.0, _FadeAlpha * 1.30), depthT);
                float wf = info.x - round(info.x);
                bool foamCell = wf > 0.3;
                int shoreMask = (int)round(info.x - 100.0);
                float t = _Time.y;
                float2 wp = floor(plane * 6.0);
                float w = sin(wp.x * 0.9 + t * 1.1 + sin(wp.y * 0.7 + t * 0.5) * 2.0) + sin(wp.y * 1.3 - t * 0.8 + wp.x * 0.3);
                half3 skyW = half3(0.80, 0.92, 1.0) * (0.62 + 0.38 * lit);
                float3 Vw = normalize(_WorldSpaceCameraPos.xyz - pos);
                // 느린 너울: 큰 물결이 지나가며 수면 밝기가 두 단계로 일렁인다.
                float swell = sin(plane.x * 0.5 + t * 0.4) * sin(plane.y * 0.43 - t * 0.3);
                color *= 1.0 + floor(swell * 2.0) * 0.025 * _WaterLife;
                // 하늘 반사: 시선이 낮을수록 수면이 하늘빛을 비춘다.
                float fres = pow(1.0 - saturate(dot(faceUp, Vw)), 3.0);
                color = lerp(color, skyW, fres * 0.36 * _WaterLife);
                // 구름 반사: 도트 단위로 끊은 구름 조각이 천천히 흘러가며 수면에 비친다. 시선이 낮을수록 또렷하다.
                // PROVISIONAL(확정 아님): 크기·속도·세기는 시험값이다.
                float cloud = step(0.60, GtValueNoise(floor(plane * 2.2) * 0.55 + float2(t * 0.12, t * 0.05)));
                color = lerp(color, half3(0.96, 0.98, 1.0), cloud * (0.08 + 0.30 * fres) * _WaterLife);
                color = lerp(color, skyW, step(1.62, w) * 0.34 * _WaterLife);
                color *= 1.0 - step(w, -1.55) * 0.10 * _WaterLife;
                // 해 반사 길: 해가 비치는 방향의 수면은 밝게 번들거리고 반짝임이 몰린다(세 단계로 끊는다).
                float sunSpec = pow(saturate(dot(reflect(-Vw, faceUp), mainLight.direction)), 28.0);
                float sunBand = floor(sunSpec * 3.0) / 3.0;
                color += mainLight.color.rgb * sunBand * 0.16 * lit * _WaterLife;
                float glintChance = 0.012 + sunSpec * 0.30;
                float glint = step(1.0 - glintChance, GtHash21(wp * 0.37 + floor(t * 2.0) * 1.7)) * lit;
                color = lerp(color, half3(1.0, 1.0, 0.96), glint * 0.80 * _WaterLife);
                if (foamCell)
                {
                    color = ApplyShoreReflection(color, plane, wp, t, shoreMask);
                    color = ApplyShoreFoam(color, plane, wp, t, lit, shoreMask);
                }

                return color;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 N = normalize(input.normalWS);
                bool plain = _PlainProp > 0.5;
                half4 tex;
                if (plain)
                {
                    // 가장 가까운 축 평면에 월드 좌표를 투영해 바닥과 같은 도트 크기로 잔무늬를 깐다(기울어진 수정도 끊기지 않게).
                    float3 a = abs(N);
                    float3 p = input.positionWS / max(0.05, _GtPropTile);
                    float2 uv = a.y >= a.x && a.y >= a.z ? p.xz : (a.x >= a.z ? p.zy : p.xy);
                    tex = SAMPLE_TEXTURE2D(_GtPropGrain, sampler_GtPropGrain, uv);
                    // 결정은 매끈해야 광택으로 읽힌다: 잔무늬를 거의 지운다(0.909 = 잔무늬 평균, 바탕색 1.1 배와 맞물린다).
                    tex.rgb = lerp(tex.rgb, half3(0.909, 0.909, 0.909), _Gloss * 0.85);
                }
                else
                {
                    tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
                }

                half3 albedo = tex.rgb * _BaseColor.rgb;
                if (_EdgeLine > 0.001)
                {
                    float2 g = input.faceUv;
                    float edge = min(min(g.x, 1.0 - g.x), min(g.y, 1.0 - g.y));
                    albedo *= 1.0 - (1.0 - step(0.045, edge)) * _EdgeLine;
                }

                float3 faceUp = float3(0, 1, 0);
                float3 faceR = float3(1, 0, 0);
                float3 faceF = float3(0, 0, 1);
                if (dot(_GtFaceUp.xyz, _GtFaceUp.xyz) > 0.1)
                {
                    faceUp = _GtFaceUp.xyz;
                    faceR = _GtFaceR.xyz;
                    faceF = _GtFaceF.xyz;
                }

                float3 viewDirWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                bool isBackFace = !plain && _WaterMat < 0.5 && _FadeAlpha > 0.99 && dot(N, viewDirWS) < -0.02;
                bool isCutawayRock = _CutCap > 0.5 || isBackFace;

                // 지형 껍데기 안쪽 뒷면(isBackFace)은 플레이어보다 뒤에 있을 때 컷아웃하지 않고 어두운 암석 단면으로 채워, 앞벽을 뚫었을 때 빈 하늘이 비치지 않게 한다.
                if (!isBackFace || (-TransformWorldToView(input.positionWS).z <= -TransformWorldToView(_GtOccHeroWS.xyz).z - _GtOccParams.z))
                {
                    GtOcclusionCutout(input.positionWS, isBackFace ? -N : N, _OccCut);
                }

                if (isCutawayRock)
                {
                    float stepSize = _VoxelStep > 0.05 ? _VoxelStep : 0.5;
                    float2 cutPlane = float2(dot(input.positionWS, faceR), dot(input.positionWS, faceF));
                    float2 cutCell = floor(cutPlane / stepSize);
                    float2 cutInCell = frac(cutPlane / stepSize);
                    float2 cutTexel = floor(cutPlane * 16.0);
                    float grain = 0.88 + GtHash21(cutTexel * 0.73 + 3.7) * 0.24;
                    float strata = 0.92 + GtHash21(float2(cutCell.x * 0.31, floor(dot(input.positionWS, faceUp) / stepSize) * 0.83)) * 0.16;
                    float edge = min(min(cutInCell.x, 1.0 - cutInCell.x), min(cutInCell.y, 1.0 - cutInCell.y));
                    float border = 1.0 - smoothstep(0.0, 0.08, edge);

                    half3 rockBase = _GtCutRockColor.a > 0.01 ? _GtCutRockColor.rgb : half3(0.034, 0.040, 0.046);
                    half3 cutColor = rockBase * grain * strata * (1.0 - border * 0.28);
                    float3 cutWarm = GtWarmLights(input.positionWS, faceUp) * 0.22;
                    cutColor += rockBase * cutWarm;
                    cutColor = GtApplyFog(cutColor, input.positionWS);
                    return half4(cutColor, _FadeAlpha);
                }

                bool isTop = dot(N, faceUp) > 0.5;
                if (plain)
                {
                    // 소품 모드: 흐린 날(그늘)에도 상자가 읽히도록 면 방향별 고정 명암(윗면 > 오른쪽 축 > 앞쪽 축 > 아랫면). PROVISIONAL(확정 아님).
                    float up = dot(N, faceUp);
                    float side = abs(dot(N, faceR));
                    albedo *= up > 0.5 ? 1.0 : (up < -0.5 ? 0.6 : lerp(0.74, 0.86, saturate(side * side)));
                }

                bool hasInfo = !plain && input.info.x > -0.5;
                float3 pos = input.positionWS;
                // 면 평면 좌표(블록 격자·패치·구름 모양은 이 좌표로 그린다). +Y 면에서는 (x, z) 와 같다.
                float2 plane = float2(dot(pos, faceR), dot(pos, faceF));

                // 평지 내부: 월드 좌표의 큰 패치(도트 칸 단위로 끊긴 3단)로 색을 살짝 옮긴다. 체스판처럼 반복되지 않는다.
                if (isTop && _PatchStrength > 0.001)
                {
                    float2 snapped = floor(plane * 16.0) / 16.0;
                    float n = GtValueNoise(snapped * 0.085) * 0.7 + GtValueNoise(snapped * 0.31 + 3.7) * 0.3;
                    float level = floor(saturate(n) * 3.0) / 2.0;
                    half3 cool = half3(0.94, 0.98, 0.93);
                    half3 warm = half3(1.07, 1.02, 0.86);
                    albedo *= lerp(half3(1, 1, 1), lerp(cool, warm, level), _PatchStrength);
                }

                // 바닥 색 얼룩: 블록 칸마다 끊어 도트 느낌을 유지한다. 밝은 무늬(큰 덩어리)와 짙은 무늬(작은 덩어리)가 겹치지 않게 짙은 쪽이 이긴다.
                if (isTop && _MacroStrength > 0.001)
                {
                    float cellStep = _VoxelStep > 0.05 ? _VoxelStep : 0.5;
                    float2 cell = (floor(plane / cellStep) + 0.5) * cellStep;
                    float nA = GtValueNoise(cell * 0.075) * 0.75 + GtValueNoise(cell * 0.23 + 7.3) * 0.25;
                    float nB = GtValueNoise(cell * 0.12 + 19.1) * 0.7 + GtValueNoise(cell * 0.41 + 2.9) * 0.3;
                    float lightAmt = step(0.58, nA) * 0.55 + step(0.66, nA) * 0.45;
                    float darkAmt = step(nB, 0.36) * 0.6 + step(nB, 0.29) * 0.4;
                    half3 tint = lerp(half3(1, 1, 1), _MacroLight.rgb, lightAmt);
                    tint = lerp(tint, _MacroDark.rgb, darkAmt);
                    // 화면 몇 장 크기의 아주 넓은 색 흐름(밝은 쪽~짙은 쪽을 부드럽게 오간다): 칸 단위 얼룩만 있으면 바닥이 한 장의 잔무늬로 읽힌다. PROVISIONAL(확정 아님): 규모 약 50m·세기 0.5.
                    float nC = GtValueNoise(cell * 0.02 + 41.3);
                    half3 broad = lerp(_MacroDark.rgb, _MacroLight.rgb, smoothstep(0.3, 0.7, nC));
                    tint *= lerp(half3(1, 1, 1), broad, 0.5);
                    albedo *= lerp(half3(1, 1, 1), tint, _MacroStrength);
                }

                if (!plain && isTop && dot(input.place, float3(1, 1, 1)) > 0.001)
                {
                    albedo = ApplyMeadowPlace(albedo, input.place, plane);
                }

                if (!plain && isTop && input.ledge.x > 0.01 && input.ledge.x < 1.5)
                {
                    albedo = ApplyLedgeTread(albedo, input.ledge, plane);
                }
                else if (!plain && !isTop && input.ledge.x > 1.5)
                {
                    albedo = ApplyLedgeWall(_BaseColor.rgb, input.ledge, dot(pos, cross(faceUp, N)), input.faceUv.y);
                }

                // 무드 조명: 윗면 블록 칸마다 밝기를 조금씩 달리해 손으로 깐 타일처럼 읽히게 한다(경계선은 긋지 않는다).
                if (_GtMood > 0.001 && isTop && !plain)
                {
                    float2 moodCell = floor(plane / max(0.05, _VoxelStep));
                    albedo *= lerp(1.0, 0.95 + GtHash21(moodCell * 0.917 + 3.1) * 0.10, saturate(_GtMood));
                }

                // 무드 조명 바닥 잔무늬(_GtMoodDim.z = 세기): 블록 칸마다 네 무늬 중 하나 — 밝은 결(풀잎 등), 짙은 얼룩, 강조 도트(낙엽 등), 잔점. 색은 군계마다(_GtDetailA/B/C).
                // 블록 한 칸을 8x8 도트로 나눠 찍어 도트 그림처럼 읽힌다. 바닥 윗면 재질(_MacroStrength 가 켜진 것)에만 둔다. PROVISIONAL(확정 아님).
                float groundDetail = saturate(_GtMood) * _GtMoodDim.z;
                if (groundDetail > 0.001 && isTop && !plain && _MacroStrength > 0.001)
                {
                    float cellSize = max(0.05, _VoxelStep);
                    float2 blockId = floor(plane / cellSize);
                    float2 px = floor(frac(plane / cellSize) * 8.0);
                    float pick = GtHash21(blockId * 1.731 + 11.7);
                    float texel = GtHash21(blockId * 3.17 + px * 0.913 + 5.3);
                    half3 detail = half3(1, 1, 1);
                    if (pick < 0.30)
                    {
                        // 풀잎: 세로 2도트 잎이 드문드문 밝게 선다.
                        float blade = step(0.78, GtHash21(blockId * 2.1 + float2(px.x, floor(px.y * 0.5)) * 1.37));
                        detail = lerp(detail, _GtDetailA.rgb, blade);
                    }
                    else if (pick < 0.50)
                    {
                        // 이끼·젖은 흙 얼룩: 칸 안의 둥근 도트 덩어리.
                        float2 center = 3.5 + (float2(GtHash21(blockId + 1.3), GtHash21(blockId + 7.9)) - 0.5) * 3.0;
                        float2 offset = px - center;
                        detail = lerp(detail, _GtDetailB.rgb, step(dot(offset, offset), 6.0 + texel * 7.0));
                    }
                    else if (pick < 0.66)
                    {
                        // 낙엽: 따뜻한 갈색·주황 도트가 흩어진다.
                        half3 leafColor = _GtDetailC.rgb * lerp(1.0, 0.8, GtHash21(px + blockId * 0.37));
                        detail = lerp(detail, leafColor, step(0.74, texel));
                    }
                    else
                    {
                        detail *= 1.0 + step(0.90, texel) * 0.32 - step(texel, 0.08) * 0.26;
                    }

                    albedo *= lerp(half3(1, 1, 1), detail, groundDetail);
                }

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

                // 설원 조명(_GtSnowGround): 눈의 옆면(그늘진 쪽)은 푸른 기를 더해 흰 윗면과 차갑게 대비시킨다. PROVISIONAL(확정 아님).
                if (_GtSnowGround > 0.001 && !isTop && !plain && _MacroStrength > 0.001)
                {
                    albedo *= lerp(half3(1, 1, 1), half3(0.92, 0.95, 1.04), saturate(_GtSnowGround));
                }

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

                // 큰 블록 시험: 윗면은 월드 블록 칸(_VoxelStep)마다, 옆면은 면 UV 칸마다 어두운 경계선과 칸별 밝기 차이를 넣어 큐브로 읽히게 한다.
                if (_GtBlockGrid > 0.5)
                {
                    float2 g = isTop ? frac(plane / max(0.05, _VoxelStep)) : input.faceUv;
                    float2 cellId = isTop ? floor(plane / max(0.05, _VoxelStep)) : floor(input.faceUv * 1.0) + floor(plane / max(0.05, _VoxelStep)) + floor(dot(pos, faceUp) / max(0.05, _VoxelStep));
                    float edge = min(min(g.x, 1.0 - g.x), min(g.y, 1.0 - g.y));
                    float edgeLine = 1.0 - smoothstep(0.0, 0.07, edge);
                    float jitter = 0.94 + GtHash21(cellId * 1.37) * 0.12;
                    albedo *= jitter * (1.0 - edgeLine * 0.32);
                }

                // 블록별 색 변주: 같은 재질의 블록도 칸마다 명도와 따뜻함·차가움이 조금씩 다르다(마인크래프트식 불규칙함). 면이 속한 고체 칸(법선 반대쪽)으로 칸을 정해
                // 윗면·옆면이 같은 블록이면 같은 값을 쓰고, 4단계로 끊어 도트 느낌을 지킨다. 물·소품(plain)은 건드리지 않는다.
                if (!plain && _WaterMat < 0.5 && _GtCellVar > 0.001)
                {
                    float cellSize = max(0.05, _VoxelStep);
                    float3 cellId = floor((pos - N * (cellSize * 0.25)) / cellSize);
                    float hv = floor(GtHash21(cellId.xz * 0.73 + cellId.y * 1.91 + 3.1) * 4.0) / 3.0;
                    float hw = floor(GtHash21(cellId.zx * 1.37 + cellId.y * 0.57 + 8.9) * 4.0) / 3.0;
                    float value = (hv - 0.5) * 0.24;
                    float warmth = (hw - 0.5) * 0.16;
                    half3 cellTint = half3(1.0 + value + warmth, 1.0 + value, 1.0 + value - warmth);
                    albedo *= lerp(half3(1, 1, 1), cellTint, _GtCellVar);                }

                // 햇빛 + 구름 그림자
                float4 shadowCoord = TransformWorldToShadowCoord(pos);
                Light mainLight = GetMainLight(shadowCoord);
                float ndl = dot(N, mainLight.direction);
                float halfLambert = ndl * 0.5 + 0.5;
                float diffuseBand = smoothstep(0.30, 0.72, halfLambert);
                float shadowFactor = lerp(0.35 + (0.15 * _GtShadeLift), 1.0, mainLight.shadowAttenuation);
                float outdoor = 1.0 - saturate(_GtCave);
                float cloud = lerp(1.0, GtCloudMask(pos), outdoor);
                float sunShare = lerp(lerp(_GtCloudShade, 1.0, cloud), 0.18, saturate(_GtCave));
                float lit = saturate(diffuseBand * shadowFactor * sunShare);
                half3 lightColor = lerp(GtLiftShade(_ShadowTint.rgb), _HighlightTint.rgb * mainLight.color.rgb, lit);
                lightColor *= GtMoodDim(lit);
                // 동굴 깊은 그늘에서도 후처리 대비 때문에 순수 검정(0,0,0) 구멍으로 뭉개지지 않고 돌 단차가 읽히도록 서늘한 지하 반사광 바닥을 남긴다.
                lightColor += half3(0.055, 0.068, 0.095) * saturate(_GtCave);

                half shade = 1.0;
                if (hasInfo)
                {
                    if (!isTop)
                    {
                        // 절벽 옆면: 윗모서리 처마 아래 짙은 음영 + 벽과 바닥이 만나는 접선의 접촉 AO(칸이 쌓여도 한 덩어리로 이어진다).
                        float yUp = input.faceUv.y;
                        float depthBelowTop = input.info.x + (1.0 - yUp);
                        float heightAboveFloor = input.info.y + yUp;
                        float overhang = exp(-depthBelowTop * 2.1) * _SideOverhangAO;
                        float crease = exp(-heightAboveFloor * 1.45) * _SideBottomAO;
                        // 한 블록 높이 벽(계단·암반 단)에서는 처마 음영과 접선 AO가 둘 다 세게 걸려 곱하면 거의 검게 눌린다.
                        // 큰 쪽에 작은 쪽의 일부만 더해 한 덩어리 어둠으로 합친다. PROVISIONAL(확정 아님): 합산 0.35·세기 0.7.
                        float wallAo = max(overhang, crease) + (0.35 * min(overhang, crease));
                        shade *= 1.0 - (saturate(wallAo) * 0.7);
                        // 무드 조명: 벽 맨 윗칸의 위쪽 도트 한 줄은 모서리가 빛을 받아 밝다(처마 음영 위에 얹는다).
                        if (_GtMood > 0.001 && input.info.x < 0.5)
                        {
                            float rimTexel = (1.0 / 16.0) / max(0.05, _VoxelStep);
                            float rimRow = step(1.0 - rimTexel, yUp);
                            shade *= lerp(1.0, 1.12, rimRow * saturate(_GtMood) * lit);
                        }
                    }
                    else if (input.info.x > 99.0)
                    {
                        int higher = (int)round(input.info.x - 100.0);
                        int lower = (int)round(input.info.y);
                        float cellSize = max(0.05, _VoxelStep);
                        float2 cell = frac(plane / cellSize);
                        // 높은 이웃(벽) 쪽 가장자리: 벽 밑 접촉 AO가 바닥으로 번진다.
                        float ao = 0.0;
                        if ((higher & 1) != 0) ao = max(ao, 1.0 - smoothstep(0.0, 1.0, 1.0 - cell.x));
                        if ((higher & 2) != 0) ao = max(ao, 1.0 - smoothstep(0.0, 1.0, cell.x));
                        if ((higher & 4) != 0) ao = max(ao, 1.0 - smoothstep(0.0, 1.0, 1.0 - cell.y));
                        if ((higher & 8) != 0) ao = max(ao, 1.0 - smoothstep(0.0, 1.0, cell.y));
                        // 물 면(소수부 표식)은 해안 비트를 거품 띠에 쓰므로 접촉 AO 를 걸지 않는다.
                        shade *= (input.info.x - round(input.info.x)) > 0.1 ? 1.0 : 1.0 - ao * ao * _SideBottomAO * 0.85;

                        // 낮은 이웃(낭떠러지) 쪽 가장자리: 윗모서리의 어두운 한 줄 + 들쭉날쭉한 풀 처마 도트.
                        float2 texel = floor(plane * 16.0);
                        float jag = GtHash21(texel * 0.37);
                        float lip = 0.0;
                        float edgeWidth = 0.125 + jag * 0.2;
                        if ((lower & 1) != 0) lip = max(lip, step(1.0 - edgeWidth, cell.x));
                        if ((lower & 2) != 0) lip = max(lip, step(cell.x, edgeWidth));
                        if ((lower & 4) != 0) lip = max(lip, step(1.0 - edgeWidth, cell.y));
                        if ((lower & 8) != 0) lip = max(lip, step(cell.y, edgeWidth));
                        albedo = lerp(albedo, albedo * half3(0.50, 0.52, 0.42), lip * _LipStrength);

                        // 경사 윗면 색 섞기: 낭떠러지 쪽 가장자리에서 풀이 흙빛으로 들쭉날쭉 번진다(도트 단위 디더). 바닥 윗면 재질에만.
                        if (lower != 0 && _SlopeBlend > 0.001 && _MacroStrength > 0.001)
                        {
                            float edgeD = 1.0;
                            if ((lower & 1) != 0) edgeD = min(edgeD, 1.0 - cell.x);
                            if ((lower & 2) != 0) edgeD = min(edgeD, cell.x);
                            if ((lower & 4) != 0) edgeD = min(edgeD, 1.0 - cell.y);
                            if ((lower & 8) != 0) edgeD = min(edgeD, cell.y);
                            float cover = saturate(1.0 - edgeD / 0.5);
                            float soilDot = step(GtHash21(texel * 0.73 + 9.1), cover * cover);
                            albedo = lerp(albedo, albedo * half3(1.04, 0.80, 0.58), soilDot * _SlopeBlend);
                        }

                        // 무드 조명: 낭떠러지 쪽 맨 바깥 도트 한 줄을 밝혀 깎인 모서리처럼 빛을 받게 한다(Graytail 타일 테두리).
                        if (_GtMood > 0.001 && lower != 0)
                        {
                            float texelCell = (1.0 / 16.0) / cellSize;
                            float bevel = 0.0;
                            if ((lower & 1) != 0) bevel = max(bevel, step(1.0 - texelCell, cell.x));
                            if ((lower & 2) != 0) bevel = max(bevel, step(cell.x, texelCell));
                            if ((lower & 4) != 0) bevel = max(bevel, step(1.0 - texelCell, cell.y));
                            if ((lower & 8) != 0) bevel = max(bevel, step(cell.y, texelCell));
                            // 그늘에서는 약하게: 어두운 계단 비탈에 밝은 줄만 남으면 격자선처럼 보인다.
                            albedo = lerp(albedo, albedo * 1.35 + 0.02, bevel * saturate(_GtMood) * lerp(0.2, 1.0, lit));
                        }
                    }
                }

                float heightT = saturate((dot(pos, faceUp) - _BaseHeight) / 6.0);
                half3 heightTint = lerp(half3(0.98, 0.99, 1.01), half3(1.0 + _HeightLift, 1.0 + _HeightLift * 0.75, 1.0 + _HeightLift * 0.3), heightT);

                // 지면 높이 색: 기준 높이(서 있던 땅)보다 낮은 곳은 어둡고 서늘·촉촉하게, 높은 곳은 밝고 따뜻하게. 평평한 지면이 높낮이로 읽히게 한다.
                // 블록(0.5) 5칸 높이차에서 최대. 바닥 윗면 재질에만.
                if (isTop && !plain && _ReliefStrength > 0.001 && _MacroStrength > 0.001)
                {
                    float rel = dot(pos, faceUp) - _BaseHeight;
                    float low = saturate(-rel / 1.5);
                    float high = saturate(rel / 1.5);
                    heightTint *= lerp(half3(1, 1, 1), half3(0.66, 0.80, 0.92), low * _ReliefStrength);
                    heightTint *= lerp(half3(1, 1, 1), half3(1.14, 1.09, 0.90), high * _ReliefStrength);
                }

                // 젖은 바닥: 동굴 지붕 아래에서는 비 웅덩이·하늘 반사가 생기지 않도록 outdoor 비중을 곱한다. 발광·결정은 제외.
                float wet = saturate(_GtWetness) * outdoor * (1.0 - saturate(_Gloss * 2.0));
                half puddle = 0.0;
                half puddleRim = 0.0;
                half puddleCore = 0.0;
                half puddleMud = 0.0;
                if (wet > 0.001)
                {
                    albedo *= lerp(1.0, isTop ? 0.76 : 0.86, wet);
                    if (isTop && !plain && _MacroStrength > 0.001)
                    {
                        float cellStep = _VoxelStep > 0.05 ? _VoxelStep : 0.5;
                        float2 cellIdx = floor(plane / cellStep);
                        float cut = lerp(0.0, 0.23, wet);
                        puddle = PuddleAt(cellIdx, cellStep, cut);
                        if (puddle > 0.5)
                        {
                            // 웅덩이 가장자리 칸(이웃 중 하나라도 마른 땅): 물가가 하늘빛으로 밝게 테를 두른다.
                            float dry = (1.0 - PuddleAt(cellIdx + float2(1, 0), cellStep, cut)) + (1.0 - PuddleAt(cellIdx - float2(1, 0), cellStep, cut))
                                + (1.0 - PuddleAt(cellIdx + float2(0, 1), cellStep, cut)) + (1.0 - PuddleAt(cellIdx - float2(0, 1), cellStep, cut));
                            puddleRim = saturate(dry);
                            // 가장자리가 아니면서 두 칸 바깥까지 물이면 한가운데(가장 깊은 곳).
                            float core = PuddleAt(cellIdx + float2(2, 0), cellStep, cut) * PuddleAt(cellIdx - float2(2, 0), cellStep, cut)
                                * PuddleAt(cellIdx + float2(0, 2), cellStep, cut) * PuddleAt(cellIdx - float2(0, 2), cellStep, cut);
                            puddleCore = (1.0 - puddleRim) * core;
                        }
                        else
                        {
                            // 물가 마른 칸: 물을 머금어 진흙처럼 한 단 더 어둡다.
                            float wetNeighbors = PuddleAt(cellIdx + float2(1, 0), cellStep, cut) + PuddleAt(cellIdx - float2(1, 0), cellStep, cut)
                                + PuddleAt(cellIdx + float2(0, 1), cellStep, cut) + PuddleAt(cellIdx - float2(0, 1), cellStep, cut);
                            puddleMud = saturate(wetNeighbors);
                        }
                    }
                }

                half3 color = albedo * lightColor * shade * heightTint;
                if (wet > 0.001)
                {
                    // 하늘을 비추는 젖은 윗면: 시선이 비스듬할수록 밝다. 웅덩이는 거의 거울이고 빗방울 도트가 반짝인다.
                    float3 Vw = normalize(_WorldSpaceCameraPos.xyz - pos);
                    float grazing = 1.0 - saturate(dot(N, Vw));
                    half3 sky = half3(0.62, 0.70, 0.80);
                    float sheen = isTop ? (0.03 + grazing * 0.12) * wet : 0.0;
                    color = lerp(color, sky * (0.55 + 0.45 * lit), saturate(sheen));
                    // 웅덩이: 바닥보다 짙고 푸른 물(바닥 결이 비친다). 가장자리 테와 하늘 반사 줄만 밝게. 전체를 밝게 띄우면 눈밭처럼 보인다.
                    // 화면 후처리 블룸이 더해지면 하얗게 떠서 물빛을 한 단 더 짙게 둔다.
                    half3 pool = color * half3(0.42, 0.48, 0.58) + sky * 0.06;
                    float streak = step(0.84, GtHash21(float2(floor(plane.x * 1.5), floor(plane.y * 8.0)) * 0.53));
                    pool = lerp(pool, sky * (0.58 + 0.22 * lit), saturate(streak * 0.40 + puddleRim * 0.22));
                    // 깊이: 가운데는 깊어 어둡고, 가장자리 칸은 얕아 바닥색이 비친다.
                    pool *= lerp(0.80, 1.0, puddleRim);
                    pool = lerp(pool, color, puddleRim * 0.30);
                    pool *= lerp(1.0, 0.72, puddleCore);
                    // 물가 진흙 테두리(마른 칸)는 어둡게.
                    color *= lerp(1.0, 0.80, puddleMud);
                    color = lerp(color, pool, puddle);
                    if (puddle > 0.5)
                    {
                        // 하늘 반사: 물결에 일렁이는 가로 밝은 띠가 천천히 흘러간다(웅덩이 안에서만).
                        float wob = sin(floor(plane.y * 8.0) * 1.7 + _Time.y * 1.4) * 0.5;
                        float band = step(0.80, GtHash21(float2(floor((plane.x + wob) * 3.0), floor(plane.y * 8.0)) * 0.37 + floor(_Time.y * 0.5) * 0.11));
                        color = lerp(color, sky * (0.62 + 0.2 * lit), band * 0.28 * (1.0 - puddleCore * 0.5));

                        // 빗방울 물결: 큰 칸마다 떨어진 한 점에서 도트 고리 두 겹이 번지며 옅어진다. 칸 두 겹을 엇갈려 촘촘하게.
                        // PROVISIONAL(확정 아님): 칸·속도·밝기는 시험값이다.
                        const float ringCell = 1.5;
                        const float rpx = 1.0 / 8.0;
                        [unroll]
                        for (int layer = 0; layer < 2; layer++)
                        {
                            float2 lp = plane + layer * 0.75 + layer * 7.3;
                            float2 rc = floor(lp / ringCell);
                            float rt = _Time.y * (0.7 + 0.2 * layer) + GtHash21(rc * 1.17 + layer) * 9.0;
                            float rslot = floor(rt);
                            float rage = frac(rt);
                            float ron = step(0.35, GtHash21(rc + rslot * 0.43 + layer * 3.1));
                            float2 rj = float2(GtHash21(rc + rslot), GtHash21(rc * 1.9 + rslot));
                            float2 centerPx = floor((rc + 0.35 + 0.3 * rj) * ringCell / rpx);
                            float rd = length(floor(lp / rpx) - centerPx);
                            float radius = rage * 4.0;
                            float ringHit = max(step(abs(rd - radius), 0.6), step(abs(rd - (radius - 2.2)), 0.6) * step(2.2, radius));
                            // 고리 바로 안쪽은 살짝 어두운 물마루 그림자.
                            float trough = step(abs(rd - (radius - 1.2)), 0.5) * step(1.2, radius);
                            color *= lerp(1.0, 0.86, trough * ron * (1.0 - rage));
                            color = lerp(color, half3(0.95, 0.97, 1.0), ringHit * ron * (1.0 - rage) * 0.7);
                        }

                        // 반짝임: 하늘빛이 물결에 부딪혀 도트 하나가 잠깐 켜졌다 꺼진다.
                        float2 glintCell = floor(plane * 6.0);
                        float glintT = _Time.y * 1.3 + GtHash21(glintCell * 0.91) * 20.0;
                        float glint = step(0.985, GtHash21(glintCell + floor(glintT) * 0.29)) * step(frac(glintT), 0.5);
                        color = lerp(color, half3(1.0, 1.0, 1.0), glint * 0.6);
                    }
                }
                // 빗방울 튀김: 비가 내리는 동안 지상 윗면 곳곳에 도트 한 칸 → 십자 → 넓은 십자로 퍼지는 물 튀김이 잠깐 생긴다(동굴 안은 제외).
                // PROVISIONAL(확정 아님): 칸 크기·빈도·밝기는 시험값이다.
                float rainFall = _GtRainFall * outdoor;
                if (isTop && rainFall > 0.01)
                {
                    const float splashCell = 0.75;
                    const float px = 1.0 / 16.0;
                    float2 cell = floor(plane / splashCell);
                    float tt = _Time.y * 1.7 + GtHash21(cell * 1.31) * 7.0;
                    float slot = floor(tt);
                    float age = frac(tt);
                    float on = step(1.0 - 0.30 * rainFall, GtHash21(cell + slot * 0.37));
                    if (on > 0.5 && age < 0.42)
                    {
                        float2 jitter = float2(GtHash21(cell + slot), GtHash21(cell * 1.7 + slot));
                        float2 centerPx = floor((cell + 0.2 + 0.6 * jitter) * splashCell / px);
                        float2 d = abs(floor(plane / px) - centerPx);
                        float frame = floor(age / 0.14);
                        float manhattan = d.x + d.y;
                        float hit = frame < 0.5 ? step(manhattan, 0.5)
                            : frame < 1.5 ? step(abs(manhattan - 1.0), 0.1)
                            : step(abs(max(d.x, d.y) - 2.0), 0.1) * step(min(d.x, d.y), 0.1);
                        color = lerp(color, half3(0.86, 0.91, 0.97), hit * 0.65 * saturate(rainFall));
                    }
                }
                // 국소 광원: 그늘 쪽 면에 따뜻한 주황빛이 번진다(색온도 대비).
                float3 warm = GtWarmLights(pos, N) * GtMoodLightBoost();
                color += albedo * warm * (0.55 + 0.45 * shade) + warm * 0.035;
                if (_Gloss > 0.001)
                {
                    // 양면 그리기라 뒷면이 보이면 법선을 뒤집어 반사를 계산한다.
                    float3 V = normalize(_WorldSpaceCameraPos.xyz - pos);
                    float3 gN = dot(N, V) < 0.0 ? -N : N;
                    float3 H = normalize(mainLight.direction + V);
                    float specRaw = pow(saturate(dot(gN, H)), lerp(18.0, 90.0, _Gloss));
                    // 부드러운 번짐 대신 도트처럼 두 단으로 끊는다.
                    float spec = (step(0.35, specRaw) * 0.45 + step(0.75, specRaw) * 0.55) * _Gloss * max(0.35, shadowFactor * sunShare);
                    // 깎인 면마다 밝기 차를 크게(흐린 날에도 면이 또렷하게 갈린다).
                    // 해가 높아도 면 차이가 나도록 빛 방향을 면 평면으로 눕혀 쓴다.
                    float3 flatL = mainLight.direction - faceUp * (dot(mainLight.direction, faceUp) * 0.8);
                    flatL = normalize(flatL + faceUp * 0.001);
                    float facetDot = dot(gN, flatL);
                    float facet = saturate(facetDot * 0.5 + 0.5);
                    color *= lerp(1.0, lerp(0.70, 1.28, facet), _Gloss);
                    // 빛 쪽으로 비스듬히 선 면(옆 모서리)은 하얗게 번쩍인다.
                    float rim = step(0.45, 1.0 - saturate(dot(gN, V))) * step(0.2, facetDot) * _Gloss;
                    color = lerp(color, _GlossSky.rgb * 1.25, saturate(rim * 0.55));
                    // 하늘을 비추는 면은 해가 없어도 하얗게 번쩍인다(도트 하이라이트).
                    float skyGlint = step(0.90, dot(gN, normalize(V + faceUp * 0.5))) * _Gloss;
                    float fresnel = pow(1.0 - saturate(dot(gN, V)), 3.0) * _Gloss;
                    color += mainLight.color.rgb * spec * 0.85;
                    color = lerp(color, _GlossSky.rgb * 1.15, saturate(skyGlint * 0.45 + fresnel * 0.35));
                    // 그늘에서도 결정이 속에서 빛나 보이게 살짝 밝힌다.
                    color += albedo * 0.12 * _Gloss * (1.0 - lit);
                }

                // 물결: 수면 윗면(정점 표식, DetailWorld.Water.cs)에 도트 칸 단위로 끊긴 밝은 물결 줄이 천천히 흐르고, 해가 비치는 곳에 반짝임이 튄다.
                // 물가 칸은 거품이 밀려왔다 빠진다. PROVISIONAL(확정 아님): 칸 크기·속도·세기는 시험값이다.
                // 정수 값이 보간되면 115.9999 처럼 읽히므로 소수부(frac) 대신 가장 가까운 정수와의 차를 쓴다.
                float waterMark = input.info.x - round(input.info.x);
                float outAlpha = _FadeAlpha;
                // 호수 바닥(정점 표식 info.y = -0.3): 위에 물이 얹혀 있으니 푸른 기운을 띠고, 물 면의 빛무늬(카우스틱)가 천천히 일렁인다.
                // PROVISIONAL(확정 아님): 색·세기·크기는 시험값이다.
                if (!plain && isTop && input.info.x > 99.0 && input.info.y < -0.2 && _WaterLife > 0.001)
                {
                    color = ApplyLakeBed(color, plane, lit);
                }

                if (isTop && (!plain || _WaterMat > 0.5) && input.info.x > 99.0 && waterMark > 0.1 && _WaterLife > 0.001)
                {
                    color = ApplyLakeSurface(color, outAlpha, input.info, plane, pos, faceUp, lit, mainLight);
                }

                // 동굴 내부 진입 시: 굴 바깥 둘레에 남은 지상 표면 지형(!plain)을 심층 암석 톤으로 차분히 눌러 지하 통로에 시선이 모이게 한다(Octopath II / Core Keeper 프레이밍).
                if (!plain && _WaterMat < 0.5 && _GtCave > 0.001)
                {
                    half3 outerRock = _GtCutRockColor.a > 0.01 ? _GtCutRockColor.rgb * 1.45 : half3(0.05, 0.06, 0.07);
                    color = lerp(color, lerp(color * 0.26, outerRock, 0.55), saturate(_GtCave * 0.92));
                }

                // 복셀 정점 AO: 모서리·틈의 접촉 그림자. 안개 전에 곱해 먼 곳은 안개에 묻힌다.
                color *= lerp(1.0, saturate(input.vertexAO), _GtVertexAO);
                color = GtApplyFog(color, input.positionWS);
                return half4(color, outAlpha);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Off

            HLSLPROGRAM
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings ShadowPassVertex(Attributes input)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                    float3 lightDirectionWS = normalize(_LightPosition - positionWS);
                #else
                    float3 lightDirectionWS = _LightDirection;
                #endif
                output.positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirectionWS));
                #if UNITY_REVERSED_Z
                    output.positionCS.z = min(output.positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #else
                    output.positionCS.z = max(output.positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return output;
            }

            half4 ShadowPassFragment(Varyings input) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }
    }
}
