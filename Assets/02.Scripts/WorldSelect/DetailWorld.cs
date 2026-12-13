using System;
using System.Collections.Generic;
using CUBE.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 상세 지면(<see cref="DetailSurface"/>)을 블록 1개 = 1 단위의 메시로 그린다. 캐릭터 주변 구획만 만들고 멀어지면 지운다.
    /// 나무·꽃·작은 바위는 원본 지형 위치로 정해 슬롯과 함께 움직인다. 좌표는 면 좌표 (u, h, v) 이고 h 가 위다.
    /// </summary>
    public sealed partial class DetailWorld : IDisposable
    {
        // PROVISIONAL(확정 아님): 배치·색 수치는 모두 시험용이다(색은 DioramaTestView 의 파스텔 팔레트).
        private const int ChunkSize = 16;

        /// <summary>상세 지면의 해상도 배율. 블록 한 변이 큐브 칸의 1/Refine 이다(디렉터 요청 2026-12-09: 블록을 더 작게, 화면 스케일은 유지).</summary>
        public const int Refine = SlotScale.DetailRefine;

        /// <summary>블록 한 변의 월드 길이.</summary>
        public const float BlockSize = SlotScale.BlockSize;

        /// <summary>나무·장식·캐릭터의 한 단위가 차지하는 월드 길이(이전 PropScale 2 × 블록 1 = 2). 화면 스케일의 기준이다.</summary>
        public const float PropWorld = 2f;

        /// <summary>나무·장식 한 단위가 차지하는 블록 수.</summary>
        public const int PropScale = (int)(PropWorld * Refine);
        // PROVISIONAL(확정 아님): 숲 나무 군락 밀집 배치를 위한 격자(12 상세 블록 = 6m, 줄기 2m → 최소 통로 2m 확보).
        private const int TreeGrid = 3 * PropScale;
        // 충돌용 줄기 높이(블록). 수관은 걷는 데 막지 않는다.
        private const int TrunkHeight = 3;
        // 나무 복셀은 지형 블록과 같은 크기이고, 줄기는 2x2 복셀이다.
        private const int TrunkVoxels = 2;
        // PROVISIONAL: 나무를 키우는 배율(디렉터 요청 2026-12-09). 나무 복셀 하나가 지형 블록 TreeScale 칸을 차지한다.
        private const int TreeScale = 2;
        private const int EdgeCliff = 6 * Refine;

        // PROVISIONAL(확정 아님): 모서리 띠 옆벽의 최대 깊이와 면 경계 쪽 벽 깊이(블록).
        private const int BandWallDepth = 8;
        private const int BandSeamWall = 2;
        // 지면 윗면 아래 이 블록 수까지의 옆면은 흙, 더 깊으면 돌.
        private const int SoilDepth = 3 * Refine;

        private const int Grass = 0;
        private const int Rock = 3;
        private const int Dirt = 6;
        private const int Leaf = 9;
        private const int Wood = 12;
        private const int Stone = 15;
        private const int Flower = 16;
        private const int FlowerCount = 4;

        // 지대별 땅 색(명도 3단), 잎 색(명도 3단), 버섯, 눈. 번호는 아래 팔레트 순서와 같다.
        private const int GrassForest = 20;
        private const int GrassFlowerField = 23;
        private const int GrassBoulder = 26;
        private const int GrassAutumn = 29;
        private const int GrassBlossom = 32;
        private const int LeafPine = 35;
        private const int LeafAutumn = 38;
        private const int LeafBlossom = 41;
        private const int MushroomCap = 44;
        private const int MushroomStem = 45;
        private const int Snow = 46;
        // 굴 바닥·벽(명도 3단)과 걷어낸 단면.
        private const int CaveFloor = 49;
        private const int CaveWall = 52;
        private const int CutCap = 55;
        // 나무 그림자가 드리운 땅(명도 3단).
        private const int TreeShadow = 56;
        // 굴 입구 둘레 표시(주황 테두리 3단). 구멍은 실제 복셀로 파여 그려지므로 칠하지 않는다. 입구까지 면과 나란한 거리(월드 칸) 기준. PROVISIONAL(확정 아님).
        private const int MouthRing = 59;
        // 횃불 막대·불꽃(불꽃은 스스로 빛난다).
        private const int TorchWood = 62;
        private const int TorchFlame = 63;
        // 9군계 프로토타입 지면·그림자(군계당 3단 = 64~90, 설원·빙판 그림자 3단 = 91~93, 동굴 투명 지붕 = 94, 호수 수면·물가 = 95~97).
        private const int BiomeSurfaceBase = 64;
        private const int SnowTreeShadow = BiomeSurfaceBase + (BiomeMap.BiomeCount * 3);
        private const int RoofGhost = SnowTreeShadow + 3;
        private const int WaterShallow = RoofGhost + 1;
        private const int WaterDeep = WaterShallow + 1;
        private const int ShoreSand = WaterDeep + 1;
        // 군계 지표 구역(SurfaceZone) 전용 색: 수레길·신설·매끈한 얼음·물틈·눈가루 테두리·용암 홈·굳은 용암·사구 미끄럼면·광맥·갓 선반·징검길 돌. PROVISIONAL(확정 아님).
        private const int ZoneBase = ShoreSand + 1;
        private const int ZoneLava = ZoneBase + 5;
        private const int ZoneLavaCrust = ZoneBase + 6;
        private const int ZoneColorCount = 11;
        // 비교용 초원 한 구간 전용 파스텔 KUBIKOS 머티리얼 슬롯(풀 3단, 나무 그림자 3단, 흙 3단, 돌 1단). 기본 탐험에서는 미사용.
        // 군계 전용 소품·대형 오브젝트 색(PropBase..)과 군계별 지층 색(StratumBase..: 군계마다 BiomePalette.StratumCount 개)이 그 뒤에 온다.
        private const int StratumBase = PropBase + PropColorCount;
        private const int CompGrass = StratumBase + (BiomeMap.BiomeCount * BiomePalette.StratumCount);
        private const int CompTreeShadow = CompGrass + 3;
        private const int CompDirt = CompTreeShadow + 3;
        private const int CompStone = CompDirt + 3;
        // 초원 시안 v2 전용(Meadow): 풀 처마 옆면, 나무껍질, 잎, 바위(각 3단). CompDirt..CompGrassSide+2 는 옆면 칸당 타일 UV 를 쓴다.
        private const int CompGrassSide = CompStone + 1;
        private const int CompBark = CompGrassSide + 3;
        private const int CompLeaf = CompBark + 3;
        private const int CompRock = CompLeaf + 3;
        // 넓은 바닥의 밝은 무늬(화산재·모암 자갈, 3단). 바닥 텍스처를 밝히고 큰 얼룩 물들임을 끈 것이다.
        private const int CompPale = CompRock + 3;
        private const int TotalPaletteCount = CompPale + 3;
        // 시안 v3 는 군계마다 시안 재질(CompGrass 이후 전부) 한 벌을 따로 쓴다. 군계 b 의 색 번호 = 시안 색 번호 + (b + 1) * CompCount.
        private const int CompCount = TotalPaletteCount - CompGrass;
        private const int ExtendedPaletteCount = TotalPaletteCount + (CompCount * BiomeMap.BiomeCount);
        // PROVISIONAL(확정 아님): 횃불은 굴 벽 면 약 1/TorchSpacing 에 꽂고, 가장 가까운 TorchLightCount 개만 실제로 비춘다(블록 단위).
        private const int TorchSpacing = 48;
        private const int TorchLightCount = 6;
        private const float TorchLightRange = 26f * BlockSize;
        private const float TorchSearchRange = 70f * BlockSize;
        private const float TorchLightIntensity = 5f;
        // PROVISIONAL(확정 아님): 지하에서는 햇빛·주변광을 이만큼으로 줄여 횃불이 보이게 한다.
        private const float UndergroundSunScale = 0.35f;
        private static readonly Color UndergroundAmbient = new(0.20f, 0.20f, 0.26f);
        private static readonly Color TorchColor = new(1f, 0.62f, 0.25f);
        private const int MouthRingRadius = 6;
        // 입구 둘레 이 거리(월드 칸) 안의 열은 지면 아래 빈칸까지 실제 복셀로 그려 구덩이·경사가 보이게 한다. PROVISIONAL(확정 아님).
        private const int MouthPitRadius = 14;
        // PROVISIONAL(확정 아님): 그림자는 나무 밑동에서 화면 앞쪽(카메라 쪽)으로 이만큼 밀리고, 종류별 반지름을 쓴다.
        private const float ShadowShift = 0.8f * Refine;

        // PROVISIONAL(확정 아님): 지면(지하에서는 통로 바닥) 아래로 그리는 깊이(블록). 더 깊은 곳은 어둠이다.
        private const int DrawDepth = 18 * Refine;

        private static readonly Color[] Palette =
        {
            new(0.66f, 0.84f, 0.52f), new(0.60f, 0.80f, 0.50f), new(0.70f, 0.86f, 0.56f),
            new(0.82f, 0.80f, 0.88f), new(0.78f, 0.77f, 0.86f), new(0.86f, 0.84f, 0.92f),
            new(0.64f, 0.47f, 0.33f), new(0.60f, 0.43f, 0.30f), new(0.68f, 0.51f, 0.36f),
            new(0.45f, 0.74f, 0.50f), new(0.50f, 0.78f, 0.54f), new(0.42f, 0.70f, 0.48f),
            new(0.66f, 0.50f, 0.40f), new(0.60f, 0.45f, 0.36f), new(0.60f, 0.45f, 0.36f),
            new(0.56f, 0.54f, 0.62f),
            new(1f, 0.72f, 0.82f), new(1f, 0.93f, 0.62f), new(0.98f, 0.98f, 1f), new(0.80f, 0.74f, 1f),
            new(0.52f, 0.74f, 0.46f), new(0.48f, 0.70f, 0.44f), new(0.56f, 0.78f, 0.50f),
            new(0.78f, 0.90f, 0.60f), new(0.74f, 0.88f, 0.58f), new(0.82f, 0.93f, 0.64f),
            new(0.68f, 0.76f, 0.56f), new(0.64f, 0.72f, 0.54f), new(0.72f, 0.80f, 0.60f),
            new(0.80f, 0.80f, 0.50f), new(0.76f, 0.76f, 0.46f), new(0.84f, 0.84f, 0.54f),
            new(0.72f, 0.88f, 0.70f), new(0.68f, 0.85f, 0.67f), new(0.76f, 0.91f, 0.73f),
            new(0.30f, 0.58f, 0.46f), new(0.34f, 0.62f, 0.48f), new(0.27f, 0.54f, 0.43f),
            new(0.96f, 0.62f, 0.30f), new(0.92f, 0.48f, 0.28f), new(0.98f, 0.74f, 0.36f),
            new(1.00f, 0.76f, 0.84f), new(0.98f, 0.70f, 0.80f), new(1.00f, 0.82f, 0.88f),
            new(0.92f, 0.36f, 0.38f), new(0.97f, 0.93f, 0.82f),
            new(0.97f, 0.98f, 1.00f), new(0.93f, 0.95f, 0.99f), new(1.00f, 1.00f, 1.00f),
            new(0.60f, 0.59f, 0.58f), new(0.56f, 0.55f, 0.54f), new(0.64f, 0.63f, 0.62f),
            new(0.44f, 0.44f, 0.46f), new(0.41f, 0.41f, 0.43f), new(0.47f, 0.47f, 0.49f),
            new(0.52f, 0.52f, 0.53f),
            new(0.36f, 0.52f, 0.36f), new(0.33f, 0.49f, 0.34f), new(0.39f, 0.55f, 0.38f),
            new(1.00f, 0.55f, 0.12f), new(0.96f, 0.50f, 0.10f), new(1.00f, 0.62f, 0.20f),
            new(0.45f, 0.30f, 0.16f), new(1.00f, 0.78f, 0.30f),
        };

        private static readonly Vector3Int[] Sides =
        {
            new(1, 0, 0), new(-1, 0, 0), new(0, 0, 1), new(0, 0, -1),
        };

        private static readonly Vector3Int[] Directions =
        {
            new(1, 0, 0), new(-1, 0, 0), new(0, 1, 0), new(0, -1, 0), new(0, 0, 1), new(0, 0, -1),
        };

        private readonly DetailSurface _surface;
        private readonly FaceFrame _faceFrame;
        private readonly Transform _root;
        private Material[] _materials = new Material[TotalPaletteCount];
        private readonly Material[][] _biomeSets = new Material[BiomeMap.BiomeCount][];
        private readonly Dictionary<Vector2Int, GameObject> _chunks = new();
        private readonly Dictionary<Vector2Int, int> _signatures = new();
        private readonly List<Vector2Int> _pending = new();
        private readonly Dictionary<Vector2Int, PlacedTree?> _trees = new();
        private readonly DetailScatter _scatter;
        private readonly BiomeMap _biomes;
        private readonly int _coarseSlotSize;
        private readonly List<Vector2Int> _stale = new();
        private readonly MeshBuilder _builder = new(ExtendedPaletteCount);
        private readonly List<int> _usedColors = new();
        private readonly Dictionary<Vector2Int, List<Vector3>> _torches = new();
        private readonly List<Vector3> _torchBuffer = new();
        private readonly Vector3[] _nearestTorch = new Vector3[TorchLightCount];
        private readonly float[] _nearestDistance = new float[TorchLightCount];
        private Light[] _torchLights;
        private float _torchClock;
        private Light _sun;
        private Color _savedAmbient;
        private float _savedSunIntensity;
        private bool _dimmed;

        public DetailWorld(Transform parent, DetailSurface surface, DetailScatter scatter, BiomeMap biomes = null)
        {
            _surface = surface;
            _faceFrame = FaceFrame.ForNormal(surface.FaceNormal, surface.Width);
            _scatter = scatter;
            _biomes = biomes;
            _coarseSlotSize = Mathf.Max(1, surface.SlotWidth / Refine);
            _root = new GameObject("DetailWorld").transform;
            _root.SetParent(parent, false);

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            for (int i = 0; i < TotalPaletteCount; i++)
            {
                Color c;
                if (i < Palette.Length)
                {
                    c = Palette[i];
                }
                else if (i < SnowTreeShadow)
                {
                    int rel = i - BiomeSurfaceBase;
                    c = BiomePalette.DetailTier((BiomeKind)(rel / 3), rel % 3);
                }
                else if (i < RoofGhost)
                {
                    int shade = i - SnowTreeShadow;
                    c = Color.Lerp(new Color(0.68f, 0.73f, 0.85f), new Color(0.74f, 0.79f, 0.90f), shade * 0.5f);
                }
                else if (i == RoofGhost)
                {
                    // 디렉터 요청(2026-12-10): 동굴 진입 시 실제 지형을 깎아 없애지 않고 반투명 지붕으로 유지한다. PROVISIONAL.
                    c = new Color(0.58f, 0.68f, 0.62f, 0.24f);
                }
                else if (i == WaterShallow)
                {
                    // 호수 얕은 물가(연옥색, PROVISIONAL).
                    c = new Color(0.44f, 0.82f, 0.84f, 1f);
                }
                else if (i == WaterDeep)
                {
                    // 호수 깊은 수면(청회색, PROVISIONAL).
                    c = new Color(0.22f, 0.50f, 0.68f, 1f);
                }
                else if (i == ShoreSand)
                {
                    // 호수 기슭 자갈·모래(PROVISIONAL).
                    c = new Color(0.79f, 0.76f, 0.62f, 1f);
                }
                else if (i >= ZoneBase && i < ZoneBase + ZoneColorCount)
                {
                    c = ZonePaletteColor(i - ZoneBase);
                }
                else if (i >= PropBase && i < StratumBase)
                {
                    c = PropColorValue((PropColor)(i - PropBase));
                }
                else if (i >= StratumBase && i < CompGrass)
                {
                    int stratum = i - StratumBase;
                    c = BiomePalette.Stratum((BiomeKind)(stratum / BiomePalette.StratumCount), stratum % BiomePalette.StratumCount);
                }
                else
                {
                    // 비교용 초원 시안 슬롯: SetComparisonOverride 호출 시 파스텔 텍스처와 명암 틴트가 설정된다.
                    c = Color.white;
                }

                var material = new Material(shader);
                material.SetColor("_BaseColor", c);
                material.SetFloat("_Smoothness", 0f);
                material.SetFloat("_Metallic", 0f);
                // 양면: 굴 속에서는 걷어낸 지붕 사이로 안쪽(뒷면)이 보이는 곳이 있어, 뒷면을 컬링하면 하늘색 구멍이 난다(캡처로 확인).
                material.SetFloat("_Cull", 0f);
                if (i == RoofGhost)
                {
                    material.SetFloat("_Surface", 1f);
                    material.SetFloat("_Blend", 0f);
                    material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                    material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                    material.SetInt("_ZWrite", 0);
                    material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                    material.renderQueue = (int)RenderQueue.Transparent;
                }
                else if (i == ZoneLava)
                {
                    material.EnableKeyword("_EMISSION");
                    material.SetColor("_EmissionColor", c * 0.8f);
                }
                else if (i == TorchFlame)
                {
                    material.EnableKeyword("_EMISSION");
                    material.SetColor("_EmissionColor", c * 2.5f);
                }
                else if (IsEmissiveProp(i))
                {
                    material.EnableKeyword("_EMISSION");
                    material.SetColor("_EmissionColor", c * 0.4f);
                }
                else if (i >= StratumBase && i < CompGrass && (i - StratumBase) == ((int)BiomeKind.Volcano * BiomePalette.StratumCount) + 4)
                {
                    // 화산 심층 열맥: 절삭면 속 마그마가 은은히 빛난다.
                    material.EnableKeyword("_EMISSION");
                    material.SetColor("_EmissionColor", c * 0.9f);
                }

                _materials[i] = material;
            }
        }

        // 충돌 메시를 만드는 동안만 true: 지붕 걷어내기·지하 기준 높이를 무시하고 실제 복셀 위치(정규 좌표)로 만든다.
        private bool _collisionMode;
        private CaveMap _cave;
        private CaveCutaway _cutaway;
        private bool _caveChanged;
        private GrasslandComparisonOverride _comparisonOverride;

        /// <summary>비교용 초원 한 구간에 파스텔 재질·촘촘한 단차 시안을 적용한다. null 이면 원래 표시로 복원한다.</summary>
        public void SetComparisonOverride(GrasslandComparisonOverride comparison)
        {
            _comparisonOverride = comparison;
            SwapGrainMaterials(comparison);
            _trees.Clear();
            ClearAllBillboards();
            _surface.HeightFilter = BuildHeightFilter(comparison);
            if (comparison != null)
            {
                ApplyComparisonMaterials(comparison);
                if (comparison.Graytail)
                {
                    ApplyMacroPatches(_materials, comparison.LookBiome);
                    ApplyZoneMacroPatches();
                }

                if (comparison.Graytail && comparison.BiomeLooks != null)
                {
                    Material[] baseMaterials = _materials;
                    for (int b = 0; b < _biomeSets.Length && b < comparison.BiomeLooks.Length; b++)
                    {
                        BiomeLookSet look = comparison.BiomeLooks[b];
                        if (look == null)
                        {
                            continue;
                        }

                        if (_biomeSets[b] == null)
                        {
                            var set = new Material[TotalPaletteCount];
                            for (int i = 0; i < TotalPaletteCount; i++)
                            {
                                set[i] = i < CompGrass ? baseMaterials[i] : new Material(baseMaterials[i]);
                            }

                            _biomeSets[b] = set;
                        }

                        _materials = _biomeSets[b];
                        ApplyComparisonMaterials(comparison.ForBiome(look));
                        for (int i = 0; i < 3; i++)
                        {
                            _materials[CompPale + i].SetColor("_BaseColor", PaleTint((BiomeKind)b) * (0.97f + (i * 0.03f)));
                        }

                        ApplyMacroPatches(_materials, (BiomeKind)b);
                    }

                    _materials = baseMaterials;
                }
            }

            foreach (Vector2Int key in _chunks.Keys)
            {
                _signatures[key] = -1;
            }
        }

        // 밝은 무늬의 물들임. 화산재는 바닥의 붉은 기를 빼고, 모암 자갈은 조금만 밝힌다.
        private static Color PaleTint(BiomeKind biome)
        {
            return biome == BiomeKind.Volcano ? new Color(0.98f, 1.28f, 1.34f) : new Color(1.17f, 1.17f, 1.15f);
        }

        // 지금 _materials 에 비교 시안 재질을 설정한다.
        private void ApplyComparisonMaterials(GrasslandComparisonOverride comparison)
        {
            Shader targetShader = comparison.CustomShader != null
                ? comparison.CustomShader
                : Shader.Find("Universal Render Pipeline/Lit");
            float voxelStep = comparison.FinerSteps ? 0.5f * BlockSize : BlockSize;
            Color[] tierTints = { new(0.96f, 0.96f, 0.96f), Color.white, new(1.04f, 1.04f, 1.04f) };
            Color[] shadowTints = { new(0.75f, 0.80f, 0.77f), new(0.78f, 0.83f, 0.80f), new(0.81f, 0.86f, 0.83f) };
            Color[] dirtTints = { new(0.94f, 0.94f, 0.94f), Color.white, new(1.05f, 1.05f, 1.05f) };
            for (int i = 0; i < 3; i++)
            {
                ConfigureComparisonMaterial(_materials[CompGrass + i], targetShader, comparison.GrassTexture, tierTints[i], voxelStep, comparison.BaseWorldHeight);
                ConfigureComparisonMaterial(_materials[CompTreeShadow + i], targetShader, comparison.GrassTexture, shadowTints[i], voxelStep, comparison.BaseWorldHeight);
                ConfigureComparisonMaterial(_materials[CompPale + i], targetShader, comparison.GrassTexture, tierTints[i], voxelStep, comparison.BaseWorldHeight);
                ConfigureComparisonMaterial(_materials[CompDirt + i], targetShader, comparison.DirtTexture, dirtTints[i], voxelStep, comparison.BaseWorldHeight);
            }

            ConfigureComparisonMaterial(_materials[CompStone], targetShader, comparison.StoneTexture, Color.white, voxelStep, comparison.BaseWorldHeight);
            if (comparison.Meadow)
            {
                ConfigureMeadowMaterials(comparison, targetShader, tierTints, dirtTints);
            }

            if (comparison.Graytail)
            {
                ConfigureGraytailMaterials(comparison);
            }
        }

        // 시안 v3 가 열마다 그 열 군계의 재질을 쓰도록 색 번호를 고르는 쪽(MeshBuilder.ColorOffset)과 짝을 이룬다.
        private Material ResolveMaterial(int color)
        {
            if (color < TotalPaletteCount)
            {
                return _materials[color];
            }

            int group = (color - CompGrass) / CompCount;
            int local = CompGrass + ((color - CompGrass) % CompCount);
            Material[] set = group - 1 < _biomeSets.Length ? _biomeSets[group - 1] : null;
            return (set ?? _materials)[local];
        }

        private static void ConfigureComparisonMaterial(
            Material material,
            Shader shader,
            Texture2D texture,
            Color tint,
            float voxelStep,
            float baseWorldHeight)
        {
            if (shader != null && material.shader != shader)
            {
                material.shader = shader;
            }

            material.SetTexture("_BaseMap", texture);
            material.SetTextureScale("_BaseMap", Vector2.one);
            material.SetTextureOffset("_BaseMap", Vector2.zero);
            material.SetColor("_BaseColor", tint);
            ResetColorToShaderDefault(material, "_HighlightTint");
            ResetColorToShaderDefault(material, "_ShadowTint");
            ResetToShaderDefault(material, "_EdgeHighlight");
            ResetToShaderDefault(material, "_SideOverhangAO");
            ResetToShaderDefault(material, "_SideBottomAO");
            material.SetFloat("_Smoothness", 0f);
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_SpecularHighlights", 0f);
            material.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            material.SetFloat("_VoxelStep", voxelStep);
            material.SetFloat("_BaseHeight", baseWorldHeight);
        }

        private static void ResetColorToShaderDefault(Material material, string property)
        {
            Shader shader = material.shader;
            int index = shader.FindPropertyIndex(property);
            if (index >= 0)
            {
                material.SetColor(property, shader.GetPropertyDefaultVectorValue(index));
            }
        }

        // 시안 v2 가 바꾼 값이 다음 시안(차분한 디오라마 등)에 남지 않게 셰이더 기본값으로 되돌린다.
        private static void ResetToShaderDefault(Material material, string property)
        {
            Shader shader = material.shader;
            int index = shader.FindPropertyIndex(property);
            if (index >= 0)
            {
                material.SetFloat(property, shader.GetPropertyDefaultFloatValue(index));
            }
        }

        /// <summary>지하에 있을 때 캐릭터에서 걸어 닿는 통로 지도. 상자 보임 판정에만 쓰고 그리기에는 쓰지 않는다.</summary>
        public CaveMap Cave
        {
            get => _cave;
            set => _cave = value;
        }

        /// <summary>지하에서 지붕을 걷어내는 설정. null 이면 실제 지형을 그대로 그린다.</summary>
        public CaveCutaway Cutaway
        {
            get => _cutaway;
            set
            {
                _caveChanged |= _cutaway != value;
                if (value != null && _cutaway == null)
                {
                    _gridReference = value.Feet;
                }

                _cutaway = value;
            }
        }

        // 지하에서 쓰는 공통 기준 높이. 지상은 칸을 열마다 자기 지면에 붙여(곡면이 이어지게) 그리는데, 굴 속의 실제 복셀은
        // 이웃 열끼리 같은 높이가 같은 곳에 놓여야 벽·바닥이 맞물린다. 걷어내기가 켜진 동안 모든 열이 이 기준을 함께 쓴다.
        private int _gridReference;

        public bool Visible
        {
            set => _root.gameObject.SetActive(value);
        }

        /// <summary>면 좌표(블록) → 월드 위치. 면의 가운데가 x·z 원점이다.</summary>
        public Vector3 ToPosition(float u, float h, float v)
        {
            if (_cutaway != null && !_collisionMode)
            {
                // WorldPosition 은 (h - 그 열의 지면 높이)를 법선 방향으로 잰다. 지면 높이를 더해 상쇄하면 (h - 공통 기준)이 된다.
                h += _surface.HeightAt(Mathf.FloorToInt(u), Mathf.FloorToInt(v)) - _gridReference;
            }

            SurfaceVector3 position = _surface.WorldPosition(u, h, v);
            return new Vector3(position.X * BlockSize, position.Y * BlockSize, position.Z * BlockSize);
        }

        private MeshBasis BasisAt(float u, float v)
        {
            SurfaceVector3 sampled = _surface.SurfaceNormalAt(u, v);
            Vector3 up = new Vector3(sampled.X, sampled.Y, sampled.Z).normalized;
            Vector3 right = Vector3.ProjectOnPlane(ToVector(_faceFrame.Right), up).normalized;
            Vector3 forward = Vector3.Cross(right, up).normalized;
            if (Vector3.Dot(forward, ToVector(_faceFrame.Forward)) < 0f)
            {
                right = -right;
                forward = -forward;
            }

            return new MeshBasis(right, up, forward);
        }

        private static Vector3 ToVector(Int3 value)
        {
            return new Vector3(value.X, value.Y, value.Z);
        }

        /// <summary>보행용: 지형 복셀이거나 나무 줄기인가.</summary>
        public bool IsSolid(Int3 cell)
        {
            int height = _surface.HeightAt(cell.X, cell.Z);
            return _surface.IsSolid(cell)
                || (cell.Y >= height && cell.Y < height + (TrunkHeight * TreeScale) && IsTrunk(cell.X, cell.Z));
        }

        public bool IsTrunk(int u, int v)
        {
            PlacedTree? tree = TreeIn(new Vector2Int(u / TreeGrid, v / TreeGrid));
            return tree.HasValue
                && (uint)(u - tree.Value.Position.x) < TrunkVoxels * TreeScale
                && (uint)(v - tree.Value.Position.y) < TrunkVoxels * TreeScale;
        }

        /// <summary>(u, v) 주변 반경 안의 구획을 만들고 멀리 있는 구획을 지운다.</summary>
        /// <param name="budget">이번에 새로 만들 최대 구획 수.</param>
        /// <param name="maxMilliseconds">0 보다 크면 이 시간을 넘긴 뒤에는 구획을 더 만들지 않는다(최소 1개는 만든다). 남은 구획은 다음 호출이 이어서 만든다.</param>
        public void Stream(float u, float v, float radius, int budget, float maxMilliseconds = 0f)
        {
            int last = (_surface.Width - 1) / ChunkSize;
            int minU = Mathf.Max(0, Mathf.FloorToInt((u - radius) / ChunkSize));
            int maxU = Mathf.Min(last, Mathf.FloorToInt((u + radius) / ChunkSize));
            int minV = Mathf.Max(0, Mathf.FloorToInt((v - radius) / ChunkSize));
            int maxV = Mathf.Min(last, Mathf.FloorToInt((v + radius) / ChunkSize));
            // 지하 지도가 바뀌면 모양이 달라지는 구획만 다시 만들 대상으로 표시한다.
            if (_caveChanged)
            {
                _caveChanged = false;
                _stale.Clear();
                foreach (Vector2Int key in _chunks.Keys)
                {
                    if (_signatures[key] != SignatureOf(key))
                    {
                        _stale.Add(key);
                    }
                }

                foreach (Vector2Int key in _stale)
                {
                    _signatures[key] = -1;
                }
            }

            // 새 구획과 모양이 달라진 구획을 캐릭터에서 가까운 순서로 만든다.
            _pending.Clear();
            for (int x = minU; x <= maxU; x++)
            {
                for (int z = minV; z <= maxV; z++)
                {
                    var key = new Vector2Int(x, z);
                    if (!_chunks.ContainsKey(key) || _signatures[key] == -1)
                    {
                        _pending.Add(key);
                    }
                }
            }

            if (_pending.Count > 1)
            {
                var center = new Vector2((u / ChunkSize) - 0.5f, (v / ChunkSize) - 0.5f);
                _pending.Sort((a, b) => (a - center).sqrMagnitude.CompareTo((b - center).sqrMagnitude));
            }

            long startTicks = System.Diagnostics.Stopwatch.GetTimestamp();
            long limitTicks = (long)(maxMilliseconds * System.Diagnostics.Stopwatch.Frequency / 1000f);
            for (int i = 0; i < _pending.Count && i < budget; i++)
            {
                if (i > 0 && limitTicks > 0 && System.Diagnostics.Stopwatch.GetTimestamp() - startTicks >= limitTicks)
                {
                    break;
                }

                Vector2Int key = _pending[i];
                _chunks.TryGetValue(key, out GameObject existing);
                _chunks[key] = BuildChunk(key, existing);
                _signatures[key] = SignatureOf(key);
            }

            _stale.Clear();
            float keep = radius + (ChunkSize * 2);
            foreach (Vector2Int key in _chunks.Keys)
            {
                float centerU = (key.x + 0.5f) * ChunkSize;
                float centerV = (key.y + 0.5f) * ChunkSize;
                // 굴 지도가 바뀌어 낡았는데 다시 만들 범위 밖인 구획은 지붕이 덮인 채 남아 굴을 가리므로 지운다(범위에 들면 새로 만든다).
                bool outOfRange = key.x < minU || key.x > maxU || key.y < minV || key.y > maxV;
                if (Mathf.Abs(centerU - u) > keep || Mathf.Abs(centerV - v) > keep || (outOfRange && _signatures[key] == -1))
                {
                    _stale.Add(key);
                }
            }

            foreach (Vector2Int key in _stale)
            {
                DestroyChunk(_chunks[key]);
                _chunks.Remove(key);
                _signatures.Remove(key);
                _torches.Remove(key);
                DestroyBillboards(key);
            }
        }

        /// <summary>
        /// 지하에 있으면 햇빛·주변광을 줄이고 가까운 횃불 몇 개에 실제 불빛을 건다. 매 프레임 불러도 된다.
        /// </summary>
        /// <param name="playerLocal">캐릭터 위치(상세 월드 좌표).</param>
        public void UpdateUnderground(Vector3 playerLocal, float deltaTime)
        {
            bool underground = _cutaway != null;
            SetUndergroundLighting(underground);
            if (!underground)
            {
                if (_torchLights != null && _torchLights[0].enabled)
                {
                    foreach (Light torchLight in _torchLights)
                    {
                        torchLight.enabled = false;
                    }
                }

                return;
            }

            _torchClock -= deltaTime;
            if (_torchClock > 0f)
            {
                return;
            }

            _torchClock = 0.2f;
            if (_torchLights == null)
            {
                _torchLights = new Light[TorchLightCount];
                for (int i = 0; i < TorchLightCount; i++)
                {
                    var holder = new GameObject($"TorchLight {i}");
                    holder.transform.SetParent(_root, false);
                    Light torchLight = holder.AddComponent<Light>();
                    torchLight.type = LightType.Point;
                    torchLight.color = TorchColor;
                    torchLight.range = TorchLightRange;
                    torchLight.intensity = TorchLightIntensity;
                    torchLight.shadows = LightShadows.None;
                    torchLight.enabled = false;
                    _torchLights[i] = torchLight;
                }
            }

            int found = 0;
            float limit = TorchSearchRange * TorchSearchRange;
            foreach (List<Vector3> list in _torches.Values)
            {
                foreach (Vector3 position in list)
                {
                    float distance = (position - playerLocal).sqrMagnitude;
                    if (distance > limit)
                    {
                        continue;
                    }

                    // 가까운 순서로 TorchLightCount 개만 남긴다(작은 배열 삽입 정렬).
                    int slot = found < TorchLightCount ? found : TorchLightCount - 1;
                    if (found >= TorchLightCount && distance >= _nearestDistance[slot])
                    {
                        continue;
                    }

                    if (found < TorchLightCount)
                    {
                        found++;
                    }

                    while (slot > 0 && _nearestDistance[slot - 1] > distance)
                    {
                        _nearestDistance[slot] = _nearestDistance[slot - 1];
                        _nearestTorch[slot] = _nearestTorch[slot - 1];
                        slot--;
                    }

                    _nearestDistance[slot] = distance;
                    _nearestTorch[slot] = position;
                }
            }

            for (int i = 0; i < TorchLightCount; i++)
            {
                _torchLights[i].enabled = i < found;
                if (i < found)
                {
                    _torchLights[i].transform.localPosition = _nearestTorch[i];
                }
            }
        }

        private void SetUndergroundLighting(bool underground)
        {
            if (underground == _dimmed)
            {
                return;
            }

            if (underground)
            {
                _sun = RenderSettings.sun;
                if (_sun == null)
                {
                    foreach (Light candidate in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
                    {
                        if (candidate.type == LightType.Directional)
                        {
                            _sun = candidate;
                            break;
                        }
                    }
                }

                _savedAmbient = RenderSettings.ambientLight;
                RenderSettings.ambientLight = UndergroundAmbient;
                if (_sun != null)
                {
                    _savedSunIntensity = _sun.intensity;
                    _sun.intensity = _savedSunIntensity * UndergroundSunScale;
                }
            }
            else
            {
                RenderSettings.ambientLight = _savedAmbient;
                if (_sun != null)
                {
                    _sun.intensity = _savedSunIntensity;
                }
            }

            _dimmed = underground;
        }

        public void Dispose()
        {
            ClearAllBillboards();
            ClearCollision();
            SetUndergroundLighting(false);
            foreach (GameObject chunk in _chunks.Values)
            {
                DestroyChunk(chunk);
            }

            _chunks.Clear();
            ReleaseGrainMaterials();
            foreach (Material material in _materials)
            {
                UnityEngine.Object.Destroy(material);
            }

            UnityEngine.Object.Destroy(_root.gameObject);
        }

        private static void DestroyChunk(GameObject chunk)
        {
            UnityEngine.Object.Destroy(chunk.GetComponent<MeshFilter>().sharedMesh);
            UnityEngine.Object.Destroy(chunk);
        }

        private static int Hash(Int3 value, int salt)
        {
            unchecked
            {
                uint hash = ((uint)value.X * 73856093u) ^ ((uint)value.Y * 19349663u) ^ ((uint)value.Z * 83492791u) ^ ((uint)salt * 2654435761u);
                hash ^= hash >> 13;
                hash *= 0x85EBCA6Bu;
                hash ^= hash >> 16;
                return (int)(hash & 0x7fffffffu);
            }
        }

        private readonly struct PlacedTree
        {
            public PlacedTree(Vector2Int position, TreeKind kind, Biome biome)
            {
                Position = position;
                Kind = kind;
                Biome = biome;
            }

            public Vector2Int Position { get; }

            public TreeKind Kind { get; }

            public Biome Biome { get; }
        }

        // 격자 한 칸에 나무가 있으면 그 줄기 열. 지대가 종류와 밀도를 정하고, 평평한 땅에만 선다.
        private PlacedTree? TreeIn(Vector2Int grid)
        {
            if (_trees.TryGetValue(grid, out PlacedTree? cached))
            {
                return cached;
            }

            PlacedTree? tree = null;
            int centerU = (grid.x * TreeGrid) + (TreeGrid / 2);
            int centerV = (grid.y * TreeGrid) + (TreeGrid / 2);
            if (centerU < _surface.Width - (3 * PropScale) && centerV < _surface.Width - (3 * PropScale))
            {
                int hash = Hash(_surface.SourceColumn(centerU, centerV), 1);
                int jitterStep = Mathf.Max(1, PropScale / 2);
                int u = centerU + ((((hash >> 8) % 3) - 1) * jitterStep);
                int v = centerV + ((((hash >> 16) % 3) - 1) * jitterStep);
                int height = _surface.HeightAt(u, v);
                bool walkableGround = height > 0 && height <= _surface.RockHeight && !_surface.IsWaterAt(u, v);
                // 시안 v3 의 두툼한 절벽 단에서는 줄기 발치가 단 경계에 걸쳐 공중에 뜨지 않게 거의 평평한 땅만 쓴다.
                int footTolerance = _comparisonOverride != null && _comparisonOverride.Terrace != null
                    && _comparisonOverride.ContainsOnFace(_surface.FaceNormal, u, v) ? 1 : PropScale;
                for (int du = 0; du < PropScale && walkableGround; du++)
                {
                    for (int dv = 0; dv < PropScale && walkableGround; dv++)
                    {
                        walkableGround = Mathf.Abs(_surface.HeightAt(u + du, v + dv) - height) <= footTolerance
                            && !_surface.IsWaterAt(u + du, v + dv);
                    }
                }

                if (walkableGround)
                {
                    Int3 source = _surface.SourceColumn(u, v);
                    Biome scatterBiome = _scatter.BiomeAt(source);
                    TreeKind kind;
                    if (_biomes != null)
                    {
                        BiomeKind slotBiome = SlotBiomeAt(source);
                        kind = _scatter.TreeAt(source, slotBiome, _surface.ZoneAt(u, v), _surface.CoverPlaceAt(u, v));
                    }
                    else
                    {
                        kind = _scatter.TreeAt(source, scatterBiome);
                    }

                    if (kind != TreeKind.None)
                    {
                        tree = new PlacedTree(new Vector2Int(u, v), kind, scatterBiome);
                    }
                }
            }

            _trees[grid] = tree;
            return tree;
        }

        // existing 이 있으면 그 오브젝트와 메시를 비워 다시 채운다(오브젝트·메시를 새로 만들고 지우지 않아 쓰레기가 적다).
        private GameObject BuildChunk(Vector2Int key, GameObject existing = null)
        {
            MeshBuilder builder = _builder;
            builder.Clear();
            builder.UvScale = 1f / Mathf.Max(0.25f, _comparisonOverride != null ? _comparisonOverride.TileWorldSize : 4f);
            builder.BlockUvFirst = _comparisonOverride != null && _comparisonOverride.Meadow ? CompDirt : -1;
            builder.BlockUvLast = CompGrassSide + 2;
            builder.UseSecondUv = _comparisonOverride != null && _comparisonOverride.Graytail;
            _billboardBuffer.Clear();
            _fadeTreeBuffer.Clear();
            _fadeTreeGroupBuffer.Clear();
            _torchBuffer.Clear();
            int firstU = key.x * ChunkSize;
            int firstV = key.y * ChunkSize;
            var voxels = new ChunkVoxels(this, firstU, firstV);
            BeginPlaces();
            bool perBiome = _comparisonOverride != null && _comparisonOverride.Graytail && _comparisonOverride.BiomeLooks != null;
            for (int u = firstU; u < Mathf.Min(firstU + ChunkSize, _surface.Width); u++)
            {
                for (int v = firstV; v < Mathf.Min(firstV + ChunkSize, _surface.Width); v++)
                {
                    if (perBiome)
                    {
                        // 열이 속한 군계의 재질·빌보드로 그린다: 슬롯 경계 양쪽이 서 있는 곳과 무관하게 같은 룩이다.
                        BiomeKind columnBiome = SlotBiomeAt(_surface.SourceColumn(u, v));
                        builder.ColorOffset = (1 + (int)columnBiome) * CompCount;
                        MeadowBillboardSprites.Look = columnBiome;
                    }

                    AddColumn(builder, voxels, u, v);
                    if (_comparisonOverride != null && _comparisonOverride.Meadow)
                    {
                        AddMeadowClusters(builder, u, v);
                    }

                    PlacedTree? tree = TreeIn(new Vector2Int(u / TreeGrid, v / TreeGrid));
                    if (tree.HasValue && tree.Value.Position == new Vector2Int(u, v)
                        && HeightShown(u, v) == _surface.HeightAt(u, v))
                    {
                        AddTree(builder, u, v);
                    }
                }
            }

            builder.ColorOffset = 0;
            if (perBiome)
            {
                MeadowBillboardSprites.Look = _comparisonOverride.LookBiome;
            }

            if (_torchBuffer.Count > 0)
            {
                _torches[key] = new List<Vector3>(_torchBuffer);
            }
            else
            {
                _torches.Remove(key);
            }

            GameObject chunk = existing;
            MeshFilter filter;
            MeshRenderer renderer;
            if (chunk == null)
            {
                chunk = new GameObject($"Chunk {key.x},{key.y}");
                chunk.transform.SetParent(_root, false);
                filter = chunk.AddComponent<MeshFilter>();
                filter.sharedMesh = new Mesh { name = "DetailChunk", indexFormat = IndexFormat.UInt32 };
                renderer = chunk.AddComponent<MeshRenderer>();
            }
            else
            {
                filter = chunk.GetComponent<MeshFilter>();
                renderer = chunk.GetComponent<MeshRenderer>();
            }

            builder.Build(filter.sharedMesh, _usedColors);
            var materials = new Material[_usedColors.Count];
            for (int i = 0; i < _usedColors.Count; i++)
            {
                materials[i] = ResolveMaterial(_usedColors[i]);
            }

            renderer.sharedMaterials = materials;
            SyncBillboards(key);
            return chunk;
        }

        // 원본 지형 칸이 속한 슬롯(큰 면에 노출된 작은 큐브 면)의 군계. 큐브 중심에서 바깥 표면으로 비춘 면의 슬롯을 읽는다.
        private BiomeKind SlotBiomeAt(Int3 source)
        {
            return _biomes == null ? BiomeKind.Grass : _surface.Terrain.BiomeAt(source, _biomes);
        }

        private bool IsGrassBiome(Int3 source)
        {
            return SlotBiomeAt(source) == BiomeKind.Grass;
        }

        // 시안 재질을 입히는 군계의 열인가(기본 초원, 시안 v3 는 서 있는 군계).
        private bool IsLookBiome(Int3 source)
        {
            if (_comparisonOverride != null && _comparisonOverride.BiomeLooks != null)
            {
                return true;
            }

            BiomeKind look = _comparisonOverride != null ? _comparisonOverride.LookBiome : BiomeKind.Grass;
            return SlotBiomeAt(source) == look;
        }

        private static Color ZonePaletteColor(int index)
        {
            switch (index)
            {
                case 0: return new Color(0.72f, 0.58f, 0.36f);    // 초원 수레길(맨흙)
                case 1: return new Color(0.80f, 0.86f, 0.96f);    // 설원 깊은 신설
                case 2: return new Color(0.62f, 0.86f, 0.96f);    // 빙판 매끈한 얼음
                case 3: return new Color(0.07f, 0.16f, 0.30f);    // 빙판 물틈
                case 4: return new Color(0.96f, 0.98f, 1.00f);    // 눈가루 테두리
                case 5: return new Color(1.00f, 0.42f, 0.10f);    // 용암 홈(발광)
                case 6: return new Color(0.10f, 0.09f, 0.11f);    // 비로 굳은 용암 껍질
                case 7: return new Color(0.88f, 0.70f, 0.42f);    // 사구 미끄럼면
                case 8: return new Color(0.66f, 0.50f, 0.92f);    // 수정 광맥
                case 9: return new Color(0.78f, 0.40f, 0.70f);    // 갓 선반
                default: return new Color(0.70f, 0.68f, 0.62f);   // 징검길 돌
            }
        }

        /// <summary>비가 오면 용암 홈이 검은 껍질로 굳는다(발광 끄기). 구역 재질은 모든 군계가 공유하므로 지금 보는 곳 날씨로 켜고 끈다.</summary>
        public void SetLavaCooled(bool cooled)
        {
            Material lava = _materials[ZoneLava];
            Color c = cooled ? ZonePaletteColor(6) : ZonePaletteColor(5);
            lava.SetColor("_BaseColor", c);
            if (cooled)
            {
                lava.DisableKeyword("_EMISSION");
            }
            else
            {
                lava.EnableKeyword("_EMISSION");
                lava.SetColor("_EmissionColor", c * 0.8f);
            }
        }

        // 구역에 따른 윗면 색 번호. 구역 색이 없으면 -1.
        private int ZoneTopColor(int u, int v, int waterDepth)
        {
            SurfaceZone zone = _surface.ZoneAt(u, v);
            switch (zone)
            {
                case SurfaceZone.CartPath: return ZoneBase;
                case SurfaceZone.DeepSnow: return ToneColor(u, v, zone, waterDepth, ZoneBase + 1);
                case SurfaceZone.SmoothIce: return ToneColor(u, v, zone, waterDepth, ZoneBase + 2);
                case SurfaceZone.Crevasse: return ZoneBase + 3;
                case SurfaceZone.FrostRim: return ZoneBase + 4;
                case SurfaceZone.LavaGroove: return ZoneLava;
                case SurfaceZone.DuneSlip: return ToneColor(u, v, zone, waterDepth, ZoneBase + 7);
                case SurfaceZone.CrystalVein: return ZoneBase + 8;
                case SurfaceZone.CapShelf: return ZoneBase + 9;
                case SurfaceZone.ShallowWater:
                    if (_biomes != null && SlotBiomeAt(_surface.SourceColumn(u, v)) != BiomeKind.Lake)
                    {
                        // 초원·숲 연못: 밝은 호수 여울색 대신 가장자리는 물결빛, 가운데는 한 단 짙은 물빛.
                        return PC(waterDepth <= 1 ? PropColor.WaterRipple : PropColor.WaterShelf);
                    }

                    return _surface.Terrain.IsCausewayStoneAt(_surface.SourceColumn(u, v)) ? ZoneBase + 10 : WaterShallow;
                case SurfaceZone.DeepWater: return waterDepth > 0 ? ToneColor(u, v, zone, waterDepth, WaterDeep) : -1;
                default: return -1;
            }
        }

        private int SurfaceColorFor(Int3 source, Biome scatterBiome, bool inShadow)
        {
            if (_biomes == null)
            {
                return inShadow ? TreeShadow : GrassOf(scatterBiome);
            }

            BiomeKind slotBiome = SlotBiomeAt(source);
            if (slotBiome == BiomeKind.Grass)
            {
                return inShadow ? TreeShadow : GrassOf(scatterBiome);
            }

            if (inShadow)
            {
                if (slotBiome == BiomeKind.Snow || slotBiome == BiomeKind.Ice)
                {
                    return SnowTreeShadow;
                }

                // 초록 그림자를 용암·사막·수정 땅에 깔지 않는다: 숲만 초록 그림자, 나머지는 땅색 그대로.
                if (slotBiome != BiomeKind.Forest)
                {
                    return BiomeSurfaceBase + ((int)slotBiome * 3);
                }

                return TreeShadow;
            }

            return BiomeSurfaceBase + ((int)slotBiome * 3);
        }

        private static int GrassOf(Biome biome)
        {
            switch (biome)
            {
                case Biome.Forest:
                    return GrassForest;
                case Biome.FlowerField:
                    return GrassFlowerField;
                case Biome.BoulderField:
                    return GrassBoulder;
                case Biome.Autumn:
                    return GrassAutumn;
                case Biome.Blossom:
                    return GrassBlossom;
                default:
                    return Grass;
            }
        }

        private static int LeafOf(Biome biome, TreeKind kind)
        {
            switch (kind)
            {
                case TreeKind.Pine:
                    return LeafPine;
                case TreeKind.Autumn:
                    return LeafAutumn;
                case TreeKind.Blossom:
                    return LeafBlossom;
                default:
                    return Leaf;
            }
        }

        private int HeightShown(int u, int v)
        {
            int height = _surface.HeightAt(u, v);
            return _cutaway == null || _collisionMode ? height : _cutaway.ClipAt(u, v, height);
        }

        private int SignatureOf(Vector2Int key)
        {
            if (_cutaway == null)
            {
                return 0;
            }

            int signature = 17;
            for (int u = (key.x * ChunkSize) - 1; u <= (key.x + 1) * ChunkSize; u++)
            {
                for (int v = (key.y * ChunkSize) - 1; v <= (key.y + 1) * ChunkSize; v++)
                {
                    signature = unchecked((signature * 31) + HeightShown(u, v));
                }
            }

            return signature & 0x7fffffff;
        }

        // 비교용 초원 한 구간(3번 시안): 같은 언덕 높이와 큰 형태를 유지하면서 경사·절벽 턱을 2x2 폭·반칸 높이 단차로 쪼갠다.
        // RoundedSurface 의 연속 지면 높이(ToPosition, normalOffset=0)를 반칸(0.5블록 = 0.25 월드 단위) 격자로 양자화해
        // 구멍·이중 오프셋 없이 능선과 경사 턱에 촘촘한 계단을 만든다. PROVISIONAL(확정 아님).
        private void AddFinerComparisonColumn(MeshBuilder builder, int u, int v, int height, int surfaceColor)
        {
            MeshBasis basis = BasisAt(u + 0.5f, v + 0.5f);
            var subSize = new Vector3(0.5f, 0.5f, 0.5f);
            float stepWorld = 0.5f * BlockSize;
            int soilHalfDepth = SoilDepth * 2;
            int baseSu = u * 2;
            int baseSv = v * 2;

            for (int du = 0; du < 2; du++)
            {
                for (int dv = 0; dv < 2; dv++)
                {
                    int su = baseSu + du;
                    int sv = baseSv + dv;
                    int topStep = SubColumnStepIndex(su, sv, out Vector3 topPoint);
                    Vector3 topCenter = topPoint - (basis.Up * (stepWorld * 0.5f));
                    builder.AddFace(topCenter, subSize, Vector3Int.up, surfaceColor + (Mathf.Abs(topStep) % 3), basis);

                    foreach (Vector3Int side in Sides)
                    {
                        int nSu = su + side.x;
                        int nSv = sv + side.z;
                        int neighborStep = (uint)nSu >= (uint)(_surface.Width * 2) || (uint)nSv >= (uint)(_surface.Width * 2)
                            ? topStep - (EdgeCliff * 2)
                            : SubColumnStepIndex(nSu, nSv, out _);
                        int minStep = Mathf.Max(neighborStep, topStep - (EdgeCliff * 2));
                        for (int step = topStep - 1; step >= minStep; step--)
                        {
                            int depthSteps = topStep - 1 - step;
                            int color = depthSteps < soilHalfDepth
                                ? CompDirt + (Mathf.Abs(step / 2) % 3)
                                : CompStone;
                            float dropWorld = (topStep - step - 0.5f) * stepWorld;
                            Vector3 sideCenter = topPoint - (basis.Up * dropWorld);
                            builder.AddFace(sideCenter, subSize, side, color, basis);
                        }
                    }
                }
            }
        }

        // 세밀한 2x2 부열 (su, sv) 의 연속 지면 높이를 반칸(0.5블록 = 0.25 월드 단위) 단차 격자로 양자화한다.
        private int SubColumnStepIndex(int su, int sv, out Vector3 quantizedTop)
        {
            int u = su >> 1;
            int v = sv >> 1;
            float fu = u + 0.25f + ((su & 1) * 0.5f);
            float fv = v + 0.25f + ((sv & 1) * 0.5f);
            int columnHeight = _surface.HeightAt(u, v);
            // normalOffset = 0 으로 호출하면 RoundedSurface.GroundPoint(fu, fv) 의 연속 지면 좌표를 그대로 얻는다.
            Vector3 raw = ToPosition(fu, columnHeight, fv);
            float stepWorld = 0.5f * BlockSize;
            MeshBasis basis = BasisAt(fu, fv);
            float alongUp = Vector3.Dot(raw, basis.Up);
            int stepIndex = Mathf.RoundToInt(alongUp / stepWorld);
            float delta = (stepIndex * stepWorld) - alongUp;
            quantizedTop = raw + (basis.Up * delta);
            return stepIndex;
        }

        // 둥근 모서리 띠의 열: 복셀 열 높이는 투영 때문에 수백 블록씩 달라 그대로 쌓으면 기둥·구멍이 생긴다.
        // 윗면을 곡면 지면 위에 놓고, 옆벽은 이웃 열과의 실제 곡면 높이 차이만큼만 그린다.
        private void AddBandColumn(MeshBuilder builder, int u, int v)
        {
            int height = _surface.HeightAt(u, v);
            Int3 source = _surface.SourceColumn(u, v);
            Biome biome = _scatter.BiomeAt(source);

            // 화산 고지대는 눈 대신 재가 덮는다. 바위도 바닥과 같은 현무암이라 소품을 받는다.
            bool volcano = _biomes != null && SlotBiomeAt(source) == BiomeKind.Volcano;
            int snow = volcano ? PC(PropColor.AshCap) : Snow;
            bool rocky = height > _surface.RockHeight;
            int above = height - _surface.Width;
            int everest = _surface.MaxHeight - _surface.Width - 1;
            bool snowy = above > everest * 55 / 100;
            int waterDepth = _surface.WaterDepthAt(u, v);
            // 연못 물가는 모래톱이 아니라 젖은 풀땅이다(모래 기슭은 호수 면만).
            bool isShore = waterDepth == 0 && _surface.IsShoreAt(u, v) && (_biomes == null || SlotBiomeAt(source) == BiomeKind.Lake);
            int surfaceColor = MouthColorAt(u, v) is int mouth
                ? mouth
                : snowy ? snow : rocky ? Rock : SurfaceColorFor(source, biome, InTreeShadow(u, v));

            var drops = new int[Sides.Length];
            int depth = 1;
            for (int i = 0; i < Sides.Length; i++)
            {
                bool outside = (uint)(u + Sides[i].x) >= _surface.Width || (uint)(v + Sides[i].z) >= _surface.Width;
                drops[i] = outside ? BandSeamWall : Mathf.Min(_surface.GroundDrop(u, v, u + Sides[i].x, v + Sides[i].z), BandWallDepth);
                depth = Mathf.Max(depth, drops[i]);
            }

            MeshBasis basis = BasisAt(u + 0.5f, v + 0.5f);
            var cubeSize = new Vector3(_surface.GroundSpacing(u, v, 1, 0), 1f, _surface.GroundSpacing(u, v, 0, 1));
            for (int k = 0; k < depth; k++)
            {
                int h = height - 1 - k;
                Vector3 center = ToPosition(u + 0.5f, h + 0.5f, v + 0.5f);
                if (k == 0)
                {
                    int zoneColor = ZoneTopColor(u, v, waterDepth);
                    int topColor = zoneColor >= 0 ? zoneColor
                        : waterDepth > 0 ? (waterDepth <= 2 ? WaterShallow : WaterDeep)
                        : isShore ? ShoreSand
                        : surfaceColor + (height % 3);
                    builder.AddFace(center, cubeSize, Vector3Int.up, topColor, basis);
                }

                for (int i = 0; i < Sides.Length; i++)
                {
                    if (k >= drops[i])
                    {
                        continue;
                    }

                    int color = snowy ? snow + Shade(u, h, v)
                        : rocky ? Rock + Shade(u, h, v)
                        : _biomes != null ? StratumColor(SlotBiomeAt(source), k, h)
                        : k < SoilDepth ? Dirt + (h % 3)
                        : Stone;
                    builder.AddFace(center, cubeSize, Sides[i], color, basis);
                }
            }

            if ((!rocky || volcano) && !IsTrunk(u, v))
            {
                AddDecoration(builder, u, v, height, source, biome);
            }
        }

        private void AddColumn(MeshBuilder builder, ChunkVoxels voxels, int u, int v)
        {
            if (_surface.IsInEdgeBand(u + 0.5f, v + 0.5f))
            {
                AddBandColumn(builder, u, v);
                return;
            }

            // 지하 화면에서는 지붕을 걷어낸 열이라 실제 지면(HeightAt)보다 낮게 그린다.
            int height = voxels.TopAt(u, v);
            if (height == 0)
            {
                return; // 공기 여백(고체가 없는 열)
            }

            bool clipped = height < _surface.HeightAt(u, v);
            Int3 source = _surface.SourceColumn(u, v);
            Biome biome = _scatter.BiomeAt(source);
            BiomeKind columnBiome = _biomes == null ? BiomeKind.Grass : SlotBiomeAt(source);
            // 화산 고지대는 눈 대신 재가 덮는다. 바위도 바닥과 같은 현무암이라 소품을 받는다.
            bool volcano = columnBiome == BiomeKind.Volcano;
            int snow = volcano ? PC(PropColor.AshCap) : Snow;
            // 큐브 화면과 같은 기준: 높이 솟은 능선 꼭대기만 바위다.
            bool rocky = height > _surface.RockHeight;
            int above = height - _surface.Width;
            int everest = _surface.MaxHeight - _surface.Width - 1;
            bool snowy = above > everest * 55 / 100;
            int waterDepth = _surface.WaterDepthAt(u, v);
            bool pondShore = waterDepth == 0 && columnBiome != BiomeKind.Lake && _surface.IsShoreAt(u, v);
            bool isShore = waterDepth == 0 && !pondShore && _surface.IsShoreAt(u, v);
            int surfaceColor = MouthColorAt(u, v) is int mouth
                ? mouth
                : snowy ? snow : rocky ? Rock : SurfaceColorFor(source, biome, InTreeShadow(u, v));

            bool useComparison = _comparisonOverride != null
                && _comparisonOverride.ContainsOnFace(_surface.FaceNormal, u, v)
                && IsLookBiome(source)
                && !clipped
                && (volcano || (!snowy && !rocky))
                && MouthColorAt(u, v) == null;
            if (useComparison)
            {
                // 장소 규칙을 쓰는 초원은 그늘을 셰이더가 흙·낙엽으로 섞으므로 각진 그림자 색을 쓰지 않는다.
                surfaceColor = pondShore || (!UsePlaces(u, v, source) && InTreeShadow(u, v)) ? CompTreeShadow : CompGrass;
                if (surfaceColor == CompGrass)
                {
                    surfaceColor = TexturedToneColor(u, v, _surface.ZoneAt(u, v), volcano && snowy, surfaceColor);
                }

                snowy = false;
                rocky = false;
                if (_comparisonOverride.FinerSteps)
                {
                    AddFinerComparisonColumn(builder, u, v, height, surfaceColor);
                    if (height >= _surface.GroundFloor && !IsTrunk(u, v))
                    {
                        AddDecoration(builder, u, v, height, source, biome);
                    }

                    return;
                }
            }

            bool graytailColumn = useComparison && _comparisonOverride.Graytail;
            bool ledgeColumn = graytailColumn && UseLedges && !clipped && UsePlaces(u, v, source);

            // 그리는 깊이 아래까지 뚫린 곳은 어두운 바닥으로 막아 하늘이 비치지 않게 한다.
            if (!voxels.IsSolid(u, voxels.Low, v) && voxels.Low < height)
            {
                builder.AddFace(ToPosition(u + 0.5f, voxels.Low - 0.5f, v + 0.5f), Vector3.one, Vector3Int.up, CutCap, BasisAt(u + 0.5f, v + 0.5f));
            }

            // 면이 생길 수 있는 높이만 훑는다: 열 아래는 모두 고체라 이웃 열의 그릴 높이 아래에는 옆면이 없다.
            // 한 칸 더 낮추는 이유: 열 맨 위 고체 칸의 윗면과 이웃의 경계가 걸리지 않게 한다.
            int first = Mathf.Min(Mathf.Min(height, height - EdgeCliff), voxels.LowestOpenAt(u, v));
            foreach (Vector3Int side in Sides)
            {
                int nextU = u + side.x;
                int nextV = v + side.z;
                bool outside = (uint)nextU >= _surface.Width || (uint)nextV >= _surface.Width;
                first = Mathf.Min(first, outside ? height - EdgeCliff : Mathf.Min(voxels.TopAt(nextU, nextV), voxels.LowestOpenAt(nextU, nextV)));
            }

            // 실제 복셀을 읽는 열(걷어낸 열·입구 둘레)은 굴 벽이 보이므로 흙 띠는 실제 지면 아래에서 센다.
            bool readsVoxels = clipped || voxels.LowestOpenAt(u, v) != int.MaxValue;
            int realTop = _surface.HeightAt(u, v);
            MeshBasis columnBasis = BasisAt(u + 0.5f, v + 0.5f);

            // 디렉터 요청(2026-12-10): 동굴 진입 시 실제 지형을 깎아 없애지 않고, 지붕 윗면을 반투명 재질로 남겨 지형 윤곽을 유지한다.
            if (clipped && realTop > height)
            {
                Vector3 ghostCenter = ToPosition(u + 0.5f, realTop - 0.5f, v + 0.5f);
                builder.AddFace(ghostCenter, Vector3.one, Vector3Int.up, RoofGhost, columnBasis);
            }
            for (int h = Mathf.Max(voxels.Low, first - 1); h < voxels.High; h++)
            {
                if (!voxels.IsSolid(u, h, v))
                {
                    continue;
                }

                // 곡면 좌표 변환(ToPosition ≈ 3µs)은 면이 실제로 생기는 칸에서만 한다.
                bool hasCenter = false;
                Vector3 center = default;
                if (!voxels.IsSolid(u, h + 1, v))
                {
                    center = ToPosition(u + 0.5f, h + 0.5f, v + 0.5f);
                    hasCenter = true;
                    // 윗면 명암은 무작위가 아니라 높이 단계로 정한다: 한 칸 오르는 곳마다 색이 바뀌어 디딜 면이 보인다.
                    // 걷어낸 열의 맨 위는 위가 실제로 고체면 단면(CutCap), 빈칸이면 통로 바닥이다.
                    int top = voxels.IsCut(u, h + 1, v) ? CutCap
                        : h == height - 1 && height >= _surface.GroundFloor && !clipped
                            ? (ZoneTopColor(u, v, waterDepth) is int zc && zc >= 0 ? zc
                                : waterDepth > 0 ? (waterDepth <= 2 ? WaterShallow : WaterDeep)
                                : isShore ? ShoreSand
                                : surfaceColor + (height % 3))
                        : CaveFloor + (h % 3);
                    if (graytailColumn && h == height - 1 && !clipped)
                    {
                        builder.Info = TopFaceInfo(voxels, u, v, height, columnBasis);
                        if (UsePlaces(u, v, source))
                        {
                            SetPlaceCorners(builder, u, v);
                        }
                    }

                    builder.AddFace(center, Vector3.one, Vector3Int.up, top, columnBasis);
                }

                foreach (Vector3Int side in Sides)
                {
                    int nextU = u + side.x;
                    int nextV = v + side.z;
                    bool outside = (uint)nextU >= _surface.Width || (uint)nextV >= _surface.Width;
                    bool open = outside ? h >= height - EdgeCliff : !voxels.IsSolid(nextU, h, nextV);
                    if (!open)
                    {
                        continue;
                    }

                    // 옆면은 풀색을 쓰지 않는다: 바로 아래가 흙, 깊게 드러난 곳은 돌이다. 이웃이 걷어낸 칸이면 단면 색이다.
                    int color = snowy ? snow + Shade(u, h, v)
                        : h < _surface.GroundFloor || (readsVoxels && h < realTop - SoilDepth) ? CaveWall + (h % 3)
                        : rocky ? Rock + Shade(u, h, v)
                        : useComparison && _comparisonOverride.Meadow && realTop - 1 - h == 0 ? CompGrassSide + (h % 3)
                        : !useComparison && _biomes != null ? StratumColor(columnBiome, realTop - 1 - h, h)
                        : realTop - 1 - h < SoilDepth ? (useComparison ? CompDirt : Dirt) + (h % 3)
                        : useComparison ? CompStone : Stone;
                    if (!hasCenter)
                    {
                        center = ToPosition(u + 0.5f, h + 0.5f, v + 0.5f);
                        hasCenter = true;
                    }

                    if (graytailColumn && !outside && !clipped)
                    {
                        builder.Info = new Vector2(realTop - 1 - h, Mathf.Max(0, h - voxels.TopAt(nextU, nextV)));
                    }

                    if (ledgeColumn && !outside && color >= CompGrass)
                    {
                        SetLedgeWall(builder, u, v, side, realTop - 1 - h);
                    }

                    builder.AddFace(center, Vector3.one, side, color, columnBasis);
                    if (readsVoxels && h < realTop - (3 * Refine))
                    {
                        TryAddTorch(builder, voxels, u, h, v, side, columnBasis);
                    }
                }
            }

            // 곡면 보정 벽은 걷어낸 열에도 필요하다: 멀리 둥근 면에서는 높이가 다른 이웃 사이에 실틈이 생겨 하늘이 비친다(마젠타 배경 캡처로 확인).
            AddMissingWalls(builder, voxels, u, v, height, rocky, snowy, clipped, useComparison, ledgeColumn);

            // 깊은 물(수심 3+) 위에는 떠 있는 수련·솟은 바위만 놓는다(DetailScatter.Cover). 징검길 위는 비운다.
            if (clipped || (rocky && !volcano) || height < _surface.GroundFloor || IsTrunk(u, v)
                || (waterDepth > 2 && _surface.ZoneAt(u, v) != SurfaceZone.DeepWater))
            {
                return;
            }

            AddCausewayStone(builder, u, v, height);
            AddDecoration(builder, u, v, height, source, biome);
            AddLitter(builder, u, v, height, source);
        }

        // 굴 벽 칸 (u, h, v) 의 옆면이 바닥에서 두 칸 위이고 앞이 트여 있으면, 일부에 횃불을 꽂는다. 고르는 기준은 복셀 모양과 해시뿐이라 지붕을 걷어내도 같은 자리다.
        private void TryAddTorch(MeshBuilder builder, ChunkVoxels voxels, int u, int h, int v, Vector3Int side, MeshBasis basis)
        {
            if (_collisionMode)
            {
                return;
            }

            int nextU = u + side.x;
            int nextV = v + side.z;
            if (h < 2 || !voxels.IsSolid(nextU, h - 2, nextV)
                || voxels.IsSolid(nextU, h - 1, nextV) || voxels.IsSolid(nextU, h, nextV) || voxels.IsSolid(nextU, h + 1, nextV))
            {
                return;
            }

            if (Hash(new Int3(u, h, v), 11 + (side.x * 2) + side.z) % TorchSpacing != 0)
            {
                return;
            }

            // 벽 면에서 바깥으로 반 칸 나온 자리. 면 좌표의 (u, v) 한 칸이 한 블록이다.
            float faceU = u + 0.5f + (side.x * 0.62f);
            float faceV = v + 0.5f + (side.z * 0.62f);
            builder.AddBox(ToPosition(faceU, h + 0.7f, faceV), new Vector3(0.26f, 1.4f, 0.26f), TorchWood, basis);
            Vector3 flame = ToPosition(faceU, h + 1.6f, faceV);
            builder.AddBox(flame, new Vector3(0.44f, 0.5f, 0.44f), TorchFlame, basis);
            _torchBuffer.Add(ToPosition(faceU + (side.x * 0.3f), h + 1.9f, faceV + (side.z * 0.3f)));
        }

        // 윗면은 곡면 지면(연속 높이)에 놓이지만 복셀 열 높이는 정수라, 이웃보다 지면이 더 높은데 복셀 높이 차가 작으면 사이가 뚫린다.
        // 곡면 높이 차(GroundDrop)가 그려진 벽보다 크면 모자란 만큼 윗쪽 큐브의 옆면을 더 그린다.
        private void AddMissingWalls(MeshBuilder builder, ChunkVoxels voxels, int u, int v, int height, bool rocky, bool snowy, bool clipped, bool useComparison = false, bool ledgeColumn = false)
        {
            MeshBasis basis = default;
            bool basisReady = false;
            foreach (Vector3Int side in Sides)
            {
                int nextU = u + side.x;
                int nextV = v + side.z;
                if ((uint)nextU >= _surface.Width || (uint)nextV >= _surface.Width)
                {
                    continue;
                }

                int nextHeight = voxels.TopAt(nextU, nextV);
                int drawn = Mathf.Max(0, height - nextHeight);
                int needed = Mathf.Min(_surface.GroundDrop(u, v, height, nextU, nextV, nextHeight), drawn + BandWallDepth);
                for (int k = drawn; k < needed; k++)
                {
                    int h = height - 1 - k;
                    if (!voxels.IsSolid(u, h, v))
                    {
                        break;
                    }

                    if (!basisReady)
                    {
                        basis = BasisAt(u + 0.5f, v + 0.5f);
                        basisReady = true;
                    }

                    int color = clipped ? CaveWall + (h % 3)
                        : snowy ? (_biomes != null && SlotBiomeAt(_surface.SourceColumn(u, v)) == BiomeKind.Volcano ? PC(PropColor.AshCap) : Snow) + Shade(u, h, v)
                        : rocky ? Rock + Shade(u, h, v)
                        : useComparison && _comparisonOverride.Meadow && h == height - 1 ? CompGrassSide + (h % 3)
                        : !useComparison && _biomes != null ? StratumColor(SlotBiomeAt(_surface.SourceColumn(u, v)), k, h)
                        : k < SoilDepth ? (useComparison ? CompDirt : Dirt) + (h % 3)
                        : useComparison ? CompStone : Stone;
                    if (ledgeColumn && color >= CompGrass)
                    {
                        SetLedgeWall(builder, u, v, side, k);
                    }

                    builder.AddFace(ToPosition(u + 0.5f, h + 0.5f, v + 0.5f), Vector3.one, side, color, basis);
                }
            }
        }

        // 한 열 바닥의 작은 장식. 군계(BiomeKind)와 지표 구역이 소품을 정한다(DetailScatter.PropAt). 군계 미적용 상태만 지대(Biome)가 정한다.
        // 초원 소품 색 바꾸기는 폐기했다: 모든 소품은 한 군계에만 속한다.
        private void AddDecoration(MeshBuilder builder, int u, int v, int height, Int3 source, Biome biome)
        {
            // 세밀한 열 Refine² 개가 같은 큐브 열을 읽으므로 그중 한 열에만 놓고, 장식이 커진 만큼 넓이당 개수를 유지하려고 일부만 남긴다.
            if (u % Refine != 0 || v % Refine != 0 || Hash(source, 4) % (PropScale * PropScale / (Refine * Refine)) != 0)
            {
                return;
            }

            if (_collisionMode)
            {
                // 충돌 메시에는 풀·꽃·덤불·소품 빌보드를 넣지 않는다. 막히는 바위(Boulder)만 상자로 넣는다.
                AddBoulderCollision(builder, u, v, height, source, biome);
                return;
            }

            Decoration kind;
            if (_biomes == null)
            {
                kind = _scatter.DecorationAt(source, biome);
            }
            else
            {
                BiomeKind slot = SlotBiomeAt(source);
                SurfaceZone zone = _surface.ZoneAt(u, v);
                BiomeProp prop = _scatter.PropAt(source, slot, zone, _surface.CoverPlaceAt(u, v));
                bool treeBiome = slot == BiomeKind.Grass || slot == BiomeKind.Forest;
                // 연못 갈대·수련은 초원 시안(빌보드) 구역에서도 물가 모양을 쓴다.
                bool pondProp = prop == BiomeProp.PondReed || prop == BiomeProp.PondLily;
                if (prop != BiomeProp.None && (pondProp || !UseMeadow(u, v, source)))
                {
                    AddBiomeProp(builder, u, v, height, prop, Hash(source, 2));
                    return;
                }

                // 초원·숲만 바위·덤불·통나무 같은 큰 장식을 더 갖는다(수레길·연못·물가는 제외). 다른 군계는 전용 대형 오브젝트가 대신한다.
                kind = prop != BiomeProp.None ? LegacyKindOf(prop) : Decoration.None;
                if (kind == Decoration.None && treeBiome && zone != SurfaceZone.CartPath && !IsPondSide(u, v))
                {
                    Decoration big = _scatter.DecorationAt(source, biome);
                    kind = big == Decoration.Boulder || big == Decoration.Bush || big == Decoration.Log ? big : Decoration.None;
                }
            }

            if (kind == Decoration.None)
            {
                return;
            }

            int hash = Hash(source, 2);
            float offsetU = 0.2f + ((hash >> 4) % 100 * 0.006f);
            float offsetV = 0.2f + ((hash >> 11) % 100 * 0.006f);

            if (UseMeadow(u, v, source))
            {
                AddMeadowDecoration(builder, u, v, height, source, kind, hash, biome);
                return;
            }

            // 아래 치수는 장식 단위. (u, v) 열 모서리 기준 위치와 크기에 PropScale 을 곱한다.
            // 비교 구역 밖·다른 군계에는 크기 배율이 새지 않게 한다(구역과 초원 군계 안에서만 적용).
            float propSize = _comparisonOverride != null && _comparisonOverride.ContainsOnFace(_surface.FaceNormal, u, v) && IsLookBiome(source)
                ? _comparisonOverride.PropSizeFactor
                : 1f;
            void Box(float du, float up, float dv, Vector3 boxSize, int color) =>
                builder.AddBox(ToPosition(u + (du * PropScale), height + (up * PropScale * propSize), v + (dv * PropScale)), boxSize * (PropScale * propSize), color, BasisAt(u + (du * PropScale), v + (dv * PropScale)));

            int pick = (hash >> 7) % FlowerCount;
            switch (kind)
            {
                case Decoration.Flower:
                    Box(offsetU, 0.14f, offsetV, Vector3.one * 0.28f, Flower + pick);
                    break;
                case Decoration.TallGrass:
                    int blade = GrassOf(biome) + 1;
                    Box(offsetU, 0.32f, offsetV, new Vector3(0.16f, 0.64f, 0.16f), blade);
                    Box(1f - offsetU, 0.22f, 1f - offsetV, new Vector3(0.14f, 0.44f, 0.14f), blade);
                    break;
                case Decoration.Mushroom:
                    Box(0.5f, 0.15f, 0.5f, new Vector3(0.14f, 0.30f, 0.14f), MushroomStem);
                    Box(0.5f, 0.36f, 0.5f, new Vector3(0.42f, 0.16f, 0.42f), MushroomCap);
                    break;
                case Decoration.SmallStone:
                    Box(0.5f, 0.22f, 0.5f, Vector3.one * 0.55f, Stone);
                    break;
                case Decoration.Boulder:
                    Box(0.5f, 0.6f, 0.5f, new Vector3(1.5f, 1.2f, 1.5f), Stone);
                    Box(0.5f, 1.3f, 0.5f, new Vector3(0.8f, 0.5f, 0.8f), Stone);
                    break;
                case Decoration.Bush:
                    Box(0.5f, 0.42f, 0.5f, new Vector3(0.95f, 0.84f, 0.95f), LeafOf(biome, biome == Biome.Autumn ? TreeKind.Autumn : biome == Biome.Blossom ? TreeKind.Blossom : TreeKind.Round) + Shade(u, height, v));
                    break;
                case Decoration.Log:
                    Vector3 size = (hash & 1) == 0 ? new Vector3(1.7f, 0.4f, 0.45f) : new Vector3(0.45f, 0.4f, 1.7f);
                    Box(0.5f, 0.2f, 0.5f, size, Wood);
                    break;
            }
        }

        // 연못 물이나 그 물가인가. 큰 바위·덤불이 물에 잠기거나 물가를 막지 않게 한다.
        private bool IsPondSide(int u, int v)
        {
            return _surface.WaterDepthAt(u, v) > 0 || _surface.IsShoreAt(u, v);
        }

        // 초원·숲 소품을 시안(Meadow/Graytail) 빌보드·덩어리 모양에 연결하는 낡은 장식 종류. 시안 구역 안에서만 쓴다.
        private static Decoration LegacyKindOf(BiomeProp prop)
        {
            switch (prop)
            {
                case BiomeProp.MeadowTuft:
                case BiomeProp.ForestFern:
                    return Decoration.TallGrass;
                case BiomeProp.MeadowFlower:
                case BiomeProp.ForestBerry:
                    return Decoration.Flower;
                case BiomeProp.MeadowMushroom:
                case BiomeProp.ForestBracket:
                    return Decoration.Mushroom;
                case BiomeProp.MeadowStepStone:
                case BiomeProp.ForestLeafPile:
                    return Decoration.SmallStone;
                default:
                    return Decoration.None;
            }
        }

        // 호수 징검길의 징검돌: 여울 위에 반 블록 솟은 둥근 돌 한 칸. 면 색(돌색)과 함께 여울이 이어진 곳을 보여 준다.
        private void AddCausewayStone(MeshBuilder builder, int u, int v, int height)
        {
            if (_biomes == null || _surface.WaterDepthAt(u, v) <= 2 || !_surface.Terrain.IsCausewayStoneAt(_surface.SourceColumn(u, v)))
            {
                return;
            }

            builder.AddBox(ToPosition(u + 0.5f, height + 0.3f, v + 0.5f), new Vector3(0.9f, 0.6f, 0.9f), ZoneBase + 10, BasisAt(u + 0.5f, v + 0.5f));
        }

        // 나무: 지형 블록 1칸 단위 복셀로 쌓는다(디렉터 요청 2026-12-09: 레퍼런스처럼 가는 줄기와 좁은 수관, 캐릭터의 3~4배 키).
        // 줄기는 2x2 칸이고 층 폭은 줄기 기준 reach 만큼 사방으로 넓어진다. 소나무는 뾰족한 층층, 키 큰 나무는 긴 줄기, 벚꽃은 넓은 수관이다.
        private void AddTree(MeshBuilder builder, int u, int v)
        {
            PlacedTree tree = TreeIn(new Vector2Int(u / TreeGrid, v / TreeGrid)).Value;
            int ground = _surface.HeightAt(u, v);
            if (!IsBiomeLarge(tree.Kind) && UseMeadow(u, v, _surface.SourceColumn(u, v)))
            {
                AddMeadowTree(builder, u, v, ground, tree.Kind);
                return;
            }

            // 주인공을 가릴 때 한 그루만 반투명하게 하려고 청크와 따로 담는다.
            MeshBuilder treeBuilder = BeginFadeTree(builder);
            BuildBlockTree(treeBuilder, u, v, ground, tree);
            FinishBlockFadeTree(treeBuilder);
        }

        // 복셀로 쌓는 나무·대형 오브젝트의 면을 채운다(초원·숲의 시안 나무는 제외).
        private void BuildBlockTree(MeshBuilder builder, int u, int v, int ground, PlacedTree tree)
        {
            if (IsBiomeLarge(tree.Kind))
            {
                if (tree.Kind == TreeKind.ObsidianPillar && UseShapedLandmarks)
                {
                    AddBasaltPillar(builder, u, v, ground, Hash(new Int3(u, v, 9), 6));
                    return;
                }

                // 군계 전용 대형 오브젝트(수양버들·기둥선인장·거대 우산버섯·수정 스파이어·유빙 갈빗대·흑요석 기둥·탄화 고사목).
                var large = new Dictionary<Vector3Int, int>();
                BuildBiomeLarge(large, tree.Kind, Hash(new Int3(u, v, 9), 6));
                EmitVoxels(builder, u, v, ground, large, false);
                return;
            }

            int leaf = LeafOf(tree.Biome, tree.Kind);
            var voxels = new Dictionary<Vector3Int, int>();
            if (tree.Kind == TreeKind.Pine && SlotBiomeAt(_surface.SourceColumn(u, v)) == BiomeKind.Snow)
            {
                BuildSnowPine(voxels, Hash(new Int3(u, v, 9), 6));
                EmitVoxels(builder, u, v, ground, voxels, true);
                return;
            }

            int trunk = tree.Kind == TreeKind.Tall ? 6 : 3;
            for (int i = 0; i < trunk; i++)
            {
                for (int du = 0; du < TrunkVoxels; du++)
                {
                    for (int dv = 0; dv < TrunkVoxels; dv++)
                    {
                        voxels[new Vector3Int(du, i, dv)] = Wood;
                    }
                }
            }

            switch (tree.Kind)
            {
                case TreeKind.Pine:
                    AddLayer(voxels, trunk, 1, true, leaf);
                    AddLayer(voxels, trunk + 1, 1, false, leaf);
                    AddLayer(voxels, trunk + 2, 0, false, leaf);
                    AddLayer(voxels, trunk + 3, 0, false, leaf);
                    voxels[new Vector3Int(0, trunk + 4, 0)] = leaf;
                    break;
                case TreeKind.Tall:
                    AddLayer(voxels, trunk, 1, true, leaf);
                    AddLayer(voxels, trunk + 1, 1, false, leaf);
                    AddLayer(voxels, trunk + 2, 0, false, leaf);
                    AddLayer(voxels, trunk + 3, 0, false, leaf);
                    voxels[new Vector3Int(0, trunk + 4, 0)] = leaf;
                    break;
                case TreeKind.Blossom:
                    AddLayer(voxels, trunk, 2, true, leaf);
                    AddLayer(voxels, trunk + 1, 2, true, leaf);
                    AddLayer(voxels, trunk + 2, 1, true, leaf);
                    AddLayer(voxels, trunk + 3, 0, false, leaf);
                    break;
                default:
                    AddLayer(voxels, trunk, 1, true, leaf);
                    AddLayer(voxels, trunk + 1, 1, false, leaf);
                    AddLayer(voxels, trunk + 2, 0, false, leaf);
                    break;
            }

            foreach (KeyValuePair<Vector3Int, int> voxel in voxels)
            {
                Vector3Int cell = voxel.Key;
                var corner = new Vector3(u + cell.x, ground + cell.y, v + cell.z);
                Vector3 center = new Vector3(u, ground, v) + ((new Vector3(cell.x, cell.y, cell.z) + (Vector3.one * 0.5f)) * TreeScale);
                foreach (Vector3Int direction in Directions)
                {
                    if (!voxels.ContainsKey(cell + direction))
                    {
                        builder.AddFace(
                            ToPosition(center.x, center.y, center.z),
                            Vector3.one * TreeScale,
                            direction,
                            voxel.Value + Shade((int)corner.x, (int)corner.y, (int)corner.z),
                            BasisAt(center.x, center.z));
                    }
                }
            }
        }

        // 굴 입구 가까운 열이면 구멍/테두리 색 번호(윗면 3단 중 첫째), 아니면 null.
        private int? MouthColorAt(int u, int v)
        {
            return _surface.MouthDistanceSquared(u, v) <= MouthRingRadius * MouthRingRadius ? MouthRing : null;
        }

        // 나무 그림자가 이 열에 걸리는가. 이웃 칸의 나무까지 본다(수관이 칸 경계를 넘는다).
        private bool InTreeShadow(int u, int v)
        {
            int gridU = u / TreeGrid;
            int gridV = v / TreeGrid;
            for (int du = -1; du <= 1; du++)
            {
                for (int dv = -1; dv <= 1; dv++)
                {
                    if (gridU + du < 0 || gridV + dv < 0)
                    {
                        continue;
                    }

                    PlacedTree? tree = TreeIn(new Vector2Int(gridU + du, gridV + dv));
                    if (tree == null)
                    {
                        continue;
                    }

                    float radius = (tree.Value.Kind == TreeKind.Blossom ? 2.4f : 1.8f) * Refine * TreeScale;
                    float x = u + 0.5f - (tree.Value.Position.x + TreeScale - ShadowShift);
                    float z = v + 0.5f - (tree.Value.Position.y + TreeScale - ShadowShift);
                    if ((x * x) + (z * z) <= radius * radius)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // 한 층의 잎. 줄기(2x2) 둘레로 reach 칸씩 넓어진 정사각형이고, roundCorners 면 네 모서리를 뺀다.
        private static void AddLayer(Dictionary<Vector3Int, int> voxels, int h, int reach, bool roundCorners, int color)
        {
            int last = TrunkVoxels - 1 + reach;
            for (int du = -reach; du <= last; du++)
            {
                for (int dv = -reach; dv <= last; dv++)
                {
                    bool cornerU = du == -reach || du == last;
                    bool cornerV = dv == -reach || dv == last;
                    if (roundCorners && reach > 0 && cornerU && cornerV)
                    {
                        continue;
                    }

                    voxels[new Vector3Int(du, h, dv)] = color;
                }
            }
        }

        private int Shade(int u, int h, int v)
        {
            return Hash(new Int3(u, h, v), 3) % 3;
        }

        // 구획 하나와 둘레 한 칸의 고체 여부. 아래(Low 밑)는 고체, 위(High 이상)는 빈칸으로 본다.
        // 지하 화면에서는 열마다 "그릴 높이(top)"가 실제 지면보다 낮다. 걷어낸 열과 입구 둘레 열은 top 아래를 실제 복셀로 읽어
        // 굴의 벽·천장·바닥이 그대로 보인다. 나머지 열은 top 아래를 모두 고체로 본다(빠르다).
        private sealed class ChunkVoxels
        {
            private const int Side = ChunkSize + 2;

            private readonly DetailSurface _surface;
            private readonly int[] _real = new int[Side * Side];
            private readonly int[] _clip = new int[Side * Side];
            private readonly int[] _top = new int[Side * Side];
            // 실제 복셀을 읽는 열, 그 열의 가장 낮은 빈칸 높이, 열마다 Low 부터 top 까지의 고체 여부.
            private readonly bool[] _dense = new bool[Side * Side];
            private readonly int[] _lowestOpen = new int[Side * Side];
            private readonly bool[] _bits;
            private readonly int _range;
            private readonly int _firstU;
            private readonly int _firstV;

            /// <param name="denseAll">true 면 모든 열의 실제 복셀을 읽는다(충돌용: 굴 속 벽·바닥·천장을 빠짐없이).</param>
            /// <param name="forceLow">0 이상이면 이 높이 아래를 읽지 않고 바닥으로 막는다(충돌용 굴 깊이 한계).</param>
            public ChunkVoxels(DetailWorld world, int firstU, int firstV, bool denseAll = false, int forceLow = -1)
            {
                _surface = world._surface;
                _firstU = firstU - 1;
                _firstV = firstV - 1;
                int lowest = int.MaxValue;
                int highest = 0;
                bool anyDense = false;
                for (int u = 0; u < Side; u++)
                {
                    for (int v = 0; v < Side; v++)
                    {
                        int column = (u * Side) + v;
                        int real = _surface.HeightAt(_firstU + u, _firstV + v);
                        int clip = world.HeightShown(_firstU + u, _firstV + v);
                        _real[column] = real;
                        _clip[column] = clip;
                        _top[column] = clip;
                        _lowestOpen[column] = int.MaxValue;
                        _dense[column] = clip > 0
                            && (denseAll || clip < real || _surface.MouthDistanceSquared(_firstU + u, _firstV + v) <= MouthPitRadius * MouthPitRadius);
                        anyDense |= _dense[column];
                        highest = Mathf.Max(highest, clip);
                        if (clip > 0)
                        {
                            lowest = Mathf.Min(lowest, clip);
                        }
                    }
                }

                // 맨 위 열의 바로 위 칸까지 실제 값을 담아야 윗면이 단면인지 열린 바닥인지 알 수 있다.
                High = highest + 1;
                Low = forceLow >= 0
                    ? Mathf.Min(forceLow, Mathf.Max(0, Mathf.Min(lowest, highest) - 1))
                    : Mathf.Max(0, Mathf.Min(lowest, highest) - DrawDepth);
                _range = Mathf.Max(1, High - Low);
                _bits = anyDense ? new bool[Side * Side * _range] : null;
                if (!anyDense)
                {
                    return;
                }

                for (int u = 0; u < Side; u++)
                {
                    for (int v = 0; v < Side; v++)
                    {
                        int column = (u * Side) + v;
                        if (!_dense[column])
                        {
                            continue;
                        }

                        for (int h = Low; h < _top[column]; h++)
                        {
                            bool solid = _surface.IsSolid(new Int3(_firstU + u, h, _firstV + v));
                            _bits[(column * _range) + (h - Low)] = solid;
                            if (!solid && h < _lowestOpen[column])
                            {
                                _lowestOpen[column] = h;
                            }
                        }
                    }
                }
            }

            public int Low { get; }

            /// <summary>그릴 높이(걷어낸 뒤). 구획 둘레 한 칸까지 읽을 수 있다.</summary>
            public int TopAt(int u, int v)
            {
                return _top[((u - _firstU) * Side) + (v - _firstV)];
            }

            public int High { get; }

            public bool IsSolid(int u, int h, int v)
            {
                if (h < Low)
                {
                    return true;
                }

                if (h >= High)
                {
                    return false;
                }

                int column = ((u - _firstU) * Side) + (v - _firstV);
                if (h >= _top[column])
                {
                    return false;
                }

                return !_dense[column] || _bits[(column * _range) + (h - Low)];
            }

            /// <summary>열 (u, v) 의 top 아래에서 가장 낮은 빈칸 높이(실제 복셀을 읽지 않거나 빈칸이 없으면 <see cref="int.MaxValue"/>).</summary>
            public int LowestOpenAt(int u, int v)
            {
                return _lowestOpen[((u - _firstU) * Side) + (v - _firstV)];
            }

            /// <summary>실제로는 고체인데 지붕을 걷어내느라 그리지 않는 칸인가.</summary>
            public bool IsCut(int u, int h, int v)
            {
                if (h < Low || h >= High)
                {
                    return false;
                }

                int column = ((u - _firstU) * Side) + (v - _firstV);
                return h >= _clip[column] && h < _real[column] && _surface.IsSolid(new Int3(u, h, v));
            }
        }

        private sealed class MeshBuilder
        {
            private readonly List<Vector3> _vertices = new();
            private readonly List<Vector3> _normals = new();
            private readonly List<Vector2> _uvs = new();
            private readonly List<Vector2> _infos = new();
            private readonly List<Vector3> _places = new();
            private readonly Vector3[] _nextPlaces = new Vector3[4];
            private bool _hasPlaces;
            private readonly List<Vector3> _ledges = new();
            private readonly Vector3[] _nextLedges = new Vector3[4];
            private bool _hasLedges;
            private readonly List<int>[] _triangles;

            public float UvScale { get; set; } = 0.25f;

            /// <summary>이 번호 범위의 색(옆면)은 면 하나가 타일 한 장이 되는 UV 를 쓴다(칸 단위 도트 정렬). -1 이면 끈다.</summary>
            public int BlockUvFirst { get; set; } = -1;

            public int BlockUvLast { get; set; } = -1;

            /// <summary>true 면 면마다 두 번째 UV(면 정보)를 함께 쓴다. 시안 v3 셰이더가 절벽 윗선·접촉 음영에 읽는다.</summary>
            public bool UseSecondUv { get; set; }

            /// <summary>시안 재질 색(CompGrass 이후)에 더하는 번호. 열의 군계마다 다른 재질 벌을 고른다. 0 이면 끈다.</summary>
            public int ColorOffset { get; set; }

            /// <summary>다음 한 면에만 쓰는 면 정보. 쓰고 나면 (-1, -1)(정보 없음)으로 돌아간다.</summary>
            public Vector2 Info { get; set; } = NoInfo;

            private static readonly Vector2 NoInfo = new(-1f, -1f);

            /// <summary>다음 윗면 한 장의 초원 장소 비중(x = 나무 그늘, y = 턱 아래, z = 빈터). 이름은 (u, v) 쪽 꼭짓점이다.</summary>
            public void SetPlaces(Vector3 lowLow, Vector3 highLow, Vector3 lowHigh, Vector3 highHigh)
            {
                // AddFace 윗면의 꼭짓점 순서(v0..v3)와 같다: (u0, v1), (u1, v1), (u1, v0), (u0, v0).
                _nextPlaces[0] = lowHigh;
                _nextPlaces[1] = highHigh;
                _nextPlaces[2] = highLow;
                _nextPlaces[3] = lowLow;
                _hasPlaces = true;
            }

            /// <summary>다음 면 한 장의 초원 턱 값. 윗면은 (계단 비중, 구간, 변화 세기), 옆면은 (2 + 깊이 칸, 구간, 변화 세기)다.</summary>
            public void SetLedges(Vector3 lowLow, Vector3 highLow, Vector3 lowHigh, Vector3 highHigh)
            {
                _nextLedges[0] = lowHigh;
                _nextLedges[1] = highHigh;
                _nextLedges[2] = highLow;
                _nextLedges[3] = lowLow;
                _hasLedges = true;
            }

            public MeshBuilder(int colorCount)
            {
                _triangles = new List<int>[colorCount];
            }

            /// <summary>쌓은 면을 비운다. 목록 용량은 남겨 두어 다음 구획에서 다시 할당하지 않는다.</summary>
            public void Clear()
            {
                _vertices.Clear();
                _normals.Clear();
                _uvs.Clear();
                _infos.Clear();
                _places.Clear();
                _hasPlaces = false;
                _ledges.Clear();
                _hasLedges = false;
                Info = NoInfo;
                foreach (List<int> triangles in _triangles)
                {
                    triangles?.Clear();
                }
            }

            /// <summary>쌓인 면을 한 변 cell 인 칸으로 묶어, 칸마다 면을 감싸는 구를 가림 판정용으로 등록한다.</summary>
            public void AddSpheresTo(TreeFadeGroup group, float cell)
            {
                var buckets = new Dictionary<Vector3Int, Bounds>();
                for (int i = 0; i + 3 < _vertices.Count; i += 4)
                {
                    Vector3 center = (_vertices[i] + _vertices[i + 1] + _vertices[i + 2] + _vertices[i + 3]) * 0.25f;
                    Vector3Int key = Vector3Int.FloorToInt(center / cell);
                    if (!buckets.TryGetValue(key, out Bounds bounds))
                    {
                        bounds = new Bounds(center, Vector3.zero);
                    }

                    for (int corner = 0; corner < 4; corner++)
                    {
                        bounds.Encapsulate(_vertices[i + corner]);
                    }

                    buckets[key] = bounds;
                }

                foreach (Bounds bounds in buckets.Values)
                {
                    group.AddSphere(bounds.center, bounds.extents.magnitude);
                }
            }

            public void AddBox(Vector3 center, Vector3 size, int color, MeshBasis basis)
            {
                foreach (Vector3Int direction in Directions)
                {
                    if (direction != Vector3Int.down)
                    {
                        AddFace(center, size, direction, color, basis);
                    }
                }
            }

            public void AddBox(Vector3 center, float size, int color, MeshBasis basis)
            {
                foreach (Vector3Int direction in Directions)
                {
                    if (direction != Vector3Int.down)
                    {
                        AddFace(center, Vector3.one * size, direction, color, basis);
                    }
                }
            }

            public void AddFace(Vector3 boxCenter, Vector3 boxSize, Vector3Int direction, int color, MeshBasis basis)
            {
                boxSize *= BlockSize;
                Vector3 normal = basis.Transform(direction);
                Vector3 sideLocal = direction.y != 0 ? Vector3.right : Vector3.up;
                Vector3 side = basis.Transform(sideLocal);
                Vector3 other = Vector3.Cross(normal, side).normalized;
                float normalSize = direction.x != 0 ? boxSize.x : direction.y != 0 ? boxSize.y : boxSize.z;
                float sideSize = sideLocal.x != 0f ? boxSize.x : sideLocal.y != 0f ? boxSize.y : boxSize.z;
                float otherSize = direction.y != 0 || direction.x != 0 ? boxSize.z : boxSize.x;
                Vector3 center = boxCenter + (normal * normalSize * 0.5f);
                Vector3 halfSide = side * (sideSize * 0.5f);
                Vector3 halfOther = other * (otherSize * 0.5f);

                int start = _vertices.Count;
                Vector3 v0 = center - halfSide - halfOther;
                Vector3 v1 = center + halfSide - halfOther;
                Vector3 v2 = center + halfSide + halfOther;
                Vector3 v3 = center - halfSide + halfOther;
                _vertices.Add(v0);
                _vertices.Add(v1);
                _vertices.Add(v2);
                _vertices.Add(v3);

                // 월드 좌표 기준 연속 UV: 단차를 반으로 쪼개도 표면 픽셀 크기와 색 얼룩 배치가 동일하게 유지된다.
                Vector3 uAxis = direction.y != 0 ? side : other;
                Vector3 vAxis = direction.y != 0 ? other : side;
                float scale = UvScale;
                if (BlockUvFirst >= 0 && direction.y == 0 && color >= BlockUvFirst && color <= BlockUvLast)
                {
                    // 면 하나 = 타일 한 장: 단차가 반 칸·한 칸이어도 풀 처마와 흙 층이 항상 같은 자리에서 시작한다.
                    _uvs.Add(new Vector2(0f, 0f));
                    _uvs.Add(new Vector2(0f, 1f));
                    _uvs.Add(new Vector2(1f, 1f));
                    _uvs.Add(new Vector2(1f, 0f));
                }
                else
                {
                    _uvs.Add(new Vector2(Vector3.Dot(v0, uAxis) * scale, Vector3.Dot(v0, vAxis) * scale));
                    _uvs.Add(new Vector2(Vector3.Dot(v1, uAxis) * scale, Vector3.Dot(v1, vAxis) * scale));
                    _uvs.Add(new Vector2(Vector3.Dot(v2, uAxis) * scale, Vector3.Dot(v2, vAxis) * scale));
                    _uvs.Add(new Vector2(Vector3.Dot(v3, uAxis) * scale, Vector3.Dot(v3, vAxis) * scale));
                }

                for (int i = 0; i < 4; i++)
                {
                    _normals.Add(normal);
                    if (UseSecondUv)
                    {
                        _infos.Add(Info);
                        _places.Add(_hasPlaces ? _nextPlaces[i] : Vector3.zero);
                        _ledges.Add(_hasLedges ? _nextLedges[i] : Vector3.zero);
                    }
                }

                Info = NoInfo;
                _hasPlaces = false;
                _hasLedges = false;

                int slot = ColorOffset != 0 && color >= CompGrass ? color + ColorOffset : color;
                List<int> triangles = _triangles[slot] ??= new List<int>();
                triangles.Add(start);
                triangles.Add(start + 1);
                triangles.Add(start + 2);
                triangles.Add(start);
                triangles.Add(start + 2);
                triangles.Add(start + 3);
            }

            /// <summary>쌓은 면으로 mesh 를 다시 채운다. usedColors 에는 쓴 색 번호(서브메시 순서)를 담는다.</summary>
            public void Build(Mesh mesh, List<int> usedColors)
            {
                mesh.Clear();
                mesh.SetVertices(_vertices);
                mesh.SetNormals(_normals);
                mesh.SetUVs(0, _uvs);
                if (UseSecondUv && _infos.Count == _vertices.Count)
                {
                    mesh.SetUVs(1, _infos);
                    mesh.SetUVs(2, _places);
                    mesh.SetUVs(3, _ledges);
                }

                usedColors.Clear();
                for (int i = 0; i < _triangles.Length; i++)
                {
                    if (_triangles[i] != null && _triangles[i].Count > 0)
                    {
                        usedColors.Add(i);
                    }
                }

                mesh.subMeshCount = usedColors.Count;
                for (int i = 0; i < usedColors.Count; i++)
                {
                    mesh.SetTriangles(_triangles[usedColors[i]], i);
                }

                mesh.RecalculateBounds();
            }
        }

        private readonly struct MeshBasis
        {
            public MeshBasis(Vector3 right, Vector3 up, Vector3 forward)
            {
                Right = right;
                Up = up;
                Forward = forward;
            }

            private Vector3 Right { get; }
            public Vector3 Up { get; }
            private Vector3 Forward { get; }

            public Vector3 Transform(Vector3 local)
            {
                return (Right * local.x) + (Up * local.y) + (Forward * local.z);
            }
        }
    }
}
