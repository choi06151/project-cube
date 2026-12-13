using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 27개 슬롯의 Transform 을 현재 배치(<see cref="CubePlacement"/>)대로 놓고, 층 회전 애니메이션을 보여 준다.
    /// 배치 계산은 <see cref="CubePlacement"/> 가 하고 이 클래스는 결과를 화면 Transform 으로 옮기기만 한다.
    /// </summary>
    public sealed class CubeRig
    {
        /// <summary>조립 상태의 슬롯 간격. 1보다 커서 슬롯 사이에 깊은 틈이 보인다. PROVISIONAL(확정 아님): 레퍼런스 큐브처럼 3×3 격자로 보이게.</summary>
        // 2026-12-13 큐브 전체 화면 3차: 1.08 → 1.05. 층 격자는 읽히되 지형이 틈으로 덜 끊겨 보이게.
        public const float AssembledSpacing = 1.05f;

        private readonly Transform[] _slots = new Transform[CubePlacement.SlotCount];
        private readonly bool[] _layerSlots = new bool[CubePlacement.SlotCount];
        private readonly float _explodedSpacing;

        // 층 회전 애니메이션(키보드 회전과 드래그를 놓은 뒤의 스냅이 함께 쓴다).
        private CubePlacement _nextPlacement;
        private float _animElapsed;
        private float _animSeconds;
        private float _animFromAngle;
        private float _animToAngle;
        private Axis _animAxis;
        private int _animTurns;

        /// <param name="parent">슬롯 오브젝트를 붙일 부모.</param>
        /// <param name="explodedSpacing">벌려 보기 때 슬롯 사이 간격.</param>
        public CubeRig(Transform parent, float explodedSpacing)
        {
            _explodedSpacing = explodedSpacing;
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                var slot = new GameObject($"Slot {id} {CubePlacement.OriginalPositionOf(id)}").transform;
                slot.SetParent(parent, false);

                // 충돌체만 둔 몸체(마우스로 누른 면을 찾는 데 쓴다). 슬롯 번호는 형제 순서와 같다.
                var body = new GameObject("Body");
                body.transform.SetParent(slot, false);
                body.AddComponent<BoxCollider>();

                _slots[id] = slot;
            }

            Placement = CubePlacement.CreateInitial();
        }

        /// <summary>슬롯 Transform(슬롯 번호 순서).</summary>
        public Transform[] Slots => _slots;

        /// <summary>지금 화면에 놓인 배치.</summary>
        public CubePlacement Placement { get; private set; }

        /// <summary>벌려 보기 중인가.</summary>
        public bool Exploded { get; private set; }

        /// <summary>회전 애니메이션이 진행 중인가.</summary>
        public bool IsAnimating { get; private set; }

        /// <summary>슬롯 사이 간격(맞붙임 또는 벌림).</summary>
        public float Spacing => Exploded ? _explodedSpacing : AssembledSpacing;

        /// <summary>배치를 화면에 반영한다(벌려 보기 상태 유지).</summary>
        public void Apply(CubePlacement placement)
        {
            Placement = placement;
            LayerActive = false;
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                SlotPose pose = placement.GetPose(id);
                // 로컬 좌표로 놓아야 큐브 루트가 부유로 움직여도 슬롯이 함께 따라간다.
                _slots[id].SetLocalPositionAndRotation(PositionOf(pose.Position), RotationOf(pose.Orientation));
            }
        }

        /// <summary>벌려 보기를 켜거나 끄고 현재 배치를 다시 놓는다.</summary>
        public void SetExploded(bool exploded)
        {
            Exploded = exploded;
            Apply(Placement);
        }

        public void SetVisible(bool visible)
        {
            foreach (Transform slot in _slots)
            {
                slot.gameObject.SetActive(visible);
            }
        }

        /// <summary>격자 위치의 화면 월드 좌표(코어 슬롯이 원점).</summary>
        public Vector3 PositionOf(Int3 position)
        {
            Int3 centered = position - CubePlacement.CorePosition;
            return new Vector3(centered.X, centered.Y, centered.Z) * Spacing;
        }

        /// <summary>층을 돌리는 중인가(드래그 시작 또는 키 회전부터 새 배치가 반영될 때까지).</summary>
        public bool LayerActive { get; private set; }

        /// <summary>돌리는 중인 층의 축·번호·현재 각도(도). <see cref="LayerActive"/> 일 때만 의미가 있다.</summary>
        public Axis ActiveAxis { get; private set; }

        public int ActiveLayer { get; private set; }

        public float ActiveAngle { get; private set; }

        /// <summary>그 슬롯이 지금 돌리는 층에 속하는가(<see cref="MarkLayer"/> 기준).</summary>
        public bool IsInActiveLayer(int slotId)
        {
            return LayerActive && _layerSlots[slotId];
        }

        /// <summary>돌릴 층에 속한 슬롯을 표시한다. 이후 <see cref="ShowLayerAngle"/> 과 애니메이션이 이 슬롯만 움직인다.</summary>
        public void MarkLayer(Axis axis, int layer)
        {
            LayerActive = true;
            ActiveAxis = axis;
            ActiveLayer = layer;
            ActiveAngle = 0f;
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                _layerSlots[id] = Placement.GetPose(id).Position.Get(axis) == layer;
            }
        }

        /// <summary>표시된 층을 현재 배치에서 angle 도 만큼 돌린 모습으로 그린다. 배치 자체는 바꾸지 않는다.</summary>
        public void ShowLayerAngle(Axis axis, float angle)
        {
            ActiveAngle = angle;
            Quaternion turn = Quaternion.AngleAxis(angle, AxisVector(axis));
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                if (!_layerSlots[id])
                {
                    continue;
                }

                SlotPose pose = Placement.GetPose(id);
                _slots[id].SetLocalPositionAndRotation(turn * PositionOf(pose.Position), turn * RotationOf(pose.Orientation));
            }
        }

        /// <summary>계산은 여기서 끝낸다. 이후 애니메이션은 층을 한 덩어리로 돌려 보이기만 한다.</summary>
        public void StartAnimation(Axis axis, int layer, int quarterTurns, float fromAngle, float seconds)
        {
            _nextPlacement = quarterTurns == 0 ? Placement : Placement.RotateLayer(axis, layer, quarterTurns);
            _animAxis = axis;
            _animTurns = quarterTurns;
            _animFromAngle = fromAngle;
            _animToAngle = 90f * quarterTurns;
            _animElapsed = 0f;
            _animSeconds = Mathf.Max(seconds, 0.01f);
            IsAnimating = true;
        }

        /// <summary>애니메이션을 진행한다. 끝나면 새 배치를 반영하고 true 를 돌려준다.</summary>
        /// <param name="quarterTurns">끝난 회전의 90° 횟수(0 이면 제자리로 돌아온 것).</param>
        public bool Advance(float deltaTime, out int quarterTurns)
        {
            quarterTurns = 0;
            _animElapsed += deltaTime;
            float t = Mathf.Clamp01(_animElapsed / _animSeconds);
            if (t >= 1f)
            {
                IsAnimating = false;
                quarterTurns = _animTurns;
                Apply(_nextPlacement);
                return true;
            }

            float eased = t * t * (3f - (2f * t));
            ShowLayerAngle(_animAxis, Mathf.Lerp(_animFromAngle, _animToAngle, eased));
            return false;
        }

        /// <summary>슬롯 방향(<see cref="Orientation"/>)을 화면 회전으로 바꾼다.</summary>
        public static Quaternion RotationOf(Orientation orientation)
        {
            Int3 forward = orientation.Apply(new Int3(0, 0, 1));
            Int3 up = orientation.Apply(new Int3(0, 1, 0));
            return Quaternion.LookRotation(
                new Vector3(forward.X, forward.Y, forward.Z),
                new Vector3(up.X, up.Y, up.Z));
        }

        /// <summary>회전축 열거형을 월드 벡터로.</summary>
        public static Vector3 AxisVector(Axis axis)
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

        /// <summary>월드 벡터가 가리키는 축.</summary>
        public static Axis AxisOf(Vector3 axisVector)
        {
            if (Mathf.Abs(axisVector.x) > 0.5f)
            {
                return Axis.X;
            }

            return Mathf.Abs(axisVector.y) > 0.5f ? Axis.Y : Axis.Z;
        }
    }
}
