using CUBE.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 월드 선택 확인 장면. 27개 슬롯을 색 큐브로 보여 주고 마우스 드래그나 키보드로 층을 돌려 본다.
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

        // PROVISIONAL(확정 아님): 시험용 표시·조작 수치.
        [SerializeField] private float _slotSpacing = 1.08f;
        [SerializeField] private float _explodedSpacing = 2.4f;
        [SerializeField] private float _keyRotateSeconds = 0.3f;
        [SerializeField] private float _snapSeconds = 0.15f;
        [SerializeField] private float _dragStartPixels = 12f;
        [SerializeField] private float _dragSlotsPerQuarterTurn = 1.8f;

        private readonly Transform[] _slots = new Transform[CubePlacement.SlotCount];
        private readonly Material[] _materials = new Material[CubePlacement.SlotCount];
        private readonly Color[] _baseColors = new Color[CubePlacement.SlotCount];
        private readonly bool[] _layerSlots = new bool[CubePlacement.SlotCount];
        private Material _topMarkerMaterial;
        private Material _sideMarkerMaterial;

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

        private GUIStyle _hudStyle;
        private Camera _camera;

        private void Start()
        {
            _camera = Camera.main;
            BuildSlots();
            ResetPlacement();
            FitCamera();
        }

        private void OnDestroy()
        {
            for (int i = 0; i < _materials.Length; i++)
            {
                if (_materials[i] != null)
                {
                    Destroy(_materials[i]);
                }
            }

            if (_topMarkerMaterial != null)
            {
                Destroy(_topMarkerMaterial);
            }

            if (_sideMarkerMaterial != null)
            {
                Destroy(_sideMarkerMaterial);
            }
        }

        private void Update()
        {
            FitCamera();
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
            if (_hudStyle == null)
            {
                _hudStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, richText = true };
                _hudStyle.normal.textColor = new Color(0.12f, 0.12f, 0.2f);
            }

            bool restored = _placement != null && _placement.IsSameAs(CubePlacement.CreateInitial());
            string state = restored ? "<color=#1b7f3b>same as initial</color>" : "<color=#b04a00>changed</color>";
            GUI.Label(
                new Rect(12, 8, 900, 120),
                $"World select check (T2)\nAxis: <b>{_selectedAxis}</b>   Layer: <b>{_selectedLayer + 1}</b>   Moves: {_moveCount}   Placement: {state}\n"
                + "Mouse: drag a cube face   Keys: X/Y/Z axis, 1/2/3 layer, Q/E rotate, R reset, Space explode",
                _hudStyle);
        }

        // 화면 비율(가로·세로 모두)에 맞춰 큐브 전체가 들어오도록 직교 카메라 크기를 맞춘다.
        // 큐브를 감싸는 구의 반지름을 쓰므로 어느 방향으로 돌아가도 잘리지 않는다.
        private void FitCamera()
        {
            if (_camera == null || !_camera.orthographic)
            {
                return;
            }

            float radius = (CurrentSpacing() + 0.5f) * 1.7321f * 1.08f;
            _camera.orthographicSize = Mathf.Max(radius, radius / Mathf.Max(_camera.aspect, 0.01f));
        }

        private float CurrentSpacing()
        {
            return _exploded ? _explodedSpacing : _slotSpacing;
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
                ResetPlacement();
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
                        _dragPhase = DragPhase.None;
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
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            _topMarkerMaterial = new Material(shader) { color = new Color(0.25f, 0.22f, 0.3f) };
            _sideMarkerMaterial = new Material(shader) { color = new Color(0.98f, 0.98f, 0.98f) };

            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                Int3 origin = CubePlacement.OriginalPositionOf(id);
                Color baseColor = CubePlacement.IsCoreSlot(id)
                    ? new Color(1f, 0.82f, 0.3f)
                    : Color.Lerp(Color.white, new Color(origin.X / 2f, origin.Y / 2f, origin.Z / 2f), 0.55f);

                var slot = new GameObject($"Slot {id} {origin}").transform;
                slot.SetParent(transform, false);

                // 본체만 충돌체를 둔다(마우스로 누른 면을 찾는 데 쓴다). 슬롯 번호는 형제 순서와 같다.
                GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
                body.name = "Body";
                body.transform.SetParent(slot, false);
                body.transform.localScale = Vector3.one * 0.94f;
                var material = new Material(shader) { color = baseColor };
                body.GetComponent<Renderer>().sharedMaterial = material;

                // 방향이 보이도록 위(+Y)와 오른쪽(+X)에 표식을 붙인다.
                AddMarker(slot, "TopMarker", new Vector3(0f, 0.47f, 0f), new Vector3(0.5f, 0.1f, 0.5f), _topMarkerMaterial);
                AddMarker(slot, "SideMarker", new Vector3(0.47f, 0f, 0f), new Vector3(0.1f, 0.4f, 0.4f), _sideMarkerMaterial);

                _slots[id] = slot;
                _materials[id] = material;
                _baseColors[id] = baseColor;
            }
        }

        private static void AddMarker(Transform parent, string markerName, Vector3 localPosition, Vector3 localScale, Material material)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.name = markerName;
            marker.transform.SetParent(parent, false);
            marker.transform.localPosition = localPosition;
            marker.transform.localScale = localScale;
            Destroy(marker.GetComponent<Collider>());
            marker.GetComponent<Renderer>().sharedMaterial = material;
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
                bool selected = _placement.GetPose(id).Position.Get(_selectedAxis) == _selectedLayer;
                _materials[id].color = selected ? Color.Lerp(_baseColors[id], Color.white, 0.45f) : _baseColors[id];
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
