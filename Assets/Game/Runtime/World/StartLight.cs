using System.Collections.Generic;

namespace CUBE.World
{
    /// <summary>
    /// 시작 위치 빛. 빛 칸은 월드 시드에서 정해지고, 정해진 뒤에는 월드 칸에 고정된다.
    /// 큐브를 돌려도 빛은 그대로이고 그 칸에 오는 슬롯이 바뀐다(PRD §1 3항).
    /// 빛은 카메라에 보이는 면(위, 앞의 두 옆면)에 닿는 칸에서만 나온다(게임 디렉터 결정 2026-12-08).
    /// </summary>
    public sealed class StartLight
    {
        // PROVISIONAL(확정 아님): 현재 확인용 아이소메트릭 카메라(바깥에서 -X, -Z, 위를 본다)에 맞춘 값이다. 카메라가 바뀌면 같이 바꾼다.
        private const int TopLayer = CubePlacement.AxisLength - 1;
        private const int NearXLayer = 0;
        private const int NearZLayer = 0;

        private static readonly Int3[] VisibleCells = BuildVisibleCells();

        private StartLight(Int3 cell)
        {
            Cell = cell;
        }

        /// <summary>빛이 고정된 월드 칸. 코어 칸이 아니고 카메라에 보이는 면에 닿는다.</summary>
        public Int3 Cell { get; }

        /// <summary>
        /// 카메라에 보이는 면(위, 앞의 두 옆면)에 닿는 칸인가.
        /// </summary>
        public static bool IsOnVisibleFace(Int3 cell)
        {
            return cell.Y == TopLayer || cell.X == NearXLayer || cell.Z == NearZLayer;
        }

        /// <summary>같은 시드는 항상 같은 빛 칸을 준다.</summary>
        public static StartLight ForSeed(int seed)
        {
            // 플랫폼과 .NET 구현에 따라 달라지지 않도록 직접 만든 정수 해시를 쓴다(System.Random 은 쓰지 않는다).
            uint hash = unchecked((uint)seed * 2654435761u);
            hash ^= hash >> 15;
            hash = unchecked(hash * 2246822519u);
            hash ^= hash >> 13;

            return new StartLight(VisibleCells[(int)(hash % (uint)VisibleCells.Length)]);
        }

        /// <summary>현재 배치에서 빛 칸에 놓인 슬롯 번호. 빛은 슬롯을 따라가지 않고 칸에 고정이다.</summary>
        public int SlotIdUnder(CubePlacement placement)
        {
            return placement.SlotIdAt(Cell);
        }

        private static Int3[] BuildVisibleCells()
        {
            var cells = new List<Int3>();
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                Int3 cell = CubePlacement.OriginalPositionOf(id);
                if (!CubePlacement.IsCoreSlot(id) && IsOnVisibleFace(cell))
                {
                    cells.Add(cell);
                }
            }

            return cells.ToArray();
        }
    }
}
