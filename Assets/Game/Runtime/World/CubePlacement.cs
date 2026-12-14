using System;

namespace CUBE.World
{
    /// <summary>
    /// 3×3×3 큐브의 배치: 27개 슬롯이 어느 칸에 어느 방향으로 놓여 있는가. 값은 바뀌지 않는다(회전은 새 배치를 돌려준다).
    /// 여기서 "슬롯"은 기존 용어로 <b>작은 큐브(셀)</b> 하나를 뜻한다. 확정 기획의 슬롯(노출 면, 54개)은 <see cref="FaceSlots"/> 다.
    /// 작은 큐브가 층과 함께 움직이면 그 큐브의 슬롯(노출 면)도 위치·방향이 함께 바뀐다(<see cref="GetFaceSlotPose"/>).
    /// 슬롯 번호는 최초 위치에서 정해진다(x + 3y + 9z). 중앙 코어 슬롯은 <see cref="CoreSlotId"/> 다.
    /// </summary>
    public sealed class CubePlacement
    {
        /// <summary>한 축당 슬롯 수.</summary>
        public const int AxisLength = 3;

        /// <summary>슬롯 총 수: 탐험 슬롯 26개 + 코어 슬롯 1개.</summary>
        public const int SlotCount = AxisLength * AxisLength * AxisLength;

        /// <summary>코어 슬롯이 놓이는 중앙 칸.</summary>
        public static readonly Int3 CorePosition = new Int3(1, 1, 1);

        private readonly SlotPose[] _poses;

        private CubePlacement(SlotPose[] poses)
        {
            _poses = poses;
        }

        /// <summary>코어 슬롯 번호.</summary>
        public static int CoreSlotId => IdOf(CorePosition);

        /// <summary>회전하지 않은 최초 배치를 만든다.</summary>
        public static CubePlacement CreateInitial()
        {
            var poses = new SlotPose[SlotCount];
            for (int id = 0; id < SlotCount; id++)
            {
                poses[id] = new SlotPose(OriginalPositionOf(id), Orientation.Identity);
            }

            return new CubePlacement(poses);
        }

        /// <summary>최초 위치로 슬롯 번호를 구한다.</summary>
        public static int IdOf(Int3 originalPosition)
        {
            EnsureInCube(originalPosition, nameof(originalPosition));
            return originalPosition.X + (AxisLength * originalPosition.Y) + (AxisLength * AxisLength * originalPosition.Z);
        }

        /// <summary>슬롯 번호의 최초 위치.</summary>
        public static Int3 OriginalPositionOf(int slotId)
        {
            if ((uint)slotId >= SlotCount)
            {
                throw new ArgumentOutOfRangeException(nameof(slotId));
            }

            return new Int3(slotId % AxisLength, (slotId / AxisLength) % AxisLength, slotId / (AxisLength * AxisLength));
        }

        /// <summary>해당 슬롯이 코어 슬롯인가.</summary>
        public static bool IsCoreSlot(int slotId)
        {
            return slotId == CoreSlotId;
        }

        /// <summary>슬롯의 현재 자세.</summary>
        public SlotPose GetPose(int slotId)
        {
            if ((uint)slotId >= SlotCount)
            {
                throw new ArgumentOutOfRangeException(nameof(slotId));
            }

            return _poses[slotId];
        }

        /// <summary>해당 칸에 놓인 슬롯 번호.</summary>
        public int SlotIdAt(Int3 position)
        {
            EnsureInCube(position, nameof(position));
            for (int id = 0; id < SlotCount; id++)
            {
                if (_poses[id].Position == position)
                {
                    return id;
                }
            }

            throw new InvalidOperationException($"{position} 칸에 슬롯이 없다. 배치가 깨졌다.");
        }

