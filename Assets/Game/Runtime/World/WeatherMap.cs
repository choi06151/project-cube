using System;

namespace CUBE.World
{
    /// <summary>
    /// 시드 기반으로 3×3×3 월드 격자 위치에 공통 날씨 4종을 뭉쳐서(군집) 고정 배정한다.
    /// 층을 회전해도 날씨는 월드 좌표에 그대로 남는다(PRD 확정).
    /// </summary>
    public sealed class WeatherMap
    {
        // PROVISIONAL(확정 아님): 26개 바깥 월드 셀의 날씨 분포(맑음 11, 비 6, 바람 폭풍 5, 번개 폭풍 4).
        private const int ClearCount = 11;
        private const int RainCount = 6;
        private const int WindCount = 5;
        private const int LightningCount = 4;
        private const int MaxClusterAttempts = 200;

        private readonly WeatherKind[] _cellWeathers;

        private WeatherMap(int seed, WeatherKind[] cellWeathers)
        {
            Seed = seed;
            _cellWeathers = cellWeathers;
        }

        /// <summary>이 날씨 배치를 만든 월드 시드.</summary>
        public int Seed { get; }

        /// <summary>
        /// 시드로 27개 월드 격자 셀의 고정 날씨를 생성한다.
        /// 비·바람 폭풍·번개 폭풍은 각각 면으로 맞닿은 한 덩어리로 뭉쳐 놓이고(디렉터 결정 2026-12-15), 덩어리 위치와 모양은 시드로 정해진다.
        /// </summary>
        public static WeatherMap ForSeed(int seed)
        {
            uint state = (uint)seed ^ 0xA24BAED5u;
            if (state == 0u)
            {
                state = 0x7F4A7C15u;
            }

            for (int attempt = 0; attempt < MaxClusterAttempts; attempt++)
            {
                state = NextUint(state);
                if (TryGrowClusters(ref state, out WeatherKind[] grown))
                {
                    return new WeatherMap(seed, grown);
                }
            }

            // 덩어리가 어느 시도에서도 안 만들어지면(실제로는 일어나지 않는다) 번호순으로 채워 항상 같은 결과를 낸다.
            var fallback = new WeatherKind[CubePlacement.SlotCount];
            int cursor = 0;
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                if (id == CubePlacement.CoreSlotId)
                {
                    continue;
                }

                fallback[id] = cursor < ClearCount
                    ? WeatherKind.Clear
                    : cursor < ClearCount + RainCount
                        ? WeatherKind.Rain
                        : cursor < ClearCount + RainCount + WindCount
                            ? WeatherKind.WindStorm
                            : WeatherKind.LightningStorm;
                cursor++;
            }

            return new WeatherMap(seed, fallback);
        }

        // 날씨 종류마다 씨앗 셀 하나를 잡고 맞닿은 빈 셀로 목표 개수까지 키운다. 막혀서 못 채우면 false(다른 난수로 다시 시도).
        private static bool TryGrowClusters(ref uint state, out WeatherKind[] weathers)
        {
            weathers = new WeatherKind[CubePlacement.SlotCount];
            var claimed = new bool[CubePlacement.SlotCount];
            claimed[CubePlacement.CoreSlotId] = true;

            WeatherKind[] kinds = { WeatherKind.Rain, WeatherKind.WindStorm, WeatherKind.LightningStorm };
            int[] sizes = { RainCount, WindCount, LightningCount };
            for (int i = kinds.Length - 1; i > 0; i--)
            {
                state = NextUint(state);
                int j = (int)(state % (uint)(i + 1));
                (kinds[i], kinds[j]) = (kinds[j], kinds[i]);
                (sizes[i], sizes[j]) = (sizes[j], sizes[i]);
            }

            for (int k = 0; k < kinds.Length; k++)
            {
                var free = new System.Collections.Generic.List<int>();
                for (int id = 0; id < CubePlacement.SlotCount; id++)
                {
                    if (!claimed[id])
                    {
                        free.Add(id);
                    }
                }

                state = NextUint(state);
                int first = free[(int)(state % (uint)free.Count)];
                var region = new System.Collections.Generic.List<int> { first };
                claimed[first] = true;
                weathers[first] = kinds[k];

                while (region.Count < sizes[k])
                {
                    var frontier = new System.Collections.Generic.List<int>();
                    foreach (int member in region)
                    {
                        AddFreeNeighbors(member, claimed, frontier);
                    }

                    if (frontier.Count == 0)
                    {
                        return false;
                    }

                    // 둥글게: 이미 덩어리에 가장 많이 맞닿은 후보만 남기고 그중에서 시드로 고른다(디렉터 결정 2026-12-15, 직선·가지 방지).
                    int best = -1;
                    var bestCells = new System.Collections.Generic.List<int>();
                    foreach (int candidate in frontier)
                    {
                        int touching = CountTouching(candidate, region);
                        if (touching > best)
                        {
                            best = touching;
                            bestCells.Clear();
                        }

                        if (touching == best)
                        {
                            bestCells.Add(candidate);
                        }
                    }

                    state = NextUint(state);
                    int next = bestCells[(int)(state % (uint)bestCells.Count)];
                    claimed[next] = true;
                    weathers[next] = kinds[k];
                    region.Add(next);
                }

                // 직선·가지 모양이면 버리고 다른 난수로 다시 한다(맞닿은 짝이 셀 수 이상이어야 2×2 고리가 있다).
                int pairs = 0;
                foreach (int member in region)
                {
                    pairs += CountTouching(member, region);
                }

                if (pairs / 2 < region.Count)
                {
                    return false;
                }
            }

            return true;
        }

