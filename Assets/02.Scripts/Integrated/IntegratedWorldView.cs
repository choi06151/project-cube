using CUBE.CombatView;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CUBE.Integrated
{
    /// <summary>
    /// 통합 장면의 진행자: 월드 선택 흐름(큐브·구름·시작 빛·틈 빛기둥·슬롯 확대)과 전투(<see cref="DetailCombat"/>)를 한 장면에서 잇는다.
    /// 흐름은 <see cref="WorldSelectView"/> 와 같고(그 파일은 다른 작업 중이라 건드리지 않고 같은 부품을 조합했다),
    /// 슬롯에 들어가면 걷기는 <see cref="SlotExplorer"/>·전투는 <see cref="DetailCombat"/> 가 맡는다.
    /// 확인용 도구이며 게임 화면이 아니다.
    /// </summary>
    public sealed class IntegratedWorldView : MonoBehaviour
    {
        // 디렉터 확정(2026-12-10): 모든 슬롯 탐험 거리 3배 확장(132 → 396). 단일 기준은 SlotScale.DefaultSlotCells.
        private const int SlotCells = SlotScale.DefaultSlotCells;

        // PROVISIONAL: Q/E 카메라 공전 속도(초당 도).
        private const float ArrivalSeconds = 0.7f;
        private const int TestWorldSeed = 12345;

        // PROVISIONAL(확정 아님): 싸움터로 쓸 평지 한 변과, 진입점에서 그 평지까지 찾아볼 최대 거리(블록).
        private const int ArenaSize = 12;
        private const int ArenaSearchDistance = 80;

        [SerializeField] private float _zoomSeconds = 0.9f;
        [SerializeField] private float _explodedSpacing = 2.4f;
        [SerializeField] private float _keyRotateSeconds = 0.3f;
        [SerializeField] private float _snapSeconds = 0.15f;
        [SerializeField] private float _dragStartPixels = 12f;
        [SerializeField] private float _dragSlotsPerQuarterTurn = 1.8f;
        [SerializeField] private Texture2D _playerSheet;
        [SerializeField] private GameObject _combatRoot;
        [SerializeField] private EnemyActor[] _enemies;
        [SerializeField] private WeaponPickup _branch;
        [SerializeField] private PlayerWeaponView _weaponView;

        private readonly GameRun _run = new GameRun(TestWorldSeed);
        private readonly WorldSelectHud _hud = new WorldSelectHud();

        private CubeRig _rig;
        private CubeDragController _drag;
        private WorldSelectCamera _cameraRig;
        private StartLightView _startLightView;
        private SeamVeilView _seamVeil;
        private CloudShellView _clouds;
        private CubeTerrainRenderer _terrainRenderer;
        private TerrainField _terrain;
        private StartLight _startLightData = StartLight.ForSeed(TestWorldSeed);
        private DetailPlayer _player;
        private DetailCombat _combat;

        private Axis _selectedAxis = Axis.Y;
        private int _selectedLayer = 2;
        private int _moveCount;
        // 시험 옵션: false 면 큐브가 완성 상태(면마다 군계 하나)로 시작한다. 확정 기획의 기본은 섞인 시작(true)이다. PROVISIONAL(확정 아님).
        [SerializeField] private bool _startScrambled;
        private RunLayout _layout;

        private WorldSelectMode _mode;
        private float _zoomElapsed;
        private int _focusSlotId = -1;
        private SlotExplorer _explorer;
        private float _arrival;
        private float _flash;
        private bool _arenaFound;

        private void Start()
        {
            Camera camera = Camera.main;
            _cameraRig = new WorldSelectCamera(camera);
            _cameraRig.ApplyOverviewLighting();

            _rig = new CubeRig(transform, _explodedSpacing);
            _terrainRenderer = new CubeTerrainRenderer(_rig.Slots);
            _startLightView = new StartLightView(_rig.Slots, _terrainRenderer);
            _seamVeil = new SeamVeilView(_rig.Slots);
            _clouds = new CloudShellView(transform);

            _player = new DetailPlayer(transform, _playerSheet);
            _player.Visible = false;
            _combat = new DetailCombat(_player, camera, _enemies, _branch, _weaponView);
            _combatRoot.SetActive(false);

            _drag = new CubeDragController(camera, transform, _rig);
            _drag.Clicked += EnterSlot;
            _drag.DragStarted += OnDragStarted;
            _drag.DragEnded += OnDragEnded;

            _hud.ResetSeedClicked += ResetWorldSeed;
            _hud.NewGameClicked += NewGame;
            _hud.BackClicked += ExitSlot;

            BuildTerrain();
            ResetPlacement();
            FitCamera();
        }

        private void OnDestroy()
        {
            _explorer?.Dispose();
            _player?.Dispose();
            _terrainRenderer?.Dispose();
            _startLightView?.Dispose();
            _seamVeil?.Dispose();
            _clouds?.Dispose();
        }

        private void Update()
        {
            FitCamera();
            _startLightView.Show(_startLightData.Cell, _rig.PositionOf(_startLightData.Cell));
            _seamVeil.Tick();
            _clouds.Show(_rig.PositionOf(_startLightData.Cell), StartLightView.FaceOf(_startLightData.Cell), !_rig.Exploded);
            if (_mode != WorldSelectMode.Overview)
            {
                UpdateZoomMode(Keyboard.current);
                return;
            }

            if (_rig.IsAnimating)
            {
                AdvanceAnimation(Time.deltaTime);
                return;
            }

            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                _drag.DragStartPixels = _dragStartPixels;
                _drag.SlotsPerQuarterTurn = _dragSlotsPerQuarterTurn;
                _drag.Handle(mouse);
            }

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

            _hud.Draw(CreateHudState());
            if (_mode == WorldSelectMode.InSlot)
            {
                _combat.DrawGui();
                if (!_arenaFound)
                {
                    GUI.Label(new Rect(10f, 80f, 700f, 24f), "No flat fighting ground found - fighting at the entry point");
                }
            }
        }

        private WorldSelectHudState CreateHudState()
        {
            string explorerLine = _explorer == null
                ? string.Empty
                : $"Standing on slot <b>{_explorer.StandingSlotId}</b> at {_explorer.PositionInSlot} of {_explorer.SlotWidth} blocks";
            CubePlacement placement = _rig.Placement;
            return new WorldSelectHudState(
                _mode,
                _run.Seed,
                _focusSlotId,
                explorerLine,
                _selectedAxis,
                _selectedLayer,
                _moveCount,
                placement != null && placement.IsSameAs(CubePlacement.CreateInitial()),
                _startLightData.Cell,
                _startLightData.SlotIdUnder(placement),
                _run.CanResetSeed,
                !_rig.IsAnimating && _drag.CurrentPhase == CubeDragController.Phase.None,
                _flash);
        }

        private void FitCamera()
        {
            if (_cameraRig == null || _mode != WorldSelectMode.Overview)
            {
                return;
            }

            _cameraRig.FitOverview(_rig.Spacing);
        }

        private void EnterSlot(int slotId, Vector3 faceNormal)
        {
            if (_mode != WorldSelectMode.Overview || _rig.IsAnimating || (uint)slotId >= CubePlacement.SlotCount)
            {
                return;
            }

            var normal = new Int3(Mathf.RoundToInt(faceNormal.x), Mathf.RoundToInt(faceNormal.y), Mathf.RoundToInt(faceNormal.z));
            Int3 position = _rig.Placement.GetPose(slotId).Position;
            if (!IsOuterFace(position, normal))
            {
                return;
            }

            if (_rig.Exploded)
            {
                _rig.SetExploded(false);
                RefreshHighlight();
            }

            _run.BeginExploration();
            _focusSlotId = slotId;
            _explorer = new SlotExplorer(transform, _terrain, _rig.Placement, position, normal, _playerSheet);

            // 탐험자 자체의 스프라이트는 숨긴다: 이 장면의 플레이어는 DetailPlayer(공격·대시 동작 포함)다.
            Transform explorerRoot = transform.Find("Explorer");
            if (explorerRoot != null)
            {
                foreach (SpriteRenderer sprite in explorerRoot.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    sprite.enabled = false;
                }
            }

            _arenaCenter = FindArena(normal);
            _startLightView.SetActive(false);
            _clouds.SetActive(false);
            _mode = WorldSelectMode.ZoomingIn;
            _zoomElapsed = 0f;
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                _terrainRenderer.SetHighlighted(id, false);
            }
        }

        private Vector3 _arenaCenter;

        // 진입점에서 가장 가까운 넓은 평지의 가운데. 없으면 진입점에서 싸운다.
        private Vector3 FindArena(Int3 normal)
        {
            // 평지 찾기와 월드 좌표 변환은 탐험자가 상세 지면의 해상도에 맞춰 처리한다.
            _arenaFound = _explorer.TryFindFlatSpot(ArenaSize, ArenaSearchDistance, out Vector3 spot);
            return _arenaFound ? spot : _explorer.Focus;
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

            LeaveDetail();
            _zoomElapsed = 0f;
            _mode = WorldSelectMode.ZoomingOut;
        }

        private void UpdateZoomMode(Keyboard keyboard)
        {
            if (_mode == WorldSelectMode.InSlot)
            {
                if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                {
                    ExitSlot();
                    return;
                }

                // Q/E: 누르는 동안 플레이어를 중심으로 카메라가 공전한다(부드럽게 가속·감속). 디렉터 확인: E = 화면이 반시계로 도는 쪽(이전 방향의 반대).
                float orbit = 0f;
                if (keyboard != null)
                {
                    orbit = (keyboard.qKey.isPressed ? 1f : 0f) - (keyboard.eKey.isPressed ? 1f : 0f);
                }

                _cameraRig.AdvanceDetail(Time.deltaTime, orbit, _explorer);
                _cameraRig.ShowDetail(_arrival, _explorer);
                _player.Tick(_combat.ReadInput(), Time.deltaTime, _explorer, _cameraRig.Camera);
                _combat.Tick(Time.deltaTime);
                _arrival = Mathf.MoveTowards(_arrival, 1f, Time.deltaTime / ArrivalSeconds);
                _flash = Mathf.MoveTowards(_flash, 0f, Time.deltaTime * 3f);
                _cameraRig.ShowDetail(_arrival, _explorer);
                return;
            }

            _zoomElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_zoomElapsed / Mathf.Max(_zoomSeconds, 0.01f));
            float amount = _mode == WorldSelectMode.ZoomingIn ? t : 1f - t;
            _cameraRig.ShowZoom(amount * amount * (3f - (2f * amount)), _explorer, _rig.Spacing);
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

        // 큐브를 숨기고 상세 지면과 전투를 시작한다.
        private void EnterDetail()
        {
            _rig.SetVisible(false);
            _explorer.Visible = true;
            _cameraRig.ApplyDetailLook();
            _cameraRig.ResetDetailYaw();
            _arrival = 0f;
            _flash = 1f;
            _cameraRig.ShowDetail(_arrival, _explorer);

            _combatRoot.SetActive(true);
            _player.Visible = true;
            _player.Reset(_explorer.Focus);
            _combat.Begin(_arenaCenter);
            _player.Render(_cameraRig.Camera);
        }

        private void LeaveDetail()
        {
            _combat.End();
            _combatRoot.SetActive(false);
            _player.Visible = false;
            _explorer.Visible = false;
            _rig.SetVisible(true);
            _cameraRig.RestoreOverviewLook();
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
        private void BuildTerrain()
        {
            // 한 판의 군계 6종 배정과 섞인 시작 배치를 시드로 정한다(WorldSelectView 와 같은 규칙).
            _layout = _startScrambled ? RunLayout.ForSeed(_run.Seed) : RunLayout.CompletedForSeed(_run.Seed);
            BiomeMap biomes = _layout.Biomes;
            _terrain = new TerrainField(_run.Seed, SlotCells, biomes);
            _cameraRig.Protrusion = (float)_terrain.EverestHeight / SlotCells;
            _terrainRenderer.Build(_terrain, biomes);
        }

        // 테스트 버튼과 R 키가 같이 쓴다. 탐험을 시작한 뒤에는 거부된다(게임 디렉터 결정 2026-12-08).
        private void ResetWorldSeed()
        {
            if (!_run.TryResetSeed(Random.Range(1, int.MaxValue)))
            {
                return;
            }

            ApplyNewSeed();
        }

        // 새 게임(시험용 대역): 탐험 중이어도 새 시드로 처음부터 시작한다. N 키와 버튼이 같이 쓴다.
        private void NewGame()
        {
            if (_mode != WorldSelectMode.Overview)
            {
                return;
            }

            _run.NewGame(Random.Range(1, int.MaxValue));
            ApplyNewSeed();
        }

        // 시드가 바뀌면 지형과 시작 빛 칸이 함께 바뀐다.
        private void ApplyNewSeed()
        {
            _startLightData = StartLight.ForSeed(_run.Seed);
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
