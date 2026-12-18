using CUBE.Shared;
using CUBE.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CUBE.WorldSelect
{
    /// <summary>상세 지면에 붙는 선택형 플레이 모듈.</summary>
    public interface ISlotDetailExtension
    {
        void EnterSlot(SlotExplorer explorer, Camera camera);

        /// <summary>진입 때 면 내용(적·픽업·상자 등)을 아직 놓는 중인가. true 인 동안 화면은 구름으로 가려 둔다.</summary>
        bool IsEntering { get; }

        /// <summary>확대 연출 중 프레임마다 불러, 탐험 진입에 필요한 무거운 계산을 나눠 미리 한다. 모두 끝났으면 true.</summary>
        bool PrepareEnter(SlotExplorer explorer);

        void TickSlot(SlotExplorer explorer, Camera camera, float deltaTime);

        /// <summary>이번 프레임 카메라 자리가 정해진 뒤 부른다. 흔들림처럼 그 위에 얹는 움직임을 여기서 더한다.</summary>
        void CameraPlaced(Camera camera);

        void ExitSlot();

        /// <summary>탐험자가 둥근 모서리를 넘어 활성 면을 바꾼다.</summary>
        void ChangeFace(SlotExplorer explorer, Camera camera);
    }

    /// <summary>
    /// 월드 선택 확인 장면의 진행자. 시드로 만든 지형을 3×3×3 큐브로 보여 주고 층을 돌려 본다. 슬롯을 클릭하면 같은 큐브로 다가가 탐험한다.
    /// 확인용 도구이며 게임 화면이 아니다. 하는 일은 단계(<see cref="WorldSelectMode"/>) 전환, 선택 층·시드 관리, 키 입력 연결뿐이고
    /// 배치 계산은 <see cref="CubePlacement"/>, 화면 배치·회전 연출은 <see cref="CubeRig"/>, 마우스 끌기는 <see cref="CubeDragController"/>,
    /// 카메라·조명은 <see cref="WorldSelectCamera"/>, 글자·버튼은 <see cref="WorldSelectHud"/>, 시작 빛은 <see cref="StartLightView"/>, 틈의 빛기둥은 <see cref="SeamVeilView"/>, 지형을 가리는 구름은 <see cref="CloudShellView"/> 가 맡는다.
    /// </summary>
    public sealed class WorldSelectView : MonoBehaviour
    {
        // 디렉터 확정(2026-12-10): 모든 슬롯 탐험 거리 3배 확장(132 → 396). 단일 기준은 SlotScale.DefaultSlotCells.
        private const int SlotCells = SlotScale.DefaultSlotCells;

        // PROVISIONAL: Q/E 카메라 공전 속도(초당 도).

        // PROVISIONAL: 도착한 면에 설 수 없을 때 다시 시도하기까지의 짧은 간격.
        private const float EdgeRetrySeconds = 0.2f;

        // PROVISIONAL(확정 아님): 구름 로딩이 아무리 빨리 끝나도 구름 속에 머무는 최소 시간(초). 구름이 눈에 읽히게 한다.
        private const float LoadHoldSeconds = 1.0f;
        // PROVISIONAL(확정 아님): 구름 로딩의 최대 시간(초). 이 안에 지형이 안 끝나도 구름을 걷는다(무한 대기 방지).
        private const float LoadMaxSeconds = 60f;
        // PROVISIONAL(확정 아님): 구름이 걷히며 플레이어를 향해 다가가는 시간(초). 디렉터 요청 2026-12-14: 팟 하지 않게 길고 부드럽게.
        private const float RevealSeconds = 2.6f;
        private float _loadElapsed;
        // 구름 로딩은 진입마다 한 번만 한다. 걷힌 뒤 조금 움직이면 스트리밍 범위가 달라져 '준비 안 됨'이 되는데, 그때 구름·확대 연출이 다시 돌면 안 된다.
        private bool _loadFinished;
        private float _revealElapsed;
        // PROVISIONAL(확정 아님): 확대 연출 중 프레임마다 도착 구획 만들기에 쓰는 최대 시간(ms).
        private const float ArrivalPrepareMilliseconds = 8f;
        private const float EnterDetailMilliseconds = 30f; // PROVISIONAL(확정 아님)
        // PROVISIONAL(확정 아님): 구름 로딩 중 프레임마다 도착 구획 만들기에 쓰는 최대 시간(ms). 구름에 가려 있어 프레임이 느려져도 된다.
        private const float LoadingPrepareMilliseconds = 14f;
        // PROVISIONAL(확정 아님): 구름이 걷히는 동안 바깥 고리 구획 만들기에 쓰는 프레임당 최대 시간(ms).
        private const float RevealPrepareMilliseconds = 6f;

        // PROVISIONAL(확정 아님): 슬롯 확대(인게임 진입) 시간.
        [SerializeField] private float _zoomSeconds = 0.9f;
        [Tooltip("확대 화면 카메라 추적 설정. 비우면 기본값을 쓴다. 시작할 때 한 번 읽으므로 바꾼 뒤에는 다시 실행해야 적용된다.")]
        [SerializeField] private CameraFollowSettings _cameraFollow;

        // PROVISIONAL(확정 아님): 시험용 표시·조작 수치.
        [SerializeField] private float _explodedSpacing = 2.4f;
        [SerializeField] private float _keyRotateSeconds = 0.3f;
        [SerializeField] private float _snapSeconds = 0.15f;
        [SerializeField] private float _dragStartPixels = 12f;
        [SerializeField] private float _dragSlotsPerQuarterTurn = 1.8f;
        [SerializeField] private Texture2D _playerSheet;
        [SerializeField] private MonoBehaviour _detailExtensionBehaviour;

        private GameRun _run;
        private readonly WorldSelectHud _hud = new WorldSelectHud();
        private readonly MouseTrail _trail = new(); // 디렉터 요청 2026-12-15: 마우스를 움직일 때 도트 반짝임
        private readonly MinimapView _minimap = new MinimapView();
        private readonly ExplorationMap _map = new ExplorationMap();
        private float _edgeCooldown;

        private CubeRig _rig;
        private CubeDragController _drag;
        private WorldSelectCamera _cameraRig;

        /// <summary>확대 화면 카메라의 방위각(도). 구도 비교 후보가 바꾼다(기본 45). 규칙·이동 계산에는 쓰이지 않는다.</summary>
        public float DetailCameraYaw
        {
            get => _cameraRig != null ? _cameraRig.DetailYaw : 45f;
            set
            {
                if (_cameraRig != null)
                {
                    _cameraRig.DetailYaw = value;
                }
            }
        }

        /// <summary>마우스 시점 시험용: 상세 카메라 방위각을 부드러운 추적을 끊지 않고 돌린다. PROVISIONAL(확정 아님).</summary>
        public void AdjustCameraYaw(float delta)
        {
            _cameraRig?.AdjustDetailYaw(delta);
        }

        private StartLightView _startLightView;
        private SeamVeilView _seamVeil;
        private CloudShellView _clouds;
        private SpaceBackdropView _space;
        private SpaceVoxelProps _spaceProps;
        private LayerOutlineView _layerOutline;
        private CubeTerrainRenderer _terrainRenderer;
        private TerrainField _terrain;
        private BiomeMap _biomes;
        // 시험 옵션: false 면 큐브가 완성 상태(면마다 군계 하나)로 시작한다. 확정 기획의 기본은 섞인 시작(true)이다. PROVISIONAL(확정 아님).
        [SerializeField] private bool _startScrambled;
        private RunLayout _layout;
        private WeatherMap _weather;
        private SignatureBuildingPlan _buildings;
        private WeatherView _weatherView;
        // 시작 위치 표시(디렉터 요청 2026-12-15): 처음에는 없고, 마우스가 올라온 슬롯의 바깥면에 할당된다. 구름의 뚫린 칸과 빛이 이것을 따른다.
        private readonly StartMarker _marker = new();

        // OnGUI 는 한 프레임에 여러 번(Layout·Repaint·입력) 불린다. 안정도 판정·요약 문자열은 프레임마다 한 번만 만든다.
        private WorldSelectHudState _hudState;
        private int _hudFrame = -1;

        /// <summary>현재 런 상태(배치·탐험·보스전·종료).</summary>
        public GameRun Run => _run;

        /// <summary>현재 월드의 9군계 배정.</summary>
        public BiomeMap Biomes => _biomes;

        /// <summary>현재 월드의 고정 날씨 배정.</summary>
        public WeatherMap Weather => _weather;

        /// <summary>현재 월드의 9군계 시그니처 건물 배치 계획.</summary>
        public SignatureBuildingPlan Buildings => _buildings;

        /// <summary>탐험 중 큐브 날씨 연출 및 노출·낙뢰 이벤트.</summary>
        public WeatherView WeatherFx => _weatherView;

        /// <summary>보스방처럼 외부 모듈이 카메라와 탐험자 표시를 직접 제어할 때 true.</summary>
        public bool ExternalArenaActive { get; set; }

        /// <summary>현재 월드 선택/탐험 단계.</summary>
        public WorldSelectMode Mode => _mode;

        /// <summary>
        /// 상세 지면(슬롯 안) HUD 의 투명도(0~1). 로딩 구름이 덮은 동안 0, 구름이 걷히며 1 까지 올라간다. 슬롯 밖에서는 1.
        /// 전투 HUD(<c>IntegratedCombatController</c>)도 이 값으로 그려 한꺼번에 스르륵 나타난다.
        /// </summary>
        public float DetailHudAlpha => _mode == WorldSelectMode.InSlot ? Mathf.SmoothStep(0f, 1f, 1f - Mathf.Clamp01(_flash)) : 1f;

        /// <summary>탐험 중 활성화된 슬롯 탐험자(개요 화면에서는 null).</summary>
        public SlotExplorer ActiveExplorer => _explorer;

        /// <summary>큰 지도(M)가 열려 있는가. 열려 있으면 전투 쪽이 클릭을 공격으로 쓰지 않는다.</summary>
        public bool MapOpen => _map.IsOpen;

        private Axis _selectedAxis = Axis.Y;
        private int _selectedLayer = 2;
        private int _moveCount;

        // 슬롯 확대(인게임 진입).
        private WorldSelectMode _mode;
        private float _zoomElapsed;
        private float _cubeHudAlpha = 1f; // 확대·축소 중 큐브 화면 패널의 투명도
        private int _focusSlotId = -1;
        private SlotExplorer _explorer;
        private float _arrival;

        // 큐브 ↔ 상세 지면을 바꾸는 순간을 덮는 흰색 페이드(0~1).
        private float _flash;

        // 새 큐브 생성(작업 스레드 계산) 진행 상태.
        // PROVISIONAL(확정 아님): 계산이 끝난 뒤 슬롯 메시를 프레임당 몇 개씩 채울지.
        private const int ApplySlotsPerFrame = 9;
        private SeedBuild _pendingSeed;
        private bool _pendingAdopted;
        private Vector3 _floatBase;
        private float _floatWeight;
        private float _floatTime;
        private ISlotDetailExtension _detailExtension;

        private void Start()
        {
            _floatBase = transform.position;
            _run = new GameRun(Random.Range(1, int.MaxValue));
            _marker.Clear();
            // 지형 계산(약 1초)을 아래 화면 준비와 겹쳐 돌린다. 슬롯 메시 자료는 렌더러가 생긴 뒤 BuildTerrain 이 만든다.
            SeedBuild firstBuild = SeedBuild.Begin(_run.Seed, _startScrambled, SlotCells, null);
            _detailExtension = _detailExtensionBehaviour as ISlotDetailExtension;
            Camera camera = Camera.main;
            _cameraRig = new WorldSelectCamera(camera);
            _cameraRig.ApplyFollowSettings(_cameraFollow);
            _cameraRig.ApplyOverviewLighting();

            _rig = new CubeRig(transform, _explodedSpacing);
            _terrainRenderer = new CubeTerrainRenderer(_rig.Slots);
            _startLightView = new StartLightView(_rig.Slots, _terrainRenderer);
            _seamVeil = new SeamVeilView(_rig.Slots);
            _clouds = new CloudShellView(transform);
            _clouds.SetWeather(_weather);
            _space = new SpaceBackdropView(transform);
            _spaceProps = new SpaceVoxelProps(transform, camera);
            _layerOutline = new LayerOutlineView(camera, transform, _rig.Slots, _terrainRenderer);
            _weatherView = new WeatherView(transform);
            _weatherView.SetVisible(false);

            _drag = new CubeDragController(camera, transform, _rig);
            _drag.Clicked += EnterSlot;
            _drag.DragStarted += OnDragStarted;
            _drag.DragEnded += OnDragEnded;

            _hud.ResetSeedClicked += ResetWorldSeed;
            _hud.NewGameClicked += NewGame;
            _hud.BackClicked += ExitSlot;
            _hud.ConfirmClicked += ConfirmPlacement;

            BuildTerrain(firstBuild);
            ResetPlacement();
            FitCamera();
            PixelCursor.Apply();
        }

        /// <summary>전투 시험 모듈을 이 월드 화면에 연결한다.</summary>
        public void SetDetailExtension(MonoBehaviour extension)
        {
            _detailExtensionBehaviour = extension;
            _detailExtension = extension as ISlotDetailExtension;
        }

        private void OnDestroy()
        {
            PixelCursor.Restore();
            _detailExtension?.ExitSlot();
            _explorer?.Dispose();
            _terrainRenderer?.Dispose();
            _startLightView?.Dispose();
            _seamVeil?.Dispose();
            _clouds?.Dispose();
            _space?.Dispose();
            _spaceProps?.Dispose();
            _layerOutline?.Dispose();
            _weatherView?.Dispose();
        }

        // PROVISIONAL(확정 아님): 큐브가 우주에 떠 있는 느낌의 느린 부유. 높이 진폭(월드 단위, 슬롯 한 변 = 1)·주기(초)·옆 흔들림 비율.
        private const float FloatHeight = 0.07f;
        private const float FloatPeriod = 6.5f;
        private const float FloatSideRatio = 0.35f;
        private const float FloatFadeSeconds = 0.25f;

        // 큐브 화면에서만 흔들고, 확대 화면(상세 지면이 같은 부모 아래에 있다)에 들어가기 전에는 0 으로 줄여 위치가 어긋나지 않게 한다.
        private void UpdateFloat(float deltaTime)
        {
            _floatWeight = Mathf.MoveTowards(
                _floatWeight,
                _mode == WorldSelectMode.Overview ? 1f : 0f,
                deltaTime / FloatFadeSeconds);
            _floatTime += deltaTime;
            float phase = _floatTime * (2f * Mathf.PI / FloatPeriod);
            var offset = new Vector3(
                Mathf.Sin(phase * 0.63f + 1.3f) * FloatHeight * FloatSideRatio,
                Mathf.Sin(phase) * FloatHeight,
                Mathf.Sin(phase * 0.41f + 4.1f) * FloatHeight * FloatSideRatio);
            transform.position = _floatBase + (offset * _floatWeight);
        }

        private void Update()
        {
            UpdateFloat(Time.deltaTime);
            FitCamera();
            _trail.Update(Mouse.current, Time.unscaledDeltaTime);
            // 셰이더와 오라는 월드 좌표를 읽으므로 큐브 루트가 부유로 움직인 만큼을 더한다.
            if (_marker.HasValue && ShowMarkerGlow)
            {
                Vector3 markerNormal = ToVector3(_marker.Normal);
                Vector3 startCellWorld = transform.TransformPoint(_rig.PositionOf(_marker.Cell));
                _startLightView.Show(_marker.Cell, startCellWorld, markerNormal);
                if (_rig.Exploded)
                {
                    _seamVeil.ClearStartCell();
                }
                else
                {
                    _seamVeil.SetStartCell(startCellWorld, markerNormal);
                }

                _seamVeil.Tick();
                // 디렉터 요청 2026-12-15: 시작 표시가 있는 지역에서도 날씨 구름은 사라지지 않는다(뚫린 칸을 쓰지 않는다).
                _clouds.Show(NoMarkerCenter, Vector3.up, !_rig.Exploded);
            }
            else
            {
                // 아직 표시가 없으면 구름이 큐브 전체를 덮고(뚫린 칸을 아주 먼 곳으로 치운다) 빛·테두리는 없다.
                _startLightView.Clear();
                _seamVeil.ClearStartCell();
                _seamVeil.Tick();
                _clouds.Show(NoMarkerCenter, Vector3.up, !_rig.Exploded);
            }

            if (_mode != WorldSelectMode.Overview)
            {
                UpdateZoomMode(Keyboard.current);
                return;
            }

            if (_rig.IsAnimating)
            {
                AdvanceAnimation(Time.deltaTime);
                _layerOutline.Refresh(_rig);
                return;
            }

            if (SeedBuildPending)
            {
                // 새 큐브를 계산하는 동안은 옛 큐브를 그대로 보여 주고 입력을 받지 않는다.
                UpdatePendingSeed();
                return;
            }

            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                _drag.DragStartPixels = _dragStartPixels;
                _drag.SlotsPerQuarterTurn = _dragSlotsPerQuarterTurn;
                _drag.Handle(mouse);
                UpdateHover(mouse);
            }

            _layerOutline.Refresh(_rig);

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && _drag.CurrentPhase == CubeDragController.Phase.None)
            {
                HandleKeyboard(keyboard);
            }
        }

        private void OnGUI()
        {
            if (_rig == null)
            {
                return;
            }

            // 미니맵·큰 지도가 전투 HUD 위에 그려지게 한다(값이 작을수록 위).
            GUI.depth = -10;

            if (_hudFrame != Time.frameCount)
            {
                _hudState = CreateHudState();
                _hudFrame = Time.frameCount;
            }

            // 큐브 화면 패널은 확대가 시작되면 스르륵 사라지고, 되돌아오면 스르륵 나타난다(디렉터 요청 2026-12-15).
            HudFade.Begin(_mode == WorldSelectMode.Overview ? 1f : _cubeHudAlpha);
            _hud.Draw(_hudState);
            HudFade.End();

            // 로딩 구름이 걷히는 동안 미니맵·지도 같은 상세 지면 HUD 도 같이 스르륵 나타난다.
            HudFade.Begin(DetailHudAlpha);
            if (_mode == WorldSelectMode.InSlot && _explorer != null && _cameraRig != null && !ExternalArenaActive)
            {
                _minimap.Draw(_explorer, _cameraRig.DetailYaw, _map);
                _map.DrawGuide(_cameraRig.Camera, _explorer);
                _map.DrawExpanded(_explorer, _cameraRig.DetailYaw);
                if (_map.IsOpen)
                {
                    // 디렉터 요청 2026-12-15: 큐브 전체 모양은 M 큰 지도에서만 보여 준다(지도 왼쪽).
                    float cubeSize = Mathf.Min(260f, Screen.width * 0.2f);
                    _minimap.DrawCube(_explorer, _cameraRig.DetailYaw, _map, new Rect(40f, (Screen.height - cubeSize) * 0.5f, cubeSize, cubeSize));
                }
            }

            HudFade.End();

            // 구름은 미니맵·지도까지 가리도록 맨 마지막에 그린다.
            _hud.DrawFlash(_hudState);
            _trail.Draw();
        }

        // 마우스가 가리키는 바깥면에 시작 위치 표시를 옮긴다. 끌거나 돌아가는 동안, 안쪽 면을 가리킬 때는 그대로 둔다.
        private void UpdateHover(Mouse mouse)
        {
            if (_drag.CurrentPhase != CubeDragController.Phase.None || _rig.IsAnimating || SeedBuildPending)
            {
                return;
            }

            if (!_drag.TryPick(mouse.position.ReadValue(), out int slotId, out Vector3 normal) || (uint)slotId >= CubePlacement.SlotCount)
            {
                return;
            }

            _marker.TryAssign(_rig.Placement.GetPose(slotId).Position, ToInt3(normal));
        }

        private static Vector3 ToVector3(Int3 v)
        {
            return new Vector3(v.X, v.Y, v.Z);
        }

        // 디렉터 요청 2026-12-15: 호버 슬롯의 노란 빛(오라·테두리 빛)은 끈다. 시작 위치 표시 값(진입 슬롯)과 좌측 패널은 그대로다. 다시 켜려면 true.
        private const bool ShowMarkerGlow = true;

        // 표시가 없을 때 구름의 뚫린 칸을 보낼 곳(화면 밖 아주 먼 곳).
        private static readonly Vector3 NoMarkerCenter = new(10000f, 10000f, 10000f);

        private static Int3 ToInt3(Vector3 v)
        {
            return new Int3(Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y), Mathf.RoundToInt(v.z));
        }

        // 큐브 전체를 훑는 안정성 판정·요약 문자열은 큐브 배치·시작 표시가 바뀔 때만 다시 계산한다(매 프레임 계산하면 배열·문자열이 계속 쌓여 GC 가 끊김을 만들었다).
        private sealed class HudDerived
        {
            public object Placement;
            public object Biomes;
            public object Weather;
            public int Seed;
            public int MoveCount;
            public bool MarkerHasValue;
            public Int3 MarkerCell;
            public Int3 MarkerNormal;
            public bool Valid;
            public string StartSummary = string.Empty;
            public string CoreSummary = string.Empty;
            public WorldStability StartStability = WorldStability.Unstable;
            public int[] StabilityCounts;
            public bool HasSlotInfo;
            public string SlotBiome = string.Empty;
            public string SlotWeather = string.Empty;
            public bool CubePerfect;
            public BiomeKind SlotBiomeKind = BiomeKind.Grass;
            public WeatherKind SlotWeatherKind = WeatherKind.Clear;
        }

        private readonly HudDerived _hudDerived = new();

        private HudDerived GetHudDerived()
        {
            CubePlacement placement = _rig.Placement;
            HudDerived d = _hudDerived;
            Int3 markerCell = _marker.HasValue ? _marker.Cell : default;
            Int3 markerNormal = _marker.HasValue ? _marker.Normal : default;
            if (d.Valid
                && ReferenceEquals(d.Placement, placement) && ReferenceEquals(d.Biomes, _biomes) && ReferenceEquals(d.Weather, _weather)
                && d.Seed == _run.Seed && d.MoveCount == _moveCount
                && d.MarkerHasValue == _marker.HasValue && d.MarkerCell.Equals(markerCell) && d.MarkerNormal.Equals(markerNormal))
            {
                return d;
            }

            d.Valid = true;
            d.Placement = placement;
            d.Biomes = _biomes;
            d.Weather = _weather;
            d.Seed = _run.Seed;
            d.MoveCount = _moveCount;
            d.MarkerHasValue = _marker.HasValue;
            d.MarkerCell = markerCell;
            d.MarkerNormal = markerNormal;
            d.StartSummary = string.Empty;
            d.CoreSummary = string.Empty;
            d.StartStability = WorldStability.Unstable;
            d.StabilityCounts = null;
            d.HasSlotInfo = false;
            d.SlotBiome = string.Empty;
            d.SlotWeather = string.Empty;
            d.CubePerfect = false;
            d.SlotBiomeKind = BiomeKind.Grass;
            d.SlotWeatherKind = WeatherKind.Clear;
            if (placement != null && _biomes != null)
            {
                WorldStability[] all = StabilityJudge.JudgeAll(_biomes, placement);
                d.StabilityCounts = new int[4];
                foreach (WorldStability s in all)
                {
                    d.StabilityCounts[(int)s]++;
                }

                d.CubePerfect = StabilityJudge.IsPerfect(_biomes, placement);
                if (_marker.HasValue)
                {
                    int markerFace = FaceSlots.FaceOfNormal(_marker.Normal);
                    d.StartStability = StabilityJudge.Judge(_biomes, placement, placement.FaceSlotIdAt(_marker.Cell, markerFace));
                    if (_weather != null)
                    {
                        d.HasSlotInfo = true;
                        d.SlotBiomeKind = _biomes.AtWorldFace(placement, _marker.Cell, markerFace);
                        d.SlotBiome = BiomeMap.DisplayName(d.SlotBiomeKind);
                        d.SlotWeatherKind = _weather.AtWorldCell(_marker.Cell);
                        d.SlotWeather = WeatherMap.DisplayName(d.SlotWeatherKind);
                    }
                }
            }

            if (placement != null && _biomes != null && _weather != null && _marker.HasValue)
            {
                // 시작 위치 표시가 비추는 슬롯(노출 면)의 군계.
                int startFace = FaceSlots.FaceOfNormal(_marker.Normal);
                d.StartSummary = $"{BiomeMap.DisplayName(_biomes.AtWorldFace(placement, _marker.Cell, startFace))} · {WeatherMap.DisplayName(_weather.AtWorldCell(_marker.Cell))}";
            }

            if (placement != null && _biomes != null)
            {
                BiomeKind[] coreNeighbors = _biomes.CoreAdjacentBiomes(placement);
                d.CoreSummary = $"+X:{BiomeMap.DisplayName(coreNeighbors[0])} -X:{BiomeMap.DisplayName(coreNeighbors[1])} +Z:{BiomeMap.DisplayName(coreNeighbors[2])} -Z:{BiomeMap.DisplayName(coreNeighbors[3])} +Y:{BiomeMap.DisplayName(coreNeighbors[4])} -Y:{BiomeMap.DisplayName(coreNeighbors[5])}";
            }

            return d;
        }

        private WorldSelectHudState CreateHudState()
        {
            string explorerLine = _explorer == null
                ? string.Empty
                : $"Standing on slot <b>{_explorer.StandingSlotId}</b> at {_explorer.PositionInSlot} of {_explorer.SlotWidth} blocks";
            CubePlacement placement = _rig.Placement;
            HudDerived d = GetHudDerived();
            return new WorldSelectHudState(
                _mode,
                _run.Seed,
                _focusSlotId,
                explorerLine,
                _selectedAxis,
                _selectedLayer,
                _moveCount,
                placement != null && placement.IsSameAs(CubePlacement.CreateInitial()),
                _marker.Cell,
                _marker.HasValue ? placement.SlotIdAt(_marker.Cell) : -1,
                _run.CanResetSeed,
                !_rig.IsAnimating && _drag.CurrentPhase == CubeDragController.Phase.None,
                _flash,
                d.StartSummary,
                d.CoreSummary,
                d.StartStability,
                d.StabilityCounts,
                d.HasSlotInfo,
                d.SlotBiome,
                d.SlotWeather,
                _marker.HasValue,
                d.CubePerfect,
                d.SlotBiomeKind,
                d.SlotWeatherKind);
        }

        private void FitCamera()
        {
            if (_cameraRig == null || _mode != WorldSelectMode.Overview)
            {
                return;
            }

            _cameraRig.FitOverview(_rig.Spacing);
        }

        // 슬롯의 바깥면을 클릭하면 카메라가 같은 큐브로 다가가며, 클릭한 면이 바닥이 되도록 돌아간다.
        private void EnterSlot(int slotId, Vector3 faceNormal)
        {
            if (_mode != WorldSelectMode.Overview || SeedBuildPending || _rig.IsAnimating || (uint)slotId >= CubePlacement.SlotCount)
            {
                return;
            }

            var normal = new Int3(Mathf.RoundToInt(faceNormal.x), Mathf.RoundToInt(faceNormal.y), Mathf.RoundToInt(faceNormal.z));
            Int3 position = _rig.Placement.GetPose(slotId).Position;
            if (!IsOuterFace(position, normal))
            {
                // 벌려 보기에서 보이는 안쪽 면은 걸을 수 있는 바닥이 아니다.
                return;
            }

            if (_rig.Exploded)
            {
                _rig.SetExploded(false);
                RefreshHighlight();
            }

            // 슬롯에 들어가는 순간 탐험이 시작되어 시드 초기화가 잠긴다.
            _run.BeginExploration();
            _focusSlotId = slotId;
            _explorer = new SlotExplorer(transform, _terrain, _rig.Placement, position, normal, _playerSheet, _biomes, _weather);
            _startLightView.SetActive(false);
            _clouds.SetActive(false);
            _mode = WorldSelectMode.ZoomingIn;
            _zoomElapsed = 0f;
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                _terrainRenderer.SetHighlighted(id, false);
            }
        }

        private static bool IsOuterFace(Int3 position, Int3 normal)
        {
            int outer = CubePlacement.AxisLength - 1;
            return (normal.X != 0 && position.X == (normal.X > 0 ? outer : 0))
                || (normal.Y != 0 && position.Y == (normal.Y > 0 ? outer : 0))
                || (normal.Z != 0 && position.Z == (normal.Z > 0 ? outer : 0));
        }

        private void ExitSlot()
        {
            if (_mode != WorldSelectMode.InSlot)
            {
                return;
            }

            _map.TryClose();
            LeaveDetail();
            _zoomElapsed = 0f;
            _mode = WorldSelectMode.ZoomingOut;
        }

        // EnterDetail 이 끝난 프레임에서 상세 지면(과 날씨) 켜기를 한 프레임 미룬다(이유는 EnterDetail 주석).
        private bool _revealPending;

        private void LateUpdate()
        {
            _spaceProps?.Sync();
            // 지면이 아직 꺼진 그 프레임에는 구름이 합성되지 않을 수 있으니 배경을 구름 색으로 맞춘다(DioramaPreviewController 가 하늘색으로 바꾼 뒤).
            if (_revealPending && _cameraRig != null && _cameraRig.Camera != null)
            {
                _cameraRig.Camera.backgroundColor = WorldSelectHud.CloudBase;
            }
        }

        private void UpdateZoomMode(Keyboard keyboard)
        {
            if (_revealPending && _mode == WorldSelectMode.InSlot && _explorer != null)
            {
                _revealPending = false;
                _explorer.Visible = true;
                _weatherView?.SetVisible(true);
            }

            if (_mode == WorldSelectMode.InSlot)
            {
                if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame && !ExternalArenaActive)
                {
                    // 큰 지도가 열려 있으면 Esc 는 지도만 닫는다.
                    if (!_map.TryClose())
                    {
                        ExitSlot();
                        return;
                    }
                }

                if (!ExternalArenaActive)
                {
                    _map.Tick(_explorer, keyboard);
                }

                if (!ExternalArenaActive)
                {
                    _explorer.Tick(Time.deltaTime, _detailExtension == null ? keyboard : null);
                    _weatherView?.Tick(_explorer, Time.deltaTime);
                }

                _detailExtension?.TickSlot(_explorer, Camera.main, Time.deltaTime);
                if (ExternalArenaActive)
                {
                    _flash = Mathf.MoveTowards(_flash, 0f, Time.deltaTime * 3f);
                    return;
                }

                _edgeCooldown = Mathf.Max(0f, _edgeCooldown - Time.deltaTime);
                if (_explorer.TryTakeEdgeRequest(out Int3 edgeDirection) && _edgeCooldown <= 0f)
                {
                    ChangeFaceAtBoundary(edgeDirection);
                }

                // 구름 로딩: 면 내용을 다 놓을 때까지(최소 시간 포함) 구름 속에 머문다. 끝나면 구름이 걷히며 플레이어를 향해 다가간다.
                _loadElapsed += Time.deltaTime;
                // 끝나는 조건: 면 내용을 다 놓았고, 도착 지점 주변 지형이 다 만들어졌고, 최소 시간이 지났다.
                // 지형이 덜 만들어진 채 구름이 걷히면 비치는 맵이 어색하므로 완성될 때까지 기다린다(상한 LoadMaxSeconds 로 영원히 막히지 않게 한다).
                bool loading = !_loadFinished && _detailExtension != null
                    && _loadElapsed < LoadMaxSeconds
                    && (_detailExtension.IsEntering || !_explorer.IsArrivalReady || _loadElapsed < LoadHoldSeconds);
                if (loading)
                {
                    // 구름이 화면을 덮은 동안은 프레임이 느려져도 보이지 않으니 도착 구획을 더 많이 만들어 로딩을 줄인다.
                    _explorer.PrepareArrival(LoadingPrepareMilliseconds);
                    _arrival = 0f;
                    _flash = 1f;
                    _revealElapsed = 0f;
                }
                else if (_revealElapsed < RevealSeconds)
                {
                    _loadFinished = true;
                    // 구름이 걷히는 동안 바깥 고리 구획을 이어 만든다(가까운 둘레만 기다리고 구름을 걷었기 때문).
                    _explorer.PrepareArrival(RevealPrepareMilliseconds);
                    // 구름이 천천히 얇아지는 동안 카메라가 플레이어를 향해 다가간다(카메라가 다시 부드러운 곡선을 얹는다).
                    _revealElapsed += Time.deltaTime;
                    float reveal = Mathf.Clamp01(_revealElapsed / RevealSeconds);
                    _arrival = reveal;
                    _flash = Mathf.Min(_flash, 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.05f, 0.85f, reveal)));
                }
                else
                {
                    _arrival = 1f;
                    _flash = Mathf.MoveTowards(_flash, 0f, Time.deltaTime * 3f);
                }

                // Q/E: 누르는 동안 플레이어를 중심으로 카메라가 공전한다(부드럽게 가속·감속). 디렉터 확인: E = 화면이 반시계로 도는 쪽(이전 방향의 반대).
                float orbit = 0f;
                if (keyboard != null && _detailExtension != null)
                {
                    orbit = (keyboard.qKey.isPressed ? 1f : 0f) - (keyboard.eKey.isPressed ? 1f : 0f);
                }

                _cameraRig.AdvanceDetail(Time.deltaTime, orbit, _explorer);
                _cameraRig.ShowDetail(_arrival, _explorer);
                _detailExtension?.CameraPlaced(_cameraRig.Camera);
                return;
            }

            if (_mode == WorldSelectMode.ZoomingIn)
            {
                // 확대 연출 동안(탐험 월드가 아직 숨겨져 있다) 도착 구획을 프레임마다 나눠 만든다.
                _explorer.PrepareArrival(ArrivalPrepareMilliseconds);
                _detailExtension?.PrepareEnter(_explorer);
            }

            _zoomElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_zoomElapsed / Mathf.Max(_zoomSeconds, 0.01f));
            float amount = _mode == WorldSelectMode.ZoomingIn ? t : 1f - t;
            _cameraRig.ShowZoom(amount * amount * (3f - (2f * amount)), _explorer, _rig.Spacing);
            // 확대는 앞 절반 동안 패널이 사라지고, 축소는 뒤 절반 동안 다시 나타난다. PROVISIONAL(확정 아님): 구간.
            _cubeHudAlpha = _mode == WorldSelectMode.ZoomingIn
                ? 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.55f, t))
                : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 1f, t));
            _flash = _mode == WorldSelectMode.ZoomingIn
                ? Mathf.Clamp01((t - 0.7f) / 0.3f)
                : Mathf.MoveTowards(_flash, 0f, Time.deltaTime * 3f);
            if (t < 1f)
            {
                return;
            }

            if (_mode == WorldSelectMode.ZoomingIn)
            {
                _mode = WorldSelectMode.InSlot;
                EnterDetail();
            }
            else
            {
                _mode = WorldSelectMode.Overview;
                _focusSlotId = -1;
                _flash = 0f;
                _explorer.Dispose();
                _explorer = null;
                _startLightView.SetActive(true);
                _clouds.SetActive(true);
                RefreshHighlight();
                FitCamera();
            }
        }

        // 경계에서 같은 탐험자의 활성 면만 바꾼다. 이웃 지형은 진입 전에 미리 그려 둔다.
        private void ChangeFaceAtBoundary(Int3 direction)
        {
            if (!_explorer.TryChangeFace(direction, out FaceCrossing plan))
            {
                _edgeCooldown = EdgeRetrySeconds;
                return;
            }

            _detailExtension?.ChangeFace(_explorer, Camera.main);
            _cameraRig.AdjustDetailYaw(plan.HeadingDelta);
            _edgeCooldown = 0f;
        }

        // 큐브를 숨기고 상세 지면을 보인다. 조명은 DioramaTestScene 과 같다.
        private void EnterDetail()
        {
            _rig.SetVisible(false);
            _loadElapsed = 0f;
            _loadFinished = false;
            _revealElapsed = 0f;
            // 확대 연출이 짧아 못 만든 구획이 남았으면 번쩍임에 가려질 이 순간에 가까운 것부터 제한 시간까지만 만든다.
            // 나머지는 탐험 중 스트리밍이 따라잡는다(한꺼번에 만들면 약 1초 멈춘다).
            _explorer.PrepareArrival(EnterDetailMilliseconds);
            _explorer.RequestCatchUp();
            // 상세 지면은 다음 프레임에 켠다. 이 프레임은 DioramaPreviewController 가 후처리 패스(메인 카메라 → 렌더 텍스처 → 표시 카메라)를
            // 처음 켜는 프레임이라 IMGUI 구름이 화면에 합성되지 않는다(2026-12-15 캡처로 확인). 지면을 켜 두면 구름 없이 평평한 지면이 한 프레임 보인다.
            _revealPending = true;
            _cameraRig.ResetDetailYaw();
            _cameraRig.ShowDetail(0f, _explorer);
            _detailExtension?.EnterSlot(_explorer, Camera.main);
            _cameraRig.ApplyDetailLook();
            _space.SetActive(false);
            _spaceProps?.SetActive(false);
            _arrival = 0f;
            _flash = 1f;
            _cameraRig.ShowDetail(_arrival, _explorer);
        }

        private void LeaveDetail()
        {
            _detailExtension?.ExitSlot();
            ExternalArenaActive = false;
            _weatherView?.SetVisible(false);
            _explorer.Visible = false;
            _rig.SetVisible(true);
            _cameraRig.RestoreOverviewLook();
            _space.SetActive(true);
            _spaceProps?.SetActive(true);
            _flash = 1f;
            _cameraRig.ShowZoom(1f, _explorer, _rig.Spacing);
        }

        private void HandleKeyboard(Keyboard keyboard)
        {
            if (keyboard.xKey.wasPressedThisFrame)
            {
                SelectAxis(Axis.X);
            }
            else if (keyboard.yKey.wasPressedThisFrame)
            {
                SelectAxis(Axis.Y);
            }
            else if (keyboard.zKey.wasPressedThisFrame)
            {
                SelectAxis(Axis.Z);
            }
            else if (keyboard.digit1Key.wasPressedThisFrame)
            {
                SelectLayer(0);
            }
            else if (keyboard.digit2Key.wasPressedThisFrame)
            {
                SelectLayer(1);
            }
            else if (keyboard.digit3Key.wasPressedThisFrame)
            {
                SelectLayer(2);
            }
            else if (keyboard.qKey.wasPressedThisFrame)
            {
                RotateSelectedLayer(-1);
            }
            else if (keyboard.eKey.wasPressedThisFrame)
            {
                RotateSelectedLayer(1);
            }
            else if (keyboard.rKey.wasPressedThisFrame)
            {
                ResetWorldSeed();
            }
            else if (keyboard.nKey.wasPressedThisFrame)
            {
                NewGame();
            }
            else if (keyboard.enterKey.wasPressedThisFrame)
            {
                ConfirmPlacement();
            }
            else if (keyboard.spaceKey.wasPressedThisFrame)
            {
                _rig.SetExploded(!_rig.Exploded);
                RefreshHighlight();
            }
        }

        // 끌기가 시작되면 눌린 층이 선택 층이 된다.
        private void OnDragStarted(Axis axis, int layer)
        {
            _selectedAxis = axis;
            _selectedLayer = layer;
            RefreshHighlight();
        }

        // 놓으면 가장 가까운 90° 로 맞추는 애니메이션을 시작한다.
        private void OnDragEnded(Axis axis, int layer, int quarterTurns, float angle)
        {
            _rig.StartAnimation(axis, layer, quarterTurns, angle, _snapSeconds);
        }

        // 현재 시드의 지형을 만든다. 층 회전은 슬롯 Transform 만 바꾸므로 시드가 바뀔 때만 다시 만든다.
        private void BuildTerrain(SeedBuild precomputed = null)
        {
            // 한 판의 군계 6종 배정과 섞인 시작 배치를 시드로 한 번에 정한다(같은 시드는 같은 결과).
            // 미리 시작해 둔 계산(Start 가 다른 준비와 겹쳐 돌린 것)이 있으면 그것을 쓴다.
            SeedBuild build = (precomputed ?? SeedBuild.Begin(_run.Seed, _startScrambled, SlotCells, _terrainRenderer)).Result();
            AdoptSeedBuild(build);
            _terrainRenderer.Apply(build.Geometry ?? _terrainRenderer.Prepare(_terrain, _biomes, _buildings), CubePlacement.SlotCount);
        }

        private void AdoptSeedBuild(SeedBuild build)
        {
            _layout = build.Layout;
            _biomes = build.Layout.Biomes;
            _terrain = build.Terrain;
            _weather = build.Weather;
            _clouds?.SetWeather(_weather);
            _buildings = build.Buildings;
            _cameraRig.Protrusion = (float)_terrain.EverestHeight / SlotCells;
        }

        // 새 큐브 생성 중이면 입력과 확대를 막는다(계산이 끝나기 전의 큐브는 옛 시드 모양이다).
        private bool SeedBuildPending => _pendingSeed != null;

        // 작업 스레드의 계산이 끝나면 지형을 갈아 끼운다. 메시 적용은 프레임당 ApplySlotsPerFrame 개씩 나눠 한다.
        private void UpdatePendingSeed()
        {
            SeedBuild build = _pendingSeed;
            if (build == null || !build.IsDone)
            {
                return;
            }

            if (!_pendingAdopted)
            {
                try
                {
                    build.Result();
                }
                catch (System.Exception)
                {
                    _pendingSeed = null;
                    throw;
                }

                _map.ResetRun();
                _marker.Clear();
                AdoptSeedBuild(build);
                _pendingAdopted = true;
            }

            if (_terrainRenderer.Apply(build.Geometry, ApplySlotsPerFrame) > 0)
            {
                return;
            }

            _pendingSeed = null;
            _pendingAdopted = false;
            ResetPlacement();
        }

        /// <summary>배치를 확정하고 시작 위치 빛 아래의 슬롯으로 자동 진입한다(PRD 확정 흐름).</summary>
        public void ConfirmPlacement()
        {
            if (_mode != WorldSelectMode.Overview || SeedBuildPending || _rig.IsAnimating || _drag.CurrentPhase != CubeDragController.Phase.None)
            {
                return;
            }

            if (!_marker.HasValue)
            {
                return; // 시작 위치를 아직 고르지 않았다(큐브 위에 마우스를 올려 고른다).
            }

            EnterSlot(_rig.Placement.SlotIdAt(_marker.Cell), ToVector3(_marker.Normal));
        }

        /// <summary>탐험/보스전/결과 화면 어디서든 새 게임을 시작해 큐브 월드 뷰로 복귀한다.</summary>
        public void StartNewGame()
        {
            if (_mode != WorldSelectMode.Overview)
            {
                if (_explorer != null)
                {
                    LeaveDetail();
                    _explorer.Dispose();
                    _explorer = null;
                }

                _mode = WorldSelectMode.Overview;
                _focusSlotId = -1;
                _flash = 0f;
                _startLightView.SetActive(true);
                _clouds.SetActive(true);
            }

            _run.NewGame(Random.Range(1, int.MaxValue));
            ApplyNewSeed();
            FitCamera();
        }

        // 테스트 버튼과 R 키가 같이 쓴다. 탐험을 시작한 뒤에는 거부된다(게임 디렉터 결정 2026-12-08).
        private void ResetWorldSeed()
        {
            if (SeedBuildPending || !_run.TryResetSeed(Random.Range(1, int.MaxValue)))
            {
                return;
            }

            ApplyNewSeed(true);
        }

        // 새 게임(시험용 대역): 탐험 중이어도 새 시드로 처음부터 시작한다. N 키와 버튼이 같이 쓴다.
        private void NewGame()
        {
            if (_mode != WorldSelectMode.Overview || SeedBuildPending)
            {
                return;
            }

            _run.NewGame(Random.Range(1, int.MaxValue));
            ApplyNewSeed(true);
        }

        // 시드가 바뀌면 지형과 시작 빛 칸이 함께 바뀐다.
        // background: 작업 스레드에서 계산하고 끝나면 Update 가 갈아 끼운다(그동안 옛 큐브가 보이고 화면은 멈추지 않는다). false 면 끝날 때까지 기다린다.
        private void ApplyNewSeed(bool background = false)
        {
            if (background)
            {
                _pendingSeed = SeedBuild.Begin(_run.Seed, _startScrambled, SlotCells, _terrainRenderer);
                _pendingAdopted = false;
                return;
            }

            // 진행 중인 계산이 있었다면 버린다(결과는 시드가 달라 쓸 수 없다).
            _pendingSeed = null;
            _pendingAdopted = false;
            _map.ResetRun();
            _marker.Clear();
            BuildTerrain();
            ResetPlacement();
        }

        private void ResetPlacement()
        {
            _moveCount = 0;
            _selectedAxis = Axis.Y;
            _selectedLayer = 2;
            ApplyPlacement(_layout != null ? _layout.Start : CubePlacement.CreateInitial());
        }

        private void SelectAxis(Axis axis)
        {
            _selectedAxis = axis;
            RefreshHighlight();
        }

        private void SelectLayer(int layer)
        {
            _selectedLayer = layer;
            RefreshHighlight();
        }

        private void RotateSelectedLayer(int quarterTurns)
        {
            _rig.MarkLayer(_selectedAxis, _selectedLayer);
            _rig.StartAnimation(_selectedAxis, _selectedLayer, quarterTurns, 0f, _keyRotateSeconds);
        }

        private void AdvanceAnimation(float deltaTime)
        {
            if (!_rig.Advance(deltaTime, out int quarterTurns))
            {
                return;
            }

            if (quarterTurns != 0)
            {
                _moveCount++;
            }

            RefreshHighlight();
        }

        private void ApplyPlacement(CubePlacement placement)
        {
            _rig.Apply(placement);
            RefreshHighlight();
        }

        private void RefreshHighlight()
        {
            CubePlacement placement = _rig.Placement;
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                _terrainRenderer.SetHighlighted(id, placement.GetPose(id).Position.Get(_selectedAxis) == _selectedLayer);
            }
        }
    }
}
