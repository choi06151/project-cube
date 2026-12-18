using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>그리디 병합: 같은 방향·키의 인접 노출면을 직사각형으로 합치되, 덮는 면 집합은 노출면과 정확히 같다.</summary>
    public class VoxelGreedyMesherTests
    {
        private static int ConstKey(int x, int y, int z, VoxelFaceDirection d)
        {
            return 0;
        }

        private static List<VoxelQuad> Greedy(Func<int, int, int, bool> solid, Func<int, int, int, VoxelFaceDirection, int> key, Int3 min, Int3 size)
        {
            var quads = new List<VoxelQuad>();
            VoxelGreedyMesher.Mesh(solid, key, min, size, quads);
            return quads;
        }

        // 사각형이 덮는 (칸, 방향) 집합. 병합 결과가 노출면 집합과 같은지 비교하는 데 쓴다.
        private static HashSet<(int, int, int, VoxelFaceDirection)> Covered(List<VoxelQuad> quads)
        {
            var set = new HashSet<(int, int, int, VoxelFaceDirection)>();
            foreach (VoxelQuad q in quads)
            {
                for (int i = 0; i < q.Width; i++)
                {
                    for (int j = 0; j < q.Height; j++)
                    {
                        Int3 c = VoxelGreedyMesher.CellAt(q, i, j);
                        Assert.IsTrue(set.Add((c.X, c.Y, c.Z, q.Direction)), "같은 면이 두 번 덮였다");
                    }
                }
            }

            return set;
        }

        private static HashSet<(int, int, int, VoxelFaceDirection)> Exposed(Func<int, int, int, bool> solid, Int3 min, Int3 size)
        {
            var faces = new List<VoxelFace>();
            VoxelFaceMesher.Mesh(solid, min, size, faces);
            var set = new HashSet<(int, int, int, VoxelFaceDirection)>();
            foreach (VoxelFace f in faces)
            {
                set.Add((f.Cell.X, f.Cell.Y, f.Cell.Z, f.Direction));
            }

            return set;
        }

        private static bool Noise(int x, int y, int z)
        {
            unchecked
            {
                int h = (x * 73856093) ^ (y * 19349663) ^ (z * 83492791);
                return ((h >> 3) & 7) < 5 || y < 2;
            }
        }

        [Test]
        public void FlatSlab_TopMergesIntoOneQuad()
        {
            List<VoxelQuad> quads = Greedy((x, y, z) => y == 0 && x >= 0 && x < 4 && z >= 0 && z < 4, ConstKey, new Int3(0, 0, 0), new Int3(4, 1, 4));
            int tops = 0;
            foreach (VoxelQuad q in quads)
            {
                if (q.Direction == VoxelFaceDirection.PosY)
                {
                    tops++;
                    Assert.AreEqual(16, q.Width * q.Height);
                }
            }

            Assert.AreEqual(1, tops);
            Assert.AreEqual(6, quads.Count); // 위·아래 1장, 옆 4장
        }

        [Test]
        public void CoverageEqualsExposedFaces_NoGapNoOverlap()
        {
            var min = new Int3(0, 0, 0);
            var size = new Int3(12, 12, 12);
            List<VoxelQuad> quads = Greedy(Noise, ConstKey, min, size);
            Assert.IsTrue(Covered(quads).SetEquals(Exposed(Noise, min, size)));
            Assert.Less(quads.Count, Exposed(Noise, min, size).Count);
        }

        [Test]
        public void DifferentKeys_DoNotMerge()
        {
            // 같은 윗면이어도 x 가 짝수/홀수로 키가 다르면 합치지 않는다.
            List<VoxelQuad> quads = Greedy((x, y, z) => y == 0 && x >= 0 && x < 4 && z >= 0 && z < 1, (x, y, z, d) => x % 2, new Int3(0, 0, 0), new Int3(4, 1, 1));
            int tops = 0;
            foreach (VoxelQuad q in quads)
            {
                if (q.Direction == VoxelFaceDirection.PosY)
                {
                    tops++;
                    Assert.AreEqual(1, q.Width * q.Height);
                }
            }

            Assert.AreEqual(4, tops);
        }

        [Test]
        public void NegativeKey_SkipsFace()
        {
            List<VoxelQuad> quads = Greedy((x, y, z) => x == 0 && y == 0 && z == 0, (x, y, z, d) => d == VoxelFaceDirection.PosY ? -1 : 0, new Int3(0, 0, 0), new Int3(1, 1, 1));
            Assert.AreEqual(5, quads.Count);
            foreach (VoxelQuad q in quads)
            {
                Assert.AreNotEqual(VoxelFaceDirection.PosY, q.Direction);
            }
        }

        [Test]
        public void QuadKeepsKeyOfItsFaces()
        {
            List<VoxelQuad> quads = Greedy((x, y, z) => y == 0 && x >= 0 && x < 3 && z == 0, (x, y, z, d) => 7, new Int3(0, 0, 0), new Int3(3, 1, 1));
            foreach (VoxelQuad q in quads)
            {
                Assert.AreEqual(7, q.Key);
            }
        }

        [Test]
        public void ChunkedWithSharedNeighbours_CoverSameFacesAsWhole()
        {
            var whole = Covered(Greedy(Noise, ConstKey, new Int3(0, 0, 0), new Int3(16, 16, 16)));
            var parts = new HashSet<(int, int, int, VoxelFaceDirection)>();
            for (int cx = 0; cx < 2; cx++)
            {
                for (int cy = 0; cy < 2; cy++)
                {
                    for (int cz = 0; cz < 2; cz++)
                    {
                        parts.UnionWith(Covered(Greedy(Noise, ConstKey, new Int3(cx * 8, cy * 8, cz * 8), new Int3(8, 8, 8))));
                    }
                }
            }

            Assert.IsTrue(whole.SetEquals(parts));
        }

        [Test]
        public void FaceDirectionsOfQuad_AreNormalAxisAligned()
        {
            // 옆면(PosX)은 Width 가 Y, Height 가 Z 방향이다.
            var quad = new VoxelQuad(new Int3(2, 3, 4), VoxelFaceDirection.PosX, 2, 3, 0);
            Assert.AreEqual(new Int3(2, 4, 6), VoxelGreedyMesher.CellAt(quad, 1, 2));
            var top = new VoxelQuad(new Int3(2, 3, 4), VoxelFaceDirection.PosY, 2, 3, 0);
            Assert.AreEqual(new Int3(3, 3, 6), VoxelGreedyMesher.CellAt(top, 1, 2));
            var front = new VoxelQuad(new Int3(2, 3, 4), VoxelFaceDirection.PosZ, 2, 3, 0);
            Assert.AreEqual(new Int3(3, 5, 4), VoxelGreedyMesher.CellAt(front, 1, 2));
        }
    }
}
