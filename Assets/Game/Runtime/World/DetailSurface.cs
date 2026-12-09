using System;

namespace CUBE.World
{
    /// <summary>
    /// 확대 화면이 읽는 지형: 큐브 지형과 <b>같은 3D 복셀 데이터</b>를 1칸 = 1블록으로 읽는다(보간·별도 높이 지도 없음).
    /// 면 좌표 (u, h, v) 의 고체 여부가 곧 큐브 칸의 고체 여부이고, 열의 지면 높이는 그 열에서 가장 바깥 고체다.
    /// <para>
    /// 해상도 배율(<c>refine</c>) R 이 1 보다 크면 블록 한 변이 1/R 이 되어 모든 치수(폭·높이·슬롯 폭)가 R 배가 된다.
    /// 깊은 칸은 큐브의 같은 복셀을 그대로 읽고, 지면의 맨 윗부분만 다시 샘플링한다: 둘레 2x2 열의 높이 폭이 1 이하인 곳은
    /// 쌍선형으로 보간해 한 칸 단차를 R 번의 잔 계단으로 쪼개고, 그보다 큰 단차(절벽)는 가장 가까운 열의 높이를 그대로 쓴다.
    /// </para>
    /// </summary>
    public sealed class DetailSurface
    {
        private readonly CubePlacement _placement;
        private readonly TerrainField _terrain;
        private readonly FaceFrame _frame;
        private readonly RoundedSurface _roundedSurface;
        private readonly Int3 _faceNormal;
        private readonly int[] _heights;
        private readonly int[] _fineHeights;
        private readonly int _refine;
        private readonly int _coarseWidth;

        /// <param name="terrain">큐브 지형.</param>
        /// <param name="placement">현재 배치.</param>
        /// <param name="faceNormal">지면으로 쓸 바깥면의 법선.</param>
        /// <param name="refine">해상도 배율. 2 면 블록 한 변이 절반이 된다(자세한 규칙은 클래스 설명).</param>
        public DetailSurface(TerrainField terrain, CubePlacement placement, Int3 faceNormal, int refine = 1)
        {
            _terrain = terrain ?? throw new ArgumentNullException(nameof(terrain));
            _placement = placement ?? throw new ArgumentNullException(nameof(placement));
            if (refine < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(refine));
            }

            _refine = refine;
            _faceNormal = faceNormal;
            _coarseWidth = terrain.WorldSize;
            Width = terrain.WorldSize * refine;
            MaxHeight = (terrain.WorldSize + terrain.MaxProtrusion) * refine;
            SlotWidth = terrain.SlotSize * refine;
            _frame = FaceFrame.ForNormal(faceNormal, _coarseWidth);
            _roundedSurface = new RoundedSurface(terrain, placement, refine);

            int coarseMax = terrain.WorldSize + terrain.MaxProtrusion;
            _heights = new int[_coarseWidth * _coarseWidth];
            for (int u = 0; u < _coarseWidth; u++)
            {
                for (int v = 0; v < _coarseWidth; v++)
                {
                    int height = 0;
                    for (int h = coarseMax - 1; h >= 0; h--)
                    {
                        if (CoarseSolid(u, h, v))
                        {
                            height = h + 1;
                            break;
                        }
                    }

                    _heights[(u * _coarseWidth) + v] = height;
                }
            }

            if (refine > 1)
            {
                _fineHeights = new int[Width * Width];
                for (int u = 0; u < Width; u++)
                {
                    for (int v = 0; v < Width; v++)
                    {
                        _fineHeights[(u * Width) + v] = FineHeight(u, v);
                    }
                }
            }
        }

        /// <summary>면 한 변의 블록 수(= 월드 한 변의 칸 수).</summary>
        public int Width { get; }

        /// <summary>읽을 수 있는 가장 높은 층 + 1. 상자 위로 솟은 산(에베레스트)까지 포함한다.</summary>
        public int MaxHeight { get; }

        /// <summary>지면 높이가 이 값을 넘는 열은 높은 능선이라 바위다.</summary>
        public int RockHeight => (_coarseWidth + _terrain.RockRise) * _refine;

        /// <summary>슬롯 한 변의 블록 수.</summary>
        public int SlotWidth { get; }

        /// <summary>이 상세 지면이 펼치는 큐브 면의 법선.</summary>
        public Int3 FaceNormal => _faceNormal;

        /// <summary>자연 지면이 내려갈 수 있는 가장 낮은 높이. 이보다 아래의 바닥은 굴 속이다.</summary>
        public int GroundFloor => (_coarseWidth - _terrain.MaxRelief) * _refine;

