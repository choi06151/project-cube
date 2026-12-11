using System;

namespace CUBE.Combat
{
    /// <summary>
    /// 평지 싸움터에 세운 블록(벽·기둥·턱)의 높이 지도. 지형처럼 칸마다 윗면 높이 하나만 갖고, 바닥은 0 이다.
    /// 몸은 원으로 보고 막힌 칸 밖으로 밀어내므로 벽을 비스듬히 걸으면 벽을 따라 미끄러진다.
    /// </summary>
    public sealed class ArenaBlocks
    {
        // 구석에 낀 몸을 두 벽에서 번갈아 밀어내는 횟수.
        private const int PushOutPasses = 4;
        private const float Skin = 0.0005f;

        private readonly float[] _heights;

        /// <param name="minX">칸이 시작하는 x.</param>
        /// <param name="minZ">칸이 시작하는 z.</param>
        /// <param name="cellSize">한 칸의 크기이자 높이 한 단.</param>
        public ArenaBlocks(float minX, float minZ, int columns, int rows, float cellSize)
        {
            if (columns < 1 || rows < 1 || cellSize <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(columns));
            }

            MinX = minX;
            MinZ = minZ;
            Columns = columns;
            Rows = rows;
            CellSize = cellSize;
            _heights = new float[columns * rows];
        }

        public float MinX { get; }

        public float MinZ { get; }

        public int Columns { get; }

        public int Rows { get; }

        public float CellSize { get; }

        /// <summary>칸의 윗면 높이. 범위 밖은 바닥(0)이다.</summary>
        public float HeightOf(int column, int row)
        {
            return column < 0 || row < 0 || column >= Columns || row >= Rows ? 0f : _heights[(row * Columns) + column];
        }

        /// <summary>그 자리의 윗면 높이.</summary>
        public float HeightAt(CombatVector point) => HeightOf(ColumnOf(point.X), RowOf(point.Z));

        /// <summary>상자 안에 가운데가 들어오는 칸을 <paramref name="top"/> 높이(한 단 단위로 반올림)까지 올린다. 겹치면 높은 쪽이 남는다.</summary>
        public void Raise(CombatVector min, CombatVector max, float top)
        {
            float height = (float)Math.Round(top / CellSize) * CellSize;
            for (int row = 0; row < Rows; row++)
            {
                float z = MinZ + ((row + 0.5f) * CellSize);
                for (int column = 0; column < Columns; column++)
                {
                    float x = MinX + ((column + 0.5f) * CellSize);
                    if (x > min.X && x < max.X && z > min.Z && z < max.Z)
                    {
                        int index = (row * Columns) + column;
                        _heights[index] = Math.Max(_heights[index], height);
                    }
                }
            }
        }

        /// <summary>반지름 <paramref name="radius"/> 인 몸이 <paramref name="reach"/> 보다 높은 칸에 걸리지 않는가.</summary>
        public bool IsOpen(CombatVector point, float radius, float reach)
        {
            return !TryFindDeepest(point, radius - Skin, reach, out _, out _);
        }

        /// <summary>몸이 <paramref name="from"/> 에서 <paramref name="to"/> 로 갈 때 실제로 닿는 자리. <paramref name="reach"/> 이하의 칸은 넘어간다.</summary>
        public CombatVector Slide(CombatVector from, CombatVector to, float radius, float reach)
        {
            CombatVector travel = to - from;
            int steps = 1 + (int)(travel.Length / (Math.Min(CellSize, radius) * 0.5f));
            CombatVector step = travel * (1f / steps);
            CombatVector position = from;
            for (int i = 0; i < steps; i++)
            {
                position = PushOut(position + step, radius, reach);
            }

            return position;
        }

