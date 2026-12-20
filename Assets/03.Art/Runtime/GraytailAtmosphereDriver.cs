using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Art
{
    /// <summary>
    /// 탐험 화면(시안 v3)의 거리 안개 전역 값과 화면 후처리의 군계별 색 보정을 매 프레임 넣는다.
    /// 군계가 바뀌면 값이 서서히 옮겨 가고, 비가 오면 화면이 한 단 어두워지고 안개가 짙어진다.
    /// PROVISIONAL(확정 아님): 안개 거리·비 보정 세기는 시험값이다.
    /// </summary>
    public sealed class GraytailAtmosphereDriver
    {
        // 기준점(플레이어 발)보다 이만큼 멀어지면 안개가 시작되고, FogRange 더 가면 최대 농도다(월드).
        // 2026-12-15 원경 개선: 시작 9→3.5, 범위 24→15. 화면에 보이는 가장 먼 땅이 시작 거리 근처라 약하게만 걸려서 당겼다(화면 위쪽 1/3 이 눈에 띄게 흐려진다).
        private const float FogStart = 3.5f;
        private const float FogRange = 15f;
        // 발 높이보다 낮은 골짜기에 더하는 안개(최대 농도 비율)와 그 높이 범위(월드).
        private const float ValleyFog = 0.30f;
        private const float ValleyDepth = 3f;
        // 비가 흠뻑 올 때의 보정.
        private const float RainExposure = 0.88f;
        private const float RainSaturation = 0.80f;
        private const float RainFogBoost = 0.14f;
        private static readonly Color RainFogTint = new(0.56f, 0.60f, 0.66f, 1f);

        // 하늘 그라데이션(안개의 해 방향 산란)과 태양 광선(후처리 빛줄기) 세기. PROVISIONAL(확정 아님).
        private const float SunGlowScale = 0.5f;
        private const float ShaftScale = 0.10f;
        private const float ShaftSpeed = 0.004f;
        private static readonly int SunDirId = Shader.PropertyToID("_GtSunDirWS");
        private static readonly int SunColorId = Shader.PropertyToID("_GtSunColorWS");
        private static readonly int ShaftId = Shader.PropertyToID("_Shaft");
        private static readonly int ShaftColorId = Shader.PropertyToID("_ShaftColor");
        private static readonly int FogColorId = Shader.PropertyToID("_GtFogColor");
        private static readonly int FogAnchorId = Shader.PropertyToID("_GtFogAnchor");
        private static readonly int FogParamsId = Shader.PropertyToID("_GtFogParams");
        private static readonly int FogUpId = Shader.PropertyToID("_GtFogUp");
        private static readonly int WetnessId = Shader.PropertyToID("_GtWetness");
        private static readonly int ShadowToneId = Shader.PropertyToID("_ShadowTone");
        private static readonly int HighlightToneId = Shader.PropertyToID("_HighlightTone");
        private static readonly int SaturationId = Shader.PropertyToID("_Saturation");
        private static readonly int ContrastId = Shader.PropertyToID("_Contrast");
        private static readonly int ExposureId = Shader.PropertyToID("_Exposure");
        private static readonly int BlurPixelsId = Shader.PropertyToID("_BlurPixels");
        private static readonly int FocusBandId = Shader.PropertyToID("_FocusBand");
        private static readonly int BloomId = Shader.PropertyToID("_Bloom");
        private static readonly int BloomThresholdId = Shader.PropertyToID("_BloomThreshold");
        private static readonly int VignetteId = Shader.PropertyToID("_Vignette");
        private static readonly int MoodId = Shader.PropertyToID("_GtMood");
        private static readonly int VertexAoId = Shader.PropertyToID("_GtVertexAO");
        private static readonly int CellVarId = Shader.PropertyToID("_GtCellVar");
        private static readonly int CaveId = Shader.PropertyToID("_GtCave");
        private static readonly int CutRockColorId = Shader.PropertyToID("_GtCutRockColor");
        private static readonly int RoofTintId = Shader.PropertyToID("_GtRoofTint");
        private static readonly int MoodDimId = Shader.PropertyToID("_GtMoodDim");
        private static readonly int DetailAId = Shader.PropertyToID("_GtDetailA");
        private static readonly int DetailBId = Shader.PropertyToID("_GtDetailB");
        private static readonly int DetailCId = Shader.PropertyToID("_GtDetailC");

        // 동굴 진입 후처리·안개 보정(Octopath II / Core Keeper 차가운 암부 대비). PROVISIONAL(확정 아님).
        private const float CaveFogStart = 5.5f;
        private const float CaveFogRange = 18.0f;
        private const float CaveFogAlpha = 0.76f;
        private const float CaveVignette = 0.48f;
        private const float CaveExposureScale = 1.00f;
        private const float CaveRoofAlpha = 0.22f;
        private static readonly Color CaveShadowShift = new(0.88f, 0.94f, 1.08f, 1f);
        private static readonly Color CaveHighlightShift = new(1.06f, 0.99f, 0.90f, 1f);

        // 무드 조명 밝기 배율(그늘, 햇빛). 숲은 수관 그늘이 화면 대부분이라 한 단 밝게 둔다. PROVISIONAL(확정 아님).
        private static readonly Vector2 MoodDimDefault = new(0.58f, 0.76f);
        private static readonly Vector2 MoodDimForest = new(0.72f, 0.86f);
        private static readonly int DappleId = Shader.PropertyToID("_GtDapple");
        private static readonly int ForestGroundId = Shader.PropertyToID("_GtForestGround");
        private static readonly int SnowGroundId = Shader.PropertyToID("_GtSnowGround");
        private float _snowGround;
        private static readonly int DesertGroundId = Shader.PropertyToID("_GtDesertGround");
        private float _desertGround;
        private static readonly int VolcanoGroundId = Shader.PropertyToID("_GtVolcanoGround");
        private float _volcanoGround;
        private static readonly int CrystalGroundId = Shader.PropertyToID("_GtCrystalGround");
        private float _crystalGround;
        private static readonly int MushroomGroundId = Shader.PropertyToID("_GtMushroomGround");
        private float _mushroomGround;
        private static readonly int GrassGroundId = Shader.PropertyToID("_GtGrassGround");
        private float _grassGround;
        private static readonly int HeatId = Shader.PropertyToID("_GtHeat");
        // 숲에서 태양 광선(후처리 빛줄기)을 키우는 배수(비 오는 날은 셰이더가 지운다). PROVISIONAL(확정 아님).
        private const float ForestShaftBoost = 1.8f;
        private float _dapple;
        private Vector2 _moodDim = MoodDimDefault;
        private float _groundDetail;
        private Vector3 _detailA = new(1.55f, 1.55f, 1.0f);
        private Vector3 _detailB = new(0.58f, 0.72f, 0.66f);
        private Vector3 _detailC = new(1.9f, 1.2f, 0.55f);

        // 무드 조명(F12) 후처리: 앞뒤를 더 흐리고(미니어처 느낌), 밝은 곳을 넓게 번지고, 가장자리를 더 어둡게. 기존 값은 셰이더 기본값이다.
        // PROVISIONAL(확정 아님): 모두 시험값이다.
        private const float BaseBlurPixels = 5f;
        private const float BaseFocusBand = 0.16f;
        private const float BaseBloom = 0.30f;
        private const float BaseBloomThreshold = 0.62f;
        private const float MoodBlurPixels = 9f;
        private const float MoodFocusBand = 0.10f;
        private const float MoodBloom = 0.75f;
        private const float MoodBloomThreshold = 0.42f;
        // 디렉터 요청 2026-12-15(재): 가장자리가 너무 어둡다. 0.62 → 0.45(PROVISIONAL, 확정 아님).
        private const float MoodVignette = 0.45f;
        private const float MoodFogScale = 0.8f;
        private const float MoodContrast = 1.08f;

        private readonly GraytailBiomeGrade _current = GraytailBiomeGrade.CreateWorking();
        private readonly GraytailBiomeGrade _mixed = GraytailBiomeGrade.CreateWorking();
        private bool _hasCurrent;
        private Vector2 _shaftDir = Vector2.up;
        private bool _hasShaftDir;

        /// <summary>복셀 정점 AO(모서리·틈 접촉 그림자) 세기(0 = 끔, 1 = 기본). 전후 비교용. PROVISIONAL(확정 아님).</summary>
        public float VertexAo { get; set; } = 1f;

        /// <summary>블록(복셀 칸)별 명도·색조 변주 세기(0 = 끔, 1 = 기본). 전후 비교용. PROVISIONAL(확정 아님).</summary>
        public float CellVariation { get; set; } = 1f;

        /// <summary>안개를 켜고 끈다(비교용). 끄면 지형 셰이더가 안개를 건너뛴다.</summary>
        public bool FogEnabled { get; set; } = true;

        /// <summary>군계 색 보정을 켜고 끈다(비교용). 끄면 초원 값(기존 후처리)을 쓴다.</summary>
        public bool GradeEnabled { get; set; } = true;

        /// <summary>무드 조명(F12) 세기(0 = 기존, 1 = 무드). 지형 셰이더 전역값과 후처리 값이 같이 바뀐다.</summary>
        public float Mood { get; set; }

        /// <summary>동굴 내부 진입 전환 정도(0 = 지상, 1 = 동굴 안). 안개·절단면 색·반투명 지붕·후처리 색온도를 부드럽게 옮긴다.</summary>
        public float CaveAmount { get; set; }

        /// <summary>
        /// 화면 위·아래를 흐리는 틸트시프트(미니어처 느낌). 디렉터 요청(2026-12-13)으로 기본 끔 — 탐험 화면 전체가 또렷하다. 켜면 이전 흐림으로 돌아간다.
        /// </summary>
        public bool TiltShift { get; set; }

        /// <summary>무드 조명 때 바닥 잔무늬(군계별 결·얼룩·강조 도트)를 깔지(전후 비교용). PROVISIONAL(확정 아님).</summary>
        public bool GroundDetail { get; set; } = true;

        /// <summary>무드가 아닐 때의 비네트(시안 v3 기본값).</summary>
        public float BaseVignette { get; set; } = 0.40f;

        /// <summary>시간대 노출 배율(1 = 그대로). 밤에 낮춘다.</summary>
        public float ExposureScale { get; set; } = 1f;

        /// <summary>시간대 채도 배율(1 = 그대로).</summary>
        public float SaturationScale { get; set; } = 1f;

        /// <summary>서 있는 군계 쪽으로 값을 옮기고 전역 안개·후처리 재질에 넣는다.</summary>
        /// <param name="explorer">탐험자(발 위치·면 위쪽).</param>
        /// <param name="biome">서 있는 군계.</param>
        /// <param name="sky">지금 하늘(배경) 색. 안개 색으로 쓴다.</param>
        /// <param name="post">화면 후처리 재질(없으면 안개만).</param>
        /// <param name="blend">이번 프레임에 목표로 옮겨 갈 비율(0~1).</param>
        public void Tick(SlotExplorer explorer, BiomeKind biome, Color sky, Material post, float blend, BiomeKind otherBiome = BiomeKind.Grass, float otherWeight = 0f)
        {
            GraytailBiomeGrade target = GraytailBiomeGrade.For(GradeEnabled ? biome : BiomeKind.Grass);
            if (GradeEnabled && otherWeight > 0f)
            {
                // 경계 가까이서는 이웃 군계 보정을 위치에 따라 미리 섞는다(경계에서 정확히 반반).
                GraytailBiomeGrade.Lerp(target, GraytailBiomeGrade.For(otherBiome), otherWeight, _mixed);
                target = _mixed;
            }

            GraytailBiomeGrade.Lerp(_current, target, _hasCurrent ? blend : 1f, _current);
            _hasCurrent = true;

            float cave = Mathf.Clamp01(CaveAmount);
            float wet = Mathf.Clamp01(Shader.GetGlobalFloat(WetnessId)) * (1f - cave);
            Vector3 feet = explorer.GroundFocus;
            Vector3 up = explorer.SurfaceNormal;
            Color caveVoid = CaveVoidColor(biome);
            Color cutRock = CutRockColor(biome);
            Color roofTint = RoofTintColor(biome);
            if (otherWeight > 0f)
            {
                caveVoid = Color.Lerp(caveVoid, CaveVoidColor(otherBiome), otherWeight);
                cutRock = Color.Lerp(cutRock, CutRockColor(otherBiome), otherWeight);
                roofTint = Color.Lerp(roofTint, RoofTintColor(otherBiome), otherWeight);
            }

            Color outdoorFog = Color.Lerp(sky, RainFogTint, wet * 0.5f);
            Color fogColor = Color.Lerp(outdoorFog, caveVoid, cave);
            // 무드에서는 먼 곳을 하늘색 안개로 밝히면 어두운 바탕이 들뜨므로 안개를 줄이고, 동굴 안에서는 먼 통로가 심층 어둠으로 자연스럽게 잠기게 한다.
            float outdoorFogAlpha = Mathf.Clamp01(_current.FogStrength + (RainFogBoost * wet)) * Mathf.Lerp(1f, MoodFogScale, Mood);
            fogColor.a = Mathf.Lerp(outdoorFogAlpha, CaveFogAlpha, cave);
            // 숲 수관 빛 얼룩: 숲 비율만큼, 동굴 안에서는 끈다. 군계가 바뀌면 서서히 옮겨 간다.
            float forestWeight = (biome == BiomeKind.Forest ? 1f - otherWeight : 0f) + (otherBiome == BiomeKind.Forest ? otherWeight : 0f);
            float dappleTarget = ForestLookSwitch.Enabled ? forestWeight * (1f - cave) : 0f;
            _dapple = Mathf.Lerp(_dapple, dappleTarget, _hasCurrent ? blend : 1f);
            Shader.SetGlobalFloat(DappleId, _dapple);
            Shader.SetGlobalFloat(ForestGroundId, _dapple);
            float snowWeight = (biome == BiomeKind.Snow ? 1f - otherWeight : 0f) + (otherBiome == BiomeKind.Snow ? otherWeight : 0f);
            float snowTarget = SnowLookSwitch.Enabled ? snowWeight * (1f - cave) : 0f;
            _snowGround = Mathf.Lerp(_snowGround, snowTarget, _hasCurrent ? blend : 1f);
            Shader.SetGlobalFloat(SnowGroundId, _snowGround);
            float desertWeight = (biome == BiomeKind.Desert ? 1f - otherWeight : 0f) + (otherBiome == BiomeKind.Desert ? otherWeight : 0f);
            _desertGround = Mathf.Lerp(_desertGround, desertWeight * (1f - cave), _hasCurrent ? blend : 1f);
            Shader.SetGlobalFloat(DesertGroundId, _desertGround);
            Shader.SetGlobalFloat(HeatId, _desertGround * (1f - Mathf.Clamp01(wet * 2f)));
            float volcanoWeight = (biome == BiomeKind.Volcano ? 1f - otherWeight : 0f) + (otherBiome == BiomeKind.Volcano ? otherWeight : 0f);
            _volcanoGround = Mathf.Lerp(_volcanoGround, volcanoWeight * (1f - cave), _hasCurrent ? blend : 1f);
            Shader.SetGlobalFloat(VolcanoGroundId, _volcanoGround);
            float crystalWeight = (biome == BiomeKind.Crystal ? 1f - otherWeight : 0f) + (otherBiome == BiomeKind.Crystal ? otherWeight : 0f);
            _crystalGround = Mathf.Lerp(_crystalGround, crystalWeight * (1f - cave), _hasCurrent ? blend : 1f);
            Shader.SetGlobalFloat(CrystalGroundId, _crystalGround);
            float mushroomWeight = (biome == BiomeKind.Mushroom ? 1f - otherWeight : 0f) + (otherBiome == BiomeKind.Mushroom ? otherWeight : 0f);
            _mushroomGround = Mathf.Lerp(_mushroomGround, mushroomWeight * (1f - cave), _hasCurrent ? blend : 1f);
            Shader.SetGlobalFloat(MushroomGroundId, _mushroomGround);
            float grassWeight = (biome == BiomeKind.Grass ? 1f - otherWeight : 0f) + (otherBiome == BiomeKind.Grass ? otherWeight : 0f);
            _grassGround = Mathf.Lerp(_grassGround, grassWeight * (1f - cave), _hasCurrent ? blend : 1f);
            Shader.SetGlobalFloat(GrassGroundId, _grassGround);
            Shader.SetGlobalFloat(MoodId, Mood);
            Shader.SetGlobalFloat(CaveId, cave);
            Shader.SetGlobalFloat(VertexAoId, VertexAo);
            Shader.SetGlobalFloat(CellVarId, CellVariation);
            Shader.SetGlobalColor(CutRockColorId, new Color(cutRock.r, cutRock.g, cutRock.b, 1f));
            Shader.SetGlobalColor(RoofTintId, new Color(roofTint.r, roofTint.g, roofTint.b, CaveRoofAlpha * cave));
            Vector2 dimTarget = biome == BiomeKind.Forest ? MoodDimForest : MoodDimDefault;
            _moodDim = Vector2.Lerp(_moodDim, dimTarget, _hasCurrent ? blend : 1f);
            float detailBlend = _hasCurrent ? blend : 1f;
            _groundDetail = Mathf.Lerp(_groundDetail, GroundDetail ? 1f : 0f, detailBlend);
            (Vector3 a, Vector3 b, Vector3 c) = DetailTints(biome);
            if (otherWeight > 0f)
            {
                (Vector3 a2, Vector3 b2, Vector3 c2) = DetailTints(otherBiome);
                a = Vector3.Lerp(a, a2, otherWeight);
                b = Vector3.Lerp(b, b2, otherWeight);
                c = Vector3.Lerp(c, c2, otherWeight);
            }

            _detailA = Vector3.Lerp(_detailA, a, detailBlend);
            _detailB = Vector3.Lerp(_detailB, b, detailBlend);
            _detailC = Vector3.Lerp(_detailC, c, detailBlend);
            Shader.SetGlobalVector(DetailAId, _detailA);
            Shader.SetGlobalVector(DetailBId, _detailB);
            Shader.SetGlobalVector(DetailCId, _detailC);
            Shader.SetGlobalVector(MoodDimId, new Vector4(_moodDim.x, _moodDim.y, _groundDetail, 0f));
            Shader.SetGlobalColor(FogColorId, fogColor);
            Shader.SetGlobalVector(FogAnchorId, new Vector4(feet.x, feet.y, feet.z, FogEnabled ? 1f : 0f));
            Shader.SetGlobalVector(FogParamsId, new Vector4(Mathf.Lerp(FogStart, CaveFogStart, cave), Mathf.Lerp(FogRange, CaveFogRange, cave), ValleyFog, ValleyDepth));
            Shader.SetGlobalVector(FogUpId, new Vector4(up.x, up.y, up.z, 0f));

            if (post == null)
            {
                return;
            }

            float effectiveMood = Mathf.Max(Mood, cave * 0.85f);
            Color shadowTone = Color.Lerp(_current.ShadowTone, _current.ShadowTone * CaveShadowShift, cave);
            Color highlightTone = Color.Lerp(_current.HighlightTone, _current.HighlightTone * CaveHighlightShift, cave);
            post.SetColor(ShadowToneId, shadowTone);
            post.SetColor(HighlightToneId, highlightTone);
            post.SetFloat(SaturationId, _current.Saturation * SaturationScale * Mathf.Lerp(1f, RainSaturation, wet));
            post.SetFloat(ContrastId, _current.Contrast * Mathf.Lerp(1f, MoodContrast, effectiveMood));
            post.SetFloat(BlurPixelsId, TiltShift ? Mathf.Lerp(BaseBlurPixels, MoodBlurPixels, Mood) : 0f);
            post.SetFloat(FocusBandId, Mathf.Lerp(BaseFocusBand, MoodFocusBand, Mood));
            post.SetFloat(BloomId, Mathf.Lerp(BaseBloom, MoodBloom, effectiveMood));
            post.SetFloat(BloomThresholdId, Mathf.Lerp(BaseBloomThreshold, MoodBloomThreshold, effectiveMood));
            post.SetFloat(VignetteId, Mathf.Lerp(Mathf.Lerp(BaseVignette, MoodVignette, Mood), CaveVignette, cave));
            post.SetFloat(ExposureId, _current.Exposure * ExposureScale * Mathf.Lerp(1f, CaveExposureScale, cave) * Mathf.Lerp(1f, RainExposure, wet));
        }

        // 군계별 바닥 잔무늬 곱 색: (밝은 결, 짙은 얼룩, 강조 도트). PROVISIONAL(확정 아님).
        private static (Vector3 A, Vector3 B, Vector3 C) DetailTints(BiomeKind biome)
        {
            switch (biome)
            {
                case BiomeKind.Forest: return (new Vector3(1.55f, 1.55f, 1.00f), new Vector3(0.58f, 0.72f, 0.66f), new Vector3(1.90f, 1.20f, 0.55f)); // 풀잎 / 이끼 / 낙엽
                case BiomeKind.Grass: return (new Vector3(1.45f, 1.45f, 0.95f), new Vector3(0.70f, 0.82f, 0.66f), new Vector3(1.70f, 1.35f, 1.45f)); // 풀잎 / 짙은 풀 / 작은 꽃
                case BiomeKind.Lake: return (new Vector3(1.40f, 1.45f, 0.95f), new Vector3(0.64f, 0.80f, 0.80f), new Vector3(1.45f, 1.40f, 1.10f)); // 풀잎 / 젖은 흙 / 조약돌
                case BiomeKind.Snow: return (new Vector3(1.12f, 1.12f, 1.14f), new Vector3(0.92f, 0.94f, 1.0f), new Vector3(0.95f, 0.96f, 1.0f)); // 반짝 눈 / 옅은 푸른 골(얼음 느낌 줄임) / 발자국 그늘
                case BiomeKind.Ice: return (new Vector3(1.22f, 1.26f, 1.32f), new Vector3(0.76f, 0.86f, 1.04f), new Vector3(1.35f, 1.40f, 1.45f)); // 서리결 / 깊은 얼음 / 반짝임
                case BiomeKind.Volcano: return (new Vector3(1.30f, 1.00f, 0.85f), new Vector3(0.58f, 0.56f, 0.60f), new Vector3(2.10f, 0.95f, 0.40f)); // 녹슨 재 / 짙은 재 / 불씨
                case BiomeKind.Desert: return (new Vector3(1.18f, 1.12f, 0.95f), new Vector3(0.95f, 0.87f, 0.77f), new Vector3(1.25f, 1.08f, 0.85f)); // 모래결 / 붉은 모래 / 자갈
                case BiomeKind.Crystal: return (new Vector3(1.20f, 1.10f, 1.35f), new Vector3(0.72f, 0.75f, 0.90f), new Vector3(1.35f, 1.05f, 1.90f)); // 운모결 / 푸른 회색 / 수정 조각
                case BiomeKind.Mushroom: return (new Vector3(1.25f, 1.10f, 1.25f), new Vector3(0.64f, 0.54f, 0.72f), new Vector3(1.50f, 1.35f, 0.95f)); // 균사 / 보라 이끼 / 포자
                default: return (Vector3.one, Vector3.one, Vector3.one);
            }
        }

        /// <summary>군계별 동굴 심층 배경·안개 색(빈 틈이나 먼 통로가 밝은 낮 하늘 대신 심층 어둠으로 잠기게 함). PROVISIONAL(확정 아님).</summary>
        public static Color CaveVoidColor(BiomeKind biome)
        {
            switch (biome)
            {
                case BiomeKind.Desert: return new Color(0.10f, 0.08f, 0.07f, 1f);
                case BiomeKind.Volcano: return new Color(0.09f, 0.07f, 0.08f, 1f);
                case BiomeKind.Crystal: return new Color(0.08f, 0.07f, 0.13f, 1f);
                case BiomeKind.Mushroom: return new Color(0.08f, 0.07f, 0.12f, 1f);
                case BiomeKind.Snow:
                case BiomeKind.Ice: return new Color(0.08f, 0.10f, 0.15f, 1f);
                case BiomeKind.Lake: return new Color(0.07f, 0.10f, 0.13f, 1f);
                default: return new Color(0.07f, 0.09f, 0.11f, 1f);
            }
        }

        // 군계별 절단면·뒷면 채움 암석 색: 감마 보정(1/2.2) 뒤에도 바닥·벽보다 확실히 어두운 심층 단면(sRGB ~0.18~0.22)으로 읽히게 선형 값을 낮춘다. PROVISIONAL(확정 아님).
        private static Color CutRockColor(BiomeKind biome)
        {
            switch (biome)
            {
                case BiomeKind.Desert: return new Color(0.046f, 0.035f, 0.032f, 1f);
                case BiomeKind.Volcano: return new Color(0.032f, 0.028f, 0.036f, 1f);
                case BiomeKind.Crystal: return new Color(0.036f, 0.032f, 0.056f, 1f);
                case BiomeKind.Mushroom: return new Color(0.036f, 0.030f, 0.050f, 1f);
                case BiomeKind.Snow: return new Color(0.038f, 0.046f, 0.064f, 1f);
                case BiomeKind.Ice: return new Color(0.032f, 0.046f, 0.068f, 1f);
                case BiomeKind.Lake: return new Color(0.030f, 0.042f, 0.056f, 1f);
                case BiomeKind.Forest: return new Color(0.030f, 0.040f, 0.036f, 1f);
                default: return new Color(0.034f, 0.040f, 0.044f, 1f);
            }
        }

        // 군계별 외곽 반투명 지붕 실루엣 색. PROVISIONAL(확정 아님).
        private static Color RoofTintColor(BiomeKind biome)
        {
            switch (biome)
            {
                case BiomeKind.Desert: return new Color(0.52f, 0.44f, 0.35f, 1f); // PROVISIONAL(확정 아님): 사막 그늘을 밝게
                case BiomeKind.Volcano: return new Color(0.22f, 0.18f, 0.19f, 1f);
                case BiomeKind.Crystal: return new Color(0.25f, 0.21f, 0.36f, 1f);
                case BiomeKind.Mushroom: return new Color(0.25f, 0.19f, 0.31f, 1f);
                case BiomeKind.Snow: return new Color(0.36f, 0.38f, 0.43f, 1f); // PROVISIONAL(확정 아님): 푸른 그늘을 약하게
                case BiomeKind.Ice: return new Color(0.22f, 0.32f, 0.44f, 1f);
                case BiomeKind.Lake: return new Color(0.20f, 0.28f, 0.33f, 1f);
                case BiomeKind.Forest: return new Color(0.19f, 0.26f, 0.21f, 1f);
                default: return new Color(0.22f, 0.28f, 0.23f, 1f);
            }
        }

        /// <summary>안개를 끈다(탐험 밖, 다른 시안).</summary>
        public void Disable()
        {
            _hasCurrent = false;
            _hasShaftDir = false;
            _dapple = 0f;
            Shader.SetGlobalFloat(DappleId, 0f);
            Shader.SetGlobalFloat(ForestGroundId, 0f);
            _snowGround = 0f;
            Shader.SetGlobalFloat(SnowGroundId, 0f);
            _desertGround = 0f;
            Shader.SetGlobalFloat(DesertGroundId, 0f);
            _volcanoGround = 0f;
            Shader.SetGlobalFloat(VolcanoGroundId, 0f);
            _crystalGround = 0f;
            Shader.SetGlobalFloat(CrystalGroundId, 0f);
            _mushroomGround = 0f;
            Shader.SetGlobalFloat(MushroomGroundId, 0f);
            _grassGround = 0f;
            Shader.SetGlobalFloat(GrassGroundId, 0f);
            Shader.SetGlobalFloat(HeatId, 0f);
            CaveAmount = 0f;
            Shader.SetGlobalVector(FogAnchorId, Vector4.zero);
            Shader.SetGlobalFloat(MoodId, 0f);
            Shader.SetGlobalFloat(CaveId, 0f);
            Shader.SetGlobalColor(CutRockColorId, Color.clear);
            Shader.SetGlobalColor(RoofTintId, Color.clear);
            Shader.SetGlobalVector(SunDirId, Vector4.zero);
        }

        /// <summary>
        /// 하늘 그라데이션(안개 색의 해 방향 산란)과 태양 광선(후처리 빛줄기)에 해를 넣는다. 시간대가 해 색·세기·고도를 정한다.
        /// 해가 낮을수록(노을) 강하고, 밤(해 세기 작음)에는 거의 없다. 비는 셰이더가 <c>_GtWetness</c> 로 지운다.
        /// PROVISIONAL(확정 아님): 세기 계수는 시험값이다.
        /// </summary>
        /// <param name="camera">화면 방향 계산에 쓰는 카메라(없으면 끈다).</param>
        /// <param name="towardSun">월드에서 해가 있는 쪽 방향(해 빛이 오는 반대).</param>
        /// <param name="sunColor">해 색(시간대 색조가 곱해진 값).</param>
        /// <param name="sunScale">시간대의 해 세기 배율(<see cref="TimeOfDayLook.SunScale"/>).</param>
        /// <param name="sunElevation">해 높이(도).</param>
        /// <param name="post">화면 후처리 재질(없으면 하늘 그라데이션만).</param>
        public void SetSun(Camera camera, Vector3 towardSun, Color sunColor, float sunScale, float sunElevation, Material post)
        {
            // 밤(0.14)은 거의 0, 낮(1)은 1. 낮은 해일수록 한 단 강하다. 동굴 안에서는 지상 태양 광선·산란을 줄인다.
            float outdoor = 1f - Mathf.Clamp01(CaveAmount);
            float day = Mathf.Clamp01((sunScale - 0.25f) / 0.65f);
            float low = 1f + (Mathf.Clamp01((30f - sunElevation) / 30f) * 0.6f);
            float strength = day * low * SunGlowScale * outdoor;
            Shader.SetGlobalVector(SunDirId, new Vector4(towardSun.x, towardSun.y, towardSun.z, strength));
            Shader.SetGlobalColor(SunColorId, sunColor);
            if (post == null)
            {
                return;
            }

            Vector2 screen = Vector2.up;
            if (camera != null)
            {
                Transform t = camera.transform;
                screen = new Vector2(Vector3.Dot(towardSun, t.right), Vector3.Dot(towardSun, t.up));
                screen = screen.sqrMagnitude < 0.0004f ? Vector2.up : screen.normalized;
            }

            // 해 방향·카메라가 조금씩 움직여도 줄기가 떨리지 않게 화면상 방향을 천천히 따라가게 한다.
            _shaftDir = _hasShaftDir ? Vector2.Lerp(_shaftDir, screen, 1f - Mathf.Exp(-2f * Time.unscaledDeltaTime)) : screen;
            _hasShaftDir = true;
            Vector2 shaftDir = _shaftDir.sqrMagnitude < 0.0004f ? screen : _shaftDir.normalized;
            post.SetVector(ShaftId, new Vector4(shaftDir.x, shaftDir.y, day * low * ShaftScale * outdoor * (1f + ((ForestShaftBoost - 1f) * _dapple)), ShaftSpeed));
            post.SetColor(ShaftColorId, sunColor);
        }
    }
}