        /// <summary>
        /// 한 층을 90° × quarterTurns 만큼 돌린 새 배치를 돌려준다. 이 배치는 바뀌지 않는다.
        /// </summary>
        /// <param name="axis">회전축.</param>
        /// <param name="layerIndex">회전축 방향 층 번호 0~2. 해당 축 좌표가 이 값인 슬롯 9개가 돈다.</param>
        /// <param name="quarterTurns">90° 단위 횟수. 음수는 반대 방향.</param>
        public CubePlacement RotateLayer(Axis axis, int layerIndex, int quarterTurns)
        {
            if ((uint)layerIndex >= AxisLength)
            {
                throw new ArgumentOutOfRangeException(nameof(layerIndex));
            }

            Orientation rotation = Orientation.Rotation(axis, quarterTurns);
            var poses = (SlotPose[])_poses.Clone();
            for (int id = 0; id < SlotCount; id++)
            {
                SlotPose pose = _poses[id];
                if (pose.Position.Get(axis) != layerIndex)
                {
                    continue;
                }

                // 큐브 중심(코어 칸)을 원점으로 돌린다. 회전축 위의 칸(가운데 층의 중심)은 위치가 그대로다.
                Int3 rotated = rotation.Apply(pose.Position - CorePosition) + CorePosition;
                poses[id] = new SlotPose(rotated, pose.Orientation.Then(rotation));
            }

            return new CubePlacement(poses);
        }

        /// <summary>층 회전 한 번을 적용한 새 배치.</summary>
        public CubePlacement Apply(LayerMove move)
        {
            return RotateLayer(move.Axis, move.Layer, move.QuarterTurns);
        }

        /// <summary>
        /// 슬롯(노출 면) 하나의 현재 자세. 작은 큐브가 층과 함께 움직이므로 위치와 바깥 방향이 함께 바뀌고, 슬롯 번호는 그대로다.
        /// </summary>
        public FaceSlotPose GetFaceSlotPose(int faceSlotId)
        {
            Int3 cell = FaceSlots.CellOf(faceSlotId);
            SlotPose pose = GetPose(IdOf(cell));
            Int3 normal = pose.Orientation.Apply(FaceSlots.Normal(FaceSlots.FaceOf(faceSlotId)));
            return new FaceSlotPose(pose.Position, FaceSlots.FaceOfNormal(normal));
        }

        /// <summary>현재 칸 position 의 작은 큐브가 face 방향으로 노출하는 슬롯 번호. 그 면이 안쪽이면 예외.</summary>
        public int FaceSlotIdAt(Int3 position, int face)
        {
            int cellId = SlotIdAt(position);
            Int3 originalNormal = _poses[cellId].Orientation.Inverse().Apply(FaceSlots.Normal(face));
            return FaceSlots.IdOf(OriginalPositionOf(cellId), FaceSlots.FaceOfNormal(originalNormal));
        }

        /// <summary><see cref="FaceSlotIdAt"/> 의 예외 없는 판. 그 면이 안쪽이면 false 이다.</summary>
        public bool TryFaceSlotIdAt(Int3 position, int face, out int faceSlotId)
        {
            int cellId = SlotIdAt(position);
            Int3 originalNormal = _poses[cellId].Orientation.Inverse().Apply(FaceSlots.Normal(face));
            Int3 original = OriginalPositionOf(cellId);
            int originalFace = FaceSlots.FaceOfNormal(originalNormal);
            if (!FaceSlots.IsExposed(original, originalFace))
            {
                faceSlotId = -1;
                return false;
            }

            faceSlotId = FaceSlots.IdOf(original, originalFace);
            return true;
        }

        /// <summary>두 배치의 모든 슬롯 자세가 같은가.</summary>
        public bool IsSameAs(CubePlacement other)
        {
            if (other == null)
            {
                return false;
            }

            for (int id = 0; id < SlotCount; id++)
            {
                if (_poses[id].Position != other._poses[id].Position
                    || _poses[id].Orientation != other._poses[id].Orientation)
                {
                    return false;
                }
            }

            return true;
        }

        private static void EnsureInCube(Int3 position, string parameterName)
        {
            if ((uint)position.X >= AxisLength || (uint)position.Y >= AxisLength || (uint)position.Z >= AxisLength)
            {
                throw new ArgumentOutOfRangeException(parameterName, $"{position} 은 큐브 밖이다.");
            }
        }
    }
}
