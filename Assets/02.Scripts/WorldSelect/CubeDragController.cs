using System;
using CUBE.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 큐브 면을 누르고 끄는 마우스 입력(루빅스 큐브 방식). 끈 방향으로 회전축·층을 정하고, 끄는 동안 층이 손을 따라 돌며,
    /// 놓으면 가장 가까운 90° 로 맞춘다는 결과만 이벤트로 알린다. 짧게 끌고 놓으면 클릭이다.
    /// 배치를 바꾸는 일은 하지 않는다(그건 호출한 쪽이 <see cref="CubeRig"/> 로 한다).
    /// </summary>
    public sealed class CubeDragController
    {
        public enum Phase
        {
            None,
            Pressed,
            Dragging,
        }

        private readonly Camera _camera;
        private readonly Transform _cubeRoot;
        private readonly CubeRig _rig;

        private Vector2 _pressScreen;
        private Vector3 _pressPoint;
        private Vector3 _pressNormal;
        private int _pressSlotId;
        private Axis _dragAxis;
        private int _dragLayer;
        private float _dragSign;
        private Vector2 _dragScreenDirection;
        private float _dragPixelsPerSlot;
        private float _dragAngle;

        /// <param name="camera">큐브를 보는 카메라.</param>
        /// <param name="cubeRoot">슬롯 오브젝트의 부모(누른 충돌체가 이 큐브의 것인지 확인한다).</param>
        /// <param name="rig">슬롯 배치.</param>
        public CubeDragController(Camera camera, Transform cubeRoot, CubeRig rig)
        {
            _camera = camera;
            _cubeRoot = cubeRoot;
            _rig = rig;
        }

        /// <summary>끌기가 시작되는 최소 화면 거리(픽셀).</summary>
        // PROVISIONAL(확정 아님): 시험용 조작 수치.
        public float DragStartPixels { get; set; } = 12f;

        /// <summary>슬롯 몇 칸을 끌면 90° 도는가(클수록 둔하다).</summary>
        public float SlotsPerQuarterTurn { get; set; } = 1.8f;

        public Phase CurrentPhase { get; private set; }

        /// <summary>끌지 않고 놓았다: 누른 슬롯 번호와 눌린 면의 법선.</summary>
        public event Action<int, Vector3> Clicked;

        /// <summary>끌기가 시작되어 회전축과 층이 정해졌다.</summary>
        public event Action<Axis, int> DragStarted;

        /// <summary>끌기를 놓았다: 축, 층, 90° 단위 횟수(-2~2), 놓을 때 각도.</summary>
        public event Action<Axis, int, int, float> DragEnded;

        public void Handle(Mouse mouse)
        {
            Vector2 position = mouse.position.ReadValue();
            switch (CurrentPhase)
            {
                case Phase.None:
                    if (mouse.leftButton.wasPressedThisFrame)
                    {
                        BeginPress(position);
                    }

                    break;
                case Phase.Pressed:
                    if (mouse.leftButton.wasReleasedThisFrame || !mouse.leftButton.isPressed)
                    {
                        // 끌지 않고 놓았으면 클릭이다.
                        CurrentPhase = Phase.None;
                        Clicked?.Invoke(_pressSlotId, _pressNormal);
                    }
                    else if ((position - _pressScreen).sqrMagnitude >= DragStartPixels * DragStartPixels)
                    {
                        BeginDrag(position);
                    }

                    break;
                case Phase.Dragging:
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
            if (WorldSelectHud.IsOverButton(new Vector2(screenPosition.x, Screen.height - screenPosition.y)))
            {
                return;
            }

            if (!TryPick(screenPosition, out int slotId, out Vector3 point, out Vector3 normal))
            {
                return;
            }

            _pressSlotId = slotId;
            _pressScreen = screenPosition;
            _pressPoint = point;
            _pressNormal = normal;
            CurrentPhase = Phase.Pressed;
        }

        /// <summary>화면 한 점 아래의 슬롯 번호와 눌린 면의 법선(축 단위 벡터). 마우스 올림 표시와 누르기가 같이 쓴다.</summary>
        public bool TryPick(Vector2 screenPosition, out int slotId, out Vector3 normal)
        {
            return TryPick(screenPosition, out slotId, out _, out normal);
        }

        private bool TryPick(Vector2 screenPosition, out int slotId, out Vector3 point, out Vector3 normal)
        {
            slotId = -1;
            point = Vector3.zero;
            normal = Vector3.zero;
            if (_camera == null)
            {
                return false;
            }

            Ray ray = _camera.ScreenPointToRay(screenPosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, 200f))
            {
                return false;
            }

            Transform slot = hit.collider.transform.parent;
            if (slot == null || slot.parent != _cubeRoot)
            {
                return false;
            }

            slotId = slot.GetSiblingIndex();
            point = hit.point;
            normal = SnapToAxis(hit.normal);
            return true;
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
                Vector2 projected = ProjectToScreen(_pressPoint, tangents[i] * _rig.Spacing);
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
            _dragAxis = CubeRig.AxisOf(rotationAxis);
            _dragSign = (rotationAxis.x + rotationAxis.y + rotationAxis.z) >= 0f ? 1f : -1f;
            _dragScreenDirection = bestScreen * side;
            _dragPixelsPerSlot = bestLength;
            _dragAngle = 0f;
            _dragLayer = _rig.Placement.GetPose(_pressSlotId).Position.Get(_dragAxis);

            _rig.MarkLayer(_dragAxis, _dragLayer);
            CurrentPhase = Phase.Dragging;
            DragStarted?.Invoke(_dragAxis, _dragLayer);
        }

        private void UpdateDrag(Vector2 screenPosition)
        {
            float distance = Vector2.Dot(screenPosition - _pressScreen, _dragScreenDirection);
            float slotsDragged = distance / _dragPixelsPerSlot;
            _dragAngle = Mathf.Clamp(_dragSign * 90f * slotsDragged / SlotsPerQuarterTurn, -180f, 180f);
            _rig.ShowLayerAngle(_dragAxis, _dragAngle);
        }

        // 놓으면 가장 가까운 90° 단위로 맞춘다(PRD: 드래그를 놓으면 90° 단위로 딱 맞춰진다).
        private void EndDrag()
        {
            CurrentPhase = Phase.None;
            int turns = Mathf.Clamp(Mathf.RoundToInt(_dragAngle / 90f), -2, 2);
            DragEnded?.Invoke(_dragAxis, _dragLayer, turns, _dragAngle);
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
    }
}
