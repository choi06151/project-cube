using System;
using System.Collections.Generic;
using CUBE.Player;
using CUBE.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 확대 화면의 탐험: 클릭한 면의 상세 지면(블록 1개 = 1 단위)을 도트 캐릭터가 걷는다.
    /// 모서리 이웃 면도 미리 그려 같은 탐험자 안에서 이어 걷는다.
    /// </summary>
    public sealed partial class SlotExplorer : IDisposable, IDetailCameraTarget
    {

        // PROVISIONAL(확정 아님): 시험용 수치. 화면 반높이는 캐릭터 키의 6배로 두어 주변 지형도 함께 보이게 한다.
        // 디렉터 결정(2026-12-09, 임시): 걷기를 2배로 올려 슬롯 한 변을 약 15초에 건넌다(이전 30초).
        // 캐릭터 크기(블록). 나무·장식과 같은 배율이다.
        /// <summary>PROVISIONAL: relative size of the player and the orthographic view during exploration.</summary>
        public const float ExplorationScale = 0.8f;

        // PROVISIONAL(확정 아님): 진입 자리를 찾는 간격(원본 칸).
        private const int SpawnSearchStep = 6;

        private const float HeroScale = DetailWorld.PropWorld * ExplorationScale;
        // 디렉터 확정(2026-12-10): 슬롯이 3배 넓어져도 이동 속도는 유지한다(17.6 상세 블록/초 = 8.8 월드 단위/초, 396칸 기준 평탄 45초).
        private const float WalkBlocksPerSecond = SlotScale.ExplorerWalkBlocksPerSecond;

        /// <summary>PROVISIONAL: 확대 화면 카메라 피치(도). 30도 = 레퍼런스의 아이소메트릭 쿼터뷰(45도는 거의 탑다운으로 보인다).</summary>
        public const float DetailPitch = 30f;

        // PROVISIONAL: 디렉터 요청(2026-12-09)으로 시야를 좁힌다(10 → 7). 캐릭터 크기는 보류.
        private const float DefaultViewHalfHeight = 4f * DetailWorld.PropWorld * ExplorationScale;
        private const float MinViewHalfHeight = 3f * DetailWorld.PropWorld * ExplorationScale;
        private const float MaxViewHalfHeight = 60f * ExplorationScale;

        // PROVISIONAL(확정 아님): 56px 시트의 캐릭터(약 48px)가 약 1블록 높이가 되도록 한다. 발 피벗은 시트 아래에서 6px.
        private const float SheetPixelsPerBlock = 48f;
        private const float SheetFeetPivotPixels = 6f;
        private const float IdleFrameSeconds = 0.15f;
        private const float WalkFrameSeconds = 0.1f;
        // 굴 입구 가장자리에서 지붕이 번갈아 걸릴 때 화면이 깜빡이지 않게, 하늘 아래로 나와 이 시간이 지나야 다시 덮는다.
        private const float UncoverHoldSeconds = 0.4f;
        // PROVISIONAL(확정 아님): 지하 지도가 따라가는 가로 거리와, 다시 만드는 이동 거리(블록).
        // PROVISIONAL(확정 아님): 굴 지도 한 번 만드는 데 에디터에서 반경 96칸 약 49ms, 64칸 약 21ms, 48칸 약 16ms(2026-12-16 측정).
        // 자주·크게 만들면 걸을 때 끊기므로 반경 64칸, 24칸 이동마다 다시 만든다(플레이어 둘레 40칸 이상이 항상 지도 안).
        private const int CaveMapRadius = 32 * DetailWorld.Refine;
        private const int CaveMapStep = 12 * DetailWorld.Refine;
        private const int NearCaveReach = 12; // PROVISIONAL(확정 아님): 입구에서 이 칸(굵은 칸) 안이면 굴을 미리 연다.
        // PROVISIONAL(확정 아님): 도착 때 한 번에 만드는 구획 수.
        private const int ArrivalChunkBudget = 120;

        // PROVISIONAL(확정 아님): 걷는 중 한 프레임에 구획 만들기에 쓰는 최대 시간(ms). 굴 지도가 바뀌어 구획이 한꺼번에 낡아도 멈춤이 이 안에 든다.
        private const float StreamMilliseconds = 3f;

        // PROVISIONAL(확정 아님): 룩 교체 직후 다시 만드는 구획의 프레임당 시간 한도와 그 기간(프레임).
        private const float LookCatchUpMilliseconds = 8f;
        private const int LookCatchUpFrames = 300;
        private int _lookCatchUpFrames;

        // 가장 최근 스트리밍에서 범위 안에 아직 못 만든 구획 수(처음엔 모름 = 최대값).
        private int _streamRemaining = int.MaxValue;

        /// <summary>
        /// 도착 지점 가까운 둘레 지형이 만들어졌는가(반경 <see cref="ArrivalCoreShare"/> 안 구획 전부 + 서 있는 곳 충돌). 구름 로딩이 이게 참이 된 뒤에 걷힌다.
        /// </summary>
        public bool IsArrivalReady => _world != null && _world.CountUnbuiltChunks(_u, _v, StreamRadius(ArrivalViewHalfHeight) * ArrivalCoreShare) == 0 && _world.HasUsableCollision(_u, _v, _cave.NeedsFullCollision) && _world.PocNearVisualReady;

        // PROVISIONAL(확정 아님): 구름이 걷히기 위해 다 만들어져야 하는 반경 비율. 바깥 고리는 구름이 걷히는 동안·탐험 중 이어 만든다(지면 높이 타일이 처음엔 타일당 약 0.2초라 전부 기다리면 수십 초).
        private const float ArrivalCoreShare = 0.5f;

        // PROVISIONAL(확정 아님): 구역 캐시 예열 반경(칸)·간격·PrepareArrival 시간 중 쓰는 비율.
        private const int ZoneWarmRadius = 60;
        private const int ZoneWarmStep = 2;
        private const float ZoneWarmShare = 1f;
        private int _zoneWarmNext;
        private bool _zoneWarmDone;
        // PROVISIONAL(확정 아님): 이웃 면 미리 만들기의 프레임당 구획 수·시간(ms). 도착(ArrivalChunkBudget)처럼 한 번에 몰아 만들지 않는다.
        private const int PreloadChunkBudget = 40;
        private const float PreloadMilliseconds = 4f;
        private const int IdleFrames = 4;
        private const int WalkFrames = 8;

        /// <summary>진입 연출이 시작되는 화면 반높이(블록).</summary>
        public const float ArrivalViewHalfHeight = 14f * DetailWorld.PropWorld * ExplorationScale;

        private readonly TerrainField _terrain;
        private readonly CubePlacement _placement;
        private readonly Transform _parent;
        private readonly BiomeMap _biomes;
        private readonly WeatherMap _weather;
        private readonly List<FaceContext> _faceContexts = new();
        private DetailLookProfile _lookProfile;
        private DetailSurface _surface;
        private DetailWorld _world;
        private FaceWalker _walker;
        private FaceFrame _faceFrame;
        private readonly Transform _player;

        // 확대 화면 공간: 지형·캐릭터는 이 아래에 큐브 좌표(내부 좌표)로 놓이고, 이 루트가 지금 서 있는 면을 위(+Y)로 돌린다.
        // 바깥(전투·이펙트·카메라)은 늘 "지면 = x·z, 위 = +Y" 로 읽는다. 공개 위치·방향은 모두 이 화면 좌표다.
        private readonly Transform _space;
        private Quaternion _view = Quaternion.identity;
        private readonly SpriteRenderer _sprite;
        private readonly SpriteRenderer _reflection;

        // PROVISIONAL(확정 아님): 경계에 도달하기 전에 이웃 지면 메시를 준비하는 거리(상세 블록).
        private const float EdgePreloadBand = 240f;
        // 물리 위치가 경계를 이만큼(블록) 넘은 뒤에야 이웃 면으로 넘긴다(경계 위에서 면이 번갈아 바뀌지 않게).
        private const float EdgeRequestOvershoot = 0.25f;
        private const float EdgeTransitionTolerance = 1f;

        // PROVISIONAL(확정 아님): 충돌 구획을 미리 준비하는 구획 수·시간, 이웃 면 충돌을 읽는 모서리 거리(블록), 화면 높이가 단차를 따라가는 속도.
        private const float CollisionBudgetMilliseconds = 3f;
        private const float EdgeCollisionBand = 48f;
        private readonly FaceOwnerGate _ownerGate = new(); // 담당 면 전환 여유(기본 6칸, 방금 떠난 면으로 되돌아가면 더 큼). PROVISIONAL(확정 아님)
        private const float StepLagRate = 18f;
        private const float MaxStepLag = 1.5f;

        // 캡슐 물리: 위치는 물리 월드 좌표(정규 좌표)이고 (u, v, 높이)는 거기서 되돌려 구한다.
        private readonly CapsuleMotor _motor = new();
        private float _stepLag;
        // 화면 높이(Focus)가 지면 기준보다 떠 있는 높이(월드). 공중에서는 지면까지의 거리, 착지한 뒤에는 착지 순간의 차이에서 서서히 0 으로 간다.
        // 착지 때 지면 기준이 한 번에 튀면 그 기준을 쓰는 카메라·입자·안개가 같이 출렁인다(사용자 제보 2026-12-15).
        private float _groundLift;

        // 카메라 초점용 공중 보정. 구덩이 가장자리를 넘는 순간 발 아래 바닥이 한 번에 깊어져 _groundLift 가 뛰는데(굴 입구 실측 5칸),
        // 그대로 쓰면 카메라 목표가 순간이동한다. 한 프레임에 크게 뛴 변화만 부드럽게 따라가고 점프 같은 연속 변화는 그대로 쓴다.
        // PROVISIONAL(확정 아님).
        private float _cameraLift;
        private float _cameraLiftResidual;
        private float _prevGroundLift;
        private const float CameraLiftJumpThreshold = 0.6f;
        private const float CameraLiftCatchUpRate = 6f;
        private float _airRefFeet;
        private bool _wasAirborne;
        private bool _jumpRequested;
        private readonly CavePresence _cave = new();
        private int _pendingFallDamage;
        private Vector3 _safeCanonical;

        // 마지막으로 딛은 자리의 발 높이(블록). 이보다 VoidFallRescueBlocks 넘게 더 내려가면 충돌이 없는 곳으로 빠진 것으로 보고 되돌린다.
        private float _safeFeet;

        // PROVISIONAL(확정 아님): 허공 추락 구조 기준(블록). 옛 기준(-4)은 발 높이가 2000대라 절대 걸리지 않았다. 절벽 낙하는 이보다 훨씬 짧다.
        private const float VoidFallRescueBlocks = 160f;
        private float _airHeight;
        private bool _visible;
        private Int3? _edgeRequest;
        private float _u;
        private float _v;
        private int _feet;
        private float _shownFeet;
        private float _openSkySeconds;
        private Int3 _caveOrigin;
        // 나눠서 만드는 중인 굴 지도. 다 되면 _world.Cave 로 바꿔 끼운다(이미 쓰는 지도가 없으면 만드는 중에도 바로 쓴다).
        private CaveMap _buildingCave;
        private const float CaveBuildMillisecondsPerFrame = 2f; // PROVISIONAL(확정 아님)
        private Int3 _nearCaveProbe;
        private float _walkClock;
        private readonly Sprite[] _sheetSprites;
        private PlayerFacing _facing = PlayerFacing.South;

        /// <param name="slotPosition">클릭한 슬롯의 현재 격자 위치. 그 면의 가운데에서 시작한다.</param>
        /// <param name="faceNormal">클릭한 바깥면의 법선.</param>
        public SlotExplorer(
            Transform parent,
            TerrainField terrain,
            CubePlacement placement,
            Int3 slotPosition,
            Int3 faceNormal,
            Texture2D playerSheet = null,
            BiomeMap biomes = null,
            WeatherMap weather = null)
        {
            _parent = parent;
            _terrain = terrain;
            _placement = placement;
            _biomes = biomes;
            _weather = weather;
            _space = new GameObject("DetailSpace").transform;
            _space.SetParent(parent, false);
            SetActiveFace(CreateFaceContext(faceNormal));

            _player = new GameObject("Explorer").transform;
            _player.localScale = Vector3.one * HeroScale;
            _player.SetParent(_space, false);

            GameObject shadowCaster = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            shadowCaster.name = "ShadowCaster";
            UnityEngine.Object.Destroy(shadowCaster.GetComponent<Collider>());
            shadowCaster.transform.SetParent(_player, false);
            shadowCaster.transform.localPosition = new Vector3(0f, 0.5f, 0f);
            shadowCaster.transform.localScale = new Vector3(0.6f, 0.5f, 0.6f);
            shadowCaster.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.ShadowsOnly;

            _sheetSprites = CutSheet(playerSheet);
            Sprite sprite = _sheetSprites != null
                ? _sheetSprites[0]
                : CUBE.Shared.PlaceholderHeroSprite.Create();
            _sprite = AddSprite("Sprite", sprite);
            // 호수 위에서만 켜지는 수면 반사: 몸을 물 아래로 뒤집어 옅게 비춘다(디렉터 요청 2026-12-19).
            _reflection = AddSprite("Reflection", sprite);
            _reflection.sortingOrder = _sprite.sortingOrder - 1;
            _reflection.enabled = false;
            // 반사는 파낸 바닥 지형에 깊이로 가려지면 안 보이므로 깊이 판정 없이 그린다(몸 아래 한 사람 키 정도만 퍼지는 작은 효과).
            Shader spriteShader = Shader.Find("Sprites/Default");
            if (spriteShader != null)
            {
                var reflectionMaterial = new Material(spriteShader) { name = "LakeReflection", hideFlags = HideFlags.HideAndDontSave };
                reflectionMaterial.SetInt("unity_GUIZTestMode", (int)UnityEngine.Rendering.CompareFunction.Always);
                _reflection.sharedMaterial = reflectionMaterial;
            }

            Spawn(slotPosition);

            Visible = false;
        }

        /// <summary>상세 지면과 캐릭터를 보일지.</summary>
        public bool Visible
        {
            set
            {
                _visible = value;
                foreach (FaceContext context in _faceContexts)
                {
                    context.World.Visible = value && IsCurrentOrAdjacent(context);
                }

                _player.gameObject.SetActive(value);
            }
        }

        /// <summary>상세 공간에서 카메라가 볼 점.</summary>
        public Vector3 Focus => _view * LocalFocus;

        // 내부(큐브) 좌표의 캐릭터 발 위치.
        private Vector3 LocalFocus => _world.ToPosition(_u, _shownFeet, _v);

        // 점프 높이를 뺀 지면 기준 초점. 카메라와 지형 표시가 점프 때 같이 오르내리면 화면 전체가 출렁이므로(사용자 제보 2026-12-15) 플레이어만 뜨게 한다.
        private Vector3 GroundLocalFocus => LocalFocus - (CubeNormal * _groundLift);

        /// <summary>내부(큐브) 좌표 → 화면 좌표 회전. 면을 넘을 때 바뀐다(<see cref="ViewVersion"/>).</summary>
        public Quaternion ViewRotation => _view;

        /// <summary>화면 좌표 회전이 바뀔 때마다 1씩 는다. 카메라처럼 화면 좌표를 기억하는 쪽이 따라 돌린다.</summary>
        public int ViewVersion { get; private set; }

        /// <summary>지금 면 좌표 u 축의 화면 방향(지면 접선에 투영).</summary>
        public Vector3 FaceRightVector => _view * Vector3.ProjectOnPlane(ToVector(_faceFrame.Right), CubeNormal).normalized;

        /// <summary>지금 면 좌표 v 축의 화면 방향(지면 접선에 투영).</summary>
        public Vector3 FaceForwardVector => _view * Vector3.ProjectOnPlane(ToVector(_faceFrame.Forward), CubeNormal).normalized;

        /// <summary>지금 면 바깥 법선의 화면 방향(평평한 곳에서는 +Y).</summary>
        public Vector3 FaceUpVector => _view * ToVector(_faceFrame.Up);

        /// <summary>플레이어를 화면 가운데보다 약간 위에 두어 앞쪽 지형을 넓게 보여 주는 카메라 초점.</summary>
        public Vector3 CameraFocus(Quaternion cameraRotation)
        {
            Vector3 screenUpOnGround = Vector3.ProjectOnPlane(cameraRotation * Vector3.up, SurfaceNormal).normalized;
            return Focus - (SurfaceNormal * _cameraLift) + (screenUpOnGround * ViewHalfHeight * 0.1f);
        }

        /// <summary>
        /// 햇빛이 비추는 방향(화면 좌표). 평지에서는 "서 있는 면 위쪽에서 비스듬히"(면 기준 고도·방위)이고,
        /// 큐브 모서리 가까이서는 이웃 면 기준 방향과 큐브 좌표에서 섞는다(모서리에서 반반).
        /// 면 기준 방향을 그대로 쓰면 면을 넘는 순간 지형에 대한 빛의 방위가 확 바뀌어 화면이 팟 하고 달라진다.
        /// </summary>
        public Vector3 SunDirection(float elevation, float azimuth, float reach)
        {
            Vector3 local = Quaternion.Euler(elevation, azimuth, 0f) * Vector3.forward;
            Vector3 own = Quaternion.LookRotation(ToVector(_faceFrame.Forward), ToVector(_faceFrame.Up)) * local;
            Vector3 cube = own;
            if (reach > 1f
                && _surface.TryEdgeNeighbor(Mathf.FloorToInt(_u), Mathf.FloorToInt(_v), out _, out int distance, out Int3 normal)
                && distance < reach)
            {
                Vector3 other = Quaternion.LookRotation(ToVector(FaceFrame.ForNormal(normal, _terrain.WorldSize).Forward), ToVector(normal)) * local;
                float weight = 0.5f * (1f - Mathf.SmoothStep(0f, 1f, distance / reach));
                cube = Vector3.Slerp(own, other, weight);
            }

            return _view * cube.normalized;
        }

        /// <summary>현재 둥근 지면의 바깥쪽 단위 법선.</summary>
        public Vector3 SurfaceNormal => _view * CubeNormal;

        // 내부(큐브) 좌표의 둥근 지면 법선.
        private Vector3 CubeNormal
        {
            get
            {
                if (_world.LinearChart)
                {
                    // 선형 좌표계: 서 있는 3D 위치의 몸체 법선(모서리 호에서 면과 무관하게 이어진다).
                    return _world.BodyNormalAt(_world.ToCanonical(_u, _feet, _v));
                }

                SurfaceVector3 normal = _surface.SurfaceNormalAt(_u, _v);
                return new Vector3(normal.X, normal.Y, normal.Z).normalized;
            }
        }

        /// <summary>현재 표면 법선과 카메라 방위각에 맞춘 상세 카메라 회전.</summary>
        public Quaternion DetailCameraRotation(float yaw)
        {
            Vector3 up = CubeNormal;
            Vector3 forward = Vector3.ProjectOnPlane(ToVector(_faceFrame.Forward), up).normalized;
            if (forward.sqrMagnitude < 0.001f)
            {
                forward = Vector3.ProjectOnPlane(ToVector(_faceFrame.Right), up).normalized;
            }

            return _view * Quaternion.LookRotation(forward, up) * Quaternion.Euler(PitchDegrees, yaw, 0f);
        }

        /// <summary>큐브 화면에서 진입 지점의 위치(큐브 중심 원점, 슬롯 한 변 1).</summary>
        public Vector3 CubeFocus
        {
            get
            {
                float scale = (float)CubePlacement.AxisLength / _surface.Width;
                float half = CubePlacement.AxisLength * 0.5f;
                return (ToVector(_faceFrame.Right) * ((_u * scale) - half))
                    + (ToVector(_faceFrame.Up) * (half - 0.1f))
                    + (ToVector(_faceFrame.Forward) * ((_v * scale) - half));
            }
        }

        /// <summary>큐브 화면에서 클릭한 면을 바닥으로 보는 카메라 방향.</summary>
        public Quaternion CubeCameraRotation =>
            Quaternion.LookRotation(ToVector(_faceFrame.Forward), ToVector(_faceFrame.Up)) * Quaternion.Euler(DetailPitch, 45f, 0f);

        /// <summary>직교 카메라 크기(블록).</summary>
        public float ViewHalfHeight { get; private set; } = DefaultViewHalfHeight;

        /// <summary>
        /// 상세 카메라 피치(도). 기본은 <see cref="DetailPitch"/>. 구도 비교 후보가 바꾸며, 규칙·이동 계산에는 쓰이지 않는다.
        /// PROVISIONAL(확정 아님).
        /// </summary>
        public float PitchDegrees { get; set; } = DetailPitch;

        /// <summary>상세 카메라 세로 시야각 덮어쓰기(도). 0 이면 카메라 기본값을 쓴다. 구도 비교용이며 규칙·이동 계산에는 쓰이지 않는다. PROVISIONAL(확정 아님).</summary>
        public float FieldOfViewOverride { get; set; }

        /// <summary>구도 비교용으로 화면 반높이를 직접 정한다(Q/E 줌 한계 안으로 자른다). 기본값 복원은 <see cref="DefaultViewHalfHeightValue"/>.</summary>
        public void OverrideViewHalfHeight(float halfHeight)
        {
            ViewHalfHeight = Mathf.Clamp(halfHeight, MinViewHalfHeight * ViewLimitScale, MaxViewHalfHeight);
        }

        /// <summary>
        /// 큰 블록 시험 프리셋이 화면 반높이 하한을 같은 비율로 낮춘다(기본 1). 규칙·이동 계산에는 쓰이지 않는다. PROVISIONAL(확정 아님).
        /// </summary>
        public float ViewLimitScale { get; set; } = 1f;

        /// <summary>기본 화면 반높이.</summary>
        public static float DefaultViewHalfHeightValue => DefaultViewHalfHeight;

        /// <summary>캐릭터가 지금 있는 슬롯 번호.</summary>
        public int StandingSlotId
        {
            get
            {
                // 중심이 면 경계(u = 면 너비)에 닿아도 마지막 열의 슬롯으로 본다.
                int lastColumn = _surface.Width - 1;
                Int3 cell = _faceFrame.ToWorldCell(new Int3(
                    Mathf.Min(Mathf.FloorToInt(_u), lastColumn) / DetailWorld.Refine,
                    _terrain.WorldSize - 1,
                    Mathf.Min(Mathf.FloorToInt(_v), lastColumn) / DetailWorld.Refine));
                int size = _terrain.SlotSize;
                return _placement.SlotIdAt(new Int3(cell.X / size, cell.Y / size, cell.Z / size));
            }
        }

        /// <summary>지금 슬롯 안에서의 위치(블록).</summary>
        public Vector2Int PositionInSlot => new(Mathf.FloorToInt(_u) % _surface.SlotWidth, Mathf.FloorToInt(_v) % _surface.SlotWidth);

        public int SlotWidth => _surface.SlotWidth;

        /// <summary>이 월드의 시드. 상자 추첨처럼 시드로 정하는 값을 화면 쪽에서 쓰려고 노출한다.</summary>
        public int Seed => _terrain.Seed;

        /// <summary>월드 지형(상자 같은 배치 계획을 시드에서 만들 때 쓴다).</summary>
        public TerrainField Terrain => _terrain;

        /// <summary>현재 배치.</summary>
        public CubePlacement Placement => _placement;

        /// <summary>3군계 배정 정보.</summary>
        public BiomeMap Biomes => _biomes;

        /// <summary>월드 좌표 고정 날씨 정보.</summary>
        public WeatherMap Weather => _weather;

        /// <summary>캐릭터가 지금 서 있는 월드 격자 위치(0..2).</summary>
        public Int3 StandingWorldGridCell
        {
            get
            {
                int lastColumn = _surface.Width - 1;
                Int3 cell = _faceFrame.ToWorldCell(new Int3(
                    Mathf.Min(Mathf.FloorToInt(_u), lastColumn) / DetailWorld.Refine,
                    _terrain.WorldSize - 1,
                    Mathf.Min(Mathf.FloorToInt(_v), lastColumn) / DetailWorld.Refine));
                int size = _terrain.SlotSize;
                int max = CubePlacement.AxisLength - 1;
                return new Int3(
                    Mathf.Clamp(cell.X / size, 0, max),
                    Mathf.Clamp(cell.Y / size, 0, max),
                    Mathf.Clamp(cell.Z / size, 0, max));
            }
        }

        /// <summary>지금 바닥으로 딛고 있는 큰 면 번호(<see cref="FaceSlots"/> 기준).</summary>
        public int StandingFace => FaceSlots.FaceOfNormal(_faceFrame.Up);

        /// <summary>
        /// 캐릭터가 지금 서 있는 슬롯(작은 큐브의 노출 면) 번호 0~53. <see cref="StandingSlotId"/> 는 작은 큐브 번호(0~26)다.
        /// </summary>
        public int StandingFaceSlotId => _placement.FaceSlotIdAt(StandingWorldGridCell, StandingFace);

        /// <summary>지금 면의 표시할 시설(미니맵·화면 가장자리). 탐험 진행자가 채운다.</summary>
        public MapMarkerBoard Markers { get; } = new();

        /// <summary>이 탐험 화면의 빌보드가 같이 읽는 플레이어·날씨 상태.</summary>
        public BillboardFocus BillboardFocus { get; } = new();

        /// <summary>현재 서 있는 슬롯(노출 면)의 군계. 지형·화면이 읽는 값과 같다.</summary>
        public BiomeKind StandingBiome => _biomes != null ? _biomes.OfFaceSlot(StandingFaceSlotId) : BiomeKind.Grass;

        /// <summary>
        /// 가까운 슬롯 경계 너머 군계와 섞는 비율. 경계에서 0.5, <paramref name="reach"/>(블록) 이상 떨어지면 0 이다.
        /// 같은 큐브 면 안만 읽는다(면 모서리는 넘지 않는다). 분위기(후처리·하늘·해)가 경계에서 뚝 바뀌지 않게 하려는 값이다.
        /// </summary>
        public void BiomeBlendNearby(float reach, out BiomeKind other, out float weight)
        {
            BiomeKind own = StandingBiome;
            other = own;
            weight = 0f;
            if (_biomes == null || _surface == null || reach < 1f)
            {
                return;
            }

            int u = Mathf.FloorToInt(_u);
            int v = Mathf.FloorToInt(_v);
            int last = _surface.Width - 1;
            float best = reach;
            for (int direction = 0; direction < 4; direction++)
            {
                int du = direction == 0 ? 1 : direction == 1 ? -1 : 0;
                int dv = direction == 2 ? 1 : direction == 3 ? -1 : 0;
                for (int step = 1; step <= 16; step++)
                {
                    float distance = reach * step / 16f;
                    if (distance >= best)
                    {
                        break;
                    }

                    int su = u + Mathf.RoundToInt(du * distance);
                    int sv = v + Mathf.RoundToInt(dv * distance);
                    if (su < 0 || sv < 0 || su > last || sv > last)
                    {
                        break;
                    }

                    BiomeKind biome = _surface.Terrain.BiomeAt(_surface.SourceColumn(su, sv), _biomes);
                    if (biome != own)
                    {
                        best = distance;
                        other = biome;
                        break;
                    }
                }
            }

            // 큐브 모서리 가까이서는 모서리 너머 이웃 면 군계와도 섞는다(면을 넘어가는 순간에도 이어지게 경계에서 반반).
            if (_surface.TryEdgeNeighbor(u, v, out int edgeSlot, out int edgeDistance) && edgeDistance < best)
            {
                BiomeKind across = _biomes.OfFaceSlot(edgeSlot);
                if (across != own)
                {
                    best = edgeDistance;
                    other = across;
                }
            }

            if (other != own)
            {
                float t = Mathf.SmoothStep(0f, 1f, best / reach);
                weight = 0.5f * (1f - t);
            }
        }

        /// <summary>현재 서 있는 월드 좌표의 고정 날씨.</summary>
        public WeatherKind StandingWeather => _weather != null ? _weather.AtWorldCell(StandingWorldGridCell) : WeatherKind.Clear;

        /// <summary>서 있는 곳이 호수 물가 모래 띠(기슭)인가. 모래 발자국이 남는 자리다.</summary>
        public bool StandingOnBeach => _surface.IsShoreAt(Mathf.FloorToInt(_u), Mathf.FloorToInt(_v));

        /// <summary>지금 발밑 열의 지표 구역(수레길·용암 홈·빙판 등).</summary>
        public SurfaceZone StandingZone =>_surface.ZoneAt(Mathf.FloorToInt(_u), Mathf.FloorToInt(_v));

        /// <summary>지금 발밑이 초원 키 큰 풀 패치인가.</summary>
        public bool StandingTallGrass => _surface.IsTallGrassAt(Mathf.FloorToInt(_u), Mathf.FloorToInt(_v));

        /// <summary>면 한 변의 세밀한 열 수.</summary>
        public int FaceWidth => _surface.Width;

        /// <summary>지금 면의 지형 그림(큰 지도·미니맵 바탕). <see cref="StepTerrainJobs"/>가 다 만들기 전에는 null.</summary>
        public Texture2D TerrainMap => _world?.MapTexture;

        /// <summary>미니맵용 평면색 도트 지형 그림. <see cref="StepTerrainJobs"/>가 다 만들기 전에는 null.</summary>
        public Texture2D MiniMap => _world?.MiniTexture;

        /// <summary>플레이어가 바라보는 화면 기준 방향(미니맵 화살표용).</summary>
        public PlayerFacing Facing => _facing;

        /// <summary>지금 면에 놓인 화면 규모 지형물 목록(지금까지 찾은 것).</summary>
        public System.Collections.Generic.IReadOnlyList<GroundFeature> TerrainFeatures() => _world == null ? System.Array.Empty<GroundFeature>() : _world.PlacedFeatures();

        /// <summary>지도용 지형 그림·지형물 훑기를 프레임당 budgetMs 만큼 이어 한다. 도착 직후 멈추지 않게 조금씩 한다.</summary>
        public void StepTerrainJobs(float budgetMs)
        {
            if (_world == null)
            {
                return;
            }

            // 지금 서 있는 슬롯(면 3x3 중 한 칸)을 먼저 읽어 미니맵을 일찍 띄운다.
            Vector2 fraction = FaceFraction;
            int column = Mathf.Clamp(Mathf.FloorToInt(fraction.x * 3f), 0, 2);
            int row = Mathf.Clamp(Mathf.FloorToInt(fraction.y * 3f), 0, 2);
            if (!_world.StepMapTexture(budgetMs, column, row))
            {
                return;
            }

            _world.StepFeatureScan(budgetMs);
        }

        /// <summary>지금 서 있는 곳 날씨에 맞춰 용암 홈 색을 바꾼다(비면 검은 껍질로 굳고 발광이 꺼진다).</summary>
        public void SyncWeatherVisuals()
        {
            bool cooled = GroundEffects.Evaluate(SurfaceZone.LavaGroove, StandingWeather).BurnPerSecond <= 0f;
            _world.SetLavaCooled(cooled);
        }

        /// <summary>동굴 단면 보기(지하) 중인가. 지상에서는 false.</summary>
        public bool InCave => _world != null && _world.Cutaway != null;

        /// <summary>
        /// 셰이더 투시(원형 비움 + 반투명 띠)를 굴 방식으로 쓸 때: 구덩이 안(하늘 열림)도 포함한다.
        /// 구덩이에서 굴 입구 쪽 벽이 지붕 밑에 들어서야 사라지던 문제(디렉터 2026-12-16 "가까이 가면 벽이 사라져")를 막는다. 메시는 걷지 않는다.
        /// </summary>
        public bool CaveSeeThrough => _cave.SeesThrough(InCave);

        /// <summary>현재 발 위에 고체 지붕(동굴)이 있는가.</summary>
        public bool IsUnderRoof => _surface.IsCovered(Mathf.FloorToInt(_u), _feet, Mathf.FloorToInt(_v));

        /// <summary>
        /// 지형 높이가 바뀐 뒤(시안 전환으로 읽는 높이가 달라진 뒤) 지금 서 있는 자리를 새 땅에 다시 앉힌다. 서 있을 수 없으면 가까운 설 자리를 찾는다.
        /// </summary>
        public void RestandAfterTerrainChange()
        {
            if (_surface == null || _walker == null)
            {
                return;
            }

            int u = Mathf.FloorToInt(_u);
            int v = Mathf.FloorToInt(_v);
            if (_walker.TryStand(_u, _v, _feet, out int feet)
                || (_walker.TryFindSurface(u, v, out int surfaceFeet) && _walker.TryStand(_u, _v, surfaceFeet, out feet)))
            {
                _feet = feet;
            }
            else
            {
                FindStandingSpot(u, v, 20 * DetailWorld.Refine);
            }

            _shownFeet = _feet;
            _world.ClearCollision();
            TeleportMotor();
            Place();
        }

        /// <summary>면 한 변의 슬롯 수.</summary>
        public int SlotsPerSide => CubePlacement.AxisLength;

        /// <summary>면 위 캐릭터 위치(0~1, 면 좌표 u·v 를 면 한 변으로 나눈 값).</summary>
        public Vector2 FaceFraction => new(_u / _surface.Width, _v / _surface.Width);

        /// <summary>지금 걷는 면의 바깥 법선(큐브 월드 축).</summary>
        public Int3 FaceNormal => _faceFrame.Up;

        /// <summary>면 좌표 u 축의 월드 방향.</summary>
        public Int3 FaceRight => _faceFrame.Right;

        /// <summary>면 좌표 v 축의 월드 방향.</summary>
        public Int3 FaceForward => _faceFrame.Forward;

        /// <summary>걷기 판정을 거쳐 평탄 전투 지면으로 옮긴다.</summary>
        public bool TrySetPosition(Vector3 position)
        {
            // 윗면이 아닌 면에서는 월드 x·z 가 면 좌표가 아니므로, 지금 자리에서 이 면의 좌표로 되돌려 읽는다.
            float u = _u;
            float v = _v;
            _world.ProjectCanonical(Quaternion.Inverse(_view) * position, ref u, ref v, out _);
            if (!_walker.TryStand(u, v, _feet, out int feet)
                && (!_walker.TryFindSurface(Mathf.FloorToInt(u), Mathf.FloorToInt(v), out int surfaceFeet)
                    || !_walker.TryStand(u, v, surfaceFeet, out feet)))
            {
                return false;
            }

            _u = u;
            _v = v;
            _feet = feet;
            _shownFeet = feet;
            TeleportMotor();
            Place();
            return true;
        }

        /// <summary>통합 전투에서 탐험자 기본 스프라이트를 감춘다.</summary>
        public void SetDefaultSpriteVisible(bool visible)
        {
            _sprite.enabled = visible;
        }

        /// <summary>착지하며 쌓인 낙하 피해(하트 수)를 꺼낸다. 한 번 꺼내면 비운다.</summary>
        public int TakeFallDamage()
        {
            int damage = _pendingFallDamage;
            _pendingFallDamage = 0;
            return damage;
        }

        /// <summary>점프를 요청한다(다음 <see cref="Tick"/> 의 물리가 받는다). 통합 플레이는 입력을 직접 읽지 않아 이쪽으로 알린다.</summary>
        public void RequestJump()
        {
            _jumpRequested = true;
        }

        /// <summary>땅을 딛고 있는가(공중이면 false).</summary>
        public bool IsGrounded => _motor.Grounded;

        /// <summary>캡슐의 수직 물리(우산버섯 창의 활강·내리꽂기가 쓴다).</summary>
        public AirbornePhysics Air => _motor.Air;

        /// <summary>발 아래 바닥까지의 높이(월드 단위). 땅에 있으면 0. 그림자·조준 화살표를 바닥에 두는 데 쓴다.</summary>
        public float AirHeight => _airHeight;

        /// <summary>발 바로 아래 바닥 위치(상세 월드). 공중에서도 그림자·조준 화살표가 바닥에 붙게 한다.</summary>
        public Vector3 GroundFocus => Focus - (SurfaceNormal * _groundLift);

        /// <summary>
        /// 한 프레임 진행: 충돌 구획 준비 → 중력·점프(수직) → 물리 위치에서 면 좌표 되돌리기 → 굴·스트리밍.
        /// 수평 이동은 <see cref="Walk"/>·<see cref="WalkWorld"/> 가 먼저 한다.
        /// </summary>
        public void Tick(float deltaTime, Keyboard keyboard)
        {
            _walkClock = 0f;
            if (keyboard != null)
            {
                ReadInput(deltaTime, keyboard);
            }

            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            UpdateCave(deltaTime);
            long t1 = System.Diagnostics.Stopwatch.GetTimestamp();
            _world.UpdateUnderground(GroundLocalFocus, deltaTime);
            long t2 = System.Diagnostics.Stopwatch.GetTimestamp();
            StreamNearbyFaces();
            long t3 = System.Diagnostics.Stopwatch.GetTimestamp();
            UpdateCollisionStreaming(false);
            long t4 = System.Diagnostics.Stopwatch.GetTimestamp();
            StepPhysics(deltaTime);
            UpdateCameraLift(deltaTime);
            Place();
            long t5 = System.Diagnostics.Stopwatch.GetTimestamp();
            double ms = 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            if ((t5 - t0) * ms > 250.0)
            {
                VoxelPocNotes.Add($"[SlowTick] cave={(t1 - t0) * ms:F0} underground={(t2 - t1) * ms:F0} stream={(t3 - t2) * ms:F0} collision={(t4 - t3) * ms:F0} physics+place={(t5 - t4) * ms:F0} face={_surface.FaceNormal}");
            }
        }

        // 카메라 초점의 공중 보정을 _groundLift 로 따라가게 한다. 한 프레임에 크게 뛴 차이만 완화한다.
        private void UpdateCameraLift(float deltaTime)
        {
            float step = _groundLift - _prevGroundLift;
            _prevGroundLift = _groundLift;
            if (Mathf.Abs(step) > CameraLiftJumpThreshold)
            {
                // 불연속 점프만 잔차로 떼어 둔다(카메라는 옛 값에 머물렀다가 서서히 따라온다).
                _cameraLiftResidual += step;
            }

            _cameraLiftResidual *= Mathf.Exp(-CameraLiftCatchUpRate * deltaTime);
            if (Mathf.Abs(_cameraLiftResidual) < 0.001f)
            {
                _cameraLiftResidual = 0f;
            }

            _cameraLift = _groundLift - _cameraLiftResidual;
        }

        // 중력·점프. 충돌 구획이 아직 없으면 떨어지지 않게 그 자리에서 기다린다.
        private void StepPhysics(float deltaTime)
        {
            bool jump = _jumpRequested;
            _jumpRequested = false;
            _stepLag = Mathf.Abs(_stepLag) < 0.001f ? 0f : _stepLag * Mathf.Exp(-StepLagRate * deltaTime);
            if (_motor.Grounded)
            {
                _groundLift = _groundLift < 0.001f ? 0f : _groundLift * Mathf.Exp(-StepLagRate * deltaTime);
            }

            if (!_world.HasUsableCollision(_u, _v, _cave.NeedsFullCollision) || !BodyOwnerCollisionReady())
            {
                return;
            }

            _motor.Up = CubeNormal;
            if (_motor.StepVertical(deltaTime, jump))
            {
                int blocks = AirbornePhysics.DropToBlocks(_motor.Air.LastLandingDrop, DetailWorld.BlockSize);
                _pendingFallDamage += FallDamage.ForDrop(blocks, DetailWorld.Refine);
            }

            SyncFromMotor();
            if (_motor.Grounded)
            {
                _safeCanonical = _motor.Position;
                _safeFeet = _shownFeet;
            }
            else if (_shownFeet < _safeFeet - VoidFallRescueBlocks)
            {
                // 충돌이 비어 있는 곳으로 빠졌다면 마지막으로 딛은 자리로 되돌린다.
                _motor.Teleport(_safeCanonical, CubeNormal);
                SyncFromMotor();
            }
        }

        // 물리 위치 → 면 좌표(u, v), 발 높이(h) 와 화면용 높이. 단차를 오르내린 만큼은 화면 높이가 천천히 따라간다.
        private void SyncFromMotor()
        {
            float u = _u;
            float v = _v;
            _world.ProjectCanonical(_motor.Position, ref u, ref v, out float height);
            _rawU = u;
            _rawV = v;
            _u = Mathf.Clamp(u, 0f, _surface.Width);
            _v = Mathf.Clamp(v, 0f, _surface.Width);
            _stepLag = Mathf.Clamp(_stepLag - (_motor.TakeStepRise() / DetailWorld.BlockSize), -MaxStepLag, MaxStepLag);
            _shownFeet = height + _stepLag;
            if (_motor.Grounded)
            {
                _feet = Mathf.RoundToInt(height);
                _airHeight = 0f;
                if (_wasAirborne)
                {
                    // 착지 순간: 직전 공중 지면 기준과 지금 화면 높이의 차이를 이어받아 기준이 튀지 않게 한다.
                    _groundLift = Mathf.Max(0f, (_shownFeet - _airRefFeet) * DetailWorld.BlockSize);
                    _wasAirborne = false;
                }
            }
            else
            {
                if (_motor.TryGroundBelow(40f, out float distance, out _))
                {
                    _airHeight = distance;
                }

                _groundLift = _airHeight;
                _airRefFeet = _shownFeet - (_airHeight / DetailWorld.BlockSize);
                _wasAirborne = true;
            }
        }

        // 마지막으로 읽은 물리 위치의 면 좌표(면 밖 값 포함). 모서리 넘기 판정에 쓴다.
        private float _rawU;
        private float _rawV;

        // 충돌 구획을 서 있는 자리와 모서리 이웃 면 둘레에 준비한다. force 면 시간 한도 없이 한꺼번에 만든다(진입·순간이동).
        private void UpdateCollisionStreaming(bool force)
        {
            float ms = force ? 0f : CollisionBudgetMilliseconds;
            int budget = force ? 64 : 2;
            _world.UpdateCollision(_u, _v, _cave.NeedsFullCollision, _feet, budget, ms);
            float edgeBand = _world.LinearChart ? Mathf.Max(EdgeCollisionBand, _surface.EdgeBand + 8f) : EdgeCollisionBand;
            foreach (FaceContext context in _faceContexts)
            {
                if (context.World == _world)
                {
                    continue;
                }

                if (!IsCurrentOrAdjacent(context) || Dot(context.Frame.Up, _faceFrame.Up) != 0)
                {
                    context.World.ClearCollision();
                    continue;
                }

                if (!FaceCrossing.IsAtBoundary(_faceFrame, context.Frame.Up, _u, _v, _surface.Width, edgeBand))
                {
                    context.World.ClearCollision();
                    continue;
                }

                FaceCrossing crossing = FaceCrossing.Plan(_faceFrame, context.Frame.Up, _u, _v, _surface.Width, 0f);
                context.World.UpdateCollision(crossing.U, crossing.V, false, 0, force ? 64 : 1, ms);
            }
        }

        // 물리 위치를 지금의 (u, v, _feet) 에 맞춰 놓는다(스폰·순간이동·지형 변경 뒤). 겹치면 위로 들어 올려 빈 자리를 찾는다.
        // standingOnly: 서 있는 구획의 충돌만 즉시 만든다(도착 때. 나머지는 PrepareArrival 이 확대 연출 중에 나눠 만든다).
        private void TeleportMotor(bool standingOnly = false)
        {
            _cave.Reset(_surface.IsCovered(Mathf.FloorToInt(_u), _feet, Mathf.FloorToInt(_v)));
            if (standingOnly)
            {
                _world.UpdateCollision(_u, _v, _cave.NeedsFullCollision, _feet, 0, 0f);
            }
            else
            {
                UpdateCollisionStreaming(true);
            }

            Vector3 up = CubeNormal;
            Vector3 position = _world.ToCanonical(_u, _feet, _v) + (up * (CapsuleMotor.Skin * 2f));
            _motor.Teleport(position, up);
            _safeCanonical = _motor.Position;
            _safeFeet = _feet;
            _stepLag = 0f;
            _groundLift = 0f;
            _cameraLift = 0f;
            _cameraLiftResidual = 0f;
            _prevGroundLift = 0f;
            _wasAirborne = false;
            _airHeight = 0f;
            SyncFromMotor();
            _shownFeet = _feet;
        }

        /// <summary>화면 기준 방향으로 걷는다(x 오른쪽, y 위). 막히면 벽을 따라 미끄러진다.</summary>
        public void Walk(Vector2 screenDirection, float distance)
        {
            if (screenDirection.sqrMagnitude < 0.0001f)
            {
                return;
            }

            _walkClock = 1f;
            _facing = FacingOf(screenDirection);

            // 화면 위 = (+u,+v) 대각선, 화면 오른쪽 = (+u,-v).
            Vector2 move = new Vector2(screenDirection.y + screenDirection.x, screenDirection.y - screenDirection.x).normalized * distance;
            MoveBy(move);
        }

        /// <summary>지면 방향(u = +x, v = +z)으로 걷는다. 카메라가 돌아도 쓸 수 있다. 벽·나무·바위에는 미끄러지고 공중에서도 쓴다.</summary>
        public void WalkWorld(Vector2 groundDirection, float distance)
        {
            if (groundDirection.sqrMagnitude < 0.0001f)
            {
                return;
            }

            _walkClock = 1f;
            MoveBy(groundDirection.normalized * distance);
        }

        // 면 좌표 방향 move(블록)를 3D 접선 이동으로 바꿔 캡슐을 옮긴다. 벽 미끄러짐·단차 오르기는 모터가 한다.
        private void MoveBy(Vector2 move)
        {
            PreloadEdges(move);
            if (!_world.HasUsableCollision(_u, _v, _cave.NeedsFullCollision) || !BodyOwnerCollisionReady())
            {
                return;
            }

            Vector3 up = CubeNormal;
            _motor.Up = up;
            Vector3 right = Vector3.ProjectOnPlane(ToVector(_faceFrame.Right), up).normalized;
            Vector3 forward = Vector3.ProjectOnPlane(ToVector(_faceFrame.Forward), up).normalized;
            _motor.MoveHorizontal(((right * move.x) + (forward * move.y)) * DetailWorld.BlockSize);
            SyncFromMotor();
            DetectEdgeRequest();
        }

        /// <summary>현재 활성 면 한 변의 상세 블록 수.</summary>
        public int SurfaceWidth => _surface != null ? _surface.Width : 0;

        /// <summary>두꺼운 단(Terrace) 높이 필터가 켜져 있는가.</summary>
        public bool HasTerrace => _lookProfile != null && _lookProfile.Terrace != null;

        /// <summary>실시간 시안 체험용 지형 재질·단차 오버라이드를 모든 면에 적용한다(null 이면 기본으로 복원).</summary>
        public void SetLookProfile(DetailLookProfile comparison)
        {
            bool lookChanged = !ReferenceEquals(_lookProfile, comparison);
            _lookProfile = comparison;
            foreach (FaceContext context in _faceContexts)
            {
                context.World.SetLookProfile(comparison);
            }

            if (_world != null)
            {
                if (lookChanged)
                {
                    RestandAfterLookChange();
                }

                // 룩이 바뀌면 보이는 구획이 모두 다시 만들어진다. 한 프레임에 몰면 1초 넘게 멈추므로 시간 제한을 두고,
                // 남은 것은 한동안 프레임당 예산을 키워 따라잡는다(기존 메시는 새 재질로 보이다가 순서대로 교체된다).
                _world.Stream(_u, _v, StreamRadius(ViewHalfHeight), ArrivalChunkBudget, LookCatchUpMilliseconds);
                _lookCatchUpFrames = LookCatchUpFrames;
            }
        }

        // 시안(높이 필터: 둔덕·단·암반)은 진입 직후에 적용돼 지면 높이가 스폰 때 읽은 값과 달라진다. 그대로 두면 캐릭터가 새 지면 안쪽에서 시작해
        // (속이 막힌 충돌 메시는 안쪽을 밀어내지 않는다) 허공으로 떨어진다(2026-12-19 재현: 필터 전 2346, 후 2348 → 약 1000블록 추락).
        // 같은 자리 근처에서 새 지면 위의 서 있을 곳을 다시 찾아 물리 위치를 옮긴다.
        private void RestandAfterLookChange()
        {
            if (!FindStandingSpot(Mathf.FloorToInt(_u), Mathf.FloorToInt(_v), 4 * DetailWorld.Refine))
            {
                return;
            }

            _shownFeet = _feet;
            TeleportMotor(true);
        }

        public void Dispose()
        {
            foreach (FaceContext context in _faceContexts)
            {
                context.Dispose();
            }

            _faceContexts.Clear();
            // 캐릭터도 확대 공간 아래에 있어 함께 지워진다.
            UnityEngine.Object.Destroy(_space.gameObject);
            if (_sheetSprites != null)
            {
                foreach (Sprite sprite in _sheetSprites)
                {
                    UnityEngine.Object.Destroy(sprite);
                }
            }
        }

        private static PlayerFacing FacingOf(Vector2 screenDirection)
        {
            if (Mathf.Abs(screenDirection.x) >= Mathf.Abs(screenDirection.y))
            {
                return screenDirection.x >= 0f ? PlayerFacing.East : PlayerFacing.West;
            }

            return screenDirection.y >= 0f ? PlayerFacing.North : PlayerFacing.South;
        }

        // 시트 전체를 칸 단위로 자른다. 행 = 방향, 열 = PlayerSheet 의 동작 순서.
        private static Sprite[] CutSheet(Texture2D sheet)
        {
            if (sheet == null)
            {
                return null;
            }

            const int Size = PlayerSheet.FrameSize;
            var sprites = new Sprite[PlayerSheet.Rows * PlayerSheet.Columns];
            var pivot = new Vector2(0.5f, SheetFeetPivotPixels / Size);
            for (int row = 0; row < PlayerSheet.Rows; row++)
            {
                for (int column = 0; column < PlayerSheet.Columns; column++)
                {
                    var rect = new Rect(column * Size, (PlayerSheet.Rows - 1 - row) * Size, Size, Size);
                    sprites[(row * PlayerSheet.Columns) + column] =
                        Sprite.Create(sheet, rect, pivot, SheetPixelsPerBlock, 0, SpriteMeshType.FullRect);
                }
            }

            return sprites;
        }

        private void ShowSheetFrame()
        {
            bool walking = _walkClock > 0f;
            float step = walking ? WalkFrameSeconds : IdleFrameSeconds;
            int count = walking ? WalkFrames : IdleFrames;
            int frame = Mathf.FloorToInt(Time.time / step) % count;
            int column = PlayerSheet.Column(walking ? PlayerAction.Walk : PlayerAction.Idle, frame);
            Sprite sprite = _sheetSprites[((int)_facing * PlayerSheet.Columns) + column];
            _sprite.sprite = sprite;
        }

        private static Vector3 ToVector(Int3 value)
        {
            return new Vector3(value.X, value.Y, value.Z);
        }

        private static float StreamRadius(float viewHalfHeight)
        {
            // 원근 카메라는 위쪽(먼 쪽)이 직교 화면보다 훨씬 멀리 보여서, 모자라면 구획 경계에서 하늘이 비친다(캡처 확인).
            // PROVISIONAL(확정 아님): 배수 1.5.
            return ((viewHalfHeight * 2f) + 16f) * DetailWorld.Refine * 1.5f;
        }

        private SpriteRenderer AddSprite(string name, Sprite sprite)
        {
            var spriteObject = new GameObject(name);
            spriteObject.transform.SetParent(_player, false);

            // 세운 스프라이트는 쿼터뷰에서 세로가 cos(35.264°)로 줄어 보이므로 그만큼 늘린다.
            spriteObject.transform.localScale = new Vector3(1f, 1f / 0.8165f, 1f);
            var spriteRenderer = spriteObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            return spriteRenderer;
        }

        // 지붕 아래이거나 입구 구덩이 안이면 굴 안으로 본다(디렉터 2026-12-16 "구덩이 바닥부터 뚫려 있게").
        // 구덩이는 하늘이 열려 있어 지붕 판정만으로는 굴 지도가 구덩이에서 더 뻗지 못한다.
        private bool InCaveSpace(int u, int feet, int v)
        {
            return _surface.IsCovered(u, feet, v) || _surface.IsSunkAt(u, v);
        }

        // 지붕 아래에 있으면 이어진 통로를 따라 머리 위 땅을 걷어낸다.
        private static readonly Unity.Profiling.ProfilerMarker UpdateCaveMarker = new("SlotExplorer.UpdateCave");

        private void UpdateCave(float deltaTime)
        {
            using var marker = UpdateCaveMarker.Auto();
            AdvanceCaveBuild();

            // _feet 은 마지막 착지 높이라서, 점프 중에 한 칸 높은 열로 넘어가면 그 땅을 지붕으로 오인해
            // 굴 절개·지하 조명이 켜졌다 꺼진다(사용자 제보 2026-12-15 "점프하면 숨겨진 굴곡이 나온다").
            // 지붕 여부는 땅에 서 있을 때만 판정하고, 공중에서는 직전 상태를 유지한다.
            if (!_motor.Grounded)
            {
                return;
            }

            var here = new Int3(Mathf.FloorToInt(_u), _feet, Mathf.FloorToInt(_v));
            _cave.Refresh(_motor.Grounded, InCaveSpace(here.X, here.Y, here.Z));
            if (_cave.InCaveSpace)
            {
                _openSkySeconds = 0f;
                if (_buildingCave == null
                    && (_world.Cave == null
                        || Mathf.Abs(here.X - _caveOrigin.X) + Mathf.Abs(here.Z - _caveOrigin.Z) >= CaveMapStep
                        || _world.Cave.FloorAt(here.X, here.Z) != here.Y))
                {
                    _caveOrigin = here;
                    BeginCaveBuild(here);
                }

                // 구덩이 안(지붕 없음)은 하늘이 열려 있어 시선 통로·머리 위 걷어내기가 필요 없다. 걷으면 구덩이 둘레 땅이 파여 나간다(디렉터 2026-12-16).
                if (!_surface.IsCovered(here.X, here.Y, here.Z))
                {
                    SetCutaway(null);
                    return;
                }

                var cutaway = new CaveCutaway(_u, _v, _feet);
                if (cutaway.DiffersFrom(_world.Cutaway, DetailWorld.ChunkColumns))
                {
                    SetCutaway(cutaway);
                }

                return;
            }

            // 입구 근처에서는 굴이 처음부터 파여 보이게 한다(디렉터 2026-12-16 "외부에서도 안이 보이게 동굴이 기본적으로 뚫려 있게").
            if (TryShowNearbyCave(here))
            {
                _openSkySeconds = 0f;
                SetCutaway(null);
                return;
            }

            _openSkySeconds += deltaTime;
            if (_openSkySeconds >= UncoverHoldSeconds)
            {
                _world.Cave = null;
                _buildingCave = null;
                SetCutaway(null);
            }
        }

        // 동굴 단면과 지하 조명 결정은 활성 월드가 가진다(탐험자는 따로 보관하지 않는다). 둘을 항상 같이 정해 기존 동작(조명 = 단면 유무)을 유지한다.
        private void SetCutaway(CaveCutaway cutaway)
        {
            _world.Cutaway = cutaway;
            _world.UndergroundLit = cutaway != null;
        }

        // 면을 옮기면 만들던 굴 지도(이전 면의 걷기 판정으로 만든 것)와 그 진행 값을 버린다. 월드가 가진 Cave·Cutaway 는 월드 것이라 건드리지 않는다.
        private void ResetCaveBuildForFaceChange()
        {
            _buildingCave = null;
            _openSkySeconds = 0f;
            _caveOrigin = default;
            _nearCaveProbe = default;
        }

        // 굴 지도를 새로 만들기 시작한다. 한 번에 만들면 에디터에서 20~50ms 끊겨서 프레임마다 조금씩 퍼뜨린다.
        private void BeginCaveBuild(Int3 start)
        {
            var map = new CaveMap(_walker, InCaveSpace, start, CaveMapRadius, deferred: true);
            _buildingCave = map;
            if (_world.Cave == null)
            {
                _world.Cave = map;
            }
        }

        private void AdvanceCaveBuild()
        {
            if (_buildingCave == null)
            {
                return;
            }

            long limit = (long)(CaveBuildMillisecondsPerFrame * System.Diagnostics.Stopwatch.Frequency / 1000f);
            long begin = System.Diagnostics.Stopwatch.GetTimestamp();
            bool done = false;
            while (!done && System.Diagnostics.Stopwatch.GetTimestamp() - begin < limit)
            {
                done = _buildingCave.Advance(128);
            }

            if (done)
            {
                if (_world.Cave != _buildingCave)
                {
                    _world.Cave = _buildingCave;
                }

                _world.NotifyCaveGrown();
                _buildingCave = null;
            }
        }

        // 지붕 밖이라도 입구 구덩이가 가까우면 구덩이 바닥에서 굴 지도를 만들어 굴 전체를 연다. 열었으면 true.
        private bool TryShowNearbyCave(Int3 here)
        {
            const int Reach = NearCaveReach * DetailWorld.Refine;
            if (_surface.MouthDistanceSquared(here.X, here.Z) > Reach * Reach)
            {
                return false;
            }

            if (_buildingCave != null
                || (_world.Cave != null && Mathf.Abs(here.X - _nearCaveProbe.X) + Mathf.Abs(here.Z - _nearCaveProbe.Z) < CaveMapStep))
            {
                return true;
            }

            _nearCaveProbe = here;
            int bestDepth = 0;
            Int3 start = here;
            // 판 깊이는 굵은 칸(Refine 열) 단위라 Refine 칸씩 건너뛰어 본다(전부 보면 한 번에 약 2400열을 읽어 20ms 넘게 걸렸다).
            for (int du = -Reach; du <= Reach; du += DetailWorld.Refine)
            {
                for (int dv = -Reach; dv <= Reach; dv += DetailWorld.Refine)
                {
                    int depth = _surface.SunkDepthAt(here.X + du, here.Z + dv);
                    if (depth > bestDepth && _walker.TryStand(here.X + du + 0.5f, here.Z + dv + 0.5f, _surface.HeightAt(here.X + du, here.Z + dv), out int feet))
                    {
                        bestDepth = depth;
                        start = new Int3(here.X + du, feet, here.Z + dv);
                    }
                }
            }

            if (bestDepth < 2)
            {
                return false;
            }

            BeginCaveBuild(start);
            return true;
        }

        private void ReadInput(float deltaTime, Keyboard keyboard)
        {
            if (keyboard.qKey.isPressed)
            {
                ViewHalfHeight = Mathf.Max(MinViewHalfHeight * ViewLimitScale, ViewHalfHeight - (12f * DetailWorld.PropWorld * ExplorationScale * deltaTime));
            }

            if (keyboard.eKey.isPressed)
            {
                ViewHalfHeight = Mathf.Min(MaxViewHalfHeight, ViewHalfHeight + (12f * DetailWorld.PropWorld * ExplorationScale * deltaTime));
            }

            float horizontal = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f)
                - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f);
            float vertical = (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f)
                - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f);
            if (horizontal != 0f && _sheetSprites == null)
            {
                _sprite.flipX = horizontal < 0f;
            }

            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                _jumpRequested = true;
            }

            Walk(new Vector2(horizontal, vertical), WalkBlocksPerSecond * deltaTime);
        }

        private void Place()
        {
            Vector3 up = CubeNormal;
            Vector3 forward = Vector3.ProjectOnPlane(ToVector(_faceFrame.Forward), up).normalized;
            _player.SetLocalPositionAndRotation(LocalFocus, Quaternion.LookRotation(forward, up) * Quaternion.Euler(0f, 45f, 0f));

            if (_sheetSprites != null)
            {
                ShowSheetFrame();
            }

            // 걷는 동안 살짝 통통 튄다(시트 캐릭터는 걷기 프레임에 이미 흔들림이 있다).
            float bob = _walkClock > 0f && _sheetSprites == null ? Mathf.Abs(Mathf.Sin(Time.time * 12f)) * 0.06f : 0f;
            float spriteY = bob + LakeFloatOffset();
            _sprite.transform.localPosition = new Vector3(0f, spriteY, 0f);
            UpdateLakeReflection(spriteY);
        }

        // 수면 반사: 수면(=발 기준 0)을 기준으로 위아래를 뒤집은 스프라이트를 옅은 푸른빛으로 깔고, 일렁임에 맞춰 알파가 숨 쉰다.
        // PROVISIONAL(확정 아님): 세기·색.
        private const float ReflectionAlpha = 0.55f;

        private void UpdateLakeReflection(float spriteY)
        {
            bool show = _lakeFloatBlend > 0.01f && _sprite.enabled && _sprite.sprite != null;
            _reflection.enabled = show;
            if (!show)
            {
                return;
            }

            _reflection.sprite = _sprite.sprite;
            _reflection.flipX = _sprite.flipX;
            float shimmer = 0.85f + (0.15f * Mathf.Sin(Time.time * 3.1f));
            _reflection.color = new Color(0.62f, 0.80f, 0.95f, ReflectionAlpha * _lakeFloatBlend * shimmer);
            Transform t = _reflection.transform;
            t.localScale = new Vector3(1f, -1f / 0.8165f, 1f);
            t.localPosition = new Vector3(0f, Mathf.Max(0.03f, -spriteY), 0f);
        }

        // 호수 위에서는 몸이 수면에 살짝 잠긴 채 천천히 위아래로 일렁인다(충돌은 수면 높이 그대로라 화면 위치만 바꾼다).
        // PROVISIONAL(확정 아님): 잠김 깊이·일렁임 폭·주기·전환 속도.
        private const float LakeFloatSink = 0.10f;
        private const float LakeFloatBobAmplitude = 0.05f;
        private const float LakeFloatBobRate = 2.4f;
        private const float LakeFloatBlendRate = 6f;
        private float _lakeFloatBlend;

        private float LakeFloatOffset()
        {
            int refine = _surface.Width / Mathf.Max(1, _surface.CoarseWidthInCells);
            bool onWater = _motor != null && _motor.Grounded
                && _surface.LakeCarveAt((int)_u / refine, (int)_v / refine) > 0;
            _lakeFloatBlend = Mathf.MoveTowards(_lakeFloatBlend, onWater ? 1f : 0f, LakeFloatBlendRate * Time.deltaTime);
            if (_lakeFloatBlend <= 0f)
            {
                return 0f;
            }

            return _lakeFloatBlend * (-LakeFloatSink + (Mathf.Sin(Time.time * LakeFloatBobRate) * LakeFloatBobAmplitude));
        }
    }
}
