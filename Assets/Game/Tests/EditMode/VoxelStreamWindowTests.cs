using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>복셀 구획 스트리밍 창: 플레이어 둘레의 구획만, 담당 면 기준으로, 가까운 순서로 고른다.</summary>
    public class VoxelStreamWindowTests
    {
        private const int World = 64;
        private const int Chunk = 16;

        private static readonly Int3[] Normals =
        {
            new Int3(1, 0, 0), new Int3(-1, 0, 0), new Int3(0, 1, 0), new Int3(0, -1, 0), new Int3(0, 0, 1), new Int3(0, 0, -1),
        };

        [Test]
        public void OwnerIntersectsBox_MatchesBruteForceOverCells()
        {
            var rng = new System.Random(7);
            for (int n = 0; n < 400; n++)
            {
                var min = new Int3(rng.Next(0, 60), rng.Next(0, 60), rng.Next(0, 60));
                var max = new Int3(min.X + rng.Next(0, 12), min.Y + rng.Next(0, 12), min.Z + rng.Next(0, 12));
                foreach (Int3 normal in Normals)
                {
                    bool expected = false;
                    for (int x = min.X; x <= max.X && !expected; x++)
                    {
                        for (int y = min.Y; y <= max.Y && !expected; y++)
                        {
                            for (int z = min.Z; z <= max.Z; z++)
                            {
                                if (VoxelRegion.OwnerNormal(new Int3(x, y, z), World).Equals(normal))
                                {
                                    expected = true;
                                    break;
                                }
                            }
                        }
                    }

                    Assert.AreEqual(expected, VoxelStreamWindow.OwnerIntersectsBox(normal, min, max, World), $"{min} {max} {normal}");
                }
            }
        }

        [Test]
        public void Select_IncludesChunkWithFocus_AndExcludesFarChunks()
        {
            var keys = new List<Int3>();
            VoxelStreamWindow.Select(32f, 63f, 32f, 20f, Chunk, World, new Int3(0, 1, 0), keys);
            Assert.IsTrue(keys.Contains(new Int3(2, 3, 2)));
            foreach (Int3 k in keys)
            {
                Assert.LessOrEqual(System.Math.Abs(k.X - 2), 2);
                Assert.LessOrEqual(System.Math.Abs(k.Z - 2), 2);
            }

            Assert.IsFalse(keys.Contains(new Int3(0, 0, 0)));
        }

        [Test]
        public void Select_IsSortedNearestFirst()
        {
            var keys = new List<Int3>();
            VoxelStreamWindow.Select(10f, 63f, 10f, 40f, Chunk, World, new Int3(0, 1, 0), keys);
            float last = -1f;
            foreach (Int3 k in keys)
            {
                float dx = ((k.X * Chunk) + 7.5f) - 10f;
                float dy = ((k.Y * Chunk) + 7.5f) - 63f;
                float dz = ((k.Z * Chunk) + 7.5f) - 10f;
                float d = (dx * dx) + (dy * dy) + (dz * dz);
                Assert.GreaterOrEqual(d + 0.001f, last);
                last = d;
            }
        }

        [Test]
        public void Select_StaysInsideCube()
        {
            var keys = new List<Int3>();
            VoxelStreamWindow.Select(2f, 2f, 2f, 60f, Chunk, World, new Int3(1, 0, 0), keys);
            foreach (Int3 k in keys)
            {
                Assert.GreaterOrEqual(k.X, 0);
                Assert.GreaterOrEqual(k.Y, 0);
                Assert.GreaterOrEqual(k.Z, 0);
                Assert.LessOrEqual(k.X, 3);
                Assert.LessOrEqual(k.Y, 3);
                Assert.LessOrEqual(k.Z, 3);
            }
        }

        [Test]
        public void Select_SixOwnersTogetherCoverWholeWindow()
        {
            var all = new HashSet<Int3>();
            foreach (Int3 normal in Normals)
            {
                var keys = new List<Int3>();
                VoxelStreamWindow.Select(30f, 40f, 20f, 200f, Chunk, World, normal, keys);
                all.UnionWith(keys);
            }

            Assert.AreEqual(4 * 4 * 4, all.Count);
        }

        [Test]
        public void Select_NeverReturnsChunkWithoutOwnedCells()
        {
            var keys = new List<Int3>();
            VoxelStreamWindow.Select(32f, 32f, 32f, 200f, Chunk, World, new Int3(1, 0, 0), keys);
            foreach (Int3 k in keys)
            {
                var min = new Int3(k.X * Chunk, k.Y * Chunk, k.Z * Chunk);
                var max = new Int3(min.X + Chunk - 1, min.Y + Chunk - 1, min.Z + Chunk - 1);
                Assert.IsTrue(VoxelStreamWindow.OwnerIntersectsBox(new Int3(1, 0, 0), min, max, World));
            }
        }

        [Test]
        public void Select_WithProtrusion_AddsChunksBeyondBoxOnlyOnOwnerSide_UpToLimit()
        {
            // 상자 밖으로 솟은 능선·산(최대 돌출 칸 수)도 담당 면이 만든다. 반대편(상자 안쪽)이나 한계 밖은 만들지 않는다.
            const int Protrusion = 20;
            var keys = new List<Int3>();
            VoxelStreamWindow.Select(30f, 62f, 30f, 40f, Chunk, World, new Int3(0, 1, 0), keys, Protrusion);
            bool beyond = false;
            foreach (Int3 k in keys)
            {
                beyond |= k.Y > ((World - 1) / Chunk);
                Assert.LessOrEqual(k.Y * Chunk, World - 1 + Protrusion, "돌출 한계를 넘는 구획은 없어야 한다");
            }

            Assert.IsTrue(beyond, "상자 밖(위) 구획이 포함되어야 한다");

            var minus = new List<Int3>();
            VoxelStreamWindow.Select(30f, 62f, 30f, 40f, Chunk, World, new Int3(0, -1, 0), minus, Protrusion);
            foreach (Int3 k in minus)
            {
                Assert.LessOrEqual(k.Y, (World - 1) / Chunk, "다른 면은 이쪽 위 구획을 가지지 않는다");
            }
        }

        [Test]
        public void Select_WithZeroProtrusion_EqualsOldBehaviour()
        {
            var a = new List<Int3>();
            var b = new List<Int3>();
            VoxelStreamWindow.Select(30f, 40f, 20f, 60f, Chunk, World, new Int3(1, 0, 0), a);
            VoxelStreamWindow.Select(30f, 40f, 20f, 60f, Chunk, World, new Int3(1, 0, 0), b, 0);
            CollectionAssert.AreEqual(a, b);
        }
    }
}
