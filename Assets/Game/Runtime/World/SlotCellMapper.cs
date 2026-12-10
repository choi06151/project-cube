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
        /// <see cref="WorldCellToSourceCell"/> 의 반대: 원본 지형 칸이 현재 배치에서 놓인 월드 격자 칸. 슬롯과 함께 움직이는 것(상자 등)을 화면에 놓을 때 쓴다.
        /// </summary>
        public static Int3 SourceCellToWorldCell(CubePlacement placement, Int3 sourceCell, int slotSize)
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
            if ((uint)sourceCell.X >= total || (uint)sourceCell.Y >= total || (uint)sourceCell.Z >= total)
            {
                throw new ArgumentOutOfRangeException(nameof(sourceCell), $"{sourceCell} 은 월드 밖이다.");
            }

            var originalSlot = new Int3(sourceCell.X / slotSize, sourceCell.Y / slotSize, sourceCell.Z / slotSize);
            SlotPose pose = placement.GetPose(CubePlacement.IdOf(originalSlot));

            int offset = slotSize - 1;
            var centered = new Int3(
                (2 * (sourceCell.X % slotSize)) - offset,
                (2 * (sourceCell.Y % slotSize)) - offset,
                (2 * (sourceCell.Z % slotSize)) - offset);
            Int3 worldCentered = pose.Orientation.Apply(centered);
            return new Int3(
                (pose.Position.X * slotSize) + ((worldCentered.X + offset) / 2),
                (pose.Position.Y * slotSize) + ((worldCentered.Y + offset) / 2),
                (pose.Position.Z * slotSize) + ((worldCentered.Z + offset) / 2));
        }
    }
}
