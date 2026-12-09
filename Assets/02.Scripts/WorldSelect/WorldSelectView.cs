using CUBE.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 월드 선택 확인 장면의 진행자. 시드로 만든 지형을 3×3×3 큐브로 보여 주고 층을 돌려 본다. 슬롯을 클릭하면 같은 큐브로 다가가 탐험한다.
    /// 확인용 도구이며 게임 화면이 아니다. 하는 일은 단계(<see cref="WorldSelectMode"/>) 전환, 선택 층·시드 관리, 키 입력 연결뿐이고
    /// 배치 계산은 <see cref="CubePlacement"/>, 화면 배치·회전 연출은 <see cref="CubeRig"/>, 마우스 끌기는 <see cref="CubeDragController"/>,
    /// 카메라·조명은 <see cref="WorldSelectCamera"/>, 글자·버튼은 <see cref="WorldSelectHud"/>, 시작 빛은 <see cref="StartLightView"/>, 틈의 빛기둥은 <see cref="SeamVeilView"/> 가 맡는다.
    /// </summary>
    public sealed class WorldSelectView : MonoBehaviour
    {
        // PROVISIONAL(확정 아님): 큐브 화면(개요 층)의 슬롯 한 변 칸 수. 탐험 크기는 DetailSurface 가 정한다.
        private const int SlotCells = 88;

        // PROVISIONAL(확정 아님): 상세 지면에 도착한 뒤 가까워지는 시간.
        private const float ArrivalSeconds = 0.7f;

        // PROVISIONAL(확정 아님): T1 시험 시드. Play 를 시작할 때의 월드다.
        private const int TestWorldSeed = 12345;

        // PROVISIONAL(확정 아님): 슬롯 확대(인게임 진입) 시간.
        [SerializeField] private float _zoomSeconds = 0.9f;

        // PROVISIONAL(확정 아님): 시험용 표시·조작 수치.
        [SerializeField] private float _explodedSpacing = 2.4f;
        [SerializeField] private float _keyRotateSeconds = 0.3f;
        [SerializeField] private float _snapSeconds = 0.15f;
        [SerializeField] private float _dragStartPixels = 12f;
        [SerializeField] private float _dragSlotsPerQuarterTurn = 1.8f;
        [SerializeField] private Texture2D _playerSheet;

        private readonly GameRun _run = new GameRun(TestWorldSeed);
        private readonly WorldSelectHud _hud = new WorldSelectHud();

        private CubeRig _rig;
        private CubeDragController _drag;
        private WorldSelectCamera _cameraRig;
        private StartLightView _startLightView;
        private SeamVeilView _seamVeil;
        private CubeTerrainRenderer _terrainRenderer;
        private TerrainField _terrain;
        private StartLight _startLightData = StartLight.ForSeed(TestWorldSeed);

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

        private void Start()
        {
            Camera camera = Camera.main;
            _cameraRig = new WorldSelectCamera(camera);
            _cameraRig.ApplyOverviewLighting();

            _rig = new CubeRig(transform, _explodedSpacing);
            _terrainRenderer = new CubeTerrainRenderer(_rig.Slots);
            _startLightView = new StartLightView(_rig.Slots, _terrainRenderer);
            _seamVeil = new SeamVeilView(_rig.Slots);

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
            _terrainRenderer?.Dispose();
            _startLightView?.Dispose();
            _seamVeil?.Dispose();
        }

        private void Update()
        {
            FitCamera();
            _startLightView.Show(_startLightData.Cell, _rig.PositionOf(_startLightData.Cell));
            _seamVeil.Tick();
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

                _explorer.Tick(Time.deltaTime, keyboard);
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
                RefreshHighlight();
                FitCamera();
            }
        }

        // 큐브를 숨기고 상세 지면을 보인다. 조명은 DioramaTestScene 과 같다.
        private void EnterDetail()
        {
            _rig.SetVisible(false);
            _explorer.Visible = true;
            _cameraRig.ApplyDetailLook();
            _arrival = 0f;
            _flash = 1f;
            _cameraRig.ShowDetail(_arrival, _explorer);
        }

        private void LeaveDetail()
        {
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
