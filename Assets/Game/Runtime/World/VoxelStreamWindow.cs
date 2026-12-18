using System;
using System.Collections.Generic;

namespace CUBE.World
{
    /// <summary>
    /// 복셀 구획 스트리밍 창(순수 계산): 플레이어(큐브 칸 좌표) 둘레 반경 안에서, 한 면이 담당하는 구획 키만 가까운 순서로 고른다.
    /// 구획 키는 칸 좌표를 구획 한 변 칸 수로 나눈 값이다.
    /// </summary>
    public static class VoxelStreamWindow
    {
        /// <summary>칸 상자 안에 <paramref name="normal"/> 면이 담당하는 칸이 하나라도 있는가(<see cref="VoxelRegion.OwnerNormal"/> 규칙과 같다).</summary>
        public static bool OwnerIntersectsBox(Int3 normal, Int3 min, Int3 max, int worldSize)
        {
            // 담당 면이 되기 가장 쉬운 칸: 그 축은 바깥 끝, 나머지 두 축은 중심에 가장 가까운 칸.
            int x = Pick(normal.X, min.X, max.X, worldSize);
            int y = Pick(normal.Y, min.Y, max.Y, worldSize);
            int z = Pick(normal.Z, min.Z, max.Z, worldSize);
            return VoxelRegion.OwnerNormal(new Int3(x, y, z), worldSize).Equals(normal);
        }

        private static int Pick(int sign, int min, int max, int worldSize)
        {
            if (sign > 0)
            {
                return max;
            }

            if (sign < 0)
            {
                return min;
            }

            int mid2 = worldSize - 1;
            // 2*c - mid2 의 절댓값이 가장 작은 c.
            int center = mid2 / 2;
            if (center < min)
            {
                return min;
            }

            return center > max ? max : center;
        }

        /// <summary>
        /// 초점(칸 좌표) 반경 안에 들고 큐브 안에 있으며 <paramref name="owner"/> 면이 담당하는 칸이 있는 구획 키를 가까운 순서로 <paramref name="output"/> 에 더한다.
        /// </summary>
        /// <param name="protrusion">상자 밖으로 솟은 능선·산을 위해 상자 밖 이 칸 수까지의 구획도 고른다(0 이면 상자 안만). 담당 면 판정은 같은 규칙이라 바깥쪽 담당 면만 가진다.</param>
        public static int Select(float focusX, float focusY, float focusZ, float radius, int chunkCells, int worldSize, Int3 owner, List<Int3> output, int protrusion = 0)
        {
            if (output == null)
            {
                throw new ArgumentNullException(nameof(output));
            }

            int before = output.Count;
            int first = protrusion > 0 ? (int)Math.Floor(-protrusion / (double)chunkCells) : 0;
            int last = (worldSize - 1 + protrusion) / chunkCells;
            int x0 = Math.Max(first, (int)Math.Floor((focusX - radius) / chunkCells));
            int x1 = Math.Min(last, (int)Math.Floor((focusX + radius) / chunkCells));
            int y0 = Math.Max(first, (int)Math.Floor((focusY - radius) / chunkCells));
            int y1 = Math.Min(last, (int)Math.Floor((focusY + radius) / chunkCells));
            int z0 = Math.Max(first, (int)Math.Floor((focusZ - radius) / chunkCells));
            int z1 = Math.Min(last, (int)Math.Floor((focusZ + radius) / chunkCells));
            var found = new List<(float Distance, Int3 Key)>();
            for (int x = x0; x <= x1; x++)
            {
                for (int y = y0; y <= y1; y++)
                {
                    for (int z = z0; z <= z1; z++)
                    {
                        var min = new Int3(x * chunkCells, y * chunkCells, z * chunkCells);
                        int hi = worldSize - 1 + protrusion;
                        var max = new Int3(Math.Min(hi, min.X + chunkCells - 1), Math.Min(hi, min.Y + chunkCells - 1), Math.Min(hi, min.Z + chunkCells - 1));
                        // 구획 상자에서 초점까지의 가장 가까운 거리가 반경 안이어야 한다.
                        float dx = Gap(focusX, min.X, max.X + 1);
                        float dy = Gap(focusY, min.Y, max.Y + 1);
                        float dz = Gap(focusZ, min.Z, max.Z + 1);
                        if ((dx * dx) + (dy * dy) + (dz * dz) > radius * radius)
                        {
                            continue;
                        }

                        if (!OwnerIntersectsBox(owner, min, max, worldSize))
                        {
                            continue;
                        }

                        float cx = min.X + (chunkCells * 0.5f) - focusX;
                        float cy = min.Y + (chunkCells * 0.5f) - focusY;
                        float cz = min.Z + (chunkCells * 0.5f) - focusZ;
                        found.Add(((cx * cx) + (cy * cy) + (cz * cz), new Int3(x, y, z)));
                    }
                }
            }

            found.Sort((a, b) => a.Distance.CompareTo(b.Distance));
            foreach ((float _, Int3 key) in found)
            {
                output.Add(key);
            }

            return output.Count - before;
        }

        private static float Gap(float value, float low, float high)
        {
            if (value < low)
            {
                return low - value;
            }

            return value > high ? value - high : 0f;
        }
    }
}