        /// <summary>발 높이 <paramref name="feet"/> 위의 열 (u, v) 에 고체가 있는가(지붕 아래인가).</summary>
        public bool IsCovered(int u, int feet, int v)
        {
            for (int h = HeightAt(u, v) - 1; h >= feet; h--)
            {
                if (IsSolid(new Int3(u, h, v)))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>면 칸 (u, h, v) 가 고체인가. 큐브 지형의 같은 칸을 그대로 읽는다(h 가 상자 위면 산). 면 밖은 빈 칸이다.</summary>
        public bool IsSolid(Int3 faceCell)
        {
            if ((uint)faceCell.X >= Width || (uint)faceCell.Y >= MaxHeight || (uint)faceCell.Z >= Width)
            {
                return false;
            }

            if (_refine == 1)
            {
                return CoarseSolid(faceCell.X, faceCell.Y, faceCell.Z);
            }

            int cu = faceCell.X / _refine;
            int cv = faceCell.Z / _refine;
            int coarseTop = _heights[(cu * _coarseWidth) + cv];

            // 가장 바깥 큐브 복셀 높이 이상은 다시 샘플링한 지면 높이로, 그 아래는 큐브의 같은 복셀로 읽는다.
            if (faceCell.Y >= (coarseTop - 1) * _refine)
            {
                return faceCell.Y < _fineHeights[(faceCell.X * Width) + faceCell.Z];
            }

            return CoarseSolid(cu, faceCell.Y / _refine, cv);
        }

        /// <summary>열 (u, v) 에서 가장 바깥 고체의 윗면 높이(블록). 고체가 없으면 0. 면 밖은 가장 가까운 열의 값이다.</summary>
        public int HeightAt(int u, int v)
        {
            return _refine == 1 ? _heights[(Clamp(u) * Width) + Clamp(v)] : _fineHeights[(Clamp(u) * Width) + Clamp(v)];
        }

        /// <summary>상세 지면의 면 좌표를 둥근 큐브 중심 원점의 블록 좌표로 바꾼다.</summary>
        public SurfaceVector3 WorldPosition(float u, float height, float v)
        {
            int columnU = (int)Math.Floor(Clamp(u));
            int columnV = (int)Math.Floor(Clamp(v));
            float normalOffset = height - HeightAt(columnU, columnV);
            return _roundedSurface.MapPoint(_faceNormal, u, normalOffset, v).Position;
        }

        /// <summary>면 좌표에서 둥근 바깥 표면의 단위 법선을 구한다.</summary>
        public SurfaceVector3 SurfaceNormalAt(float u, float v)
        {
            return _roundedSurface.Sample(_faceNormal, Clamp(u), Clamp(v)).Normal;
        }

        /// <summary>
        /// 열 (u, v) 가 원본 지형의 어느 블록인가. 장식처럼 슬롯과 함께 움직여야 하는 것의 기준이다.
        /// </summary>
        public Int3 SourceColumn(int u, int v)
        {
            Int3 world = _frame.ToWorldCell(new Int3(Clamp(u) / _refine, _coarseWidth - 1, Clamp(v) / _refine));
            return SlotCellMapper.WorldCellToSourceCell(_placement, world, _terrain.SlotSize);
        }

        private bool CoarseSolid(int u, int h, int v)
        {
            if ((uint)u >= _coarseWidth || (uint)h >= _terrain.WorldSize + _terrain.MaxProtrusion || (uint)v >= _coarseWidth)
            {
                return false;
            }

            return _terrain.IsSolidInWorld(_placement, _frame.ToWorldCell(new Int3(u, h, v)));
        }

        private int CoarseHeight(int u, int v)
        {
            int cu = u < 0 ? 0 : u >= _coarseWidth ? _coarseWidth - 1 : u;
            int cv = v < 0 ? 0 : v >= _coarseWidth ? _coarseWidth - 1 : v;
            return _heights[(cu * _coarseWidth) + cv];
        }

        // 세밀한 열 (fu, fv) 의 지면 높이: 둘레 2x2 큐브 열의 높이 폭이 1 이하면 쌍선형 보간, 아니면 자기 큐브 열의 높이.
        private int FineHeight(int fu, int fv)
        {
            float x = ((fu + 0.5f) / _refine) - 0.5f;
            float z = ((fv + 0.5f) / _refine) - 0.5f;
            int u0 = (int)Math.Floor(x);
            int v0 = (int)Math.Floor(z);
            float tx = x - u0;
            float tz = z - v0;
            int h00 = CoarseHeight(u0, v0);
            int h10 = CoarseHeight(u0 + 1, v0);
            int h01 = CoarseHeight(u0, v0 + 1);
            int h11 = CoarseHeight(u0 + 1, v0 + 1);
            int min = Math.Min(Math.Min(h00, h10), Math.Min(h01, h11));
            int max = Math.Max(Math.Max(h00, h10), Math.Max(h01, h11));
            if (max - min > 1)
            {
                return CoarseHeight(fu / _refine, fv / _refine) * _refine;
            }

            float near = (h00 * (1f - tx)) + (h10 * tx);
            float far = (h01 * (1f - tx)) + (h11 * tx);
            float value = (near * (1f - tz)) + (far * tz);
            return (int)Math.Floor((value * _refine) + 0.5f);
        }

        private int Clamp(int value)
        {
            return value < 0 ? 0 : value >= Width ? Width - 1 : value;
        }

        private float Clamp(float value)
        {
            return value < 0f ? 0f : value >= Width ? Width - 1 : value;
        }
    }
}
