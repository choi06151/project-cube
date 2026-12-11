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
    public sealed class SlotExplorer : IDisposable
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
        private readonly Material _silhouetteMaterial;
        private readonly SpriteRenderer _silhouette;

        // PROVISIONAL(확정 아님): 경계에 도달하기 전에 이웃 지면 메시를 준비하는 거리(상세 블록).
        private const float EdgePreloadBand = 120f;
        private const float EdgeTransitionTolerance = 1f;

        // PROVISIONAL(확정 아님): 낙하 표현. 중력은 블록/초²(해상도 2배라 9.8m/s² = 19.6), 이 낙차(블록)보다 크면 낙하로 그린다.
        private const float Gravity = 19.6f;
        private const float FallStartGap = 1.5f;

        private float _fallSpeed;
        private bool _isFalling;
        private float _fallStartFeet;
        private int _pendingFallDamage;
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

            // 지형·나무에 가려도 위치를 알 수 있게 흐린 모습을 항상 위에 겹쳐 그린다.
            _silhouetteMaterial = new Material(Shader.Find("UI/Default"));
            _silhouetteMaterial.SetInt("unity_GUIZTestMode", (int)CompareFunction.Always);
            _silhouette = AddSprite("Silhouette", sprite);
            _silhouette.sharedMaterial = _silhouetteMaterial;
            _silhouette.color = new Color(1f, 1f, 1f, 0.3f);
            _silhouette.sortingOrder = 1;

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
            _isFalling = false;
            _fallSpeed = 0f;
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
            float u = (position.x / DetailWorld.BlockSize) + (_surface.Width * 0.5f);
            float v = (position.z / DetailWorld.BlockSize) + (_surface.Width * 0.5f);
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
            Place();
            return true;
        }

        /// <summary>통합 전투에서 탐험자 기본 스프라이트를 감춘다.</summary>
        public void SetDefaultSpriteVisible(bool visible)
        {
            _sprite.enabled = visible;
            _silhouette.enabled = visible;
        }

        /// <summary>착지하며 쌓인 낙하 피해(하트 수)를 꺼낸다. 한 번 꺼내면 비운다.</summary>
        public int TakeFallDamage()
        {
            int damage = _pendingFallDamage;
            _pendingFallDamage = 0;
            return damage;
        }

        public void Tick(float deltaTime, Keyboard keyboard)
        {
            _walkClock = 0f;
            if (keyboard != null && !_isFalling)
            {
                ReadInput(deltaTime, keyboard);
            }

            UpdateCave(deltaTime);
            _world.UpdateUnderground(Focus, deltaTime);
            StreamNearbyFaces();
            FollowFeet(deltaTime);
            Place();
        }

        // 작은 단차는 빠르게 따라가고, 큰 낙차는 입력을 막은 채 중력으로 떨어진다.
        private void FollowFeet(float deltaTime)
        {
            float gap = _shownFeet - _feet;
            if (gap > FallStartGap && !_isFalling)
            {
                _isFalling = true;
                _fallStartFeet = _shownFeet;
            }

            if (_isFalling)
            {
                _fallSpeed += Gravity * deltaTime;
                _shownFeet = Mathf.Max(_feet, _shownFeet - (_fallSpeed * deltaTime));
                if (_shownFeet <= _feet)
                {
                    _fallSpeed = 0f;
                    _isFalling = false;
                    _pendingFallDamage += FallDamage.ForDrop(Mathf.RoundToInt(_fallStartFeet - _feet), DetailWorld.Refine);
                }

                return;
            }

            _fallSpeed = 0f;
            _shownFeet = Mathf.Lerp(_shownFeet, _feet, 1f - Mathf.Exp(-18f * deltaTime));
        }

        /// <summary>화면 기준 방향으로 걷는다(x 오른쪽, y 위). 막히면 한 축씩 미끄러진다.</summary>
        public void Walk(Vector2 screenDirection, float distance)
        {
            if (_isFalling || screenDirection.sqrMagnitude < 0.0001f)
            {
                return;
            }

            _walkClock = 1f;
            _facing = FacingOf(screenDirection);

            // 화면 위 = (+u,+v) 대각선, 화면 오른쪽 = (+u,-v).
            Vector2 move = new Vector2(screenDirection.y + screenDirection.x, screenDirection.y - screenDirection.x).normalized * distance;
            MoveBy(move);
        }

        /// <summary>지면 방향(u = +x, v = +z)으로 걷는다. 카메라가 돌아도 쓸 수 있다. 막히면 한 축씩 미끄러진다.</summary>
        public void WalkWorld(Vector2 groundDirection, float distance)
        {
            if (_isFalling || groundDirection.sqrMagnitude < 0.0001f)
            {
                return;
            }

            _walkClock = 1f;
            MoveBy(groundDirection.normalized * distance);
        }

        private void MoveBy(Vector2 move)
        {
            PreloadEdges(move);
            float fromU = _u;
            float fromV = _v;
            if (!TryMoveTo(_u + move.x, _v + move.y) && !TryMoveTo(_u + move.x, _v))
            {
                TryMoveTo(_u, _v + move.y);
            }

            DetectEdgePush(move, (_u - fromU) * Mathf.Sign(move.x), (_v - fromV) * Mathf.Sign(move.y));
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

        // 막힘 = 미는 방향으로 나아간 거리가 밀려던 거리의 30% 미만이며, 중심이 경계 1칸 안에 있다.
        private void DetectEdgePush(Vector2 move, float progressU, float progressV)
        {
            float width = _surface.Width;
            Int3 directionU = move.x > 0f ? _faceFrame.Right : Negate(_faceFrame.Right);
            Int3 directionV = move.y > 0f ? _faceFrame.Forward : Negate(_faceFrame.Forward);
            bool pushU = move.x != 0f
                && progressU < Mathf.Abs(move.x) * 0.3f
                && FaceCrossing.IsAtBoundary(_faceFrame, directionU, _u, _v, width, EdgeTransitionTolerance);
            bool pushV = move.y != 0f
                && progressV < Mathf.Abs(move.y) * 0.3f
                && FaceCrossing.IsAtBoundary(_faceFrame, directionV, _u, _v, width, EdgeTransitionTolerance);
            if (!pushU && !pushV)
            {
                return;
            }

            if (pushU && (!pushV || Mathf.Abs(move.x) >= Mathf.Abs(move.y)))
            {
                _edgeRequest = directionU;
            }
            else
            {
                _edgeRequest = directionV;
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

        /// <summary>같은 탐험자 안에서 둥근 경계의 활성 면 좌표만 이어 간다.</summary>
        public bool TryChangeFace(Int3 direction, out FaceCrossing crossing)
        {
            crossing = PlanCrossing(direction);
            if (!FaceCrossing.IsAtBoundary(
                    _faceFrame, direction, _u, _v, _surface.Width, EdgeTransitionTolerance))
            {
                return false;
            }

            FaceContext next = FindFaceContext(crossing.NewNormal) ?? CreateFaceContext(crossing.NewNormal);

            // 모서리 띠에서는 복셀 열 높이가 투영 때문에 급락하므로 단차 판정 대신 양쪽이 공유하는 곡면 지면점에 선다.
            if (!EdgeHandoff.TryResolve(next.Surface, crossing, out int nextFeet)
                || next.World.IsTrunk((int)Mathf.Clamp(Mathf.Floor(crossing.U), 0, next.Surface.Width - 1), (int)Mathf.Clamp(Mathf.Floor(crossing.V), 0, next.Surface.Width - 1)))
            {
                return false;
            }

            Vector3 oldFocus = Focus;
            SurfaceVector3 destination = next.Surface.WorldPosition(crossing.U, nextFeet, crossing.V);
            SurfaceVector3 normal = next.Surface.SurfaceNormalAt(crossing.U, crossing.V);
            float offset = (((oldFocus.x / DetailWorld.BlockSize) - destination.X) * normal.X)
                + (((oldFocus.y / DetailWorld.BlockSize) - destination.Y) * normal.Y)
                + (((oldFocus.z / DetailWorld.BlockSize) - destination.Z) * normal.Z);

            SetActiveFace(next);
            _u = crossing.U;
            _v = crossing.V;
            _feet = nextFeet;
            _shownFeet = nextFeet + offset;
            _fallSpeed = 0f;
            _isFalling = false;
            ApplyFaceVisibility();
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
            UnityEngine.Object.Destroy(_silhouetteMaterial);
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
            _silhouette.sprite = sprite;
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
            FindStandingSpot(center.X, center.Z, 20 * DetailWorld.Refine);
            FinishSpawn();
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
            Place();
        }

        // 지붕 아래에 있으면 이어진 통로를 따라 머리 위 땅을 걷어낸다.
        private void UpdateCave(float deltaTime)
        {
            var here = new Int3(Mathf.FloorToInt(_u), _feet, Mathf.FloorToInt(_v));
            if (_surface.IsCovered(here.X, here.Y, here.Z))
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
                _silhouette.flipX = _sprite.flipX;
            }

            Walk(new Vector2(horizontal, vertical), WalkBlocksPerSecond * deltaTime);
        }

        private bool TryMoveTo(float u, float v)
        {
            float boundaryU = Mathf.Clamp(u, 0f, _surface.Width);
            float boundaryV = Mathf.Clamp(v, 0f, _surface.Width);

            // 둥근 모서리 띠 안에서 띠 안으로 걷는 동안은 렌더링되는 곡면을 따라 걷는다(열 단차 판정 없음).
            // 띠 밖에서 들어올 때와 띠를 나갈 때는 아래 평면 판정이 그대로 적용된다.
            if (_surface.IsInEdgeBand(_u, _v) && _surface.IsInEdgeBand(boundaryU, boundaryV))
            {
                int column = Mathf.Min(Mathf.FloorToInt(boundaryU), _surface.Width - 1);
                int row = Mathf.Min(Mathf.FloorToInt(boundaryV), _surface.Width - 1);
                int surfaceFeet = _surface.HeightAt(column, row);
                if (_world.IsTrunk(column, row) || surfaceFeet > _surface.RockHeight)
                {
                    return false;
                }

                _u = boundaryU;
                _v = boundaryV;
                _feet = surfaceFeet;
                _shownFeet = surfaceFeet;
                _isFalling = false;
                _fallSpeed = 0f;
                return true;
            }

            // 걸어 내려갈 수 있는 높이를 넘는 낙차는 막지 않고 떨어진다(착지 때 FollowFeet 가 낙하 피해를 센다).
            if (!_walker.TryStand(boundaryU, boundaryV, _feet, out int feet)
                && !_walker.TryStandAtFaceBoundary(boundaryU, boundaryV, _feet, out feet)
                && !_walker.TryDrop(boundaryU, boundaryV, _feet, out feet))
            {
                return false;
            }

            _u = boundaryU;
            _v = boundaryV;
            _feet = feet;
            return true;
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
            _silhouette.transform.localPosition = _sprite.transform.localPosition;
        }
    }
}
