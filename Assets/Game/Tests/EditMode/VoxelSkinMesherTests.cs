using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 굵은 면 + 세분화 면 혼합 메시: 두 패스가 합쳐 경계면(고체↔공기, 하위칸 해상도)을 빠짐없이, 겹침 없이 정확히 한 번씩 덮는다.
    /// 구획을 나눠 호출해도 합집합이 같다(틈·중복 없음).
    /// </summary>
    public class VoxelSkinMesherTests
    {
        // 시험 월드: 굵은 고체는 높이 지도(8x8 열), 일부 열의 윗부분 두 칸은 세분화 칸(하위칸 높이가 열마다 다름).
        private const int Size = 8;
        private static readonly int[,] Heights =
        {
            { 3, 3, 3, 4, 4, 4, 2, 2 },
            { 3, 4, 4, 4, 5, 4, 2, 3 },
            { 3, 4, 5, 5, 5, 4, 3, 3 },
            { 2, 4, 5, 6, 5, 4, 3, 3 },
            { 2, 3, 5, 5, 5, 4, 4, 3 },
            { 2, 3, 4, 4, 4, 4, 4, 4 },
            { 1, 2, 3, 3, 3, 4, 5, 5 },
            { 1, 1, 2, 3, 3, 4, 5, 6 },
        };

        private static bool Coarse(int x, int y, int z)
        {
            if ((uint)x >= Size || (uint)z >= Size || y < 0)
            {
                return false;
            }

            return y < Heights[x, z];
        }

        // 세분화 칸: 열의 맨 윗 칸과 그 위 한 칸. 하위칸 높이(0~2 층)는 위치로 정한 결정적 값.
        private static int SkinMask(int x, int y, int z)
        {
            if ((uint)x >= Size || (uint)z >= Size || x < 1 || z < 1 || x > Size - 2 || z > Size - 2)
            {
                return -1;
            }

            int top = Heights[x, z];
            if (y != top - 1 && y != top)
            {
                return -1;
            }

            int mask = 0;
            for (int s = 0; s < 8; s++)
            {
                int layers = 1 + ((((x * 7) + (z * 3) + (s & 1) + ((s >> 2) * 2)) % 3));
                int level = (y - (top - 1)) * 2 + ((s >> 1) & 1); // 맨 윗 칸 아래층 0, 위층 1, 그 위 칸 2, 3
                if (level < layers)
                {
                    mask |= 1 << s;
                }
            }

            return mask;
        }

        private static bool Fine(int fx, int fy, int fz)
        {
            int cx = fx >> 1;
            int cy = fy >> 1;
            int cz = fz >> 1;
            int m = SkinMask(cx, cy, cz);
            if (m >= 0)
            {
                return ((m >> ((fx & 1) | ((fy & 1) << 1) | ((fz & 1) << 2))) & 1) != 0;
            }

            return Coarse(cx, cy, cz);
        }

        private static HashSet<(int, int, int, int)> Brute(int x0, int y0, int z0, int x1, int y1, int z1)
        {
            var set = new HashSet<(int, int, int, int)>();
            for (int x = x0; x < x1; x++)
            {
                for (int y = y0; y < y1; y++)
                {
                    for (int z = z0; z < z1; z++)
                    {
                        if (!Fine(x, y, z))
                        {
                            continue;
                        }

                        for (int d = 0; d < 6; d++)
                        {
                            Int3 n = VoxelFaceMesher.Normal((VoxelFaceDirection)d);
                            if (!Fine(x + n.X, y + n.Y, z + n.Z))
                            {
                                set.Add((x, y, z, d));
                            }
                        }
                    }
                }
            }

            return set;
        }

        private static void Expand(List<VoxelQuad> coarse, List<VoxelQuad> fine, HashSet<(int, int, int, int)> into, ref int duplicates)
        {
            foreach (VoxelQuad q in coarse)
            {
                for (int j = 0; j < q.Height; j++)
                {
                    for (int i = 0; i < q.Width; i++)
                    {
                        Int3 c = VoxelGreedyMesher.CellAt(q, i, j);
                        for (int a = 0; a < 2; a++)
                        {
                            for (int b = 0; b < 2; b++)
                            {
                                Int3 f = FineOf(c, q.Direction, a, b);
                                duplicates += into.Add((f.X, f.Y, f.Z, (int)q.Direction)) ? 0 : 1;
                            }
                        }
                    }
                }
            }

            foreach (VoxelQuad q in fine)
            {
                for (int j = 0; j < q.Height; j++)
                {
                    for (int i = 0; i < q.Width; i++)
                    {
                        Int3 f = VoxelGreedyMesher.CellAt(q, i, j);
                        duplicates += into.Add((f.X, f.Y, f.Z, (int)q.Direction)) ? 0 : 1;
                    }
                }
            }
        }

        // 굵은 칸 c 의 방향 d 쪽 면에 닿는 하위칸 4개 중 (a, b) 번째.
        private static Int3 FineOf(Int3 c, VoxelFaceDirection d, int a, int b)
        {
            int axis = (int)d / 2;
            int positive = (int)d % 2 == 0 ? 1 : 0;
            int x = c.X * 2;
            int y = c.Y * 2;
            int z = c.Z * 2;
            switch (axis)
            {
                case 0: return new Int3(x + positive, y + a, z + b);
                case 1: return new Int3(x + a, y + positive, z + b);
                default: return new Int3(x + a, y + b, z + positive);
            }
        }

        private static void Run(Int3 min, Int3 size, HashSet<(int, int, int, int)> into, ref int duplicates, Func<int, int, int, VoxelFaceDirection, int> fineKey)
        {
            var coarse = new List<VoxelQuad>();
            var fine = new List<VoxelQuad>();
            VoxelSkinMesher.Mesh(Coarse, SkinMask, (x, y, z, d) => 0, fineKey, min, size, coarse, fine);
            Expand(coarse, fine, into, ref duplicates);
        }

        [Test]
        public void CoarsePlusFinePasses_CoverEveryBoundaryFace_ExactlyOnce()
        {
            var got = new HashSet<(int, int, int, int)>();
            int duplicates = 0;
            Run(new Int3(0, 0, 0), new Int3(Size, 8, Size), got, ref duplicates, (x, y, z, d) => 0);
            HashSet<(int, int, int, int)> want = Brute(0, 0, 0, Size * 2, 16, Size * 2);
            Assert.AreEqual(0, duplicates, "같은 면을 두 번 덮으면 안 된다");
            Assert.IsTrue(got.SetEquals(want), $"덮은 면 {got.Count} 개 / 경계면 {want.Count} 개가 같은 집합이어야 한다");
        }

        [Test]
        public void SplittingIntoChunks_GivesSameCoverage_NoSeamGapsOrDuplicates()
        {
            var got = new HashSet<(int, int, int, int)>();
            int duplicates = 0;
            for (int cx = 0; cx < Size; cx += 3)
            {
                for (int cz = 0; cz < Size; cz += 3)
                {
                    for (int cy = 0; cy < 8; cy += 3)
                    {
                        Run(new Int3(cx, cy, cz), new Int3(Math.Min(3, Size - cx), Math.Min(3, 8 - cy), Math.Min(3, Size - cz)), got, ref duplicates, (x, y, z, d) => 0);
                    }
                }
            }

            HashSet<(int, int, int, int)> want = Brute(0, 0, 0, Size * 2, 16, Size * 2);
            Assert.AreEqual(0, duplicates);
            Assert.IsTrue(got.SetEquals(want), $"구획으로 나눠도 같아야 한다: {got.Count} vs {want.Count}");
        }

        [Test]
        public void KeyReturningNegative_DropsOnlyThoseFineFaces()
        {
            var coarse = new List<VoxelQuad>();
            var fine = new List<VoxelQuad>();
            VoxelSkinMesher.Mesh(Coarse, SkinMask, (x, y, z, d) => 0, (x, y, z, d) => d == VoxelFaceDirection.PosY ? -1 : 0, new Int3(0, 0, 0), new Int3(Size, 8, Size), coarse, fine);
            foreach (VoxelQuad q in fine)
            {
                Assert.AreNotEqual(VoxelFaceDirection.PosY, q.Direction);
            }

            Assert.Greater(fine.Count, 0);
        }
    }
}
