using System;
using System.Collections.Generic;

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
        private readonly int _coarseMaxHeight;
        private Int3[] _mouthCells;
        private Func<int, int, int, int> _heightFilter;
        private int[] _filteredHeights;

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
            _coarseMaxHeight = terrain.WorldSize + terrain.MaxProtrusion;
            // 열 단위 지연 캐시(0 = 미계산, 저장값 = 높이 + 1). EnterSlot 시 전체 396x396 전수 스캔 병목을 제거한다.
            _heights = new int[_coarseWidth * _coarseWidth];
            if (refine > 1)
            {
                _fineHeights = new int[Width * Width];
            }
        }

        /// <summary>
        /// 열 높이를 걸러내는 선택적 함수(u, v, 원래 높이) → 높이. 시안 후보(두툼한 절벽 단)용이며 null 이면 원본 지형 그대로다.
        /// 걷기·그리기·소품 배치가 모두 <see cref="HeightAt"/>·<see cref="IsSolid"/> 를 거치므로 같은 높이를 본다.
        /// </summary>
        public Func<int, int, int, int> HeightFilter
        {
            get => _heightFilter;
            set
            {
                _heightFilter = value;
                // 걸러낸 값은 열마다 한 번만 계산해 둔다(필터가 무겁고 높이는 한 프레임에도 수만 번 읽힌다).
                _filteredHeights = value == null ? null : new int[Width * Width];
            }
        }

        /// <summary>면 한 변의 블록 수(= 월드 한 변의 칸 수).</summary>
        public int Width { get; }

        /// <summary>읽을 수 있는 가장 높은 층 + 1. 상자 위로 솟은 산(에베레스트)까지 포함한다.</summary>
        public int MaxHeight { get; }

        /// <summary>이 지면이 읽는 원본 지형(군계는 지형의 슬롯 군계 조회로 묻는다).</summary>
        public TerrainField Terrain => _terrain;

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

        /// <summary>
        /// 모서리 둥근 띠의 폭(블록). 이 띠 안의 열 높이는 둥근 몸체를 평면에 투영한 값이라 모서리로 갈수록 급락한다.
        /// 걷기는 이 띠에서 열 단차 대신 렌더링되는 곡면(지면점)을 따른다.
        /// </summary>
        public int EdgeBand => _terrain.EdgeRadius * _refine;

        /// <summary>면 좌표 (u, v) 가 모서리 둥근 띠 안인가.</summary>
        public bool IsInEdgeBand(float u, float v)
        {
            float nearest = Math.Min(Math.Min(u, Width - u), Math.Min(v, Width - v));
            return nearest < EdgeBand;
        }

        /// <summary>
        /// 둥근 띠에서 열 (u, v) 의 지면이 이웃 열 지면보다 법선 방향으로 얼마나 높은가(블록, 올림, 0 이상).
        /// 띠의 복셀 열 높이는 투영 때문에 수백 블록씩 다르므로, 옆벽은 이 값만큼만 그린다.
        /// 이웃이 면 밖이면 0.
        /// </summary>
        public int GroundDrop(int u, int v, int nextU, int nextV)
        {
            if ((uint)nextU >= Width || (uint)nextV >= Width)
            {
                return 0;
            }

            return GroundDrop(u, v, HeightAt(u, v), nextU, nextV, HeightAt(nextU, nextV));
        }

        /// <summary>
        /// 두 열의 윗면을 지정한 높이로 그렸을 때의 곡면 높이 차(블록). 지붕을 걷어낸 굴에서는 그리는 높이가 실제 지면보다 한참 낮아
        /// 같은 이웃이라도 곡률 차이가 지면 기준 값과 달라지므로 그린 높이로 재야 틈이 안 생긴다.
        /// </summary>
        public int GroundDrop(int u, int v, int height, int nextU, int nextV, int nextHeight)
        {
            if ((uint)nextU >= Width || (uint)nextV >= Width)
            {
                return 0;
            }

            if (LinearChart)
            {
                return Math.Max(0, height - nextHeight); // 선형 좌표에서는 칸 높이 차가 곧 실제 높이 차다
            }

            SurfaceVector3 here = WorldPosition(u + 0.5f, height, v + 0.5f);
            SurfaceVector3 there = WorldPosition(nextU + 0.5f, nextHeight, nextV + 0.5f);
            SurfaceVector3 normal = SurfaceNormalAt(u + 0.5f, v + 0.5f);
            float drop = ((here.X - there.X) * normal.X) + ((here.Y - there.Y) * normal.Y) + ((here.Z - there.Z) * normal.Z);
            return drop <= 0f ? 0 : (int)Math.Ceiling(drop);
        }

        /// <summary>
        /// 열 (u, v) 와 (u+du, v+dv) 지면점 사이 거리(블록, 최대 1). 둥근 띠에서 열 간격은 모서리에 갈수록 줄어들어,
        /// 윗면을 1x1 로 그리면 서로 겹쳐 줄무늬가 생긴다. 면 밖 이웃은 반대쪽 이웃으로 잰다.
        /// </summary>
        public float GroundSpacing(int u, int v, int du, int dv)
        {
            int otherU = u + du;
            int otherV = v + dv;
            if ((uint)otherU >= Width || (uint)otherV >= Width)
            {
                otherU = u - du;
                otherV = v - dv;
                if ((uint)otherU >= Width || (uint)otherV >= Width)
                {
                    return 1f;
                }
            }

            SurfaceVector3 a = WorldPosition(u + 0.5f, HeightAt(u, v), v + 0.5f);
            SurfaceVector3 b = WorldPosition(otherU + 0.5f, HeightAt(otherU, otherV), otherV + 0.5f);
            float dx = a.X - b.X;
            float dy = a.Y - b.Y;
            float dz = a.Z - b.Z;
            float distance = (float)Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
            return distance > 1f ? 1f : distance;
        }

        /// <summary>면 칸 (u, h, v) 가 고체인가. 큐브 지형의 같은 칸을 그대로 읽는다(h 가 상자 위면 산). 면 밖은 빈 칸이다.</summary>
        public bool IsSolid(Int3 faceCell)
        {
            if ((uint)faceCell.X >= Width || (uint)faceCell.Y >= MaxHeight || (uint)faceCell.Z >= Width)
            {
                return false;
            }

            if (_heightFilter != null)
            {
                int raw = RawHeightAt(faceCell.X, faceCell.Z);
                int filtered = FilteredHeightAt(faceCell.X, faceCell.Z);
                if (filtered != raw)
                {
                    // 걸러낸 높이가 원래와 다르면 그 높이까지를 속이 찬 땅으로 본다(굴 천장은 입구 밖에서는 걸러내지 않는다).
                    if (faceCell.Y >= filtered)
                    {
                        return false;
                    }

                    if (faceCell.Y >= raw)
                    {
                        return true;
                    }
                }
            }

            if (_refine == 1)
            {
                return CoarseSolid(faceCell.X, faceCell.Y, faceCell.Z);
            }

            int cu = faceCell.X / _refine;
            int cv = faceCell.Z / _refine;
            int coarseTop = CoarseHeight(cu, cv);

            // 가장 바깥 큐브 복셀 높이 이상은 다시 샘플링한 지면 높이로, 그 아래는 큐브의 같은 복셀로 읽는다.
            if (faceCell.Y >= (coarseTop - 1) * _refine)
            {
                if (faceCell.Y >= FineHeightAt(faceCell.X, faceCell.Z))
                {
                    return false;
                }

                // 입구 경사의 첫 칸들은 맨 위 큐브 칸 안을 판다. 다시 샘플링한 지면이 그 구덩이를 메우면 입구가 막히므로, 실제 복셀이 비면 비운다.
                int coarseY = faceCell.Y / _refine;
                return coarseY >= coarseTop || CoarseSolid(cu, coarseY, cv);
            }

            return CoarseSolid(cu, faceCell.Y / _refine, cv);
        }

        /// <summary>열 (u, v) 에서 가장 바깥 고체의 윗면 높이(블록). 고체가 없으면 0. 면 밖은 가장 가까운 열의 값이다.</summary>
        public int HeightAt(int u, int v)
        {
            int clampedU = Clamp(u);
            int clampedV = Clamp(v);
            return FilteredHeightAt(clampedU, clampedV);
        }

        /// <summary>필터(<see cref="HeightFilter"/>)를 거치기 전 원본 지형의 열 높이. 필터가 이웃 열의 원래 높이를 볼 때 쓴다.</summary>
        public int UnfilteredHeightAt(int u, int v)
        {
            return RawHeightAt(Clamp(u), Clamp(v));
        }

        private int FilteredHeightAt(int u, int v)
        {
            if (_heightFilter == null)
            {
                return RawHeightAt(u, v);
            }

            int index = (u * Width) + v;
            int cached = _filteredHeights[index];
            if (cached != 0)
            {
                return cached - 1;
            }

            int filtered = _heightFilter(u, v, RawHeightAt(u, v));
            _filteredHeights[index] = filtered + 1;
            return filtered;
        }

        // 필터를 거치기 전 열 높이(원본 지형이 정한 값).
        private int RawHeightAt(int u, int v)
        {
            return _refine == 1 ? CoarseHeight(u, v) : FineHeightAt(u, v);
        }

        /// <summary>
        /// 열 (u, v) 의 면 기준면 위 위치(법선 방향 0). <see cref="WorldPosition"/> 과 달리 열의 지면 높이를 읽지 않는다.
        /// 높이를 읽으면 지면 필터가 둘레 타일을 통째로 계산하므로, 먼 자리가 가까운지 볼 때만 쓴다.
        /// </summary>
        public SurfaceVector3 ColumnPosition(float u, float v)
        {
            if (LinearChart)
            {
                // 세밀한 필터 높이(둘레 타일 계산, 호출당 수십~수백 ms)를 읽지 않고, 캐시되는 큰 칸 높이로 수직 위치만 어림한다.
                // 호출부는 수평 위치·표지 위치만 쓴다. 면 첫 방문 때 픽업·동굴 계획 수백 개가 이 함수를 불러 수 초씩 멈추던 것을 없앤다.
                int coarseU = (int)Math.Floor(Clamp(u)) / _refine;
                int coarseV = (int)Math.Floor(Clamp(v)) / _refine;
                return ChartPosition(u, CoarseHeight(coarseU, coarseV) * _refine, v);
            }

            float edgeU = Math.Min(Math.Max(u, 0f), Width);
            float edgeV = Math.Min(Math.Max(v, 0f), Width);
            return _roundedSurface.MapPoint(_faceNormal, edgeU, 0f, edgeV).Position;
        }

        /// <summary>
        /// 상세 지면의 면 좌표를 둥근 큐브 중심 원점의 블록 좌표로 바꾼다. 오프셋은 "그 열의 지면 높이" 기준이라
        /// 면 모서리에서 면끼리 열 높이가 어긋나도 이어져 보인다. 다만 그대로면 동굴로 판 바닥(높이 = 지면 높이)이
        /// 오프셋 0 이 되어 파기 전 지표 위치로 되돌아가므로(화면·충돌에서 구덩이가 메워짐, 디렉터 확인 2026-12-15),
        /// 입구 구덩이로 파인 열은 판 깊이(SunkDepthAt)만큼 내린다. 입구는 모서리에서 떨어져 있어 모서리 연속성과 무관하다.
        /// </summary>
        public SurfaceVector3 WorldPosition(float u, float height, float v)
        {
            if (LinearChart)
            {
                return ChartPosition(u, height, v);
            }

            int columnU = (int)Math.Floor(Clamp(u));
            int columnV = (int)Math.Floor(Clamp(v));
            float normalOffset = height - HeightAt(columnU, columnV) - (SunkDepthAt(columnU, columnV) * _refine);
            // 가장자리 열의 장식처럼 면 끝을 살짝 넘는 좌표는 면 경계로 붙인다.
            float edgeU = Math.Min(Math.Max(u, 0f), Width);
            float edgeV = Math.Min(Math.Max(v, 0f), Width);
            return _roundedSurface.MapPoint(_faceNormal, edgeU, normalOffset, edgeV).Position;
        }

        /// <summary>
        /// 화면 배치용 좌표: 열마다 자기 지면에 붙이는 대신 모든 열이 공통 기준 높이(<paramref name="reference"/>)를 함께 쓰도록
        /// 높이를 보정한 뒤 <see cref="WorldPosition"/> 으로 옮긴다. 물리(정규) 좌표는 <see cref="WorldPosition"/> 그대로다.
        /// 연산 순서를 보존한다: <c>height += (HeightAt - reference)</c> 의 괄호 안은 정수 뺄셈이고, float 에서
        /// <c>(height + HeightAt) - reference</c> 와 비트가 다르다.
        /// </summary>
        public SurfaceVector3 GridPosition(float u, float height, float v, int reference)
        {
            if (LinearChart)
            {
                return ChartPosition(u, height, v);
            }

            height += HeightAt((int)Math.Floor(u), (int)Math.Floor(v)) - reference;
            return WorldPosition(u, height, v);
        }

        /// <summary>
        /// 화면에 보이는 연속 지면의 높이(블록, 면 기준면에서 바깥 방향). 윗면은 이 높이에 그려지므로, 눈에 보이는 턱을 찾을 때는
        /// 열 높이(<see cref="HeightAt"/>)가 아니라 이 값을 읽는다(둥근 면의 투영 때문에 둘의 턱 위치가 몇 칸씩 어긋난다).
        /// </summary>
        public float GroundElevationAt(float u, float v)
        {
            return _roundedSurface.GroundElevation(_faceNormal, Math.Min(Math.Max(u, 0f), Width), Math.Min(Math.Max(v, 0f), Width));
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

        /// <summary>
        /// 열 (u, v) 이 동굴 입구 구덩이로 파였는가: 입구 둘레(구덩이 너비 안)이고, 그 열의 지면이 동굴을 파기 전
        /// 원래 지면(<see cref="TerrainField.ReliefAt"/>)보다 두 칸 이상 낮을 때. 구덩이 바닥·아래 벽을 어둡게 칠하는 데 쓴다.
        /// 이웃 높이와 비교하면 비탈·계단 지형을 구덩이로 오인해 "어두운 평지" 얼룩이 생긴다(2026-12-15 확인). 실제 판 양과 비교하면 오인이 없다.
        /// </summary>
        public bool IsSunkAt(int u, int v)
        {
            return SunkDepthAt(u, v) >= 2;
        }

        /// <summary>열 (u, v) 이 입구 구덩이로 파인 깊이(큐브 칸). 안 파였거나 입구에서 멀면 0. 깊을수록 어둡게 칠하는 데 쓴다.</summary>
        public int SunkDepthAt(int u, int v)
        {
            const int Reach = 15; // 입구 구덩이 반지름 7 의 중심이 입구에서 2칸 앞이라 가장 먼 열이 9칸(월드 칸). 경사로 절개부 여유.
            if (MouthDistanceSquared(u, v) > Reach * Reach)
            {
                return 0;
            }

            int cu = Clamp(u) / _refine;
            int cv = Clamp(v) / _refine;
            int original = _terrain.WorldSize - _terrain.ReliefAt(SourceColumn(u, v));
            return Math.Max(0, original - CoarseHeight(cu, cv));
        }

        /// <summary>
        /// 원본 지형 칸이 이 면의 맨 위 지면(필터 전 높이 기준)에 놓여 있으면 그 열을 돌려준다. 건물 자리처럼 지형물이 피해야 하는 곳을 찾을 때 쓴다.
        /// 높이 필터를 거치지 않으므로 필터 안에서 불러도 순환하지 않는다.
        /// </summary>
        public bool TryTopColumnOfSource(Int3 sourceCell, out int u, out int v)
        {
            u = 0;
            v = 0;
            if (!_terrain.Contains(sourceCell))
            {
                return false;
            }

            Int3 world = SlotCellMapper.SourceCellToWorldCell(_placement, sourceCell, _terrain.SlotSize);
            Int3 face = _frame.ToFaceCell(world);
            u = (face.X * _refine) + (_refine / 2);
            v = (face.Z * _refine) + (_refine / 2);
            if (face.Y < 0 || (uint)u >= Width || (uint)v >= Width)
            {
                return false;
            }

            return Math.Abs((face.Y * _refine) - RawHeightAt(u, v)) <= _refine;
        }

        /// <summary>
        /// 열 (u, v) 에서 가장 가까운 면 가장자리(큐브 모서리) 너머 이웃 면의 슬롯과 그 가장자리까지 거리(블록).
        /// 이웃 면 슬롯은 현재 배치에서 이 열이 속한 칸의 큐브가 그쪽으로 내놓은 면이다(화면에 보이는 이웃).
        /// </summary>
        public bool TryEdgeNeighbor(int u, int v, out int faceSlotId, out int distance)
        {
            return TryEdgeNeighbor(u, v, out faceSlotId, out distance, out _);
        }

        /// <summary><see cref="TryEdgeNeighbor(int, int, out int, out int)"/> 에 이웃 면의 바깥 법선을 더한 것.</summary>
        public bool TryEdgeNeighbor(int u, int v, out int faceSlotId, out int distance, out Int3 neighborNormal)
        {
            int cu = Clamp(u);
            int cv = Clamp(v);
            int last = Width - 1;
            int toLowU = cu;
            int toHighU = last - cu;
            int toLowV = cv;
            int toHighV = last - cv;
            distance = Math.Min(Math.Min(toLowU, toHighU), Math.Min(toLowV, toHighV));
            Int3 direction;
            if (distance == toLowU)
            {
                direction = Negate(_frame.Right);
            }
            else if (distance == toHighU)
            {
                direction = _frame.Right;
            }
            else if (distance == toLowV)
            {
                direction = Negate(_frame.Forward);
            }
            else
            {
                direction = _frame.Forward;
            }

            Int3 world = _frame.ToWorldCell(new Int3(cu / _refine, _coarseWidth - 1, cv / _refine));
            int size = _terrain.SlotSize;
            var slot = new Int3(world.X / size, world.Y / size, world.Z / size);
            neighborNormal = direction;
            return _placement.TryFaceSlotIdAt(slot, FaceSlots.FaceOfNormal(direction), out faceSlotId);
        }

        /// <summary>
        /// 열 (u, v) 위 둥근 바깥 표면의 3차원 점(큐브 좌표). 모서리 양쪽 면이 같은 점은 같은 값을 돌려주므로,
        /// 이 값으로 뽑은 무늬는 면을 넘어서도 끊기지 않는다.
        /// </summary>
        public SurfaceVector3 SurfacePointAt(float u, float v)
        {
            return _roundedSurface.Sample(_faceNormal, Math.Min(Math.Max(u, 0f), Width), Math.Min(Math.Max(v, 0f), Width)).Position;
        }

        private static Int3 Negate(Int3 value)
        {
            return new Int3(-value.X, -value.Y, -value.Z);
        }

        /// <summary>열 (u, v) 의 지표 특수 구역(발밑 기믹이 읽는 값).</summary>
        public SurfaceZone ZoneAt(int u, int v)
        {
            return _terrain.ZoneAt(SourceColumn(u, v));
        }

        /// <summary>열 (u, v) 의 식생 자리(물가·턱 발치·물틈 가장자리 등).</summary>
        public CoverPlace CoverPlaceAt(int u, int v)
        {
            return _terrain.CoverPlaceAt(SourceColumn(u, v));
        }

        /// <summary>열 (u, v) 가 초원 키 큰 풀 군락 패치 안인가.</summary>
        public bool IsTallGrassAt(int u, int v)
        {
            return _terrain.IsTallGrassAt(SourceColumn(u, v));
        }

        /// <summary>열 (u, v) 의 호수 수심(0 = 마른 땅, 1~2 = 얕은 물가, 3+ = 깊은 수면).</summary>
        public int WaterDepthAt(int u, int v)
        {
            return _terrain.WaterDepthAt(SourceColumn(u, v));
        }

        /// <summary>열 (u, v) 이 호수의 이어진 수면인가.</summary>
        public bool IsWaterAt(int u, int v)
        {
            return WaterDepthAt(u, v) > 0;
        }

        /// <summary>열 (u, v) 이 호수 수면 바로 바깥의 물가(기슭) 띠인가.</summary>
        public bool IsShoreAt(int u, int v)
        {
            return _terrain.IsShoreAt(SourceColumn(u, v));
        }

        /// <summary>
        /// 열 (u, v) 에서 이 면에 있는 가장 가까운 굴 입구까지 면과 나란한 방향 거리의 제곱(월드 칸). 이 면에 입구가 없으면 <see cref="int.MaxValue"/>.
        /// 입구는 면에서 깊이 내려간 곳이라, 법선 방향 차이는 무시하고 겉 위치만 비교한다.
        /// </summary>
        public int MouthDistanceSquared(int u, int v)
        {
            Int3 column = _frame.ToWorldCell(new Int3(Clamp(u) / _refine, _coarseWidth - 1, Clamp(v) / _refine));
            int best = int.MaxValue;
            _mouthCells ??= BuildMouthCells();
            foreach (Int3 world in _mouthCells)
            {
                int outer = _faceNormal.X + _faceNormal.Y + _faceNormal.Z > 0 ? _terrain.WorldSize - 1 : 0;
                int along = _faceNormal.X != 0 ? world.X : _faceNormal.Y != 0 ? world.Y : world.Z;
                if (Math.Abs(along - outer) > _terrain.MaxRelief + 4)
                {
                    continue; // 다른 면의 입구
                }

                int dx = _faceNormal.X != 0 ? 0 : world.X - column.X;
                int dy = _faceNormal.Y != 0 ? 0 : world.Y - column.Y;
                int dz = _faceNormal.Z != 0 ? 0 : world.Z - column.Z;
                best = Math.Min(best, (dx * dx) + (dy * dy) + (dz * dz));
            }

            return best;
        }

        // 입구가 면마다 여럿이라(자연 동굴 포함) 이 면 것만 미리 걸러 둔다. 열마다 부르는 MouthDistanceSquared 의 반복 수를 줄인다.
        private Int3[] BuildMouthCells()
        {
            int outer = _faceNormal.X + _faceNormal.Y + _faceNormal.Z > 0 ? _terrain.WorldSize - 1 : 0;
            var cells = new List<Int3>();
            foreach (Int3 entrance in _terrain.CaveEntrances)
            {
                Int3 world = SlotCellMapper.SourceCellToWorldCell(_placement, entrance, _terrain.SlotSize);
                int along = _faceNormal.X != 0 ? world.X : _faceNormal.Y != 0 ? world.Y : world.Z;
                if (Math.Abs(along - outer) <= _terrain.MaxRelief + 4)
                {
                    cells.Add(world);
                }
            }

            return cells.ToArray();
        }

        // ---- 복셀 선형 좌표계(2026-12-18, 2차 PoC): 렌더·충돌·플레이어가 같은 큐브 칸 공간을 쓴다. ----

        /// <summary>
        /// true 면 면 좌표 (u, h, v) 를 둥근 몸체에 펼치지 않고 큐브 중심 원점의 선형 좌표(블록 단위)로 바꾼다. 같은 3D 점은 어느 면에서 읽어도 같은 위치이고
        /// 칸 위치가 복셀 지형의 실제 칸과 같다. 높이는 열 기준 보정 없이 절대값이다. 기본 false(기존 둥근 펼침 그대로).
        /// </summary>
        public bool LinearChart { get; set; }

        /// <summary>면 좌표 → 큐브 중심 원점의 선형 위치(블록). <see cref="LinearChart"/> 와 무관하게 순수 변환이다.</summary>
        public SurfaceVector3 ChartPosition(float u, float height, float v)
        {
            float half = Width * 0.5f;
            float a = u - half;
            float b = height - half;
            float c = v - half;
            Int3 r = _frame.Right;
            Int3 up = _frame.Up;
            Int3 f = _frame.Forward;
            return new SurfaceVector3(
                (r.X * a) + (up.X * b) + (f.X * c),
                (r.Y * a) + (up.Y * b) + (f.Y * c),
                (r.Z * a) + (up.Z * b) + (f.Z * c));
        }

        /// <summary>선형 위치(블록) → 이 면의 (u, h, v). <see cref="ChartPosition"/> 의 역변환이다.</summary>
        public void ChartFaceCoordinates(SurfaceVector3 position, out float u, out float height, out float v)
        {
            float half = Width * 0.5f;
            Int3 r = _frame.Right;
            Int3 up = _frame.Up;
            Int3 f = _frame.Forward;
            u = (r.X * position.X) + (r.Y * position.Y) + (r.Z * position.Z) + half;
            height = (up.X * position.X) + (up.Y * position.Y) + (up.Z * position.Z) + half;
            v = (f.X * position.X) + (f.Y * position.Y) + (f.Z * position.Z) + half;
        }

        /// <summary>
        /// 선형 위치(블록)에서 둥근 몸체의 바깥 단위 법선: 안쪽 직육면체에서 가장 가까운 점을 향하는 방향이다. 평평한 곳은 축 방향이고 모서리 호에서는 방사 방향이다.
        /// 몸 안쪽 깊은 곳(안쪽 상자 안)은 가장 큰 축 방향을 돌려준다.
        /// </summary>
        public SurfaceVector3 BodyNormalAt(SurfaceVector3 position)
        {
            float inner = (Width * 0.5f) - EdgeBand;
            float dx = position.X - Math.Max(-inner, Math.Min(inner, position.X));
            float dy = position.Y - Math.Max(-inner, Math.Min(inner, position.Y));
            float dz = position.Z - Math.Max(-inner, Math.Min(inner, position.Z));
            float length = (float)Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
            if (length < 1e-4f)
            {
                Int3 owner = ChartOwner(position);
                return new SurfaceVector3(owner.X, owner.Y, owner.Z);
            }

            return new SurfaceVector3(dx / length, dy / length, dz / length);
        }

        /// <summary>선형 위치(블록)를 담당하는 바깥 면의 법선: 중심에서 가장 먼 축(둥근 모서리 호의 45도 선에서 갈린다).</summary>
        public Int3 ChartOwner(SurfaceVector3 position)
        {
            float ax = Math.Abs(position.X);
            float ay = Math.Abs(position.Y);
            float az = Math.Abs(position.Z);
            if (ax >= ay && ax >= az)
            {
                return new Int3(position.X >= 0f ? 1 : -1, 0, 0);
            }

            return ay >= az ? new Int3(0, position.Y >= 0f ? 1 : -1, 0) : new Int3(0, 0, position.Z >= 0f ? 1 : -1);
        }

        // ---- 복셀 PoC(2026-12-18): 면과 무관한 큐브 칸(월드 칸) 단위 읽기. 기존 면 좌표 읽기는 그대로다. ----

        /// <summary>면 한 변의 큰 칸(큐브 칸) 수.</summary>
        public int CoarseWidthInCells => _coarseWidth;

        /// <summary>월드 칸이 큐브 지형 상자 안인가.</summary>
        public bool ContainsWorldCell(Int3 worldCell)
        {
            return _terrain.Contains(worldCell);
        }

        /// <summary>월드 칸의 고체 여부(지형 원본 그대로, 고립 복셀 정리 전, 지면 높이 필터·소품 없음).</summary>
        public bool IsSolidWorldCellRaw(Int3 worldCell)
        {
            return _terrain.IsSolidInWorld(_placement, worldCell);
        }

        /// <summary>
        /// 월드 칸의 고체 여부(복셀 렌더·충돌이 읽는 판정). 원본에서 본체와 이어지지 않은 작은 덩어리(고립 복셀)만 뺀다.
        /// 모서리 둥근 띠의 지표 경계에서 1~수십 칸짜리 덩어리가 허공에 떠 있는 것이 확인되어(2026-12-18) 렌더와 충돌이 같이 지운다.
        /// 지표에서 <see cref="AnchorDepth"/> 칸 이상 깊은 고체(동굴 천장 포함)와 상자 밖 산은 항상 본체로 본다. 결과는 칸 위치만으로 정해져 구획·면과 무관하다.
        /// </summary>
        public bool IsSolidWorldCell(Int3 worldCell)
        {
            return _terrain.IsSolidInWorld(_placement, worldCell) && !(OrphanCleanup && IsOrphan(worldCell));
        }

        /// <summary>고립 복셀 정리를 쓰는가. 전후 비교 캡처용 시험 스위치이며 기본 true.</summary>
        public static bool OrphanCleanup { get; set; } = true;

        // ---- 표면 세분화(스킨, 2026-12-18): 지표층 큰 칸만 2x2x2 하위칸으로 읽어 옛 세밀 지면(IsSolid, 해상도 2)을 복셀 구조 위에 되살린다. ----

        private FaceFrame _fineFrame;
        private int[] _skinBand;

        /// <summary>세밀(하위칸) 월드 좌표 → 이 면의 세밀 열 (u, v). 구역·물 같은 열 단위 정보를 하위칸 해상도로 읽을 때 쓴다. 해상도 1 이면 칸 좌표 그대로.</summary>
        public void FineColumnOf(Int3 fineWorld, out int u, out int v)
        {
            _fineFrame ??= FaceFrame.ForNormal(_faceNormal, Width);
            Int3 face = _fineFrame.ToFaceCell(fineWorld);
            u = face.X;
            v = face.Z;
        }

        /// <summary>이 면에서 높은 능선이 눈으로 덮이는 기준: 열 높이(세밀 블록)가 이 값을 넘으면 눈이다(옛 열 방식의 snowy 규칙과 같다).</summary>
        public bool IsSnowHeight(int height)
        {
            int above = height - Width;
            int everest = MaxHeight - Width - 1;
            return above > everest * 55 / 100;
        }

        /// <summary>이 면이 하위칸 세분화를 할 수 있는가(해상도 2 이상).</summary>
        public bool SkinRefined => _refine >= 2;

        /// <summary>
        /// 스킨이 시작되는 면 가장자리 거리(큰 칸). 0 이면 면 가장자리 둥근 띠 안의 담당 칸도 평지와 같은 하위칸 크기로 세분화한다
        /// (디렉터 2026-12-18: 모서리 블록이 평지보다 크다는 지적). 예전에는 EdgeRadius + 2 였고 그 안쪽은 큰 칸 그대로였다.
        /// 두 면의 소유 경계 이음매는 OwnerBoundary 테스트가 지킨다.
        /// </summary>
        public int SkinMargin => 0;

        /// <summary>
        /// 월드 칸이 이 면 담당의 세분화 칸이면 하위칸 고체 비트(bit = x + 2y + 4z, 월드 축 기준 하위 번호)를 <paramref name="mask"/> 에 담아 true.
        /// 세분화 칸이란: 이 면이 담당하고, 면 가장자리 띠 밖이며, 옛 세밀 지면(필터 포함)과 큰 칸 판정이 달라지는 칸이다. 그 밖은 false(큰 칸 판정을 쓴다).
        /// 해상도 1 인 면은 항상 false.
        /// </summary>
        public bool TrySkin(Int3 worldCell, out int mask)
        {
            mask = 0;
            if (_refine < 2 || !VoxelRegion.OwnerNormal(worldCell, _coarseWidth).Equals(_faceNormal))
            {
                return false;
            }

            Int3 face = _frame.ToFaceCell(worldCell);
            int margin = SkinMargin;
            if (face.X < margin || face.X >= _coarseWidth - margin || face.Z < margin || face.Z >= _coarseWidth - margin || face.Y < 0)
            {
                return false;
            }

            SkinBandOf(face.X, face.Z, out int low, out int high);
            if (face.Y < low || face.Y > high)
            {
                return false;
            }

            _fineFrame ??= FaceFrame.ForNormal(_faceNormal, Width);
            for (int s = 0; s < 8; s++)
            {
                var fine = new Int3((2 * worldCell.X) + (s & 1), (2 * worldCell.Y) + ((s >> 1) & 1), (2 * worldCell.Z) + ((s >> 2) & 1));
                if (IsSolid(_fineFrame.ToFaceCell(fine)))
                {
                    mask |= 1 << s;
                }
            }

            bool coarse = _terrain.IsSolidInWorld(_placement, worldCell);
            if (mask != (coarse ? 0xFF : 0))
            {
                return true;
            }

            // 모양은 같아도 윗면 네 열의 지표 색(구역·물 깊이·물가)이 갈리면 하위칸으로 쪼개 옛 얼룩 크기를 지킨다.
            return coarse && mask == 0xFF && face.Y == CoarseHeight(face.X, face.Z) - 1 && TopToneSplits(face.X, face.Z);
        }

        // 큰 열 (cu, cv) 의 네 세밀 열이 지표 색을 가르는 성질(구역, 물 여부·깊음, 물가)이 서로 다른가.
        private bool TopToneSplits(int cu, int cv)
        {
            int first = -1;
            for (int i = 0; i < _refine; i++)
            {
                for (int j = 0; j < _refine; j++)
                {
                    int u = (cu * _refine) + i;
                    int v = (cv * _refine) + j;
                    int depth = WaterDepthAt(u, v);
                    int tone = ((int)ZoneAt(u, v) << 3) | (depth > 2 ? 4 : depth > 0 ? 2 : 0) | (IsShoreAt(u, v) ? 1 : 0);
                    if (first < 0)
                    {
                        first = tone;
                    }
                    else if (tone != first)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // 큰 열 (cu, cv) 의 세분화 후보 행 범위(큰 칸 높이). 네 하위 열의 세밀 높이(필터 포함)와 큰 높이가 만드는 범위 + 1칸 여유. 열마다 한 번만 계산한다.
        private void SkinBandOf(int cu, int cv, out int low, out int high)
        {
            _skinBand ??= new int[_coarseWidth * _coarseWidth];
            int index = (cu * _coarseWidth) + cv;
            int packed = _skinBand[index];
            if (packed == 0)
            {
                int top = CoarseHeight(cu, cv);
                int lowFine = (top - 1) * _refine;
                int highFine = top * _refine;
                for (int i = 0; i < _refine; i++)
                {
                    for (int j = 0; j < _refine; j++)
                    {
                        int h = FilteredHeightAt((cu * _refine) + i, (cv * _refine) + j);
                        lowFine = Math.Min(lowFine, h);
                        highFine = Math.Max(highFine, h);
                    }
                }

                int lowRow = Math.Max(0, (lowFine / _refine) - 1);
                int highRow = (highFine / _refine) + 1;
                packed = (lowRow + 1) | ((highRow + 1) << 16);
                _skinBand[index] = packed;
            }

            low = (packed & 0xFFFF) - 1;
            high = (packed >> 16) - 1;
        }

        // PROVISIONAL(확정 아님): 지표 아래 이만큼 깊으면 본체로 본다 / 덩어리가 이 칸 수를 넘으면 본체로 본다.
        private const int AnchorDepth = 2;
        private const int OrphanMaxCells = 64;

        [ThreadStatic]
        private static List<Int3> _orphanVisited;

        [ThreadStatic]
        private static Stack<Int3> _orphanStack;

        private int GroundDepthOf(Int3 worldCell)
        {
            Int3 source = SlotCellMapper.WorldCellToSourceCell(_placement, worldCell, _terrain.SlotSize);
            return _terrain.DepthOf(source) - _terrain.ReliefAt(source);
        }

        // 이 고체 칸이 속한 덩어리가 본체에 닿지 않고 OrphanMaxCells 보다 작게 끝나면 고립이다. 덩어리마다 결과가 같다(시작 칸과 무관).
        private bool IsOrphan(Int3 start)
        {
            if (!_terrain.Contains(start) || GroundDepthOf(start) >= AnchorDepth)
            {
                return false;
            }

            List<Int3> visited = _orphanVisited ??= new List<Int3>(OrphanMaxCells + 8);
            Stack<Int3> stack = _orphanStack ??= new Stack<Int3>(OrphanMaxCells + 8);
            visited.Clear();
            stack.Clear();
            visited.Add(start);
            stack.Push(start);
            while (stack.Count > 0)
            {
                Int3 cell = stack.Pop();
                for (int d = 0; d < 6; d++)
                {
                    var next = new Int3(
                        cell.X + (d == 0 ? 1 : d == 1 ? -1 : 0),
                        cell.Y + (d == 2 ? 1 : d == 3 ? -1 : 0),
                        cell.Z + (d == 4 ? 1 : d == 5 ? -1 : 0));
                    if (visited.Contains(next) || !_terrain.IsSolidInWorld(_placement, next))
                    {
                        continue;
                    }

                    if (!_terrain.Contains(next) || GroundDepthOf(next) >= AnchorDepth || visited.Count >= OrphanMaxCells)
                    {
                        return false;
                    }

                    visited.Add(next);
                    stack.Push(next);
                }
            }

            return true;
        }

        /// <summary>월드 칸이 지면(원본 지형이 정한 겉)보다 몇 칸 깊은가. 0 이상이면 땅속(고체 또는 굴), 음수면 지면 위 공기. 상자 밖은 -1.</summary>
        public int DepthBelowGround(Int3 worldCell)
        {
            if (!_terrain.Contains(worldCell))
            {
                return -1;
            }

            Int3 source = SlotCellMapper.WorldCellToSourceCell(_placement, worldCell, _terrain.SlotSize);
            return _terrain.DepthOf(source) - _terrain.ReliefAt(source);
        }

        /// <summary>월드 칸의 원본 칸(군계 조회용). 상자 안 칸만.</summary>
        public Int3 SourceCellOfWorld(Int3 worldCell)
        {
            return SlotCellMapper.WorldCellToSourceCell(_placement, worldCell, _terrain.SlotSize);
        }

        /// <summary>면 좌표(큰 칸 단위) → 월드 칸.</summary>
        public Int3 FaceCellToWorldCell(Int3 faceCoarseCell)
        {
            return _frame.ToWorldCell(faceCoarseCell);
        }

        /// <summary>월드 칸 → 면 좌표(큰 칸 단위).</summary>
        public Int3 WorldCellToFaceCell(Int3 worldCell)
        {
            return _frame.ToFaceCell(worldCell);
        }

        /// <summary>호수 바닥을 파내는 최대 칸 수(렌더 전용). PROVISIONAL(확정 아님): 시험 수치.</summary>
        public const int LakeCarveMaxCells = 3;

        private byte[] _lakeCarve;

        /// <summary>
        /// 큰 열 (cu, cv) 의 호수 바닥 파기 칸 수(0 = 안 판다). 수심이 깊을수록 더 파며, 징검돌·모서리 둥근 띠·마른 땅은 0 이다.
        /// 화면(렌더)만 파고 충돌은 원래 수면에 둬서, 몸이 물 위에 뜬 채 다니게 한다.
        /// </summary>
        public int LakeCarveAt(int cu, int cv)
        {
            if ((uint)cu >= _coarseWidth || (uint)cv >= _coarseWidth)
            {
                return 0;
            }

            _lakeCarve ??= new byte[_coarseWidth * _coarseWidth];
            int index = (cu * _coarseWidth) + cv;
            if (_lakeCarve[index] != 0)
            {
                return _lakeCarve[index] - 1;
            }

            // 안 파는 칸(마른 땅·물가·징검돌·모서리 띠)에서 멀어질수록 한 칸씩 깊어져(최대 LakeCarveMaxCells), 어디서든 벽이 한 칸을 넘지 않는다.
            int carve = LakeBaseCarve(cu, cv);
            for (int ring = 1; ring < carve; ring++)
            {
                if (HasNoCarveOnRing(cu, cv, ring))
                {
                    carve = ring;
                    break;
                }
            }

            _lakeCarve[index] = (byte)(carve + 1);
            return carve;
        }

        private int LakeBaseCarve(int cu, int cv)
        {
            if ((uint)cu >= _coarseWidth || (uint)cv >= _coarseWidth)
            {
                return 0;
            }

            int u = cu * _refine;
            int v = cv * _refine;
            int depth = WaterDepthAt(u, v);
            if (depth <= 0 || IsInEdgeBand(u + 0.5f, v + 0.5f) || _terrain.IsCausewayStoneAt(SourceColumn(u, v)))
            {
                return 0;
            }

            // 수심 값은 노이즈로 들쭉날쭉해(등고선이 기둥 줄이 된다, 2026-12-19) 쓰지 않는다. 깊이는 파지 않는 칸까지의 거리로만 정한다.
            return LakeCarveMaxCells;
        }

        // 가운데 (cu, cv) 둘레 ring 칸 거리(체비쇼프)에 안 파는 칸이 있는가.
        private bool HasNoCarveOnRing(int cu, int cv, int ring)
        {
            for (int du = -ring; du <= ring; du++)
            {
                for (int dv = -ring; dv <= ring; dv++)
                {
                    if ((Math.Abs(du) == ring || Math.Abs(dv) == ring) && LakeBaseCarve(cu + du, cv + dv) == 0)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// 월드 칸이 호수 바닥 파기로 비워지는 물 칸인가(이 면 담당 칸만). 맨 위 칸은 원래 수면 높이이고 물 면이 그 윗면에 얹힌다.
        /// <paramref name="isSurface"/> 는 그 맨 위 칸인지.
        /// </summary>
        public bool IsLakeCarvedCell(Int3 worldCell, out bool isSurface)
        {
            isSurface = false;
            Int3 face = _frame.ToFaceCell(worldCell);
            if ((uint)face.X >= _coarseWidth || (uint)face.Z >= _coarseWidth || face.Y < 0)
            {
                return false;
            }

            int carve = LakeCarveAt(face.X, face.Z);
            if (carve == 0 || !VoxelRegion.OwnerNormal(worldCell, _coarseWidth).Equals(_faceNormal))
            {
                return false;
            }

            int top = CoarseHeight(face.X, face.Z) - 1;
            if (face.Y > top || face.Y <= top - carve)
            {
                return false;
            }

            isSurface = face.Y == top;
            return true;
        }

        /// <summary>이 면의 굴 입구 월드 칸(이 면에 속한 것만).</summary>
        public Int3[] MouthWorldCells()
        {
            return (_mouthCells ??= BuildMouthCells());
        }

        private bool CoarseSolid(int u, int h, int v)
        {
            if ((uint)u >= _coarseWidth || (uint)h >= _terrain.WorldSize + _terrain.MaxProtrusion || (uint)v >= _coarseWidth)
            {
                return false;
            }

            CoarseProbeCount++;
            return _terrain.IsSolidInWorld(_placement, _frame.ToWorldCell(new Int3(u, h, v)));
        }

        /// <summary>열 높이를 구하려고 지형을 읽은 칸 수(진단·테스트용).</summary>
        public long CoarseProbeCount { get; private set; }

        private int CoarseHeight(int u, int v)
        {
            int cu = u < 0 ? 0 : u >= _coarseWidth ? _coarseWidth - 1 : u;
            int cv = v < 0 ? 0 : v >= _coarseWidth ? _coarseWidth - 1 : v;
            int index = (cu * _coarseWidth) + cv;
            int cached = _heights[index];
            if (cached != 0)
            {
                return cached - 1;
            }

            int height = TopSolidAbove(cu, cv);
            if (height == 0)
            {
                for (int h = _coarseWidth - 1; h >= 0; h--)
                {
                    if (CoarseSolid(cu, h, cv))
                    {
                        height = h + 1;
                        break;
                    }
                }
            }

            _heights[index] = height + 1;
            return height;
        }

        // 큐브 겉 위(h >= 월드 크기)의 가장 높은 고체 칸 + 1, 없으면 0.
        // 그 구간은 열이 큐브 겉의 같은 점으로 투영되어 지면 깊이가 모두 같고 칸 깊이만 높이에 따라 줄어든다.
        // 그래서 고체 여부가 아래쪽부터 이어진 구간(아래 = 고체, 위 = 공기)이라 이분 탐색으로 경계를 찾는다.
        // 위에서 한 칸씩 훑는 것과 결과가 같다(DetailSurfaceColumnScanTests 가 전수 비교한다).
        private int TopSolidAbove(int u, int v)
        {
            int low = _coarseWidth;
            int high = _coarseMaxHeight - 1;
            if (low > high || !CoarseSolid(u, low, v))
            {
                return 0;
            }

            while (low < high)
            {
                int mid = (low + high + 1) >> 1;
                if (CoarseSolid(u, mid, v))
                {
                    low = mid;
                }
                else
                {
                    high = mid - 1;
                }
            }

            return low + 1;
        }

        private int FineHeightAt(int u, int v)
        {
            int index = (u * Width) + v;
            int cached = _fineHeights[index];
            if (cached != 0)
            {
                return cached - 1;
            }

            int height = FineHeight(u, v);
            _fineHeights[index] = height + 1;
            return height;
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
