using System;

namespace CUBE.World
{
    /// <summary>
    /// 확대 화면의 상세 지면: 큐브 한 바깥면을 블록 높이 지도로 만든다. 큐브 지형(개요 층)의 겉면 깊이를 윤곽으로 삼아
    /// 슬롯 하나를 걸어서 약 1분인 크기로 넓힌다. 면 전체가 하나의 지면이라 슬롯 사이가 이어진다.
    /// 지금은 겉면 높이만 있고 동굴 속은 없다.
    /// </summary>
    public sealed class DetailSurface
    {
        /// <summary>가장 낮은 지면의 높이(블록). 면 가장자리의 절벽 두께가 된다.</summary>
        // PROVISIONAL(확정 아님): 아래 수치는 모두 시험용이다.
        public const int BaseHeight = 8;

        /// <summary>개요 지형 깊이 한 단계가 만드는 높이(블록).</summary>
        public const int BlocksPerLevel = 3;

        // 개요 칸 하나의 블록 수. 홀수여야 칸 중심이 블록 중심에 온다. 슬롯 16칸 × 19 = 304블록(초당 5블록이면 약 61초).
        private const int BlocksPerCell = 19;

        // 칸 중심 둘 사이(반 블록 단위 38) 중 양 끝 RampMargin 은 평평하고 가운데에서만 오르내린다.
        private const int HalfUnitsPerCell = BlocksPerCell * 2;
        private const int RampMargin = 5;
        private const int RampLength = HalfUnitsPerCell - (RampMargin * 2);

        private const int BumpPatch = 6;

        private readonly CubePlacement _placement;
        private readonly FaceFrame _detailFrame;
        private readonly int[] _levels;
        private readonly int _cells;
        private readonly int _seed;

        /// <param name="terrain">큐브 지형.</param>
        /// <param name="placement">현재 배치.</param>
        /// <param name="faceNormal">지면으로 쓸 바깥면의 법선.</param>
        public DetailSurface(TerrainField terrain, CubePlacement placement, Int3 faceNormal)
        {
            if (terrain == null)
            {
                throw new ArgumentNullException(nameof(terrain));
            }

            _placement = placement ?? throw new ArgumentNullException(nameof(placement));
            _cells = terrain.WorldSize;
            _seed = terrain.Seed;
            SlotWidth = terrain.SlotSize * BlocksPerCell;
            Width = _cells * BlocksPerCell;
            _detailFrame = FaceFrame.ForNormal(faceNormal, Width);

            FaceFrame frame = FaceFrame.ForNormal(faceNormal, _cells);
            _levels = new int[_cells * _cells];
            for (int u = 0; u < _cells; u++)
            {
                for (int v = 0; v < _cells; v++)
                {
                    int depth = 0;
                    while (depth < TerrainField.MaxRelief
                        && !terrain.IsSolidInWorld(placement, frame.ToWorldCell(new Int3(u, _cells - 1 - depth, v))))
                    {
                        depth++;
                    }

                    _levels[(u * _cells) + v] = TerrainField.MaxRelief - depth;
                }
            }
        }

        /// <summary>면 한 변의 블록 수.</summary>
        public int Width { get; }

        /// <summary>슬롯 한 변의 블록 수.</summary>
        public int SlotWidth { get; }

        /// <summary>열 (u, v) 의 지면 높이(블록). 면 밖은 가장 가까운 열의 값이다.</summary>
        public int HeightAt(int u, int v)
        {
            u = Clamp(u, Width);
            v = Clamp(v, Width);
            Split(u, out int cellU, out int weightU);
            Split(v, out int cellV, out int weightV);

            int a = LevelAt(cellU, cellV);
            int b = LevelAt(cellU + 1, cellV);
            int c = LevelAt(cellU, cellV + 1);
            int d = LevelAt(cellU + 1, cellV + 1);

            int area = RampLength * RampLength;
            int sum = (a * (RampLength - weightU) * (RampLength - weightV))
                + (b * weightU * (RampLength - weightV))
                + (c * (RampLength - weightU) * weightV)
                + (d * weightU * weightV);
            int height = BaseHeight + (((sum * BlocksPerLevel) + (area / 2)) / area);

            // 평지에만 한 칸짜리 둔덕을 얹는다. 비탈에 얹으면 두 칸 단차가 생긴다.
            if (a == b && a == c && a == d && HasBump(u, v))
            {
                height++;
            }

            return height;
        }

        /// <summary>
        /// 열 (u, v) 가 원본 지형의 어느 블록인가. 장식처럼 슬롯과 함께 움직여야 하는 것의 기준이다.
        /// </summary>
        public Int3 SourceColumn(int u, int v)
        {
            Int3 world = _detailFrame.ToWorldCell(new Int3(Clamp(u, Width), Width - 1, Clamp(v, Width)));
            return SlotCellMapper.WorldCellToSourceCell(_placement, world, SlotWidth);
        }

        private static int Clamp(int value, int length)
        {
            return value < 0 ? 0 : value >= length ? length - 1 : value;
        }

        // 블록 → 왼쪽(아래) 개요 칸 번호와 다음 칸으로 넘어가는 가중치(0 ~ RampLength).
        private static void Split(int block, out int cell, out int weight)
        {
            int position = (2 * block) + 1 - BlocksPerCell;
            cell = position < 0 ? -1 : position / HalfUnitsPerCell;
            int rest = position - (cell * HalfUnitsPerCell);
            weight = Math.Max(0, Math.Min(RampLength, rest - RampMargin));
        }

        private int LevelAt(int u, int v)
        {
            return _levels[(Clamp(u, _cells) * _cells) + Clamp(v, _cells)];
        }

        private bool HasBump(int u, int v)
        {
            Int3 source = SourceColumn(u, v);
            unchecked
            {
                uint hash = (uint)_seed ^ ((uint)(source.X / BumpPatch) * 0x9E3779B1u);
                hash = (hash ^ ((uint)(source.Y / BumpPatch) * 0x85EBCA6Bu)) * 0xC2B2AE35u;
                hash = (hash ^ ((uint)(source.Z / BumpPatch) * 0x27D4EB2Fu)) * 0x165667B1u;
                hash ^= hash >> 15;
                return hash % 4u == 0u;
            }
        }
    }
}