        /// <summary>몸 아래에서 가장 높은 윗면. <paramref name="reach"/> 보다 높은 칸은 옆에 선 벽이라 세지 않는다.</summary>
        public float FloorUnder(CombatVector point, float radius, float reach)
        {
            float floor = 0f;
            for (int row = RowOf(point.Z - radius); row <= RowOf(point.Z + radius); row++)
            {
                for (int column = ColumnOf(point.X - radius); column <= ColumnOf(point.X + radius); column++)
                {
                    float height = HeightOf(column, row);
                    if (height > floor && height <= reach + Skin && Offset(point, column, row).Length < radius)
                    {
                        floor = height;
                    }
                }
            }

            return floor;
        }

        /// <summary>막힌 자리면 가장 가까운 빈 자리를, 아니면 그대로 돌려준다.</summary>
        public CombatVector NearestOpen(CombatVector point, float radius, float reach)
        {
            if (IsOpen(point, radius, reach))
            {
                return point;
            }

            int farthest = Math.Max(Columns, Rows) * 2;
            for (int ring = 1; ring <= farthest; ring++)
            {
                float distance = ring * CellSize * 0.5f;
                int directions = 8 * ring;
                for (int i = 0; i < directions; i++)
                {
                    double angle = i * Math.PI * 2.0 / directions;
                    CombatVector candidate = point + (new CombatVector((float)Math.Cos(angle), (float)Math.Sin(angle)) * distance);
                    if (IsOpen(candidate, radius, reach))
                    {
                        return candidate;
                    }
                }
            }

            return point;
        }

        /// <summary>높이 <paramref name="altitude"/> 로 날아가는 것이 두 점 사이에서 블록에 막히는가.</summary>
        public bool BlocksFlight(CombatVector from, CombatVector to, float altitude)
        {
            CombatVector travel = to - from;
            int steps = 1 + (int)(travel.Length / (CellSize * 0.25f));
            for (int i = 0; i <= steps; i++)
            {
                if (HeightAt(from + (travel * (i / (float)steps))) > altitude)
                {
                    return true;
                }
            }

            return false;
        }

        private int ColumnOf(float x) => (int)Math.Floor((x - MinX) / CellSize);

        private int RowOf(float z) => (int)Math.Floor((z - MinZ) / CellSize);

        // 칸에서 가장 가까운 점 → 몸 가운데. 가운데가 칸 안이면 0 이다.
        private CombatVector Offset(CombatVector point, int column, int row)
        {
            float left = MinX + (column * CellSize);
            float bottom = MinZ + (row * CellSize);
            return new CombatVector(
                point.X - Math.Max(left, Math.Min(left + CellSize, point.X)),
                point.Z - Math.Max(bottom, Math.Min(bottom + CellSize, point.Z)));
        }

        // 가장 깊이 파고든 칸부터 밀어내야 평평한 벽의 칸 이음매에서 모서리에 튕기지 않는다.
        private bool TryFindDeepest(CombatVector point, float radius, float reach, out CombatVector offset, out bool inside)
        {
            offset = default;
            inside = false;
            float nearest = radius;
            bool found = false;
            for (int row = RowOf(point.Z - radius); row <= RowOf(point.Z + radius); row++)
            {
                for (int column = ColumnOf(point.X - radius); column <= ColumnOf(point.X + radius); column++)
                {
                    if (HeightOf(column, row) <= reach + Skin)
                    {
                        continue;
                    }

                    CombatVector away = Offset(point, column, row);
                    float distance = away.Length;
                    if (distance < nearest)
                    {
                        nearest = distance;
                        offset = away;
                        inside = distance <= 0f;
                        found = true;
                    }
                }
            }

            return found;
        }

        private CombatVector PushOut(CombatVector point, float radius, float reach)
        {
            for (int pass = 0; pass < PushOutPasses; pass++)
            {
                if (!TryFindDeepest(point, radius, reach, out CombatVector offset, out bool inside))
                {
                    return point;
                }

                if (inside)
                {
                    return NearestOpen(point, radius, reach);
                }

                point += offset.Normalized * (radius - offset.Length);
            }

            return point;
        }
    }
}
