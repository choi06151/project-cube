using System;

namespace CUBE.World
{
    /// <summary>
    /// 현재 배치에서 월드 격자 칸이 원본 지형의 어느 칸인지 찾는다. 지형이 슬롯과 함께 움직인다는 규칙의 계산 부분이다.
    /// </summary>
    public static class SlotCellMapper
    {
        /// <summary>
        /// 월드 격자 칸(각 축 0 ~ 3×slotSize-1)에 대응하는 원본 지형 칸을 돌려준다.
        /// </summary>
        /// <param name="placement">현재 배치.</param>
        /// <param name="worldCell">월드 격자 칸.</param>
        /// <param name="slotSize">슬롯 한 변의 칸 수. 1 이상.</param>
        public static Int3 WorldCellToSourceCell(CubePlacement placement, Int3 worldCell, int slotSize)
        {
            if (placement == null)
            {
                throw new ArgumentNullException(nameof(placement));
            }

            if (slotSize < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(slotSize));
            }

            int total = slotSize * CubePlacement.AxisLength;
            if ((uint)worldCell.X >= total || (uint)worldCell.Y >= total || (uint)worldCell.Z >= total)
            {
                throw new ArgumentOutOfRangeException(nameof(worldCell), $"{worldCell} 은 월드 밖이다.");
            }

            var slotPosition = new Int3(worldCell.X / slotSize, worldCell.Y / slotSize, worldCell.Z / slotSize);
            var local = new Int3(worldCell.X % slotSize, worldCell.Y % slotSize, worldCell.Z % slotSize);

            int slotId = placement.SlotIdAt(slotPosition);
            SlotPose pose = placement.GetPose(slotId);

            // 슬롯 중심 기준 좌표를 정수로 다루기 위해 2배 한다: 2·지역 - (slotSize - 1).
            int offset = slotSize - 1;
            var centered = new Int3((2 * local.X) - offset, (2 * local.Y) - offset, (2 * local.Z) - offset);
            Int3 sourceCentered = pose.Orientation.Inverse().Apply(centered);
            var sourceLocal = new Int3(
                (sourceCentered.X + offset) / 2,
                (sourceCentered.Y + offset) / 2,
                (sourceCentered.Z + offset) / 2);

            Int3 origin = CubePlacement.OriginalPositionOf(slotId);
            return new Int3(
                (origin.X * slotSize) + sourceLocal.X,
                (origin.Y * slotSize) + sourceLocal.Y,
                (origin.Z * slotSize) + sourceLocal.Z);
        }

        /// <summary>
        /// <see cref="WorldCellToSourceCell"/> 과 같지만 큐브 밖의 칸도 받는다. 큐브 밖 칸은 가장 가까운 슬롯에 딸린 것으로 보고,
        /// 그 슬롯의 방향대로 원본 칸(역시 원본 큐브 밖일 수 있다)을 돌려준다.
        /// </summary>
        public static Int3 WorldCellToSourceCellExtended(CubePlacement placement, Int3 worldCell, int slotSize)
        {
            if (placement == null)
            {
                throw new ArgumentNullException(nameof(placement));
            }

            if (slotSize < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(slotSize));
            }

            var slotPosition = new Int3(
                ClampSlot(FloorDiv(worldCell.X, slotSize)),
                ClampSlot(FloorDiv(worldCell.Y, slotSize)),
                ClampSlot(FloorDiv(worldCell.Z, slotSize)));
            var local = new Int3(
                worldCell.X - (slotPosition.X * slotSize),
                worldCell.Y - (slotPosition.Y * slotSize),
                worldCell.Z - (slotPosition.Z * slotSize));

            int slotId = placement.SlotIdAt(slotPosition);
            SlotPose pose = placement.GetPose(slotId);

            // 정수 좌표를 2배 해서 다룬다. 90° 회전은 성분을 바꾸고 부호만 뒤집으므로 (성분 + offset) 은 항상 짝수라 나누어 떨어진다.
            int offset = slotSize - 1;
            var centered = new Int3((2 * local.X) - offset, (2 * local.Y) - offset, (2 * local.Z) - offset);
            Int3 sourceCentered = pose.Orientation.Inverse().Apply(centered);
            var sourceLocal = new Int3(
                (sourceCentered.X + offset) / 2,
                (sourceCentered.Y + offset) / 2,
                (sourceCentered.Z + offset) / 2);

            Int3 origin = CubePlacement.OriginalPositionOf(slotId);
            return new Int3(
                (origin.X * slotSize) + sourceLocal.X,
                (origin.Y * slotSize) + sourceLocal.Y,
                (origin.Z * slotSize) + sourceLocal.Z);
        }

        private static int FloorDiv(int value, int divisor)
        {
            int quotient = value / divisor;
            return (value % divisor != 0 && (value < 0) != (divisor < 0)) ? quotient - 1 : quotient;
        }

        private static int ClampSlot(int slot)
        {
            return Math.Max(0, Math.Min(CubePlacement.AxisLength - 1, slot));
        }
    }
}
