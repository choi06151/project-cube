using System;
using System.Collections.Generic;
using CUBE.Shared;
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
        // PROVISIONAL(확정 아님): 배치·색 수치는 모두 시험용이다(초기 파스텔 팔레트에서 출발).
        private const int ChunkSize = 16;

        /// <summary>구획 한 변의 열 수(<see cref="CaveCutaway"/> 가 가까운 구획을 가를 때 쓴다).</summary>
        public const int ChunkColumns = ChunkSize;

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
        // 구덩이 깊은 바닥(동굴 입구, 명도 3단).
        private const int PitDeep = 64;
        private const int BiomeSurfaceBase = PitDeep + 3;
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
        // 2026-12-16 굴을 통째로 걷은 뒤 먼 곳까지 같은 밝기로 보여서, 주변광을 더 낮추고 아래 손전등 반경으로 초점을 만든다(디렉터 "1번 조명 반경").
        private const float UndergroundSunScale = 0.25f;
        // 지상↔지하 조명 전환 시간(초). PROVISIONAL(확정 아님).
        private const float UndergroundFadeSeconds = 0.8f;
        private static readonly Color UndergroundAmbient = new(0.14f, 0.14f, 0.19f);
        // PROVISIONAL(확정 아님): 캐릭터를 따라다니는 손전등. 반경 밖은 어둡게 떨어진다(블록 단위).
        private const float LanternRange = 22f * BlockSize;
        private const float LanternIntensity = 4.5f;
        private const float LanternHeight = 3f * BlockSize;
        private static readonly Color LanternColor = new(1f, 0.82f, 0.58f);
        private static readonly Color TorchColor = new(1f, 0.62f, 0.25f);
        private const int MouthRingRadius = 6;
        // 입구 경사로가 14칸 밖으로 이어져도 높이맵 벽으로 막히지 않도록 지하 통로까지 미리 읽는다. PROVISIONAL(확정 아님): 반경 48 월드 칸.
        private const int MouthVoxelRadius = 48;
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
            // 굴 바닥·벽·걷어낸 단면 3단 명도 분리(Core Keeper / Minecraft Dungeons 레퍼런스):
            // 걷는 바닥(중간 명도, 적·예고 가독성 확보) > 동굴 벽면(중암부 암석) > 절단면 캡(가장 어두운 심층 단면). PROVISIONAL(확정 아님).
            new(0.52f, 0.51f, 0.53f), new(0.49f, 0.48f, 0.50f), new(0.55f, 0.54f, 0.56f),
            new(0.34f, 0.34f, 0.38f), new(0.31f, 0.31f, 0.35f), new(0.37f, 0.37f, 0.41f),
            new(0.14f, 0.14f, 0.18f),
            new(0.36f, 0.52f, 0.36f), new(0.33f, 0.49f, 0.34f), new(0.39f, 0.55f, 0.38f),
            new(1.00f, 0.55f, 0.12f), new(0.96f, 0.50f, 0.10f), new(1.00f, 0.62f, 0.20f),
            new(0.45f, 0.30f, 0.16f), new(1.00f, 0.78f, 0.30f),
            // 구덩이 깊은 바닥(명도 3단): 후처리 대비에서 완전 검정(0,0,0)으로 뭉개지지 않고 계단 단차가 읽히는 심층 청회색. PROVISIONAL(확정 아님).
            new(0.28f, 0.28f, 0.34f), new(0.25f, 0.25f, 0.31f), new(0.31f, 0.31f, 0.37f),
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
        private Quaternion _viewRotation = Quaternion.identity;
        private Material[] _materials = new Material[TotalPaletteCount];
        private readonly Material[][] _biomeSets = new Material[BiomeMap.BiomeCount][];
        private readonly Dictionary<Vector2Int, GameObject> _chunks = new();
        private readonly Dictionary<Vector2Int, int> _signatures = new();
        private readonly List<Vector2Int> _pending = new();
        private readonly ChunkDistanceOrder _pendingOrder = new();
        private readonly Dictionary<Vector2Int, PlacedTree?> _trees = new();
        private readonly DetailScatter _scatter;
        private readonly BiomeMap _biomes;
        private readonly int _coarseSlotSize;
        private readonly List<Vector2Int> _stale = new();
        private readonly MeshBuilder _builder = new(ExtendedPaletteCount);
        private ChunkJob _job; // 만드는 중인 구획(여러 프레임에 걸친다)
        private readonly List<int> _usedColors = new();
        private readonly Dictionary<Vector2Int, List<Vector3>> _torches = new();
        private readonly List<Vector3> _torchBuffer = new();
        private readonly Vector3[] _nearestTorch = new Vector3[TorchLightCount];
        private readonly float[] _nearestDistance = new float[TorchLightCount];
        private Light[] _torchLights;
        private Light _lantern;
        private float _torchClock;
        private Light _sun;
        private Color _savedAmbient;
        private float _savedSunIntensity;
        private bool _dimmed;
        private readonly UndergroundBlend _undergroundBlend = new();

        public DetailWorld(Transform parent, DetailSurface surface, DetailScatter scatter, BiomeMap biomes = null)
        {
            _surface = surface;
            _gridReference = surface.Width;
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
                    // 비교용 초원 시안 슬롯: SetLookProfile 호출 시 파스텔 텍스처와 명암 틴트가 설정된다.
                    c = Color.white;
                }

                var material = new Material(shader);
                material.SetColor(ShaderIds.BaseColor, c);
                material.SetFloat(ShaderIds.Smoothness, 0f);
                material.SetFloat(ShaderIds.Metallic, 0f);
                // 양면: 굴 속에서는 걷어낸 지붕 사이로 안쪽(뒷면)이 보이는 곳이 있어, 뒷면을 컬링하면 하늘색 구멍이 난다(캡처로 확인).
                material.SetFloat(ShaderIds.Cull, 0f);
                if (i == RoofGhost)
                {
                    material.SetFloat(ShaderIds.Surface, 1f);
                    material.SetFloat("_Blend", 0f);
                    material.SetInt(ShaderIds.SrcBlend, (int)BlendMode.SrcAlpha);
                    material.SetInt(ShaderIds.DstBlend, (int)BlendMode.OneMinusSrcAlpha);
                    material.SetInt(ShaderIds.ZWrite, 0);
                    material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                    material.renderQueue = (int)RenderQueue.Transparent;
                }
                else if (i == ZoneLava)
                {
                    material.EnableKeyword("_EMISSION");
                    material.SetColor(ShaderIds.EmissionColor, c * 0.8f);
                }
                else if (i == TorchFlame)
                {
                    material.EnableKeyword("_EMISSION");
                    material.SetColor(ShaderIds.EmissionColor, c * 2.5f);
                }
                else if (IsEmissiveProp(i))
                {
                    material.EnableKeyword("_EMISSION");
                    material.SetColor(ShaderIds.EmissionColor, c * 0.4f);
                }
                else if (i >= StratumBase && i < CompGrass && (i - StratumBase) == ((int)BiomeKind.Volcano * BiomePalette.StratumCount) + 4)
                {
                    // 화산 심층 열맥: 절삭면 속 마그마가 은은히 빛난다.
                    material.EnableKeyword("_EMISSION");
                    material.SetColor(ShaderIds.EmissionColor, c * 0.9f);
                }

                _materials[i] = material;
            }
        }

        private CaveMap _cave;
        private CaveCutaway _cutaway;
        private bool _caveChanged;
        private DetailLookProfile _lookProfile;

        /// <summary>비교용 초원 한 구간에 파스텔 재질·촘촘한 단차 시안을 적용한다. null 이면 원래 표시로 복원한다.</summary>
        public void SetLookProfile(DetailLookProfile comparison)
        {
            bool lookChanged = !ReferenceEquals(_lookProfile, comparison);
            _lookProfile = comparison;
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
                            _materials[CompPale + i].SetColor(ShaderIds.BaseColor, PaleTint((BiomeKind)b) * (0.97f + (i * 0.03f)));
                        }

                        ApplyMacroPatches(_materials, (BiomeKind)b);
                        SetPlaceColors(_materials, (BiomeKind)b);
                    }

                    _materials = baseMaterials;
                }
            }

            foreach (Vector2Int key in _chunks.Keys)
            {
                _signatures[key] = -1;
            }

            // 복셀 구획은 만들 때 재질 객체를 쥐므로, 시안이 나중에 적용되면 먼저 만든 구획이 옛 Lit 재질(회색 판)로 남는다.
            // 시안이 바뀐 경우에만 다음 틱에 복셀 구획을 다시 만든다(2026-12-19 수정 지형 회색 판).
            if (lookChanged && (_voxelChunks.Count > 0 || _voxelQueue.Count > 0))
            {
                _voxelVersion = -1;
            }
        }

        // 밝은 무늬의 물들임. 화산재는 바닥의 붉은 기를 빼고, 모암 자갈은 조금만 밝힌다.
        private static Color PaleTint(BiomeKind biome)
        {
            return biome == BiomeKind.Volcano ? new Color(0.98f, 1.28f, 1.34f) : new Color(1.17f, 1.17f, 1.15f);
        }

        // 지금 _materials 에 비교 시안 재질을 설정한다.
        private void ApplyComparisonMaterials(DetailLookProfile comparison)
        {
            Shader targetShader = comparison.CustomShader != null
                ? comparison.CustomShader
                : Shader.Find("Universal Render Pipeline/Lit");
            float voxelStep = BlockSize;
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

            material.SetTexture(ShaderIds.BaseMap, texture);
            material.SetTextureScale("_BaseMap", Vector2.one);
            material.SetTextureOffset("_BaseMap", Vector2.zero);
            material.SetColor(ShaderIds.BaseColor, tint);
            ResetColorToShaderDefault(material, "_HighlightTint");
            ResetColorToShaderDefault(material, "_ShadowTint");
            ResetToShaderDefault(material, "_EdgeHighlight");
            ResetToShaderDefault(material, "_SideOverhangAO");
            ResetToShaderDefault(material, "_SideBottomAO");
            material.SetFloat(ShaderIds.Smoothness, 0f);
            material.SetFloat(ShaderIds.Metallic, 0f);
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

        /// <summary>
        /// 지하에 있을 때 캐릭터에서 걸어 닿는 통로 지도. 상자 보임 판정과 그리기에 함께 쓴다:
        /// 지도 범위 안은 이어진 통로 전체를 바닥까지 걷어내 개미집 단면처럼 처음부터 다 보인다
        /// (디렉터 2026-12-16 "기본적으로 다 완성돼 있는 상태로" — 걸어야 드러나는 거품 방식에서 변경).
        /// </summary>
        public CaveMap Cave
        {
            get => _cave;
            set
            {
                _caveChanged |= _cave != value;
                _cave = value;
            }
        }

        /// <summary>지하에서 지붕을 걷어내는 설정. null 이면 실제 지형을 그대로 그린다.</summary>
        public CaveCutaway Cutaway
        {
            get => _cutaway;
            set
            {
                _caveChanged |= _cutaway != value;
                _cutaway = value;
            }
        }

        /// <summary>
        /// 지하 조명(햇빛·주변광 감소, 횃불·랜턴)을 원하는가. 단면(<see cref="Cutaway"/>) 객체와 별개의 결정이며 이 월드의 상태다.
        /// 어느 월드를 켤지·초기화할지는 SlotExplorer 가 정한다(면 전환 때 이 월드의 값은 그대로 남는다).
        /// </summary>
        public bool UndergroundLit { get; set; }

        // 지하에서 쓰는 공통 기준 높이. 지상은 칸을 열마다 자기 지면에 붙여(곡면이 이어지게) 그리는데, 굴 속의 실제 복셀은
        // 이웃 열끼리 같은 높이가 같은 곳에 놓여야 벽·바닥이 맞물린다. 걷어내기가 켜진 동안 모든 열이 이 기준을 함께 쓴다.
        private int _gridReference;

        public bool Visible
        {
            set => _root.gameObject.SetActive(value);
        }

        /// <summary>면 좌표(블록) → 월드 위치. 면의 가운데가 x·z 원점이다.</summary>
        /// <summary>
        /// <see cref="ToPosition"/> 과 같되 굴 단면 보정(그 열의 지면 높이 읽기)을 하지 않는다. 지면 높이를 읽으면 둘레 타일을 통째로 계산하므로
        /// 먼 열의 대략 위치(가까운지 판단)만 필요할 때 쓴다. 높이 축 값은 믿지 말고 수평 위치만 쓴다.
        /// </summary>
        public Vector3 ToColumnPosition(float u, float h, float v)
        {
            SurfaceVector3 position = _surface.ColumnPosition(u, v);
            return new Vector3(position.X * BlockSize, position.Y * BlockSize, position.Z * BlockSize);
        }

        public Vector3 ToPosition(float u, float h, float v)
        {
            // 굴 안팎을 가리지 않고 항상 공통 격자로 놓는다(디렉터 2026-12-16 "항상 격자 모드로 통일"). 굴에 들어설 때 지형 배치가
            // 바뀌어 화면이 튀던 것을 없앤다. 기준은 모든 면이 같은 값(면 너비)이라 모서리에서도 어긋나지 않는다. PROVISIONAL(확정 아님).
            // 화면 배치 전용이다(산식은 DetailSurface.GridPosition, T1). 물리(정규) 좌표는 ToCanonical 이 갖고, 충돌 메시를 만드는 경로는 용도(BuildPurpose)로 둘 중 하나를 고른다(T2).
            SurfaceVector3 position = _surface.GridPosition(u, h, v, _gridReference);
            return new Vector3(position.X * BlockSize, position.Y * BlockSize, position.Z * BlockSize);
        }

        private MeshBasis BasisAt(float u, float v)
        {
            if (_surface.LinearChart)
            {
                // 선형 좌표계의 블록은 면 축에 정렬된다(둥근 면 기울기 없음).
                Vector3 frameRight = ToVector(_faceFrame.Right);
                Vector3 frameUp = ToVector(_faceFrame.Up);
                Vector3 frameForward = Vector3.Cross(frameRight, frameUp).normalized;
                if (Vector3.Dot(frameForward, ToVector(_faceFrame.Forward)) < 0f)
                {
                    frameRight = -frameRight;
                    frameForward = -frameForward;
                }

                return new MeshBasis(frameRight, frameUp, frameForward);
            }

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
        /// <returns>범위 안에 아직 만들지 못하고 남은 구획 수(0이면 다 만들었다).</returns>
        /// <summary>
        /// 중심 (u, v) 반경 안에서 아직 안 만들어졌거나 낡은 구획 수. 구름 로딩이 '가까운 둘레는 다 됐는가'만 볼 때 쓴다(만들지는 않는다).
        /// </summary>
        public int CountUnbuiltChunks(float u, float v, float radius)
        {
            int last = (_surface.Width - 1) / ChunkSize;
            int minU = Mathf.Max(0, Mathf.FloorToInt((u - radius) / ChunkSize));
            int maxU = Mathf.Min(last, Mathf.FloorToInt((u + radius) / ChunkSize));
            int minV = Mathf.Max(0, Mathf.FloorToInt((v - radius) / ChunkSize));
            int maxV = Mathf.Min(last, Mathf.FloorToInt((v + radius) / ChunkSize));
            int count = 0;
            for (int x = minU; x <= maxU; x++)
            {
                for (int z = minV; z <= maxV; z++)
                {
                    // 사각형 모서리까지 세면 반경보다 멀리 있는 구획이 로딩을 붙잡으므로 구획 가운데가 원 안인 것만 센다.
                    float du = ((x + 0.5f) * ChunkSize) - u;
                    float dv = ((z + 0.5f) * ChunkSize) - v;
                    if ((du * du) + (dv * dv) > radius * radius)
                    {
                        continue;
                    }

                    var key = new Vector2Int(x, z);
                    if (!_chunks.ContainsKey(key) || _signatures[key] == -1)
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        public int Stream(float u, float v, float radius, int budget, float maxMilliseconds = 0f)
        {
            SetVoxelPlayer(u, v);
            TickVoxelWorld(maxMilliseconds * 0.5f);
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
                // 람다로 정렬하면 부를 때마다 클로저가 새로 생긴다. 중심만 바꾸는 비교기를 재사용한다.
                _pendingOrder.Center = new Vector2((u / ChunkSize) - 0.5f, (v / ChunkSize) - 0.5f);
                _pending.Sort(_pendingOrder);
            }

            // 시간 제한(maxMilliseconds > 0)이 있으면 구획 하나를 여러 프레임에 나눠 만든다. 제한이 없으면 끝까지 만든다.
            long startTicks = System.Diagnostics.Stopwatch.GetTimestamp();
            long limitTicks = (long)(maxMilliseconds * System.Diagnostics.Stopwatch.Frequency / 1000f);
            long deadline = limitTicks > 0 ? startTicks + limitTicks : long.MaxValue;
            int built = 0;
            int next = 0;
            // 지난 호출에서 만들던 구획이 이번에 끝나면, 대기 목록(이미 만들어 둔 것)에 같은 키가 있어도 다시 만들지 않는다.
            Vector2Int? resumed = _job?.Key;
            while (built < budget)
            {
                if (_job == null)
                {
                    if (next >= _pending.Count)
                    {
                        break;
                    }

                    Vector2Int pendingKey = _pending[next++];
                    if (resumed.HasValue && pendingKey == resumed.Value)
                    {
                        continue;
                    }

                    _chunks.TryGetValue(pendingKey, out GameObject existing);
                    _job = BeginChunk(pendingKey, existing);
                }

                if (!RunChunk(_job, deadline))
                {
                    break;
                }

                ChunkJob done = _job;
                _job = null;
                // 만드는 동안 지하 상태가 바뀌었으면(서명이 다르면) 다시 만들 대상으로 남긴다.
                bool stillValid = done.Existing == null || (_chunks.TryGetValue(done.Key, out GameObject current) && current == done.Existing);
                if (stillValid)
                {
                    _chunks[done.Key] = FinishChunk(done);
                    _signatures[done.Key] = done.Signature == SignatureOf(done.Key) ? done.Signature : -1;
                }
                else
                {
                    _builder.Clear();
                }

                built++;
                if (limitTicks > 0 && System.Diagnostics.Stopwatch.GetTimestamp() >= deadline)
                {
                    break;
                }
            }

            int remaining = Mathf.Max(0, _pending.Count - built);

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
                if (_job != null && _job.Key == key)
                {
                    _job = null; // 지워지는 구획을 만들던 중이면 버린다
                }

                DestroyChunk(_chunks[key]);
                _chunks.Remove(key);
                _signatures.Remove(key);
                _torches.Remove(key);
                DestroyBillboards(key);
            }

            return remaining;
        }

        public void Dispose()
        {
            _job = null;
            ReleaseMapTexture();
            ClearAllBillboards();
            ClearCollision();
            ClearVoxelCollision();
            foreach (GameObject voxelChunk in _voxelChunks.Values)
            {
                DestroyVoxelChunk(voxelChunk);
            }

            _voxelChunks.Clear();
            SetUndergroundLighting(false);
            foreach (GameObject chunk in _chunks.Values)
            {
                DestroyChunk(chunk);
            }

            _chunks.Clear();
            ReleaseGrainMaterials();
            ReleaseLakeMaterials();
            foreach (Material material in _materials)
            {
                UnityEngine.Object.Destroy(material);
            }

            // 군계별 비교 재질 세트: CompGrass 앞쪽은 기본 세트를 그대로 가리키므로(위에서 이미 지움) 복제한 뒤쪽만 지운다.
            foreach (Material[] set in _biomeSets)
            {
                if (set == null)
                {
                    continue;
                }

                for (int i = CompGrass; i < set.Length; i++)
                {
                    UnityEngine.Object.Destroy(set[i]);
                }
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

        // existing 이 있으면 그 오브젝트와 메시를 비워 다시 채운다(오브젝트·메시를 새로 만들고 지우지 않아 쓰레기가 적다).
        private static readonly Unity.Profiling.ProfilerMarker BuildChunkMarker = new("DetailWorld.BuildChunk");
        private static readonly Unity.Profiling.ProfilerMarker VoxelsMarker = new("DetailWorld.BuildChunk.Voxels");
        private static readonly Unity.Profiling.ProfilerMarker ColumnsMarker = new("DetailWorld.BuildChunk.Columns");
        private static readonly Unity.Profiling.ProfilerMarker CornersMarker = new("DetailWorld.BuildChunk.Corners");
        private static readonly Unity.Profiling.ProfilerMarker MeshBuildMarker = new("DetailWorld.BuildChunk.MeshBuild");
        private static readonly Unity.Profiling.ProfilerMarker BillboardMarker = new("DetailWorld.BuildChunk.Billboards");
        private static readonly Unity.Profiling.ProfilerMarker FaceLoopMarker = new("DetailWorld.AddColumn.FaceLoop");
        private static readonly Unity.Profiling.ProfilerMarker MissingWallsMarker = new("DetailWorld.AddColumn.MissingWalls");
        private static readonly Unity.Profiling.ProfilerMarker CausewayMarker = new("DetailWorld.AddColumn.Causeway");
        private static readonly Unity.Profiling.ProfilerMarker DecorationMarker = new("DetailWorld.AddColumn.Decoration");
        private static readonly Unity.Profiling.ProfilerMarker LitterMarker = new("DetailWorld.AddColumn.Litter");

        // 구획 하나를 만드는 일. 한 구획이 에디터에서 10~40ms 걸려 한 프레임에 끝내면 끊기므로, 열 단위로 멈췄다 이어 간다.
        // 만드는 동안 이전 메시(있으면)가 그대로 보이고, 다 끝나야 바꿔 끼운다.
        private sealed class ChunkJob
        {
            public Vector2Int Key;
            public GameObject Existing;
            public int Signature;
            public ChunkVoxels Voxels;
            public int FirstU;
            public int FirstV;
            public int Rows;
            public int Columns;
            public int NextColumn;
            public bool PerBiome;
            public bool CornersDone;
            public bool TerrainByVoxel;
        }

        private ChunkJob BeginChunk(Vector2Int key, GameObject existing)
        {
            MeshBuilder builder = _builder;
            builder.Clear();
            builder.UvScale = 1f / Mathf.Max(0.25f, _lookProfile != null ? _lookProfile.TileWorldSize : 4f);
            builder.BlockUvFirst = _lookProfile != null && _lookProfile.Meadow ? CompDirt : -1;
            builder.BlockUvLast = CompGrassSide + 2;
            builder.UseSecondUv = _lookProfile != null && _lookProfile.Graytail;
            _billboardBuffer.Clear();
            _fadeTreeBuffer.Clear();
            _fadeTreeGroupBuffer.Clear();
            _torchBuffer.Clear();
            BeginPlaces();
            int firstU = key.x * ChunkSize;
            int firstV = key.y * ChunkSize;
            return new ChunkJob
            {
                Key = key,
                Existing = existing,
                Signature = SignatureOf(key),
                FirstU = firstU,
                FirstV = firstV,
                Rows = Mathf.Min(ChunkSize, _surface.Width - firstU),
                Columns = Mathf.Min(ChunkSize, _surface.Width - firstV),
                PerBiome = _lookProfile != null && _lookProfile.Graytail && _lookProfile.BiomeLooks != null,
                TerrainByVoxel = VoxelHides(key),
            };
        }

        // deadlineTicks 까지 이어서 만든다. 열 하나는 반드시 끝낸다(진행이 멈추지 않게). 다 만들었으면 true.
        private bool RunChunk(ChunkJob job, long deadlineTicks)
        {
            using var marker = BuildChunkMarker.Auto();
            if (job.Voxels == null && !job.TerrainByVoxel) // 복셀이 지형을 그리는 구획은 열 복셀(칸당 큰 할당)이 필요 없다
            {
                using (VoxelsMarker.Auto())
                {
                    job.Voxels = new ChunkVoxels(this, job.FirstU, job.FirstV, BuildPurpose.Screen);
                }

                if (System.Diagnostics.Stopwatch.GetTimestamp() >= deadlineTicks)
                {
                    return false;
                }
            }

            // 꼭짓점 비중은 열이 처음 쓸 때 한꺼번에 계산하면 그 열 하나가 10~20ms 를 떠안는다. 미리 행 단위로 나눠 채운다.
            if (!job.CornersDone)
            {
                using (CornersMarker.Auto())
                {
                    // 복셀이 지형을 그리는 구획은 윗면 꼭짓점 비중이 필요 없다(소품은 EnsureCorners 로 필요할 때만 채운다).
                    if (!job.TerrainByVoxel && _lookProfile != null && _lookProfile.Graytail && !AdvanceCorners(job.FirstU, job.FirstV, deadlineTicks))
                    {
                        return false;
                    }
                }

                job.CornersDone = true;
            }

            int total = job.Rows * job.Columns;
            using (ColumnsMarker.Auto())
            {
                while (job.NextColumn < total)
                {
                    int u = job.FirstU + (job.NextColumn / job.Columns);
                    int v = job.FirstV + (job.NextColumn % job.Columns);
                    job.NextColumn++;
                    BuildColumn(_builder, job, u, v);
                    if (job.NextColumn < total && System.Diagnostics.Stopwatch.GetTimestamp() >= deadlineTicks)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private void BuildColumn(MeshBuilder builder, ChunkJob job, int u, int v)
        {
            if (job.PerBiome)
            {
                // 열이 속한 군계의 재질·빌보드로 그린다: 슬롯 경계 양쪽이 서 있는 곳과 무관하게 같은 룩이다. 경계 둘레는 이웃 군계가 섞인다.
                BiomeKind columnBiome = BlendedBiomeAt(u, v);
                builder.ColorOffset = (1 + (int)columnBiome) * CompCount;
                MeadowBillboardSprites.Look = columnBiome;
            }

            if (!job.TerrainByVoxel)
            {
                AddColumn(builder, job.Voxels, u, v, BuildPurpose.Screen);
            }
            else
            {
                AddColumnProps(builder, u, v, BuildPurpose.Screen); // 복셀이 지형을 그리는 구획은 열 지형 면 없이 열 장식(꽃·수련·갈대·바위·징검돌·낙엽)만 만든다
            }

            if (_lookProfile != null && _lookProfile.Meadow)
            {
                AddMeadowClusters(builder, u, v);
            }

            if (job.PerBiome)
            {
                AddBiomeClumps(builder, u, v);
                AddBiomeSetPieces(builder, u, v);
            }

            PlacedTree? tree = TreeIn(new Vector2Int(u / TreeGrid, v / TreeGrid));
            if (tree.HasValue && tree.Value.Position == new Vector2Int(u, v)
                && HeightShown(u, v) == _surface.HeightAt(u, v))
            {
                AddTree(builder, u, v);
            }
        }

        // 다 만든 구획을 메시·재질·빌보드에 반영하고 오브젝트를 돌려준다.
        private GameObject FinishChunk(ChunkJob job)
        {
            Vector2Int key = job.Key;
            GameObject existing = job.Existing;
            MeshBuilder builder = _builder;
            builder.ColorOffset = 0;
            if (job.PerBiome)
            {
                MeadowBillboardSprites.Look = _lookProfile.LookBiome;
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

            using (MeshBuildMarker.Auto())
            {
                builder.Build(filter.sharedMesh, _usedColors);
            }

            var materials = new Material[_usedColors.Count];
            for (int i = 0; i < _usedColors.Count; i++)
            {
                materials[i] = ResolveMaterial(_usedColors[i]);
            }

            renderer.sharedMaterials = materials;
            // 복셀이 지형을 그리고 소품만 담은 구획은 켜 둔다(소품이 보여야 한다). 지형이 들어 있는 옛 메시는 복셀과 겹치므로 끈다.
            if (job.TerrainByVoxel)
            {
                _voxelPropsOnlyChunks.Add(key);
            }
            else
            {
                _voxelPropsOnlyChunks.Remove(key);
            }

            renderer.enabled = !VoxelHides(key) || job.TerrainByVoxel;
            using (BillboardMarker.Auto())
            {
                SyncBillboards(key);
            }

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
            if (_lookProfile != null && _lookProfile.BiomeLooks != null)
            {
                return true;
            }

            BiomeKind look = _lookProfile != null ? _lookProfile.LookBiome : BiomeKind.Grass;
            return SlotBiomeAt(source) == look;
        }

        private static Color ZonePaletteColor(int index)
        {
            switch (index)
            {
                case 0: return new Color(0.72f, 0.58f, 0.36f);    // 초원 수레길(맨흙)
                case 1: return new Color(0.80f, 0.86f, 0.96f);    // 설원 깊은 신설
                case 2: return new Color(0.66f, 0.82f, 0.95f);    // 빙판 매끈한 얼음(2026-12-20: 옅은 푸른 얼음)
                case 3: return new Color(0.22f, 0.46f, 0.70f);    // 빙판 물틈(2026-12-20: 검정이 아니라 물로 읽히는 맑은 푸른색)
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
            lava.SetColor(ShaderIds.BaseColor, c);
            if (cooled)
            {
                lava.DisableKeyword("_EMISSION");
            }
            else
            {
                lava.EnableKeyword("_EMISSION");
                lava.SetColor(ShaderIds.EmissionColor, c * 0.8f);
            }
        }

        // 호수 여울: 연옥색 한 판에 물결 덩이(약 18%)와 한 단 짙은 깊이 얼룩(약 10%, 깊은 쪽일수록 더)을 흩어 수면이 살아 보이게 한다.
        // PROVISIONAL(확정 아님): 비율·덩이 크기.
        private int LakeShallowColor(int u, int v, int waterDepth)
        {
            unchecked
            {
                uint ripple = (uint)(((u / 4) * 73856093) ^ ((v / 3) * 19349663) ^ 0x1b873593);
                ripple ^= ripple >> 15;
                ripple *= 0x2c1b3c6du;
                ripple ^= ripple >> 12;
                if ((ripple & 0xFF) < 46)
                {
                    return PC(PropColor.WaterRipple);
                }

                uint stain = (uint)(((u / 11) * 83492791) ^ ((v / 11) * 2654435761u) ^ 0x7feb352d);
                stain ^= stain >> 16;
                stain *= 0x846ca68bu;
                stain ^= stain >> 13;
                return (stain & 0xFF) < (waterDepth >= 2 ? 40 : 18) ? PC(PropColor.WaterShelf) : WaterShallow;
            }
        }

        // 용암 윗면: 가장자리 두 칸은 식은 껍질(검은 돌), 안쪽에도 껍질이 덩이로 떠서 단색 한 판으로 보이지 않게 한다.
        // PROVISIONAL(확정 아님): 껍질 폭 2칸·덩이 비율 약 12%.
        private int LavaTopColor(int u, int v)
        {
            const int Rim = 2;
            if (_surface.ZoneAt(u + Rim, v) != SurfaceZone.LavaGroove || _surface.ZoneAt(u - Rim, v) != SurfaceZone.LavaGroove
                || _surface.ZoneAt(u, v + Rim) != SurfaceZone.LavaGroove || _surface.ZoneAt(u, v - Rim) != SurfaceZone.LavaGroove)
            {
                return ZoneLavaCrust;
            }

            unchecked
            {
                uint h = (uint)(((u / 3) * 73856093) ^ ((v / 3) * 19349663) ^ 0x5bd1e995);
                h ^= h >> 13;
                h *= 0x85ebca6bu;
                h ^= h >> 16;
                return (h & 0xFF) < 31 ? ZoneLavaCrust : ZoneLava;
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
                case SurfaceZone.LavaGroove: return LavaTopColor(u, v);
                case SurfaceZone.DuneSlip: return ToneColor(u, v, zone, waterDepth, ZoneBase + 7);
                case SurfaceZone.CrystalVein: return ZoneBase + 8;
                case SurfaceZone.CapShelf: return ZoneBase + 9;
                case SurfaceZone.ShallowWater:
                    if (_biomes != null && SlotBiomeAt(_surface.SourceColumn(u, v)) != BiomeKind.Lake)
                    {
                        // 초원·숲 연못: 밝은 호수 여울색 대신 가장자리는 물결빛, 가운데는 한 단 짙은 물빛.
                        return PC(waterDepth <= 1 ? PropColor.WaterRipple : PropColor.WaterShelf);
                    }

                    // 호수 여울도 깊이 얼룩·물결 무늬를 받아 한 판의 단색으로 보이지 않게 한다.
                    return _surface.Terrain.IsCausewayStoneAt(_surface.SourceColumn(u, v))
                        ? ZoneBase + 10
                        : LakeShallowColor(u, v, waterDepth);
                case SurfaceZone.DeepWater: return waterDepth > 0 ? ToneColor(u, v, zone, waterDepth, WaterDeep) : -1;
                default: return -1;
            }
        }

        private int SurfaceColorFor(Int3 source, Biome scatterBiome, bool inShadow, BiomeKind? biomeOverride = null)
        {
            if (_biomes == null)
            {
                return inShadow ? TreeShadow : GrassOf(scatterBiome);
            }

            BiomeKind slotBiome = biomeOverride ?? SlotBiomeAt(source);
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
            // 굴 안에서도 지붕·벽을 메시에서 걷어내지 않는다(걸을 때마다 다시 만들어 끊겼다). 비우기는 셰이더가 한다(디렉터 2026-12-16).
            return _surface.HeightAt(u, v);
        }

        // 구획 메시를 다시 만들어야 하는지 가르는 값. 굴 안이면 "플레이어 가까운 구획인가"만 본다(걸어서 구획 경계를 넘을 때만 바뀐다).
        private int SignatureOf(Vector2Int key)
        {
            int passage = PassageSignatureOf(key.x * ChunkSize, key.y * ChunkSize);
            int near = CaveReadState.Of(_cutaway, key.x, key.y, ChunkSize);
            return (passage << 2) | near;
        }

        // 걸어서 닿는 통로(굴 지도) 둘레는 플레이어와 멀어도 실제 복셀로 읽는다. 구획 거리만으로 정하면 걸을 때 앞쪽 굴이 속 찬 바위에서
        // 갑자기 파인 굴로 바뀌고, 투시로 비운 자리 뒤에 속 빈 껍데기·허공이 비쳤다. PROVISIONAL(확정 아님): 통로에서 이 열 수 안을 읽는다.
        private const int PassageReach = 3;

        // 구획 둘레(PassageReach 포함)의 통로 열 위치·바닥 높이를 섞은 값. 통로가 없으면 0, 있으면 양수다.
        // 같은 구획 안에서 통로가 넓어지거나 바닥이 바뀌어도 값이 달라져 구획을 다시 만든다.
        private int PassageSignatureOf(int firstU, int firstV)
        {
            CaveMap cave = _cave;
            if (cave == null)
            {
                return 0;
            }

            uint hash = 2166136261u;
            bool any = false;
            for (int u = firstU - PassageReach; u < firstU + ChunkSize + PassageReach; u++)
            {
                for (int v = firstV - PassageReach; v < firstV + ChunkSize + PassageReach; v++)
                {
                    int? floor = cave.FloorAt(u, v);
                    if (floor.HasValue)
                    {
                        any = true;
                        hash = unchecked((hash ^ (uint)floor.Value) * 16777619u);
                        hash = unchecked((hash ^ (uint)(((u - firstU) * 64) + (v - firstV))) * 16777619u);
                    }
                }
            }

            return any ? (int)((hash & 0x1FFFFFFu) | 1u) : 0;
        }

        // 구획 둘레에 통로 열이 하나라도 있는가. 열마다 따지기 전에 구획 단위로 거른다.
        private bool ChunkNearPassage(int firstU, int firstV)
        {
            return PassageSignatureOf(firstU, firstV) != 0;
        }

        // 열 (u, v) 에서 PassageReach 열 안의 통로 바닥 중 가장 낮은 높이. 통로가 없으면 int.MaxValue.
        private int PassageFloorNear(int u, int v)
        {
            CaveMap cave = _cave;
            int lowest = int.MaxValue;
            for (int du = -PassageReach; du <= PassageReach; du++)
            {
                for (int dv = -PassageReach; dv <= PassageReach; dv++)
                {
                    int? floor = cave.FloorAt(u + du, v + dv);
                    if (floor.HasValue && floor.Value < lowest)
                    {
                        lowest = floor.Value;
                    }
                }
            }

            return lowest;
        }

        /// <summary>굴 지도가 더 퍼졌을 때 부른다. 통로 둘레 구획의 읽기 범위가 달라질 수 있어 다음 스트리밍에서 다시 판단한다.</summary>
        public void NotifyCaveGrown()
        {
            _caveChanged = true;
        }

        // 구획 (chunkU, chunkV) 의 굴 속 복셀을 실제로 읽어 그려야 하는가.
        private bool ReadsCaveVoxels(int chunkU, int chunkV)
        {
            return CaveReadState.ReadsCaveVoxels(_cutaway, chunkU, chunkV, ChunkSize);
        }

        // 둥근 모서리 띠의 열: 복셀 열 높이는 투영 때문에 수백 블록씩 달라 그대로 쌓으면 기둥·구멍이 생긴다.
        // 윗면을 곡면 지면 위에 놓고, 옆벽은 이웃 열과의 실제 곡면 높이 차이만큼만 그린다.
        private void AddBandColumn(MeshBuilder builder, int u, int v, BuildPurpose purpose)
        {
            int height = _surface.HeightAt(u, v);
            Int3 source = _surface.SourceColumn(u, v);
            Biome biome = _scatter.BiomeAt(source);

            // 화산 고지대는 눈 대신 재가 덮는다. 바위도 바닥과 같은 현무암이라 소품을 받는다.
            // 모서리 너머 이웃 면 군계가 섞여 칠해지는 열이면 그 군계로 읽는다(높이·모양은 그대로).
            bool bandMixed = TryBandMix(u, v, out BiomeKind bandBiome);
            bool volcano = _biomes != null && (bandMixed ? bandBiome : SlotBiomeAt(source)) == BiomeKind.Volcano;
            int snow = volcano ? PC(PropColor.AshCap) : Snow;
            bool rocky = height > _surface.RockHeight;
            int above = height - _surface.Width;
            int everest = _surface.MaxHeight - _surface.Width - 1;
            bool snowy = above > everest * 55 / 100;
            int waterDepth = _surface.WaterDepthAt(u, v);
            // 연못 물가는 모래톱이 아니라 젖은 풀땅이다(모래 기슭은 호수 면만).
            bool isShore = waterDepth == 0 && _surface.IsShoreAt(u, v) && (_biomes == null || SlotBiomeAt(source) == BiomeKind.Lake);
            // 입구 둘레 주황 칠은 구덩이 바닥을 납작한 판처럼 보이게 해서 뺐다(디렉터 2026-12-15: 마인크래프트처럼 파인 구덩이). 입구 표시는 마커·구덩이 벽·횃불이 맡는다.
            int surfaceColor = snowy ? snow : rocky ? Rock : SurfaceColorFor(source, biome, InTreeShadow(u, v), bandMixed ? bandBiome : null);

            // 모서리 띠도 안쪽 열과 같은 질감 재질을 쓴다. 띠의 옆벽은 곡면을 메우는 판이라 윗면과 같은 재질로 칠해, 돌·흙 벽이 따로 보여 선이 생기는 것을 막는다.
            bool useComparison = _lookProfile != null
                && _lookProfile.ContainsOnFace(_surface.FaceNormal, u, v)
                && IsLookBiome(source)
                && (volcano || (!snowy && !rocky))
                && MouthColorAt(u, v) == null;
            if (useComparison)
            {
                surfaceColor = TexturedToneColor(u, v, _surface.ZoneAt(u, v), volcano && snowy, CompGrass);
                snowy = false;
                rocky = false;
            }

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
            // 윗면 색(구역·물·모래·질감)을 한 번만 정하고 옆벽도 같은 색을 쓴다: 윗면과 벽이 따로 칠해져 띠 시작선이 일자로 보이는 것을 막는다.
            int bandZone = bandMixed ? -1 : ZoneTopColor(u, v, waterDepth);
            int bandTop = bandZone >= 0 ? bandZone
                : waterDepth > 0 ? (waterDepth <= 2 ? WaterShallow : WaterDeep)
                : isShore ? ShoreSand
                : surfaceColor + (height % 3);
            for (int k = 0; k < depth; k++)
            {
                int h = height - 1 - k;
                Vector3 center = PositionFor(purpose, u + 0.5f, h + 0.5f, v + 0.5f);
                if (k == 0)
                {
                    builder.AddFace(center, cubeSize, Vector3Int.up, bandTop, basis);
                }

                for (int i = 0; i < Sides.Length; i++)
                {
                    if (k >= drops[i])
                    {
                        continue;
                    }

                    int color = snowy ? snow + Shade(u, h, v)
                        : rocky ? Rock + Shade(u, h, v)
                        : bandTop;
                    builder.AddFace(center, cubeSize, Sides[i], color, basis);
                }
            }

            if ((!rocky || volcano) && !IsTrunk(u, v))
            {
                AddDecorationFor(builder, u, v, height, source, biome, purpose);
            }
        }

        private void AddColumn(MeshBuilder builder, ChunkVoxels voxels, int u, int v, BuildPurpose purpose)
        {
            if (_surface.IsInEdgeBand(u + 0.5f, v + 0.5f))
            {
                AddBandColumn(builder, u, v, purpose);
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
            // 색·구역·군계는 경계 둘레에서 이웃 열과 섞은 좌표로 읽는다(높이·충돌·장식 자리는 원래 열).
            BlendCoords(u, v, out int bu, out int bv);
            Int3 look = bu == u && bv == v ? source : _surface.SourceColumn(bu, bv);
            Biome biome = _scatter.BiomeAt(look);
            // 모서리 가까운 열은 모서리 너머 이웃 면 군계와 불규칙하게 뒤섞여 칠해진다.
            bool bandMixed = TryBandMix(u, v, out BiomeKind bandBiome);
            BiomeKind columnBiome = _biomes == null ? BiomeKind.Grass : bandMixed ? bandBiome : SlotBiomeAt(look);
            // 화산 고지대는 눈 대신 재가 덮는다. 바위도 바닥과 같은 현무암이라 소품을 받는다.
            bool volcano = columnBiome == BiomeKind.Volcano;
            int snow = volcano ? PC(PropColor.AshCap) : Snow;
            // 큐브 화면과 같은 기준: 높이 솟은 능선 꼭대기만 바위다.
            bool rocky = height > _surface.RockHeight;
            int above = height - _surface.Width;
            int everest = _surface.MaxHeight - _surface.Width - 1;
            bool snowy = above > everest * 55 / 100;
            int waterDepth = _surface.WaterDepthAt(u, v);
            // 입구 구덩이: 벽 턱(2~3칸)은 동굴벽 회색, 바닥(4칸 이상)은 거의 검정으로 칠해 깊이가 읽히게 한다(디렉터 2026-12-15 재재지적). PROVISIONAL(확정 아님).
            int sunkDepth = waterDepth == 0 ? _surface.SunkDepthAt(u, v) : 0;
            bool pondShore = waterDepth == 0 && columnBiome != BiomeKind.Lake && _surface.IsShoreAt(u, v);
            bool isShore = waterDepth == 0 && !pondShore && _surface.IsShoreAt(u, v);
            // 입구 둘레 주황 칠은 구덩이 바닥을 납작한 판처럼 보이게 해서 뺐다(디렉터 2026-12-15: 마인크래프트처럼 파인 구덩이). 입구 표시는 마커·구덩이 벽·횃불이 맡는다.
            int surfaceColor = snowy ? snow : rocky ? Rock : SurfaceColorFor(look, biome, InTreeShadow(u, v), bandMixed ? bandBiome : null);

            bool useComparison = _lookProfile != null
                && _lookProfile.ContainsOnFace(_surface.FaceNormal, u, v)
                && IsLookBiome(look)
                && !clipped
                && (volcano || (!snowy && !rocky))
                && MouthColorAt(u, v) == null;
            if (useComparison)
            {
                // 장소 규칙을 쓰는 초원은 그늘을 셰이더가 흙·낙엽으로 섞으므로 각진 그림자 색을 쓰지 않는다.
                surfaceColor = pondShore || (!UsePlaces(u, v, source) && InTreeShadow(u, v)) ? CompTreeShadow : CompGrass;
                if (surfaceColor == CompGrass)
                {
                    surfaceColor = TexturedToneColor(bu, bv, _surface.ZoneAt(bu, bv), volcano && snowy, surfaceColor);
                }

                snowy = false;
                rocky = false;
            }

            bool graytailColumn = useComparison && _lookProfile.Graytail;
            bool ledgeColumn = graytailColumn && UseLedges && !clipped && UsePlaces(u, v, source);

            // 그리는 깊이 아래까지 뚫린 곳은 어두운 바닥으로 막아 하늘이 비치지 않게 한다.
            if (!voxels.IsSolid(u, voxels.Low, v) && voxels.Low < height)
            {
                builder.AddFace(PositionFor(purpose, u + 0.5f, voxels.Low - 0.5f, v + 0.5f), Vector3.one, Vector3Int.up, CutCap, BasisAt(u + 0.5f, v + 0.5f));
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
            // 1블록 잔기복(GroundRelief)을 그대로 쓰면 반투명 지붕이 체스판처럼 끊겨 떠 보이므로, 매끄러운 원본 지형 높이(UnfilteredHeightAt)로 지붕 윤곽을 그린다.
            int smoothRoofTop = _surface.UnfilteredHeightAt(u, v);
            if (clipped && smoothRoofTop > height)
            {
                Vector3 ghostCenter = PositionFor(purpose, u + 0.5f, smoothRoofTop - 0.5f, v + 0.5f);
                builder.AddFace(ghostCenter, Vector3.one, Vector3Int.up, RoofGhost, columnBasis);
            }
            var faceLoopScope = FaceLoopMarker.Auto();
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
                    center = PositionFor(purpose, u + 0.5f, h + 0.5f, v + 0.5f);
                    hasCenter = true;
                    // 윗면 명암은 무작위가 아니라 높이 단계로 정한다: 한 칸 오르는 곳마다 색이 바뀌어 디딜 면이 보인다.
                    // 걷어낸 열의 맨 위는 위가 실제로 고체면 단면(CutCap), 빈칸이면 통로 바닥이다.
                    int top = voxels.IsCut(u, h + 1, v) ? CutCap
                        : h == height - 1 && height >= _surface.GroundFloor && !clipped
                            ? (sunkDepth >= 4 ? PitDeep + (height % 3) // 바닥만 어둡게: 깊이는 바닥색과 벽 단차가 말해 준다. 입구 쪽 턱(2~3칸)은 주변 지면 색을 따른다(디렉터 2026-12-16). PROVISIONAL(확정 아님).
                                : !bandMixed && ZoneTopColor(bu, bv, waterDepth) is int zc && zc >= 0 ? zc
                                : waterDepth > 0 ? (waterDepth <= 2 ? WaterShallow : WaterDeep)
                                : isShore ? ShoreSand
                                : surfaceColor + (height % 3))
                        : CaveFloor + (h % 3);
                    if (graytailColumn && h == height - 1 && !clipped)
                    {
                        builder.Info = TopFaceInfo(voxels, u, v, height, columnBasis);
                        if (waterDepth > 0)
                        {
                            builder.Info += new Vector2(WaterInfoFraction(u, v, waterDepth), 0f);
                        }

                        if (UsePlaces(u, v, source))
                        {
                            SetPlaceCorners(builder, u, v);
                        }
                        else if (UsePlaceGround(u, v, source))
                        {
                            SetPlaceGroundCorners(builder, u, v, source);
                        }
                    }

                    builder.AddFace(center, Vector3.one, Vector3Int.up, top, columnBasis);
                    if (purpose == BuildPurpose.Screen && top >= CaveFloor && top < CaveFloor + 3 && readsVoxels && h < realTop - (3 * Refine))
                    {
                        TryAddCaveDecor(builder, voxels, u, h, v, columnBiome, columnBasis);
                    }
                }

                // 굴 천장: 아래가 빈 칸이면 아랫면을 그린다. 지붕을 셰이더로 비우거나 카메라가 낮아져 굴 안쪽에서 올려다볼 때 천장이 뚫려 보이지 않게 한다.
                // 충돌 메시에는 넣지 않는다(걷기 규칙의 머리 여유와 캡슐 키가 달라 낮은 통로에서 걸릴 수 있다).
                if (purpose == BuildPurpose.Screen && readsVoxels && h > voxels.Low && !voxels.IsSolid(u, h - 1, v))
                {
                    if (!hasCenter)
                    {
                        center = ToPosition(u + 0.5f, h + 0.5f, v + 0.5f);
                        hasCenter = true;
                    }

                    builder.AddFace(center, Vector3.one, Vector3Int.down, CaveWall + (h % 3), columnBasis);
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
                        : useComparison && _lookProfile.Meadow && realTop - 1 - h == 0 ? CompGrassSide + (h % 3)
                        : !useComparison && _biomes != null ? StratumColor(columnBiome, realTop - 1 - h, h)
                        : realTop - 1 - h < SoilDepth ? (useComparison ? CompDirt : Dirt) + (h % 3)
                        : useComparison ? CompStone : Stone;
                    if (!hasCenter)
                    {
                        center = PositionFor(purpose, u + 0.5f, h + 0.5f, v + 0.5f);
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
                    if (purpose == BuildPurpose.Screen && readsVoxels && h < realTop - (3 * Refine))
                    {
                        TryAddTorch(builder, voxels, u, h, v, side, columnBasis);
                    }
                }
            }

            faceLoopScope.Dispose();
            // 곡면 보정 벽은 걷어낸 열에도 필요하다: 멀리 둥근 면에서는 높이가 다른 이웃 사이에 실틈이 생겨 하늘이 비친다(마젠타 배경 캡처로 확인).
            using (MissingWallsMarker.Auto())
            {
                AddMissingWalls(builder, voxels, u, v, height, rocky, snowy, clipped, purpose, useComparison, ledgeColumn);
            }

            // 깊은 물(수심 3+) 위에는 떠 있는 수련·솟은 바위만 놓는다(DetailScatter.Cover). 징검길 위는 비운다.
            if (clipped || (rocky && !volcano) || height < _surface.GroundFloor || IsTrunk(u, v)
                || (waterDepth > 2 && _surface.ZoneAt(u, v) != SurfaceZone.DeepWater))
            {
                return;
            }

            using (CausewayMarker.Auto())
            {
                AddCausewayStone(builder, u, v, height, purpose);
            }

            using (DecorationMarker.Auto())
            {
                AddDecorationFor(builder, u, v, height, source, biome, purpose);
            }

            // 낙엽 등 자잘한 장식은 화면에만 놓는다(충돌 메시에는 넣지 않는다).
            if (purpose == BuildPurpose.Screen)
            {
                using (LitterMarker.Auto())
                {
                    AddLitter(builder, u, v, height, source);
                }
            }
        }

        // 굴 벽 칸 (u, h, v) 의 옆면이 바닥에서 두 칸 위이고 앞이 트여 있으면, 일부에 횃불을 꽂는다. 고르는 기준은 복셀 모양과 해시뿐이라 지붕을 걷어내도 같은 자리다.
        private void TryAddTorch(MeshBuilder builder, ChunkVoxels voxels, int u, int h, int v, Vector3Int side, MeshBasis basis)
        {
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
        private void AddMissingWalls(MeshBuilder builder, ChunkVoxels voxels, int u, int v, int height, bool rocky, bool snowy, bool clipped, BuildPurpose purpose, bool useComparison = false, bool ledgeColumn = false)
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
                int needed = Mathf.Min(voxels.GroundDrop(u, v, nextU, nextV), drawn + BandWallDepth);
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
                        : useComparison && _lookProfile.Meadow && h == height - 1 ? CompGrassSide + (h % 3)
                        : !useComparison && _biomes != null ? StratumColor(SlotBiomeAt(_surface.SourceColumn(u, v)), k, h)
                        : k < SoilDepth ? (useComparison ? CompDirt : Dirt) + (h % 3)
                        : useComparison ? CompStone : Stone;
                    if (ledgeColumn && color >= CompGrass)
                    {
                        SetLedgeWall(builder, u, v, side, k);
                    }

                    builder.AddFace(PositionFor(purpose, u + 0.5f, h + 0.5f, v + 0.5f), Vector3.one, side, color, basis);
                }
            }
        }

        // 복셀이 지형을 그리는 구획의 열 장식: AddColumn 의 끝부분(징검돌·장식·낙엽)을 같은 조건으로 따로 부른다. 지형 면은 만들지 않는다.
        // 걷어낸 열(clipped)은 복셀 구획에서 화면 전용 절단이 처리하므로 여기서는 없다고 본다.
        private void AddColumnProps(MeshBuilder builder, int u, int v, BuildPurpose purpose)
        {
            int height = _surface.HeightAt(u, v);
            if (height == 0)
            {
                return;
            }

            Int3 source = _surface.SourceColumn(u, v);
            bool rocky = height > _surface.RockHeight;
            if (_surface.IsInEdgeBand(u + 0.5f, v + 0.5f))
            {
                bool bandMixed = TryBandMix(u, v, out BiomeKind bandBiome);
                bool bandVolcano = _biomes != null && (bandMixed ? bandBiome : SlotBiomeAt(source)) == BiomeKind.Volcano;
                if ((!rocky || bandVolcano) && !IsTrunk(u, v))
                {
                    AddDecorationFor(builder, u, v, height, source, _scatter.BiomeAt(source), purpose);
                }

                return;
            }

            BlendCoords(u, v, out int bu, out int bv);
            Int3 look = bu == u && bv == v ? source : _surface.SourceColumn(bu, bv);
            Biome biome = _scatter.BiomeAt(look);
            bool mixed = TryBandMix(u, v, out BiomeKind mixBiome);
            BiomeKind columnBiome = _biomes == null ? BiomeKind.Grass : mixed ? mixBiome : SlotBiomeAt(look);
            bool volcano = columnBiome == BiomeKind.Volcano;
            int waterDepth = _surface.WaterDepthAt(u, v);
            if ((rocky && !volcano) || height < _surface.GroundFloor || IsTrunk(u, v)
                || (waterDepth > 2 && _surface.ZoneAt(u, v) != SurfaceZone.DeepWater))
            {
                return;
            }

            AddCausewayStone(builder, u, v, height, purpose);
            AddDecorationFor(builder, u, v, height, source, biome, purpose);
            if (purpose == BuildPurpose.Screen)
            {
                AddLitter(builder, u, v, height, source);
            }
        }

        // 한 열 바닥의 장식을 용도에 맞게 놓는다. 어디에 놓을지(칸 선택·발자국 지면·구덩이 제외)는 화면·충돌이 같고,
        // 화면은 풀·꽃·소품 빌보드(AddDecoration)를, 충돌은 막히는 바위·통나무 상자(AddBoulderCollision)만 넣는다.
        private void AddDecorationFor(MeshBuilder builder, int u, int v, int height, Int3 source, Biome biome, BuildPurpose purpose)
        {
            if (!TryDecorationSpot(u, v, height, source, out int ground))
            {
                return;
            }

            if (purpose == BuildPurpose.Collision)
            {
                AddBoulderCollision(builder, u, v, ground, source, biome);
                return;
            }

            AddDecoration(builder, u, v, ground, source, biome);
        }

        // 장식을 놓을 수 있는 열인가(화면·충돌 공통). 놓을 수 있으면 발자국 아래 지면 높이를 ground 로 돌려준다.
        private bool TryDecorationSpot(int u, int v, int height, Int3 source, out int ground)
        {
            ground = height;

            // 세밀한 열 Refine² 개가 같은 큐브 열을 읽으므로 그중 한 열에만 놓고, 장식이 커진 만큼 넓이당 개수를 유지하려고 일부만 남긴다.
            if (u % Refine != 0 || v % Refine != 0 || Hash(source, 4) % (PropScale * PropScale / (Refine * Refine)) != 0)
            {
                return false;
            }

            // 소품은 기준 열보다 옆으로 PropScale 칸까지 퍼진다. 기준 열 높이만 쓰면 이웃이 낮은 곳(암반 가장자리·도랑·오르내림 비탈)에서 허공에 뜬다.
            if (!TryFootprintGround(u, v, height, out ground))
            {
                return false;
            }

            // 입구 구덩이 안에는 풀·꽃·소품을 심지 않는다: 바닥에 풀이 자라면 "어두운 풀밭"으로 읽혀 파인 걸 못 알아본다(디렉터 2026-12-15). PROVISIONAL(확정 아님).
            return !_surface.IsSunkAt(u, v);
        }

        // 한 열 바닥의 작은 장식(화면 전용). 군계(BiomeKind)와 지표 구역이 소품을 정한다(DetailScatter.PropAt). 군계 미적용 상태만 지대(Biome)가 정한다.
        // 초원 소품 색 바꾸기는 폐기했다: 모든 소품은 한 군계에만 속한다.
        private void AddDecoration(MeshBuilder builder, int u, int v, int height, Int3 source, Biome biome)
        {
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
            void Box(float du, float up, float dv, Vector3 boxSize, int color) =>
                builder.AddBox(ToPosition(u + (du * PropScale), height + (up * PropScale), v + (dv * PropScale)), boxSize * PropScale, color, BasisAt(u + (du * PropScale), v + (dv * PropScale)));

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

        // 소품이 덮는 칸(기준 열 ~ +PropScale)의 가장 낮은 지면 높이. 높이 차가 한 단(Refine)을 넘으면 비탈·벽 끝이라 놓지 않는다(false).
        // 약간 기운 곳은 낮은 쪽에 맞춰 높은 쪽에 살짝 묻힌다. PROVISIONAL(확정 아님): 한 단 한도.
        private bool TryFootprintGround(int u, int v, int height, out int ground)
        {
            int lowest = height;
            int highest = height;
            int far = PropScale - 1;
            int mid = far / 2;
            for (int i = 0; i < 5; i++)
            {
                int cu = u + (i == 1 || i == 3 ? far : i == 4 ? mid : 0);
                int cv = v + (i == 2 || i == 3 ? far : i == 4 ? mid : 0);
                int near = _surface.HeightAt(cu, cv);
                lowest = Mathf.Min(lowest, near);
                highest = Mathf.Max(highest, near);
            }

            ground = lowest;
            return highest - lowest <= Refine;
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
        private void AddCausewayStone(MeshBuilder builder, int u, int v, int height, BuildPurpose purpose)
        {
            if (_biomes == null || _surface.WaterDepthAt(u, v) <= 2 || !_surface.Terrain.IsCausewayStoneAt(_surface.SourceColumn(u, v)))
            {
                return;
            }

            builder.AddBox(PositionFor(purpose, u + 0.5f, height + 0.3f, v + 0.5f), new Vector3(0.9f, 0.6f, 0.9f), ZoneBase + 10, BasisAt(u + 0.5f, v + 0.5f));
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

        private int Shade(int u, int h, int v)
        {
            return Hash(new Int3(u, h, v), 3) % 3;
        }
    }
}
