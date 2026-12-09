using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 큰 지형: 시드의 원본 지형에 긴 능선과 그 옆의 골짜기가 있고, 슬롯 경계를 모른 채 지나간다.
    /// </summary>
    public class RidgeTerrainTests
    {
        private const int Slot = 88;
        private static readonly int[] Seeds = { 12345, 1, 777 };

        [Test]
        public void Ridges_AreLong_AndCrossSlotSeams()
        {
            foreach (int seed in Seeds)
            {
                var field = new TerrainField(seed, Slot);
                bool[] high = TopMask(field, elevation => elevation >= Slot / 10);
                int longest = LongestSpan(high, field.WorldSize);
                Assert.That(longest, Is.GreaterThanOrEqualTo(Slot * 3 / 2), $"시드 {seed}: 능선이 슬롯 하나 반보다 짧다");
            }
        }

        [Test]
        public void Valleys_AreLong_AndRunBesideRidges()
        {
            foreach (int seed in Seeds)
            {
                var field = new TerrainField(seed, Slot);
                bool[] low = TopMask(field, elevation => elevation <= -Slot / 20);
                Assert.That(LongestSpan(low, field.WorldSize), Is.GreaterThanOrEqualTo(Slot), $"시드 {seed}: 골짜기가 짧다");

                // 골짜기 칸의 대부분은 슬롯 반 변 안에 능선이 있다.
                bool[] high = TopMask(field, elevation => elevation >= Slot / 10);
                int size = field.WorldSize;
                int valleys = 0;
                int beside = 0;
                for (int x = 0; x < size; x += 4)
                {
                    for (int z = 0; z < size; z += 4)
                    {
                        if (!low[(x * size) + z])
                        {
                            continue;
                        }

                        valleys++;
                        beside += HasWithin(high, size, x, z, Slot / 2) ? 1 : 0;
                    }
                }

                Assert.That(beside / (double)valleys, Is.GreaterThanOrEqualTo(0.7), $"시드 {seed}: 골짜기가 능선 옆에 있지 않다");
            }
        }

        [Test]
        public void Plains_StayWide()
        {
            foreach (int seed in Seeds)
            {
                var field = new TerrainField(seed, Slot);
                bool[] plain = TopMask(field, elevation => Math.Abs(elevation) <= Slot / 22);
                int count = 0;
                foreach (bool cell in plain)
                {
                    count += cell ? 1 : 0;
                }

                Assert.That(count / (double)plain.Length, Is.InRange(0.25, 0.70), $"시드 {seed}: 평지 비율");
            }
        }

        [Test]
        public void Ridges_ContinueOverCubeEdges()
        {
            // 윗면 가장자리 열과 맞닿은 옆면 가장자리 열의 지면 깊이는 모서리 칸에서 같은 값이다.
            var field = new TerrainField(12345, Slot);
            int last = field.WorldSize - 1;
            for (int z = 0; z <= last; z++)
            {
                int fromTop = field.ReliefAt(new Int3(0, last + 1, z));
                int fromSide = field.ReliefAt(new Int3(-1, last, z));
                Assert.AreEqual(fromTop, fromSide, $"z={z}: 모서리 바깥에서 지형이 갈라진다");
            }
        }

        // 윗면 열의 높이(평지 0, 능선 +, 골짜기 -).
        private static bool[] TopMask(TerrainField field, Func<int, bool> predicate)
        {
            int size = field.WorldSize;
            var mask = new bool[size * size];
            for (int x = 0; x < size; x++)
            {
                for (int z = 0; z < size; z++)
                {
                    mask[(x * size) + z] = predicate(field.ElevationAt(new Int3(x, size - 1, z)));
                }
            }

            return mask;
        }

        // 이어진 덩어리 중 x 또는 z 방향으로 가장 길게 뻗은 길이.
        private static int LongestSpan(bool[] mask, int size)
        {
            var visited = new bool[mask.Length];
            var queue = new Queue<int>();
            int longest = 0;
            for (int start = 0; start < mask.Length; start++)
            {
                if (!mask[start] || visited[start])
                {
                    continue;
                }

                visited[start] = true;
                queue.Enqueue(start);
                int minX = size;
                int maxX = 0;
                int minZ = size;
                int maxZ = 0;
                while (queue.Count > 0)
                {
                    int current = queue.Dequeue();
                    int x = current / size;
                    int z = current % size;
                    minX = Math.Min(minX, x);
                    maxX = Math.Max(maxX, x);
                    minZ = Math.Min(minZ, z);
                    maxZ = Math.Max(maxZ, z);
                    for (int d = 0; d < 4; d++)
                    {
                        int nx = x + (d == 0 ? 1 : d == 1 ? -1 : 0);
                        int nz = z + (d == 2 ? 1 : d == 3 ? -1 : 0);
                        int next = (nx * size) + nz;
                        if ((uint)nx < size && (uint)nz < size && mask[next] && !visited[next])
                        {
                            visited[next] = true;
                            queue.Enqueue(next);
                        }
                    }
                }

                longest = Math.Max(longest, Math.Max(maxX - minX, maxZ - minZ) + 1);
            }

            return longest;
        }

        private static bool HasWithin(bool[] mask, int size, int x, int z, int radius)
        {
            for (int dx = -radius; dx <= radius; dx += 2)
            {
                for (int dz = -radius; dz <= radius; dz += 2)
                {
                    int nx = x + dx;
                    int nz = z + dz;
                    if ((uint)nx < size && (uint)nz < size && mask[(nx * size) + nz])
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
