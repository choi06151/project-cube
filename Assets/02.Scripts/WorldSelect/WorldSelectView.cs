using CUBE.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CUBE.WorldSelect
{
    /// <summary>상세 지면에 붙는 선택형 플레이 모듈.</summary>
    public interface ISlotDetailExtension
    {
        void EnterSlot(SlotExplorer explorer, Camera camera);

        void TickSlot(SlotExplorer explorer, Camera camera, float deltaTime);

        void ExitSlot();

        /// <summary>모서리를 넘어 다른 면의 탐험으로 바뀐다. 체력·무기는 이어 가고 캐릭터는 새 탐험의 자리에 둔다.</summary>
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
        // PROVISIONAL(확정 아님): 큐브 화면(개요 층)의 슬롯 한 변 칸 수. 탐험 크기는 DetailSurface 가 정한다.
        // PROVISIONAL: 통합 씬과 같은 값(88 → 132).
        private const int SlotCells = 132;

        // PROVISIONAL: Q/E 카메라 공전 속도(초당 도).

        // PROVISIONAL: 모서리 넘기 실패/성공 뒤 다시 시도하기까지 쉬는 시간(초). 새 면을 만드는 비용 때문에 연속 시도를 막는다.
        private const float EdgeRetrySeconds = 1.5f;

        // PROVISIONAL(확정 아님): 상세 지면에 도착한 뒤 가까워지는 시간.
        private const float ArrivalSeconds = 0.7f;

        // PROVISIONAL(확정 아님): 슬롯 확대(인게임 진입) 시간.
        [SerializeField] private float _zoomSeconds = 0.9f;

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
        private readonly MinimapView _minimap = new MinimapView();
        private float _edgeCooldown;

        private CubeRig _rig;
        private CubeDragController _drag;
        private WorldSelectCamera _cameraRig;
        private StartLightView _startLightView;
        private SeamVeilView _seamVeil;
        private CloudShellView _clouds;
        private SpaceBackdropView _space;
        private LayerOutlineView _layerOutline;
        private CubeTerrainRenderer _terrainRenderer;
        private TerrainField _terrain;
        private StartLight _startLightData;

        private Axis _selectedAxis = Axis.Y;
        private int _selectedLayer = 2;
        private int _moveCount;

        // 슬롯 확대(인게임 진입).
        private WorldSelectMode _mode;
        private float _zoomElapsed;
        private int _focusSlotId = -1;
        private SlotExplorer _explorer;
        private float _arrival;

        // 큐브 ↔ 상세 지면을 바꾸는 순간을 덮는 흰색 페이드(0~1).
        private float _flash;
        private Vector3 _floatBase;
        private float _floatWeight;
        private float _floatTime;
        private ISlotDetailExtension _detailExtension;

        private void Start()
        {
            _floatBase = transform.position;
            _run = new GameRun(Random.Range(1, int.MaxValue));
            _startLightData = StartLight.ForSeed(_run.Seed);
            _detailExtension = _detailExtensionBehaviour as ISlotDetailExtension;
            Camera camera = Camera.main;
            _cameraRig = new WorldSelectCamera(camera);
            _cameraRig.ApplyOverviewLighting();

            _rig = new CubeRig(transform, _explodedSpacing);
            _terrainRenderer = new CubeTerrainRenderer(_rig.Slots);
            _startLightView = new StartLightView(_rig.Slots, _terrainRenderer);
            _seamVeil = new SeamVeilView(_rig.Slots);
            _clouds = new CloudShellView(transform);
            _space = new SpaceBackdropView(transform);
            _layerOutline = new LayerOutlineView(camera, transform, _rig.Slots, _terrainRenderer);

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

        /// <summary>전투 시험 모듈을 이 월드 화면에 연결한다.</summary>
        public void SetDetailExtension(MonoBehaviour extension)
        {
            _detailExtensionBehaviour = extension;
            _detailExtension = extension as ISlotDetailExtension;
        }

        private void OnDestroy()
        {
            _detailExtension?.ExitSlot();
            _explorer?.Dispose();
            _terrainRenderer?.Dispose();
            _startLightView?.Dispose();
            _seamVeil?.Dispose();
            _clouds?.Dispose();
            _space?.Dispose();
            _layerOutline?.Dispose();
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
            // 셰이더와 오라는 월드 좌표를 읽으므로 큐브 루트가 부유로 움직인 만큼을 더한다.
            Vector3 startCellWorld = transform.TransformPoint(_rig.PositionOf(_startLightData.Cell));
            _startLightView.Show(_startLightData.Cell, startCellWorld);
            if (_rig.Exploded)
            {
                _seamVeil.ClearStartCell();
            }
            else
            {
                _seamVeil.SetStartCell(startCellWorld, StartLightView.FaceOf(_startLightData.Cell));
            }

            _seamVeil.Tick();
            _clouds.Show(startCellWorld,StartLightView.FaceOf(_startLightData.Cell), !_rig.Exploded);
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

            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                _drag.DragStartPixels = _dragStartPixels;
                _drag.SlotsPerQuarterTurn = _dragSlotsPerQuarterTurn;
                _drag.Handle(mouse);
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

            _hud.Draw(CreateHudState());
            if (_mode == WorldSelectMode.InSlot && _explorer != null && _cameraRig != null)
            {
                _minimap.Draw(_explorer, _cameraRig.DetailYaw);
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

        // 슬롯의 바깥면을 클릭하면 카메라가 같은 큐브로 다가가며, 클릭한 면이 바닥이 되도록 돌아간다.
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
            _explorer = new SlotExplorer(transform, _terrain, _rig.Placement, position, normal, _playerSheet);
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

                _explorer.Tick(Time.deltaTime, _detailExtension == null ? keyboard : null);
                _detailExtension?.TickSlot(_explorer, Camera.main, Time.deltaTime);
                _edgeCooldown = Mathf.Max(0f, _edgeCooldown - Time.deltaTime);
                if (_explorer.TryTakeEdgeRequest(out Int3 edgeDirection) && _edgeCooldown <= 0f)
                {
                    CrossEdge(edgeDirection);
                }

                _arrival = Mathf.MoveTowards(_arrival, 1f, Time.deltaTime / ArrivalSeconds);
                _flash = Mathf.MoveTowards(_flash, 0f, Time.deltaTime * 3f);

                // Q/E: 누르는 동안 플레이어를 중심으로 카메라가 공전한다(부드럽게 가속·감속). 디렉터 확인: E = 화면이 반시계로 도는 쪽(이전 방향의 반대).
                float orbit = 0f;
                if (keyboard != null && _detailExtension != null)
                {
                    orbit = (keyboard.qKey.isPressed ? 1f : 0f) - (keyboard.eKey.isPressed ? 1f : 0f);
                }

                _cameraRig.AdvanceDetail(Time.deltaTime, orbit, _explorer);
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

        // 면 가장자리에서 옆면으로 넘어간다: 새 면의 탐험을 만들어 바꿔 끼운다. 서 있을 곳이 없으면(모서리가 깎인 곳) 그대로 두고 잠시 쉰다.
        private void CrossEdge(Int3 direction)
        {
            FaceCrossing plan = _explorer.PlanCrossing(direction);
            var next = new SlotExplorer(transform, _terrain, _rig.Placement, default, plan.NewNormal, _playerSheet, plan);
            if (next.EntryFailed)
            {
                next.Dispose();
                _edgeCooldown = EdgeRetrySeconds;
                return;
            }

            SlotExplorer previous = _explorer;
            _detailExtension?.ChangeFace(next, Camera.main);
            previous.Visible = false;
            previous.Dispose();
            _explorer = next;
            _explorer.Visible = true;
            _focusSlotId = _explorer.StandingSlotId;
            _cameraRig.AdjustDetailYaw(plan.HeadingDelta);
            _cameraRig.ShowDetail(1f, _explorer);
            _arrival = 1f;
            _flash = 0f;
            _edgeCooldown = EdgeRetrySeconds;
        }

        // 큐브를 숨기고 상세 지면을 보인다. 조명은 DioramaTestScene 과 같다.
        private void EnterDetail()
        {
            _rig.SetVisible(false);
            _explorer.Visible = true;
            _cameraRig.ResetDetailYaw();
            _cameraRig.ShowDetail(0f, _explorer);
            _detailExtension?.EnterSlot(_explorer, Camera.main);
            _cameraRig.ApplyDetailLook();
            _space.SetActive(false);
            _arrival = 0f;
            _flash = 1f;
            _cameraRig.ShowDetail(_arrival, _explorer);
        }

        private void LeaveDetail()
        {
            _detailExtension?.ExitSlot();
            _explorer.Visible = false;
            _rig.SetVisible(true);
            _cameraRig.RestoreOverviewLook();
            _space.SetActive(true);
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
            _terrain = new TerrainField(_run.Seed, SlotCells);
            _cameraRig.Protrusion = (float)_terrain.EverestHeight / SlotCells;
            _terrainRenderer.Build(_terrain);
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
            ApplyPlacement(CubePlacement.CreateInitial());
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