        // ?꾨낫 ????대? ?⑹뼱由ъ뿉 ?랁븳 ?怨?硫댁쑝濡?留욌떯? 媛쒖닔.
        private static int CountTouching(int id, System.Collections.Generic.List<int> region)
        {
            Int3 cell = CubePlacement.OriginalPositionOf(id);
            int count = 0;
            foreach (int member in region)
            {
                Int3 other = CubePlacement.OriginalPositionOf(member);
                if (Math.Abs(cell.X - other.X) + Math.Abs(cell.Y - other.Y) + Math.Abs(cell.Z - other.Z) == 1)
                {
                    count++;
                }
            }

            return count;
        }

        private static void AddFreeNeighbors(int id, bool[] claimed, System.Collections.Generic.List<int> frontier)
        {
            Int3 cell = CubePlacement.OriginalPositionOf(id);
            int max = CubePlacement.AxisLength - 1;
            for (int axis = 0; axis < 3; axis++)
            {
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    int x = cell.X + (axis == 0 ? sign : 0);
                    int y = cell.Y + (axis == 1 ? sign : 0);
                    int z = cell.Z + (axis == 2 ? sign : 0);
                    if (x < 0 || y < 0 || z < 0 || x > max || y > max || z > max)
                    {
                        continue;
                    }

                    int neighbor = CubePlacement.IdOf(new Int3(x, y, z));
                    if (!claimed[neighbor] && !frontier.Contains(neighbor))
                    {
                        frontier.Add(neighbor);
                    }
                }
            }
        }

        /// <summary>월드 격자 위치(0..2)의 고정 날씨를 돌려준다.</summary>
        public WeatherKind AtWorldCell(Int3 worldGridCell)
        {
            int max = CubePlacement.AxisLength - 1;
            int x = Math.Max(0, Math.Min(max, worldGridCell.X));
            int y = Math.Max(0, Math.Min(max, worldGridCell.Y));
            int z = Math.Max(0, Math.Min(max, worldGridCell.Z));
            return _cellWeathers[CubePlacement.IdOf(new Int3(x, y, z))];
        }

        /// <summary>HUD 표기용 한글 날씨 이름.</summary>
        public static string DisplayName(WeatherKind weather)
        {
            return weather switch
            {
                WeatherKind.Rain => "비",
                WeatherKind.WindStorm => "바람 폭풍",
                WeatherKind.LightningStorm => "번개 폭풍",
                _ => "맑음",
            };
        }

        /// <summary>바람 폭풍 구역의 결정적 수평 바람 단위 벡터(Y=0).</summary>
        public static SurfaceVector3 WindDirectionForSeed(int seed, Int3 worldGridCell)
        {
            uint hash = (uint)seed * 2654435761u;
            hash ^= (uint)(worldGridCell.X * 73856093);
            hash ^= (uint)(worldGridCell.Y * 19349663);
            hash ^= (uint)(worldGridCell.Z * 83492791);
            hash = NextUint(hash);
            double radians = (hash % 3600u) * (Math.PI / 1800.0);
            return new SurfaceVector3((float)Math.Cos(radians), 0f, (float)Math.Sin(radians));
        }

        private static uint NextUint(uint x)
        {
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            return x;
        }
    }
}
