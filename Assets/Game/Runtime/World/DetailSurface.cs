using System;

namespace CUBE.World
{
    /// <summary>
    /// 확대 화면이 읽는 지형: 큐브 지형과 <b>같은 3D 복셀 데이터</b>를 1칸 = 1블록으로 읽는다(보간·별도 높이 지도 없음).
    /// 면 좌표 (u, h, v) 의 고체 여부가 곧 큐브 칸의 고체 여부이고, 열의 지면 높이는 그 열에서 가장 바깥 고체다.
    /// </summary>
    public sealed class DetailSurface
    {
        private readonly CubePlacement _placement;
        private readonly TerrainField _terrain;
        private readonly FaceFrame _frame;
        private readonly int[] _heights;

        /// <param name="terrain">큐브 지형.</param>
        /// <param name="placement">현재 배치.</param>
        /// <param name="faceNormal">지면으로 쓸 바깥면의 법선.</param>
        public DetailSurface(TerrainField terrain, CubePlacement placement, Int3 faceNormal)
        {
            _terrain = terrain ?? throw new ArgumentNullException(nameof(terrain));
            _placement = placement ?? throw new ArgumentNullException(nameof(placement));
            Width = terrain.WorldSize;
            MaxHeight = terrain.WorldSize + terrain.MaxProtrusion;
            SlotWidth = terrain.SlotSize;
            _frame = FaceFrame.ForNormal(faceNormal, Width);

            _heights = new int[Width * Width];
            for (int u = 0; u < Width; u++)
            {
                for (int v = 0; v < Width; v++)
                {
                    int height = 0;
                    for (int h = MaxHeight - 1; h >= 0; h--)
                    {
                        if (IsSolid(new Int3(u, h, v)))
                        {
                            height = h + 1;
                            break;
                        }
                    }

                    _heights[(u * Width) + v] = height;
                }
            }
        }

        /// <summary>면 한 변의 블록 수(= 월드 한 변의 칸 수).</summary>
        public int Width { get; }

        /// <summary>읽을 수 있는 가장 높은 층 + 1. 상자 위로 솟은 산(에베레스트)까지 포함한다.</summary>
        public int MaxHeight { get; }

        /// <summary>지면 높이가 이 값을 넘는 열은 높은 능선이라 바위다.</summary>
        public int RockHeight => Width + _terrain.RockRise;

        /// <summary>슬롯 한 변의 블록 수.</summary>
        public int SlotWidth { get; }

        /// <summary>면 칸 (u, h, v) 가 고체인가. 큐브 지형의 같은 칸을 그대로 읽는다(h 가 상자 위면 산). 면 밖은 빈 칸이다.</summary>
        public bool IsSolid(Int3 faceCell)
        {
            if ((uint)faceCell.X >= Width || (uint)faceCell.Y >= MaxHeight || (uint)faceCell.Z >= Width)
            {
                return false;
            }

            return _terrain.IsSolidInWorld(_placement, _frame.ToWorldCell(faceCell));
        }

        /// <summary>열 (u, v) 에서 가장 바깥 고체의 윗면 높이(블록). 고체가 없으면 0. 면 밖은 가장 가까운 열의 값이다.</summary>
        public int HeightAt(int u, int v)
        {
            return _heights[(Clamp(u) * Width) + Clamp(v)];
        }

        /// <summary>
        /// 열 (u, v) 가 원본 지형의 어느 블록인가. 장식처럼 슬롯과 함께 움직여야 하는 것의 기준이다.
        /// </summary>
        public Int3 SourceColumn(int u, int v)
        {
            Int3 world = _frame.ToWorldCell(new Int3(Clamp(u), Width - 1, Clamp(v)));
            return SlotCellMapper.WorldCellToSourceCell(_placement, world, SlotWidth);
        }

        private int Clamp(int value)
        {
            return value < 0 ? 0 : value >= Width ? Width - 1 : value;
        }
    }
}
