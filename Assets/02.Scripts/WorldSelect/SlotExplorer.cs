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
    public sealed class SlotExplorer : IDisposable, IDetailCameraTarget
    {
        private sealed class FaceContext : IDisposable
        {
            public FaceContext(FaceFrame frame, DetailSurface surface, DetailWorld world, FaceWalker walker)
            {
                Frame = frame;
                Surface = surface;
                World = world;
                Walker = walker;
            }

            public FaceFrame Frame { get; }
            public DetailSurface Surface { get; }
            public DetailWorld World { get; }
            public FaceWalker Walker { get; }

            public void Dispose()
            {
                World.Dispose();
            }
        }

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
        private const int CaveMapRadius = 48 * DetailWorld.Refine;
        private const int CaveMapStep = 3 * DetailWorld.Refine;
        // 지붕을 걷어낸 모양을 다시 만드는 이동 거리(블록). PROVISIONAL(확정 아님).
        private const float CutawayStep = 3f;
        private const float DefaultCutawayYaw = 45f;
        // PROVISIONAL(확정 아님): 도착 때 한 번에 만드는 구획 수.
        private const int ArrivalChunkBudget = 120;

        // PROVISIONAL(확정 아님): 걷는 중 한 프레임에 구획 만들기에 쓰는 최대 시간(ms). 굴 지도가 바뀌어 구획이 한꺼번에 낡아도 멈춤이 이 안에 든다.
        private const float StreamMilliseconds = 3f;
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
        private GrasslandComparisonOverride _comparisonOverride;
        private DetailSurface _surface;
        private DetailWorld _world;
        private FaceWalker _walker;
        private FaceFrame _faceFrame;
        private readonly Transform _player;
        private readonly SpriteRenderer _sprite;

        // PROVISIONAL(확정 아님): 경계에 도달하기 전에 이웃 지면 메시를 준비하는 거리(상세 블록).
        private const float EdgePreloadBand = 120f;
        // 물리 위치가 경계를 이만큼(블록) 넘은 뒤에야 이웃 면으로 넘긴다(경계 위에서 면이 번갈아 바뀌지 않게).
        private const float EdgeRequestOvershoot = 0.25f;
        private const float EdgeTransitionTolerance = 1f;

        // PROVISIONAL(확정 아님): 충돌 구획을 미리 준비하는 구획 수·시간, 이웃 면 충돌을 읽는 모서리 거리(블록), 화면 높이가 단차를 따라가는 속도.
        private const float CollisionBudgetMilliseconds = 3f;
        private const float EdgeCollisionBand = 48f;
        private const float StepLagRate = 18f;
        private const float MaxStepLag = 1.5f;

        // 캡슐 물리: 위치는 물리 월드 좌표(정규 좌표)이고 (u, v, 높이)는 거기서 되돌려 구한다.
        private readonly CapsuleMotor _motor = new();
        private float _stepLag;
        private bool _jumpRequested;
        private bool _covered;
        private int _pendingFallDamage;
        private Vector3 _safeCanonical;
        private float _airHeight;
        private bool _visible;
        private Int3? _edgeRequest;
        private float _u;
        private float _v;
        private int _feet;
        private float _shownFeet;
        private float _openSkySeconds;
        private Int3 _caveOrigin;
        private CaveCutaway _cutaway;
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
            SetActiveFace(CreateFaceContext(faceNormal));

            _player = new GameObject("Explorer").transform;
            _player.localScale = Vector3.one * HeroScale;
            _player.SetParent(parent, false);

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
        public Vector3 Focus => _world.ToPosition(_u, _shownFeet, _v);

        /// <summary>플레이어를 화면 가운데보다 약간 위에 두어 앞쪽 지형을 넓게 보여 주는 카메라 초점.</summary>
        public Vector3 CameraFocus(Quaternion cameraRotation)
        {
            Vector3 screenUpOnGround = Vector3.ProjectOnPlane(cameraRotation * Vector3.up, SurfaceNormal).normalized;
            return Focus + (screenUpOnGround * ViewHalfHeight * 0.1f);
        }

        /// <summary>현재 둥근 지면의 바깥쪽 단위 법선.</summary>
        public Vector3 SurfaceNormal
        {
            get
            {
                SurfaceVector3 normal = _surface.SurfaceNormalAt(_u, _v);
                return new Vector3(normal.X, normal.Y, normal.Z).normalized;
            }
        }

        /// <summary>현재 표면 법선과 카메라 방위각에 맞춘 상세 카메라 회전.</summary>
        public Quaternion DetailCameraRotation(float yaw)
        {
            Vector3 up = SurfaceNormal;
            Vector3 forward = Vector3.ProjectOnPlane(ToVector(_faceFrame.Forward), up).normalized;
            if (forward.sqrMagnitude < 0.001f)
            {
                forward = Vector3.ProjectOnPlane(ToVector(_faceFrame.Right), up).normalized;
            }

            return Quaternion.LookRotation(forward, up) * Quaternion.Euler(PitchDegrees, yaw, 0f);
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

        /// <summary>현재 서 있는 슬롯(노출 면)의 군계. 지형·화면이 읽는 값과 같다.</summary>
        public BiomeKind StandingBiome => _biomes != null ? _biomes.OfFaceSlot(StandingFaceSlotId) : BiomeKind.Grass;

        /// <summary>현재 서 있는 월드 좌표의 고정 날씨.</summary>
        public WeatherKind StandingWeather => _weather != null ? _weather.AtWorldCell(StandingWorldGridCell) : WeatherKind.Clear;

        /// <summary>지금 발밑 열의 지표 구역(수레길·용암 홈·빙판 등).</summary>
        public SurfaceZone StandingZone => _surface.ZoneAt(Mathf.FloorToInt(_u), Mathf.FloorToInt(_v));

        /// <summary>지금 발밑이 초원 키 큰 풀 패치인가.</summary>
        public bool StandingTallGrass => _surface.IsTallGrassAt(Mathf.FloorToInt(_u), Mathf.FloorToInt(_v));

        /// <summary>
        /// 지면 방향(u, v) 으로 <paramref name="distance"/> 나아간 열이 도보로 들어갈 수 없는 구역(깊은 물·빙판 물틈)인가.
        /// 이미 그런 구역 안에 있으면 빠져나오는 걸음은 막지 않는다.
        /// </summary>
        public bool IsGroundBlockedAhead(Vector2 groundDirection, float distance)
        {
            if (groundDirection.sqrMagnitude < 0.0001f)
            {
                return false;
            }

            Vector2 ahead = groundDirection.normalized * distance;
            SurfaceZone next = _surface.ZoneAt(Mathf.FloorToInt(_u + ahead.x), Mathf.FloorToInt(_v + ahead.y));
            if (!GroundEffects.Evaluate(next, WeatherKind.Clear).Blocked)
            {
                return false;
            }

            return !GroundEffects.Evaluate(StandingZone, WeatherKind.Clear).Blocked;
        }

        /// <summary>
        /// 지면 방향으로 한 블록 앞 열과 지금 열의 높이 차(블록). 양수 = 오르막, 음수 = 내리막.
        /// </summary>
        public float SlopeAhead(Vector2 groundDirection)
        {
            if (groundDirection.sqrMagnitude < 0.0001f)
            {
                return 0f;
            }

            Vector2 ahead = groundDirection.normalized * 2f;
            int here = _surface.HeightAt(Mathf.FloorToInt(_u), Mathf.FloorToInt(_v));
            int there = _surface.HeightAt(Mathf.FloorToInt(_u + ahead.x), Mathf.FloorToInt(_v + ahead.y));
            return there - here;
        }

        /// <summary>
        /// 캐릭터 근처 월드 위치가 놓인 면 열 (u, v). 캐릭터를 기준으로 지면 접선 축에 투영하는 근사라 가까운 거리에서만 맞는다.
        /// </summary>
        public bool TryColumnNear(Vector3 worldPosition, out int u, out int v)
        {
            Vector3 up = SurfaceNormal;
            Vector3 delta = Vector3.ProjectOnPlane(worldPosition - Focus, up);
            Vector3 right = Vector3.ProjectOnPlane(ToVector(_faceFrame.Right), up).normalized;
            Vector3 forward = Vector3.ProjectOnPlane(ToVector(_faceFrame.Forward), up).normalized;
            float fineU = _u + (Vector3.Dot(delta, right) / DetailWorld.BlockSize);
            float fineV = _v + (Vector3.Dot(delta, forward) / DetailWorld.BlockSize);
            u = Mathf.FloorToInt(fineU);
            v = Mathf.FloorToInt(fineV);
            return (uint)u < _surface.Width && (uint)v < _surface.Width;
        }

        /// <summary>월드 위치를 지금 걷는 면의 세밀한 열 좌표(소수)로 바꾼다. 윗면이 아닌 면에서도 면 법선 기준이다.</summary>
        public void ToFaceCoords(Vector3 worldPosition, out float fineU, out float fineV)
        {
            Vector3 up = SurfaceNormal;
            Vector3 delta = Vector3.ProjectOnPlane(worldPosition - Focus, up);
            Vector3 right = Vector3.ProjectOnPlane(ToVector(_faceFrame.Right), up).normalized;
            Vector3 forward = Vector3.ProjectOnPlane(ToVector(_faceFrame.Forward), up).normalized;
            fineU = _u + (Vector3.Dot(delta, right) / DetailWorld.BlockSize);
            fineV = _v + (Vector3.Dot(delta, forward) / DetailWorld.BlockSize);
        }

        /// <summary>면 위 세밀한 열 (u, v) 의 바깥쪽 단위 법선(월드). 면 밖 좌표는 가장자리로 묶는다.</summary>
        public Vector3 GroundNormalAt(int fineU, int fineV)
        {
            SurfaceVector3 normal = _surface.SurfaceNormalAt(Mathf.Clamp(fineU, 0, _surface.Width - 1) + 0.5f, Mathf.Clamp(fineV, 0, _surface.Width - 1) + 0.5f);
            return new Vector3(normal.X, normal.Y, normal.Z).normalized;
        }

        /// <summary>면 위 세밀한 열 (u, v) 의 지표 구역. 면 밖이면 <see cref="SurfaceZone.Plain"/>.</summary>
        public SurfaceZone ZoneAtColumn(int fineU, int fineV)
        {
            return (uint)fineU < _surface.Width && (uint)fineV < _surface.Width ? _surface.ZoneAt(fineU, fineV) : SurfaceZone.Plain;
        }

        /// <summary>면 한 변의 세밀한 열 수.</summary>
        public int FaceWidth => _surface.Width;

        /// <summary>캐릭터 근처 월드 위치의 지표 구역. 면 밖이면 <see cref="SurfaceZone.Plain"/>.</summary>
        public SurfaceZone ZoneNear(Vector3 worldPosition)
        {
            return TryColumnNear(worldPosition, out int u, out int v) ? _surface.ZoneAt(u, v) : SurfaceZone.Plain;
        }

        /// <summary>지금 서 있는 곳 날씨에 맞춰 용암 홈 색을 바꾼다(비면 검은 껍질로 굳고 발광이 꺼진다).</summary>
        public void SyncWeatherVisuals()
        {
            bool cooled = GroundEffects.Evaluate(SurfaceZone.LavaGroove, StandingWeather).BurnPerSecond <= 0f;
            _world.SetLavaCooled(cooled);
        }

        /// <summary>캐릭터 근처 월드 위치가 키 큰 풀 패치 안인가.</summary>
        public bool IsTallGrassNear(Vector3 worldPosition)
        {
            return TryColumnNear(worldPosition, out int u, out int v) && _surface.IsTallGrassAt(u, v);
        }

        /// <summary>현재 발 위에 고체 지붕(동굴)이 있는가.</summary>
        public bool IsUnderRoof => _surface.IsCovered(Mathf.FloorToInt(_u), _feet, Mathf.FloorToInt(_v));

        /// <summary>
        /// 원본 지형 칸(슬롯과 함께 움직이는 기준)이 지금 보는 면 위 어디인지 구한다. 세밀한 열 (u, v)와 발 높이, 그리고 그 칸이 면의 맨 위 지면인지(onTop)를 돌려준다.
        /// </summary>
        public bool TryLocate(Int3 sourceCell, out int fineU, out int feet, out int fineV, out bool onTop)
        {
            const int Refine = DetailWorld.Refine;
            fineU = 0;
            fineV = 0;
            feet = 0;
            onTop = false;
            if (!_terrain.Contains(sourceCell))
            {
                return false;
            }

            Int3 world =SlotCellMapper.SourceCellToWorldCell(_placement, sourceCell, _terrain.SlotSize);
            Int3 face = _faceFrame.ToFaceCell(world);
            fineU = (face.X * Refine) + (Refine / 2);
            fineV = (face.Z * Refine) + (Refine / 2);
            feet = face.Y * Refine;
            onTop = false;
            if ((uint)fineU >= _surface.Width || (uint)fineV >= _surface.Width || face.Y < 0)
            {
                return false;
            }

            int top = _surface.HeightAt(fineU, fineV);
            onTop = Mathf.Abs(feet - top) <= Refine;
            if (onTop)
            {
                feet = top;
            }

            return true;
        }

        /// <summary>지금 면에서 통로로 이어진 열 (u, v) 의 바닥 높이(굴 밖이면 null).</summary>
        public int? CaveFloorAt(int fineU, int fineV)
        {
            return _world.Cave?.FloorAt(fineU, fineV);
        }

        /// <summary>면 위 세밀한 열 (u, v) 의 발 높이를 상세 월드 좌표로 바꾼다.</summary>
        public Vector3 GroundPoint(int fineU, int feet, int fineV)
        {
            return _world.ToPosition(fineU + 0.5f, feet, fineV + 0.5f);
        }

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

        /// <summary>면 위 세밀한 열 (u, v) 의 지금 읽는 지면 높이(블록).</summary>
        public int SurfaceHeightAt(int fineU, int fineV)
        {
            return _surface.HeightAt(fineU, fineV);
        }

        /// <summary>상세 월드 좌표 <paramref name="position"/> 의 x·z 는 두고, 높이만 그 자리 지상 표면에 맞춘다. 표면이 없으면 그대로 돌려준다.</summary>
        public Vector3 SnapToGround(Vector3 position)
        {
            int u = Mathf.FloorToInt((position.x / DetailWorld.BlockSize) + (_surface.Width * 0.5f));
            int v = Mathf.FloorToInt((position.z / DetailWorld.BlockSize) + (_surface.Width * 0.5f));
            return TrySurfaceGroundPoint(u, v, out Vector3 ground) ? new Vector3(position.x, ground.y, position.z) : position;
        }

        /// <summary>면 위 세밀한 열 (u, v) 의 실제 지상 표면 월드 좌표를 반환한다(적·제단 지상 배치용).</summary>
        public bool TrySurfaceGroundPoint(int fineU, int fineV, out Vector3 ground)
        {
            int u = Mathf.Clamp(fineU, 0, _surface.Width - 1);
            int v = Mathf.Clamp(fineV, 0, _surface.Width - 1);
            int top = _surface.HeightAt(u, v);
            if (top <= 0)
            {
                ground = Focus;
                return false;
            }

            ground = _world.ToPosition(u + 0.5f, top, v + 0.5f);
            return true;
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

        /// <summary>현재 배치에서 슬롯 격자 위치(0~2)에 놓인 슬롯 번호.</summary>
        public int SlotIdAtGrid(Int3 gridPosition)
        {
            return _placement.SlotIdAt(gridPosition);
        }

        /// <summary>현재 배치에서 슬롯 격자 위치의 큐브가 worldNormal 쪽으로 내놓은 슬롯(노출 면) 번호 0~53.</summary>
        public int FaceSlotIdAtGrid(Int3 gridPosition, Int3 worldNormal)
        {
            return _placement.FaceSlotIdAt(gridPosition, FaceSlots.FaceOfNormal(worldNormal));
        }

        /// <summary>지금 딛고 있는 큰 면의 칸(su, sv)에 놓인 슬롯(노출 면) 번호 0~53.</summary>
        public int FaceSlotIdAtFace(int su, int sv)
        {
            int size = _terrain.SlotSize;
            Int3 cell = _faceFrame.ToWorldCell(new Int3((su * size) + (size / 2), _terrain.WorldSize - 1, (sv * size) + (size / 2)));
            return _placement.FaceSlotIdAt(new Int3(cell.X / size, cell.Y / size, cell.Z / size), StandingFace);
        }

        /// <summary>미니맵 칸(su, sv = 면 좌표의 슬롯 칸)에 놓인 슬롯 번호.</summary>
        public int SlotIdAtFace(int su, int sv)
        {
            int size = _terrain.SlotSize;
            Int3 cell = _faceFrame.ToWorldCell(new Int3((su * size) + (size / 2), _terrain.WorldSize - 1, (sv * size) + (size / 2)));
            return _placement.SlotIdAt(new Int3(cell.X / size, cell.Y / size, cell.Z / size));
        }

        /// <summary>전투용 평탄 지면을 찾고 그 중심의 상세 월드 좌표를 반환한다.</summary>
        public bool TryFindFlatSpot(int size, int maxDistance, out Vector3 position)
        {
            position = Focus;
            if (!FlatSpotFinder.TryFind(
                    _surface.HeightAt,
                    _surface.Width,
                    Mathf.FloorToInt(_u),
                    Mathf.FloorToInt(_v),
                    size * DetailWorld.Refine,
                    maxDistance * DetailWorld.Refine,
                    out int centerU,
                    out int centerV))
            {
                return false;
            }

            // 깊은 물·빙판 물틈 한가운데는 도보로 설 수 없는 곳이라 전투 시작 지점으로 쓰지 않는다.
            if (GroundEffects.Evaluate(_surface.ZoneAt(centerU, centerV), WeatherKind.Clear).Blocked)
            {
                return false;
            }

            int height = _surface.HeightAt(centerU, centerV);
            position = _world.ToPosition(centerU + 0.5f, height, centerV + 0.5f);
            return true;
        }

        /// <summary>걷기 판정을 거쳐 평탄 전투 지면으로 옮긴다.</summary>
        public bool TrySetPosition(Vector3 position)
        {
            // 윗면이 아닌 면에서는 월드 x·z 가 면 좌표가 아니므로, 지금 자리에서 이 면의 좌표로 되돌려 읽는다.
            float u = _u;
            float v = _v;
            _world.ProjectCanonical(position, ref u, ref v, out _);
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
        public Vector3 GroundFocus => Focus - (SurfaceNormal * _airHeight);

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

            UpdateCave(deltaTime);
            _world.UpdateUnderground(Focus, deltaTime);
            StreamNearbyFaces();
            UpdateCollisionStreaming(false);
            StepPhysics(deltaTime);
            Place();
        }

        // 중력·점프. 충돌 구획이 아직 없으면 떨어지지 않게 그 자리에서 기다린다.
        private void StepPhysics(float deltaTime)
        {
            bool jump = _jumpRequested;
            _jumpRequested = false;
            _stepLag = Mathf.Abs(_stepLag) < 0.001f ? 0f : _stepLag * Mathf.Exp(-StepLagRate * deltaTime);
            if (!_world.HasUsableCollision(_u, _v, _covered))
            {
                return;
            }

            _motor.Up = SurfaceNormal;
            if (_motor.StepVertical(deltaTime, jump))
            {
                int blocks = AirbornePhysics.DropToBlocks(_motor.Air.LastLandingDrop, DetailWorld.BlockSize);
                _pendingFallDamage += FallDamage.ForDrop(blocks, DetailWorld.Refine);
            }

            SyncFromMotor();
            if (_motor.Grounded)
            {
                _safeCanonical = _motor.Position;
            }
            else if (_shownFeet < -4f)
            {
                // 충돌이 비어 있는 곳으로 빠졌다면 마지막으로 딛은 자리로 되돌린다.
                _motor.Teleport(_safeCanonical, SurfaceNormal);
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
            }
            else if (_motor.TryGroundBelow(40f, out float distance, out _))
            {
                _airHeight = distance;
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
            _world.UpdateCollision(_u, _v, _covered, _feet, budget, ms);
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

                if (!FaceCrossing.IsAtBoundary(_faceFrame, context.Frame.Up, _u, _v, _surface.Width, EdgeCollisionBand))
                {
                    context.World.ClearCollision();
                    continue;
                }

                FaceCrossing crossing = FaceCrossing.Plan(_faceFrame, context.Frame.Up, _u, _v, _surface.Width, 0f);
                context.World.UpdateCollision(crossing.U, crossing.V, false, 0, force ? 64 : 1, ms);
            }
        }

        // 물리 위치를 지금의 (u, v, _feet) 에 맞춰 놓는다(스폰·순간이동·지형 변경 뒤). 겹치면 위로 들어 올려 빈 자리를 찾는다.
        private void TeleportMotor()
        {
            _covered = _surface.IsCovered(Mathf.FloorToInt(_u), _feet, Mathf.FloorToInt(_v));
            UpdateCollisionStreaming(true);
            Vector3 up = SurfaceNormal;
            Vector3 position = _world.ToCanonical(_u, _feet, _v) + (up * (CapsuleMotor.Skin * 2f));
            _motor.Teleport(position, up);
            _safeCanonical = _motor.Position;
            _stepLag = 0f;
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
            if (!_world.HasUsableCollision(_u, _v, _covered))
            {
                return;
            }

            Vector3 up = SurfaceNormal;
            _motor.Up = up;
            Vector3 right = Vector3.ProjectOnPlane(ToVector(_faceFrame.Right), up).normalized;
            Vector3 forward = Vector3.ProjectOnPlane(ToVector(_faceFrame.Forward), up).normalized;
            _motor.MoveHorizontal(((right * move.x) + (forward * move.y)) * DetailWorld.BlockSize);
            SyncFromMotor();
            DetectEdgeRequest();
        }

        // 넓은 모서리 띠에서는 이웃 메시만 준비한다. 면 좌표는 중심이 실제 경계에 닿은 뒤에만 바꾼다.
        private void PreloadEdges(Vector2 move)
        {
            float width = _surface.Width;
            if (move.x < 0f && _u <= EdgePreloadBand)
            {
                PreloadFace(Negate(_faceFrame.Right));
            }
            else if (move.x > 0f && _u >= width - EdgePreloadBand)
            {
                PreloadFace(_faceFrame.Right);
            }

            if (move.y < 0f && _v <= EdgePreloadBand)
            {
                PreloadFace(Negate(_faceFrame.Forward));
            }
            else if (move.y > 0f && _v >= width - EdgePreloadBand)
            {
                PreloadFace(_faceFrame.Forward);
            }
        }

        private void PreloadFace(Int3 direction)
        {
            FaceCrossing crossing = PlanCrossing(direction);
            FaceContext context = FindFaceContext(crossing.NewNormal) ?? CreateFaceContext(crossing.NewNormal);
            context.World.Visible = _visible;
            context.World.Stream(crossing.U, crossing.V, StreamRadius(ViewHalfHeight), ArrivalChunkBudget);
        }

        private void StreamNearbyFaces()
        {
            float radius = StreamRadius(ViewHalfHeight);
            _world.Visible = _visible;
            _world.Stream(_u, _v, radius, _world.Cutaway != null ? 48 : 24, StreamMilliseconds);
            foreach (FaceContext context in _faceContexts)
            {
                if (context.World == _world)
                {
                    continue;
                }

                bool isAdjacent = IsCurrentOrAdjacent(context);
                context.World.Visible = _visible && isAdjacent;
                if (!isAdjacent)
                {
                    continue;
                }

                FaceCrossing crossing = FaceCrossing.Plan(
                    _faceFrame, context.Frame.Up, _u, _v, _surface.Width, 0f);
                context.World.Stream(crossing.U, crossing.V, radius, 12, StreamMilliseconds / 2f);
            }
        }

        // 물리 위치가 이 면의 경계(둥근 모서리의 45도 선)를 넘었으면 그쪽 이웃 면으로 넘기라는 요청을 남긴다.
        private void DetectEdgeRequest()
        {
            float width = _surface.Width;
            float overU = Mathf.Max(_rawU - width, -_rawU);
            float overV = Mathf.Max(_rawV - width, -_rawV);
            if (Mathf.Max(overU, overV) < EdgeRequestOvershoot)
            {
                return;
            }

            if (overU >= overV)
            {
                _edgeRequest = _rawU >= width * 0.5f ? _faceFrame.Right : Negate(_faceFrame.Right);
            }
            else
            {
                _edgeRequest = _rawV >= width * 0.5f ? _faceFrame.Forward : Negate(_faceFrame.Forward);
            }
        }

        private static Int3 Negate(Int3 value)
        {
            return new Int3(-value.X, -value.Y, -value.Z);
        }

        /// <summary>현재 활성 면 한 변의 상세 블록 수.</summary>
        public int SurfaceWidth => _surface != null ? _surface.Width : 0;

        /// <summary>두꺼운 단(Terrace) 높이 필터가 켜져 있는가.</summary>
        public bool HasTerrace => _comparisonOverride != null && _comparisonOverride.Terrace != null;

        /// <summary>실시간 시안 체험용 지형 재질·단차 오버라이드를 모든 면에 적용한다(null 이면 기본으로 복원).</summary>
        public void SetComparisonOverride(GrasslandComparisonOverride comparison)
        {
            _comparisonOverride = comparison;
            foreach (FaceContext context in _faceContexts)
            {
                context.World.SetComparisonOverride(comparison);
            }

            if (_world != null)
            {
                _world.Stream(_u, _v, StreamRadius(ViewHalfHeight), ArrivalChunkBudget, 0f);
            }
        }

        private FaceContext CreateFaceContext(Int3 normal)
        {
            FaceFrame frame = FaceFrame.ForNormal(normal, _terrain.WorldSize);
            var surface = new DetailSurface(_terrain, _placement, normal, DetailWorld.Refine);
            var world = new DetailWorld(_parent, surface, new DetailScatter(_terrain.Seed), _biomes);
            if (_comparisonOverride != null)
            {
                world.SetComparisonOverride(_comparisonOverride);
            }
            var walker = new FaceWalker(
                FaceFrame.ForNormal(new Int3(0, 1, 0), surface.Width),
                world.IsSolid,
                surface.MaxHeight,
                DetailWorld.Refine,
                (u, v) => MushroomShelf.ExtraClimb(surface.ZoneAt(u, v)) * DetailWorld.Refine);
            var context = new FaceContext(frame, surface, world, walker);
            _faceContexts.Add(context);
            context.World.Visible = _visible && IsCurrentOrAdjacent(context);
            return context;
        }

        private void SetActiveFace(FaceContext context)
        {
            _surface = context.Surface;
            _world = context.World;
            _walker = context.Walker;
            _faceFrame = context.Frame;
            ApplyFaceVisibility();
        }

        private FaceContext FindFaceContext(Int3 normal)
        {
            foreach (FaceContext context in _faceContexts)
            {
                if (context.Frame.Up == normal)
                {
                    return context;
                }
            }

            return null;
        }

        private bool IsCurrentOrAdjacent(FaceContext context)
        {
            return _faceFrame == null || Dot(context.Frame.Up, _faceFrame.Up) >= 0;
        }

        private void ApplyFaceVisibility()
        {
            foreach (FaceContext context in _faceContexts)
            {
                context.World.Visible = _visible && IsCurrentOrAdjacent(context);
            }
        }

        private static int Dot(Int3 left, Int3 right)
        {
            return (left.X * right.X) + (left.Y * right.Y) + (left.Z * right.Z);
        }

        /// <summary>모서리를 넘기려는 밀기가 있었다면 그 월드 방향을 꺼낸다(한 번 꺼내면 비운다).</summary>
        public bool TryTakeEdgeRequest(out Int3 direction)
        {
            direction = _edgeRequest ?? default;
            bool pending = _edgeRequest.HasValue;
            _edgeRequest = null;
            return pending;
        }

        /// <summary>지금 자리에서 그 방향 모서리를 넘을 때의 새 면·자리·카메라 회전량.</summary>
        public FaceCrossing PlanCrossing(Int3 direction)
        {
            return FaceCrossing.Plan(_faceFrame, direction, _u, _v, _surface.Width, 0f);
        }

        /// <summary>
        /// 같은 탐험자 안에서 활성 면만 바꾼다. 캡슐의 3D 위치는 그대로 두고 이웃 면의 좌표로 다시 읽는다
        /// (둥근 모서리 양쪽 충돌 구획이 같은 곡면을 공유하므로 위치가 튀지 않는다).
        /// </summary>
        public bool TryChangeFace(Int3 direction, out FaceCrossing crossing)
        {
            crossing = PlanCrossing(direction);
            if (!FaceCrossing.IsAtBoundary(
                    _faceFrame, direction, _u, _v, _surface.Width, EdgeTransitionTolerance))
            {
                return false;
            }

            FaceContext next = FindFaceContext(crossing.NewNormal) ?? CreateFaceContext(crossing.NewNormal);
            float u = crossing.U;
            float v = crossing.V;
            next.World.ProjectCanonical(_motor.Position, ref u, ref v, out float height);

            SetActiveFace(next);
            _rawU = u;
            _rawV = v;
            _u = Mathf.Clamp(u, 0f, _surface.Width);
            _v = Mathf.Clamp(v, 0f, _surface.Width);
            _feet = Mathf.RoundToInt(height);
            _shownFeet = height + _stepLag;
            _motor.Up = SurfaceNormal;
            ApplyFaceVisibility();
            UpdateCollisionStreaming(true);
            Place();
            return true;
        }

        public void Dispose()
        {
            foreach (FaceContext context in _faceContexts)
            {
                context.Dispose();
            }

            _faceContexts.Clear();
            UnityEngine.Object.Destroy(_player.gameObject);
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

        // 클릭한 슬롯 면의 가운데에서 가까운 순서로 설 수 있는 열을 찾는다.
        private void Spawn(Int3 slotPosition)
        {
            int size = _terrain.SlotSize;
            var slotCenter = new Int3(
                (slotPosition.X * size) + (size / 2),
                (slotPosition.Y * size) + (size / 2),
                (slotPosition.Z * size) + (size / 2));
            Int3 coarseCenter = _faceFrame.ToFaceCell(slotCenter);
            var center = new Int3(
                (coarseCenter.X * DetailWorld.Refine) + (DetailWorld.Refine / 2),
                coarseCenter.Y,
                (coarseCenter.Z * DetailWorld.Refine) + (DetailWorld.Refine / 2));

            _u = center.X + 0.5f;
            _v = center.Z + 0.5f;
            _feet = _surface.HeightAt(center.X, center.Z);
            FindSafeColumn(center.X, center.Z, (size / 2) - SpawnSearchStep, out int safeU, out int safeV);
            FindStandingSpot(safeU, safeV, 20 * DetailWorld.Refine);
            FinishSpawn();
        }

        // 면 규모 지형에서는 슬롯 가운데가 깊은 물·물틈·용암일 수 있다. 같은 슬롯에서 가장 가까운 안전한 열을 찾고, 없으면 가운데를 쓴다.
        private void FindSafeColumn(int centerU, int centerV, int maxRadiusCells, out int safeU, out int safeV)
        {
            int step = SpawnSearchStep * DetailWorld.Refine;
            for (int ring = 0; ring * SpawnSearchStep <= maxRadiusCells; ring++)
            {
                for (int i = -ring; i <= ring; i++)
                {
                    for (int j = -ring; j <= ring; j++)
                    {
                        if (Mathf.Max(Mathf.Abs(i), Mathf.Abs(j)) != ring)
                        {
                            continue;
                        }

                        safeU = centerU + (i * step);
                        safeV = centerV + (j * step);
                        GroundEffect effect = GroundEffects.Evaluate(_surface.ZoneAt(safeU, safeV), WeatherKind.Clear);
                        if (!effect.Blocked && effect.BurnPerSecond <= 0f)
                        {
                            return;
                        }
                    }
                }
            }

            safeU = centerU;
            safeV = centerV;
        }

        private bool FindStandingSpot(int centerU, int centerV, int maxRadius)
        {
            for (int radius = 0; radius <= maxRadius; radius++)
            {
                for (int du = -radius; du <= radius; du++)
                {
                    for (int dv = -radius; dv <= radius; dv++)
                    {
                        // 안쪽은 이전 반지름에서 이미 봤다.
                        if (Mathf.Max(Mathf.Abs(du), Mathf.Abs(dv)) != radius)
                        {
                            continue;
                        }

                        int u = centerU + du;
                        int v = centerV + dv;
                        if ((uint)u >= _surface.Width || (uint)v >= _surface.Width)
                        {
                            continue;
                        }

                        if (!_world.IsTrunk(u, v)
                            && _walker.TryStand(u + 0.5f, v + 0.5f, _surface.HeightAt(u, v), out int feet))
                        {
                            _u = u + 0.5f;
                            _v = v + 0.5f;
                            _feet = feet;
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private void FinishSpawn()
        {
            _shownFeet = _feet;
            // 도착 순간에는 캐릭터에서 가까운 구획만 먼저 만들고(진입이 멈추는 시간을 줄인다), 나머지는 Tick 의 스트리밍이 채운다.
            _world.Stream(_u, _v, StreamRadius(ArrivalViewHalfHeight), ArrivalChunkBudget);
            TeleportMotor();
            Place();
        }

        // 지붕 아래에 있으면 이어진 통로를 따라 머리 위 땅을 걷어낸다.
        private void UpdateCave(float deltaTime)
        {
            var here = new Int3(Mathf.FloorToInt(_u), _feet, Mathf.FloorToInt(_v));
            _covered = _surface.IsCovered(here.X, here.Y, here.Z);
            if (_covered)
            {
                _openSkySeconds = 0f;
                if (_world.Cave == null
                    || Mathf.Abs(here.X - _caveOrigin.X) + Mathf.Abs(here.Z - _caveOrigin.Z) >= CaveMapStep
                    || _world.Cave.FloorAt(here.X, here.Z) != here.Y)
                {
                    _caveOrigin = here;
                    _world.Cave = new CaveMap(_walker, _surface.IsCovered, here, CaveMapRadius);
                }

                var cutaway = new CaveCutaway(_u, _v, _feet, CameraYawDegrees(), DetailPitch, DetailWorld.Refine);
                if (cutaway.DiffersFrom(_cutaway, CutawayStep))
                {
                    _cutaway = cutaway;
                    _world.Cutaway = cutaway;
                }

                return;
            }

            _openSkySeconds += deltaTime;
            if (_openSkySeconds >= UncoverHoldSeconds)
            {
                _world.Cave = null;
                _world.Cutaway = null;
                _cutaway = null;
            }
        }

        // 카메라가 보는 방향을 면 좌표 (u, v) 기준 방위각으로 구한다(45 = +u,+v 쪽).
        private float CameraYawDegrees()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                return DefaultCutawayYaw;
            }

            Vector3 up = SurfaceNormal;
            Vector3 forward = Vector3.ProjectOnPlane(_parent.InverseTransformDirection(camera.transform.forward), up);
            if (forward.sqrMagnitude < 0.0001f)
            {
                return DefaultCutawayYaw;
            }

            Vector3 right = Vector3.ProjectOnPlane(ToVector(_faceFrame.Right), up).normalized;
            Vector3 front = Vector3.ProjectOnPlane(ToVector(_faceFrame.Forward), up).normalized;
            forward.Normalize();
            return Mathf.Atan2(Vector3.Dot(forward, right), Vector3.Dot(forward, front)) * Mathf.Rad2Deg;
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
            Vector3 up = SurfaceNormal;
            Vector3 forward = Vector3.ProjectOnPlane(ToVector(_faceFrame.Forward), up).normalized;
            _player.SetPositionAndRotation(Focus, Quaternion.LookRotation(forward, up) * Quaternion.Euler(0f, 45f, 0f));

            if (_sheetSprites != null)
            {
                ShowSheetFrame();
            }

            // 걷는 동안 살짝 통통 튄다(시트 캐릭터는 걷기 프레임에 이미 흔들림이 있다).
            float bob = _walkClock > 0f && _sheetSprites == null ? Mathf.Abs(Mathf.Sin(Time.time * 12f)) * 0.06f : 0f;
            _sprite.transform.localPosition = new Vector3(0f, bob, 0f);
        }
    }
}
