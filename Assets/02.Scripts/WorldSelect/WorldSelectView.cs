using CUBE.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 월드 선택 확인 장면. 시드로 만든 지형을 3×3×3 큐브로 보여 주고 층을 돌려 본다. 슬롯을 클릭하면 같은 큐브로 다가가 탐험한다.
    /// 확인용 도구이며 게임 화면이 아니다. 배치 계산은 <see cref="CubePlacement"/> 가 하고 이 클래스는 결과를 그리기만 한다.
    /// </summary>
    public sealed class WorldSelectView : MonoBehaviour
    {
        private enum DragPhase
        {
            None,
            Pressed,
            Dragging,
        }

        private enum ViewMode
        {
            Overview,
            ZoomingIn,
            InSlot,
            ZoomingOut,
        }

        // PROVISIONAL(확정 아님): 큐브 화면(개요 층)의 슬롯 한 변 칸 수. 탐험 크기는 DetailSurface 가 정한다.
        private const int SlotCells = 16;

        // 슬롯이 틈 없이 맞붙어야 지형이 이어져 보인다.
        private const float AssembledSpacing = 1f;

        // PROVISIONAL(확정 아님): 큐브를 이만큼(직교 크기)까지 확대한 뒤 상세 지면으로 바꾼다.
        private const float CubeZoomSize = 0.3f;
        private const float ArrivalSeconds = 0.7f;
        private const float DetailCameraDistance = 40f;

        // PROVISIONAL(확정 아님): 슬롯 확대(인게임 진입) 시간.
        [SerializeField] private float _zoomSeconds = 0.9f;

        // PROVISIONAL(확정 아님): 시험용 표시·조작 수치.
        [SerializeField] private float _explodedSpacing = 2.4f;
        [SerializeField] private float _keyRotateSeconds = 0.3f;
        [SerializeField] private float _snapSeconds = 0.15f;
        [SerializeField] private float _dragStartPixels = 12f;
        [SerializeField] private float _dragSlotsPerQuarterTurn = 1.8f;
        [SerializeField] private Texture2D _playerSheet;

        private readonly Transform[] _slots = new Transform[CubePlacement.SlotCount];
        private readonly bool[] _layerSlots = new bool[CubePlacement.SlotCount];
        private CubeTerrainRenderer _terrainRenderer;
        private TerrainField _terrain;

        // 시작 빛 표시: 슬롯의 자식이 아니라 월드 칸에 고정된다(PRD §1 3항). 회전해도 이 자리에 그대로 있다.
        private Transform _startLight;
        private Material _startLightMaterial;
        private Light _startLightSource;

        // PROVISIONAL(확정 아님): T1 시험 시드. Play 를 시작할 때의 월드다.
        private const int TestWorldSeed = 12345;

        private readonly GameRun _run = new GameRun(TestWorldSeed);
        private StartLight _startLightData = StartLight.ForSeed(TestWorldSeed);
        private CubePlacement _placement;
        private CubePlacement _nextPlacement;
        private Axis _selectedAxis = Axis.Y;
        private int _selectedLayer = 2;
        private int _moveCount;
        private bool _exploded;

        // 층 회전 애니메이션(키보드 회전과 드래그를 놓은 뒤의 스냅이 함께 쓴다).
        private bool _animating;
        private float _animElapsed;
        private float _animSeconds;
        private float _animFromAngle;
        private float _animToAngle;
        private Axis _animAxis;
        private int _animTurns;

        // 마우스 드래그.
        private DragPhase _dragPhase;
        private Vector2 _pressScreen;
        private Vector3 _pressPoint;
        private Vector3 _pressNormal;
        private int _pressSlotId;
        private Axis _dragAxis;
        private float _dragSign;
        private Vector2 _dragScreenDirection;
        private float _dragPixelsPerSlot;
        private float _dragAngle;

        // 슬롯 확대(인게임 진입).
        private ViewMode _mode;
        private float _zoomElapsed;
        private int _focusSlotId = -1;
        private Vector3 _overviewCameraPosition;
        private Light _sceneSun;
        private Quaternion _overviewSunRotation;
        private Quaternion _overviewCameraRotation;
        private Vector3 _overviewFocus;
        private float _cameraDistance;
        private SlotExplorer _explorer;
        private Color _overviewBackground;
        private float _arrival;

        // 큐브 ↔ 상세 지면을 바꾸는 순간을 덮는 흰색 페이드(0~1).
        private float _flash;

        private GUIStyle _hudStyle;
        private Camera _camera;

        private void Start()
        {
            _camera = Camera.main;
            _overviewCameraPosition = _camera.transform.position;
            _overviewCameraRotation = _camera.transform.rotation;
            foreach (Light sceneLight in FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (sceneLight.type == LightType.Directional)
                {
                    _sceneSun = sceneLight;
                    break;
                }
            }

            _cameraDistance = Vector3.Dot(-_overviewCameraPosition, _camera.transform.forward);
            _overviewFocus = _overviewCameraPosition + (_camera.transform.forward * _cameraDistance);
            if (_sceneSun != null)
            {
                _overviewSunRotation = _sceneSun.transform.rotation;
            }

            _overviewBackground = _camera.backgroundColor;
            ApplyLighting();
            BuildSlots();
            BuildTerrain();
            BuildStartLight();
            ResetPlacement();
            FitCamera();
        }

        // PROVISIONAL(확정 아님): 지형 색이 하얗게 날리지 않는 조명 값. 칸이 작아 실시간 그림자는 가장자리가 깨져 끈다.
        private void ApplyLighting()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.58f, 0.58f, 0.68f);
            if (_sceneSun != null)
            {
                _sceneSun.intensity = 0.95f;
                _sceneSun.shadows = LightShadows.None;
            }
        }

        private void OnDestroy()
        {
            _explorer?.Dispose();
            _terrainRenderer?.Dispose();
            if (_startLightMaterial != null)
            {
                Destroy(_startLightMaterial);
            }
        }

        private void Update()
        {
            FitCamera();
            UpdateStartLight();
            if (_mode != ViewMode.Overview)
            {
                UpdateZoomMode(Keyboard.current);
                return;
            }

            if (_animating)
            {
                AdvanceAnimation(Time.deltaTime);
                return;
            }

            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                HandleMouse(mouse);
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && _dragPhase == DragPhase.None)
            {
                HandleKeyboard(keyboard);
            }
        }

        private void OnGUI()
        {
            DrawHud();
            if (_flash > 0.001f)
            {
                GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01(_flash));
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }
        }

        private void DrawHud()
        {
            if (_hudStyle == null)
            {
                _hudStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, richText = true };
                _hudStyle.normal.textColor = new Color(0.12f, 0.12f, 0.2f);
            }

            bool restored = _placement != null && _placement.IsSameAs(CubePlacement.CreateInitial());
            string state = restored ? "<color=#1b7f3b>same as initial</color>" : "<color=#b04a00>changed</color>";
            int lightSlot = _startLightData.SlotIdUnder(_placement);
            if (_mode != ViewMode.Overview)
            {
                string where = _mode == ViewMode.InSlot ? "Exploring" : "Zooming";
                string inSlot = _explorer == null
                    ? string.Empty
                    : $"Standing on slot <b>{_explorer.StandingSlotId}</b> at {_explorer.PositionInSlot} of {_explorer.SlotWidth} blocks";
                GUI.Label(
                    new Rect(12, 8, 1200, 120),
                    $"{where}: entered slot <b>{_focusSlotId}</b>   {inSlot}   World seed: <b>{_run.Seed}</b>\n"
                    + "WASD/arrows walk   Q/E zoom   Esc: back to cube",
                    _hudStyle);

                if (_mode == ViewMode.InSlot && GUI.Button(ButtonRect(0), "Back to cube (Esc)"))
                {
                    ExitSlot();
                }

                return;
            }

            GUI.Label(
                new Rect(12, 8, 900, 120),
                $"World select check (T2/T3)   World seed: <b>{_run.Seed}</b>\nAxis: <b>{_selectedAxis}</b>   Layer: <b>{_selectedLayer + 1}</b>   Moves: {_moveCount}   Placement: {state}\n"
                + $"Start light cell: {_startLightData.Cell} (fixed in world)   Slot under light: <b>{lightSlot}</b> (initial: {CubePlacement.IdOf(_startLightData.Cell)})\n"
                + "Mouse: click a cube to zoom in, drag a face to rotate   Keys: X/Y/Z axis, 1/2/3 layer, Q/E rotate, R reset seed (before exploring only), N new game, Space explode",
                _hudStyle);

            // 테스트 버튼(우측 하단): 탐험 시작 전에만 시드를 초기화할 수 있다. 탐험 중에는 잠긴다.
            bool canInteract = !_animating && _dragPhase == DragPhase.None;
            bool wasEnabled = GUI.enabled;
            GUI.enabled = canInteract && _run.CanResetSeed;
            string resetLabel = _run.CanResetSeed ? "Reset world seed (test)" : "Reset locked (exploring)";
            if (GUI.Button(ButtonRect(0), resetLabel))
            {
                ResetWorldSeed();
            }

            // 새 게임(시험용): 어느 때나 새 시드로 처음부터 시작하고 잠금을 푼다.
            GUI.enabled = canInteract;
            if (GUI.Button(ButtonRect(1), "New game (test)"))
            {
                NewGame();
            }

            GUI.enabled = wasEnabled;
        }

        // 우측 하단 버튼 영역(IMGUI 좌표, 위가 0). index 0 이 맨 아래, 1 은 그 위.
        // 클릭 판정에서 이 영역은 큐브 선택으로 치지 않는다.
        private static Rect ButtonRect(int index)
        {
            const float buttonWidth = 220f;
            const float buttonHeight = 48f;
            const float gap = 8f;
            float y = Screen.height - buttonHeight - 16f - (index * (buttonHeight + gap));
            return new Rect(Screen.width - buttonWidth - 16f, y, buttonWidth, buttonHeight);
        }

        private static bool IsOverButton(Vector2 imguiPosition)
        {
            return ButtonRect(0).Contains(imguiPosition) || ButtonRect(1).Contains(imguiPosition);
        }

        // 화면 비율(가로·세로 모두)에 맞춰 큐브 전체가 들어오도록 직교 카메라 크기를 맞춘다.
        // 큐브를 감싸는 구의 반지름을 쓰므로 어느 방향으로 돌아가도 잘리지 않는다.
        private void FitCamera()
        {
            if (_camera == null || !_camera.orthographic || _mode != ViewMode.Overview)
            {
                return;
            }

            _camera.orthographicSize = FitSize();
        }

        private float FitSize()
        {
            // 봉우리가 큐브 밖으로 솟아도 잘리지 않게 한 변의 반을 봉우리 최대 높이만큼 넓힌다.
            float peak = (float)TerrainField.MaxProtrusion / SlotCells;
            float radius = (CurrentSpacing() + 0.5f + peak) * 1.7321f * 1.08f;
            return Mathf.Max(radius, radius / Mathf.Max(_camera.aspect, 0.01f));
        }

        // 슬롯의 바깥면을 클릭하면 카메라가 같은 큐브로 다가가며, 클릭한 면이 바닥이 되도록 돌아간다.
        private void EnterSlot(int slotId, Vector3 faceNormal)
        {
            if (_mode != ViewMode.Overview || _animating || (uint)slotId >= CubePlacement.SlotCount)
            {
                return;
            }

            var normal = new Int3(Mathf.RoundToInt(faceNormal.x), Mathf.RoundToInt(faceNormal.y), Mathf.RoundToInt(faceNormal.z));
            Int3 position = _placement.GetPose(slotId).Position;
            if (!IsOuterFace(position, normal))
            {
                // 벌려 보기에서 보이는 안쪽 면은 걸을 수 있는 바닥이 아니다.
                return;
            }

            if (_exploded)
            {
                _exploded = false;
                ApplyPlacement(_placement);
            }

            // 슬롯에 들어가는 순간 탐험이 시작되어 시드 초기화가 잠긴다.
            _run.BeginExploration();
            _focusSlotId = slotId;
            _explorer = new SlotExplorer(transform, _terrain, _placement, position, normal, _playerSheet);
            _startLight.gameObject.SetActive(false);
            _mode = ViewMode.ZoomingIn;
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
            if (_mode != ViewMode.InSlot)
            {
                return;
            }

            LeaveDetail();
            _zoomElapsed = 0f;
            _mode = ViewMode.ZoomingOut;
        }

        private void UpdateZoomMode(Keyboard keyboard)
        {
            if (_mode == ViewMode.InSlot)
            {
                if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                {
                    ExitSlot();
                    return;
                }

                _explorer.Tick(Time.deltaTime, keyboard);
                _arrival = Mathf.MoveTowards(_arrival, 1f, Time.deltaTime / ArrivalSeconds);
                _flash = Mathf.MoveTowards(_flash, 0f, Time.deltaTime * 3f);
                ShowDetail();
                return;
            }

            _zoomElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_zoomElapsed / Mathf.Max(_zoomSeconds, 0.01f));
            float amount = _mode == ViewMode.ZoomingIn ? t : 1f - t;
            ShowZoom(amount * amount * (3f - (2f * amount)));
            _flash = _mode == ViewMode.ZoomingIn
                ? Mathf.Clamp01((t - 0.7f) / 0.3f)
                : Mathf.MoveTowards(_flash, 0f, Time.deltaTime * 3f);
            if (t < 1f)
            {
                return;
            }

            if (_mode == ViewMode.ZoomingIn)
            {
                _mode = ViewMode.InSlot;
                EnterDetail();
            }
            else
            {
                _mode = ViewMode.Overview;
                _focusSlotId = -1;
                _flash = 0f;
                _explorer.Dispose();
                _explorer = null;
                _startLight.gameObject.SetActive(true);
                RefreshHighlight();
                FitCamera();
            }
        }

        // amount 0 = 큐브 전체, 1 = 진입 지점 가까이. 클릭한 면이 바닥이 되도록 돌아간다.
        private void ShowZoom(float amount)
        {
            Quaternion rotation = Quaternion.Slerp(_overviewCameraRotation, _explorer.CubeCameraRotation, amount);

            // 크기는 비율로 보간해야 확대 속도가 일정하게 느껴진다.
            float size = FitSize() * Mathf.Pow(CubeZoomSize / FitSize(), amount);

            // 보는 점은 화면에 보이는 범위가 줄어드는 만큼 옮겨야 목표가 화면 밖으로 밀리지 않는다.
            float travel = Mathf.InverseLerp(FitSize(), CubeZoomSize, size);
            Vector3 focus = Vector3.Lerp(_overviewFocus, _explorer.CubeFocus, travel);
            _camera.orthographicSize = size;
            _camera.transform.SetPositionAndRotation(focus - (rotation * Vector3.forward * _cameraDistance), rotation);
        }

        // 상세 지면의 아이소메트릭 카메라. 도착 직후에는 조금 멀리서 다가가 확대가 이어지는 느낌을 준다.
        private void ShowDetail()
        {
            Quaternion rotation = Quaternion.Euler(35.264f, 45f, 0f);
            float eased = _arrival * _arrival * (3f - (2f * _arrival));
            _camera.orthographicSize = Mathf.Lerp(SlotExplorer.ArrivalViewHalfHeight, _explorer.ViewHalfHeight, eased);
            _camera.transform.SetPositionAndRotation(
                _explorer.Focus - (rotation * Vector3.forward * DetailCameraDistance),
                rotation);
        }

        // 큐브를 숨기고 상세 지면을 보인다. 조명은 DioramaTestScene 과 같다.
        private void EnterDetail()
        {
            SetCubeVisible(false);
            _explorer.Visible = true;
            _camera.backgroundColor = new Color(0.74f, 0.88f, 0.98f);
            RenderSettings.ambientLight = new Color(0.78f, 0.78f, 0.86f);
            if (_sceneSun != null)
            {
                _sceneSun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
                _sceneSun.color = new Color(1f, 0.96f, 0.9f);
                _sceneSun.intensity = 1.1f;
                _sceneSun.shadows = LightShadows.Soft;
            }

            _arrival = 0f;
            _flash = 1f;
            ShowDetail();
        }

        private void LeaveDetail()
        {
            _explorer.Visible = false;
            SetCubeVisible(true);
            _camera.backgroundColor = _overviewBackground;
            if (_sceneSun != null)
            {
                _sceneSun.transform.rotation = _overviewSunRotation;
            }

            ApplyLighting();
            _flash = 1f;
            ShowZoom(1f);
        }

        private void SetCubeVisible(bool visible)
        {
            foreach (Transform slot in _slots)
            {
                slot.gameObject.SetActive(visible);
            }
        }

        private float CurrentSpacing()
        {
            return _exploded ? _explodedSpacing : AssembledSpacing;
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
                _exploded = !_exploded;
                ApplyPlacement(_placement);
            }
        }

        private void HandleMouse(Mouse mouse)
        {
            Vector2 position = mouse.position.ReadValue();
            switch (_dragPhase)
            {
                case DragPhase.None:
                    if (mouse.leftButton.wasPressedThisFrame)
                    {
                        BeginPress(position);
                    }

                    break;
                case DragPhase.Pressed:
                    if (mouse.leftButton.wasReleasedThisFrame || !mouse.leftButton.isPressed)
                    {
                        // 끌지 않고 놓았으면 클릭이다: 그 슬롯으로 확대한다.
                        _dragPhase = DragPhase.None;
                        EnterSlot(_pressSlotId, _pressNormal);
                    }
                    else if ((position - _pressScreen).sqrMagnitude >= _dragStartPixels * _dragStartPixels)
                    {
                        BeginDrag(position);
                    }

                    break;
                case DragPhase.Dragging:
                    UpdateDrag(position);
                    if (mouse.leftButton.wasReleasedThisFrame || !mouse.leftButton.isPressed)
                    {
                        EndDrag();
                    }

                    break;
            }
        }

        // 눌렀을 때 어느 슬롯의 어느 면을 눌렀는지 찾는다.
        private void BeginPress(Vector2 screenPosition)
        {
            if (_camera == null)
            {
                return;
            }

            // 우측 하단 버튼 위의 클릭은 큐브 선택이 아니다(IMGUI 좌표는 위가 0, 마우스 좌표는 아래가 0).
            if (IsOverButton(new Vector2(screenPosition.x, Screen.height - screenPosition.y)))
            {
                return;
            }

            Ray ray = _camera.ScreenPointToRay(screenPosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, 200f))
            {
                return;
            }

            Transform slot = hit.collider.transform.parent;
            if (slot == null || slot.parent != transform)
            {
                return;
            }

            _pressSlotId = slot.GetSiblingIndex();
            _pressScreen = screenPosition;
            _pressPoint = hit.point;
            _pressNormal = SnapToAxis(hit.normal);
            _dragPhase = DragPhase.Pressed;
        }

        // 끈 방향이 눌린 면의 두 변 중 어느 쪽에 가까운지로 회전축과 방향을 정한다(루빅스 큐브와 같다).
        private void BeginDrag(Vector2 screenPosition)
        {
            Vector2 drag = (screenPosition - _pressScreen).normalized;
            Vector3[] tangents = TangentAxes(_pressNormal);

            Vector3 bestTangent = tangents[0];
            Vector2 bestScreen = Vector2.right;
            float bestLength = 1f;
            float bestDot = 0f;
            for (int i = 0; i < tangents.Length; i++)
            {
                Vector2 projected = ProjectToScreen(_pressPoint, tangents[i] * CurrentSpacing());
                float length = projected.magnitude;
                if (length < 0.001f)
                {
                    continue;
                }

                float dot = Vector2.Dot(drag, projected / length);
                if (Mathf.Abs(dot) > Mathf.Abs(bestDot))
                {
                    bestDot = dot;
                    bestTangent = tangents[i];
                    bestScreen = projected / length;
                    bestLength = length;
                }
            }

            float side = bestDot >= 0f ? 1f : -1f;
            Vector3 movement = bestTangent * side;

            // 면 위의 점이 movement 방향으로 움직이려면 법선 × 이동 방향 축으로 (+) 회전해야 한다.
            Vector3 rotationAxis = Vector3.Cross(_pressNormal, movement);
            _dragAxis = AxisOf(rotationAxis);
            _dragSign = (rotationAxis.x + rotationAxis.y + rotationAxis.z) >= 0f ? 1f : -1f;
            _dragScreenDirection = bestScreen * side;
            _dragPixelsPerSlot = bestLength;
            _dragAngle = 0f;

            _selectedAxis = _dragAxis;
            _selectedLayer = _placement.GetPose(_pressSlotId).Position.Get(_dragAxis);
            MarkLayerSlots(_dragAxis, _selectedLayer);
            RefreshHighlight();
            _dragPhase = DragPhase.Dragging;
        }

        private void UpdateDrag(Vector2 screenPosition)
        {
            float distance = Vector2.Dot(screenPosition - _pressScreen, _dragScreenDirection);
            float slotsDragged = distance / _dragPixelsPerSlot;
            _dragAngle = Mathf.Clamp(_dragSign * 90f * slotsDragged / _dragSlotsPerQuarterTurn, -180f, 180f);
            ShowLayerAngle(_dragAxis, _dragAngle);
        }

        // 놓으면 가장 가까운 90° 단위로 맞춘다(PRD: 드래그를 놓으면 90° 단위로 딱 맞춰진다).
        private void EndDrag()
        {
            _dragPhase = DragPhase.None;
            int turns = Mathf.Clamp(Mathf.RoundToInt(_dragAngle / 90f), -2, 2);
            StartAnimation(_dragAxis, _selectedLayer, turns, _dragAngle, _snapSeconds);
        }

        private void BuildSlots()
        {
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                var slot = new GameObject($"Slot {id} {CubePlacement.OriginalPositionOf(id)}").transform;
                slot.SetParent(transform, false);

                // 충돌체만 둔 몸체(마우스로 누른 면을 찾는 데 쓴다). 슬롯 번호는 형제 순서와 같다.
                var body = new GameObject("Body");
                body.transform.SetParent(slot, false);
                body.AddComponent<BoxCollider>();

                _slots[id] = slot;
            }

            _terrainRenderer = new CubeTerrainRenderer(_slots);
        }

        // 현재 시드의 지형을 만든다. 층 회전은 슬롯 Transform 만 바꾸므로 시드가 바뀔 때만 다시 만든다.
        private void BuildTerrain()
        {
            _terrain = new TerrainField(_run.Seed, SlotCells);
            _terrainRenderer.Build(_terrain);
        }

        private void BuildStartLight()
        {
            var lightObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            lightObject.name = "StartLight";
            Destroy(lightObject.GetComponent<Collider>());
            _startLightMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { color = new Color(1f, 0.85f, 0.35f) };
            lightObject.GetComponent<Renderer>().sharedMaterial = _startLightMaterial;
            _startLight = lightObject.transform;

            // 주변 큐브 윗면을 따뜻하게 비추는 점광원.
            var source = new GameObject("StartLightSource");
            source.transform.SetParent(_startLight, false);
            _startLightSource = source.AddComponent<Light>();
            _startLightSource.type = LightType.Point;
            _startLightSource.color = new Color(1f, 0.8f, 0.4f);
            _startLightSource.range = 3.5f;
            _startLightSource.intensity = 3f;
        }

        // 빛 칸 위(월드 좌표)에 떠 있는 발광 구. 슬롯 배치와 무관하게 위치가 고정이다. 은은히 깜빡인다.
        private void UpdateStartLight()
        {
            if (_startLight == null)
            {
                return;
            }

            // 그 칸의 보이는 면 한 장의 중심에 구를 붙인다(위 > 앞 -Z > 앞 -X 순). 어느 칸의 빛인지 분명하게 한다.
            Int3 cell = _startLightData.Cell;
            Vector3 normal;
            if (cell.Y == CubePlacement.AxisLength - 1)
            {
                normal = Vector3.up;
            }
            else if (cell.Z == 0)
            {
                normal = Vector3.back;
            }
            else
            {
                normal = Vector3.left;
            }

            // 슬롯 반 변 0.5 보다 조금 띄워 지형 위에 얹힌 모양으로 둔다.
            _startLight.position = PositionOf(cell) + (normal * 0.62f);
            float pulse = 1f + (0.18f * Mathf.Sin(Time.time * 3f));
            _startLight.localScale = Vector3.one * 0.38f * pulse;
            _startLightSource.intensity = 1.5f * pulse;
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
            if (_mode != ViewMode.Overview)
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
            MarkLayerSlots(_selectedAxis, _selectedLayer);
            StartAnimation(_selectedAxis, _selectedLayer, quarterTurns, 0f, _keyRotateSeconds);
        }

        // 계산은 여기서 끝낸다. 이후 애니메이션은 층을 한 덩어리로 돌려 보이기만 한다.
        private void StartAnimation(Axis axis, int layer, int quarterTurns, float fromAngle, float seconds)
        {
            _nextPlacement = quarterTurns == 0 ? _placement : _placement.RotateLayer(axis, layer, quarterTurns);
            _animAxis = axis;
            _animTurns = quarterTurns;
            _animFromAngle = fromAngle;
            _animToAngle = 90f * quarterTurns;
            _animElapsed = 0f;
            _animSeconds = Mathf.Max(seconds, 0.01f);
            _animating = true;
        }

        private void AdvanceAnimation(float deltaTime)
        {
            _animElapsed += deltaTime;
            float t = Mathf.Clamp01(_animElapsed / _animSeconds);
            if (t >= 1f)
            {
                _animating = false;
                if (_animTurns != 0)
                {
                    _moveCount++;
                }

                ApplyPlacement(_nextPlacement);
                return;
            }

            float eased = t * t * (3f - (2f * t));
            ShowLayerAngle(_animAxis, Mathf.Lerp(_animFromAngle, _animToAngle, eased));
        }

        private void MarkLayerSlots(Axis axis, int layer)
        {
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                _layerSlots[id] = _placement.GetPose(id).Position.Get(axis) == layer;
            }
        }

        // 표시된 층(_layerSlots)을 현재 배치에서 angle 도 만큼 돌린 모습으로 그린다. 배치 자체는 바꾸지 않는다.
        private void ShowLayerAngle(Axis axis, float angle)
        {
            Quaternion turn = Quaternion.AngleAxis(angle, AxisVector(axis));
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                if (!_layerSlots[id])
                {
                    continue;
                }

                SlotPose pose = _placement.GetPose(id);
                _slots[id].SetPositionAndRotation(turn * PositionOf(pose.Position), turn * RotationOf(pose.Orientation));
            }
        }

        private void ApplyPlacement(CubePlacement placement)
        {
            _placement = placement;
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                SlotPose pose = placement.GetPose(id);
                _slots[id].SetPositionAndRotation(PositionOf(pose.Position), RotationOf(pose.Orientation));
            }

            RefreshHighlight();
        }

        private void RefreshHighlight()
        {
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                _terrainRenderer.SetHighlighted(id, _placement.GetPose(id).Position.Get(_selectedAxis) == _selectedLayer);
            }
        }

        private Vector3 PositionOf(Int3 position)
        {
            Int3 centered = position - CubePlacement.CorePosition;
            return new Vector3(centered.X, centered.Y, centered.Z) * CurrentSpacing();
        }

        private static Quaternion RotationOf(Orientation orientation)
        {
            Int3 forward = orientation.Apply(new Int3(0, 0, 1));
            Int3 up = orientation.Apply(new Int3(0, 1, 0));
            return Quaternion.LookRotation(
                new Vector3(forward.X, forward.Y, forward.Z),
                new Vector3(up.X, up.Y, up.Z));
        }

        // 월드 벡터 offset 이 화면에서 몇 픽셀, 어느 방향인지.
        private Vector2 ProjectToScreen(Vector3 origin, Vector3 offset)
        {
            Vector3 a = _camera.WorldToScreenPoint(origin);
            Vector3 b = _camera.WorldToScreenPoint(origin + offset);
            return new Vector2(b.x - a.x, b.y - a.y);
        }

        private static Vector3 SnapToAxis(Vector3 direction)
        {
            float ax = Mathf.Abs(direction.x);
            float ay = Mathf.Abs(direction.y);
            float az = Mathf.Abs(direction.z);
            if (ax >= ay && ax >= az)
            {
                return new Vector3(Mathf.Sign(direction.x), 0f, 0f);
            }

            return ay >= az ? new Vector3(0f, Mathf.Sign(direction.y), 0f) : new Vector3(0f, 0f, Mathf.Sign(direction.z));
        }

        private static Vector3[] TangentAxes(Vector3 normal)
        {
            if (Mathf.Abs(normal.x) > 0.5f)
            {
                return new[] { Vector3.up, Vector3.forward };
            }

            if (Mathf.Abs(normal.y) > 0.5f)
            {
                return new[] { Vector3.right, Vector3.forward };
            }

            return new[] { Vector3.right, Vector3.up };
        }

        private static Axis AxisOf(Vector3 axisVector)
        {
            if (Mathf.Abs(axisVector.x) > 0.5f)
            {
                return Axis.X;
            }

            return Mathf.Abs(axisVector.y) > 0.5f ? Axis.Y : Axis.Z;
        }

        private static Vector3 AxisVector(Axis axis)
        {
            switch (axis)
            {
                case Axis.X:
                    return Vector3.right;
                case Axis.Y:
                    return Vector3.up;
                default:
                    return Vector3.forward;
            }
        }
    }
}
