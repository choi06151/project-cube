using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>복셀 PoC 의 노출면 추출: 고체·공기 경계 면만, 청크 경계에서도 같은 판정.</summary>
    public class VoxelFaceMesherTests
    {
        private static List<VoxelFace> Mesh(System.Func<int, int, int, bool> solid, Int3 min, Int3 size)
        {
            var faces = new List<VoxelFace>();
            VoxelFaceMesher.Mesh(solid, min, size, faces);
            return faces;
        }

        [Test]
        public void SingleCell_HasSixFaces()
        {
            List<VoxelFace> faces = Mesh((x, y, z) => x == 1 && y == 1 && z == 1, new Int3(0, 0, 0), new Int3(3, 3, 3));
            Assert.AreEqual(6, faces.Count);
        }

        [Test]
        public void TwoAdjacentCells_HaveNoInternalFaces()
        {
            List<VoxelFace> faces = Mesh((x, y, z) => y == 1 && z == 1 && (x == 1 || x == 2), new Int3(0, 0, 0), new Int3(4, 3, 3));
            Assert.AreEqual(10, faces.Count);
        }

        [Test]
        public void HollowCube_HasInnerAndOuterFaces()
        {
            // 5x5x5 고체 가운데 한 칸이 비어 있다(동굴): 겉 150 + 속 6.
            List<VoxelFace> faces = Mesh((x, y, z) => x >= 0 && x < 5 && y >= 0 && y < 5 && z >= 0 && z < 5 && !(x == 2 && y == 2 && z == 2),
                new Int3(0, 0, 0), new Int3(5, 5, 5));
            Assert.AreEqual(156, faces.Count);
        }

        [Test]
        public void SplittingIntoChunks_GivesSameFaceSetAsWhole()
        {
            bool Solid(int x, int y, int z)
            {
                unchecked
                {
                    int h = (x * 73856093) ^ (y * 19349663) ^ (z * 83492791);
                    return ((h >> 3) & 7) < 4 || y < 2; // 임의지만 결정적인 고체 분포
                }
            }

            var whole = new HashSet<(int, int, int, VoxelFaceDirection)>();
            foreach (VoxelFace f in Mesh(Solid, new Int3(0, 0, 0), new Int3(8, 8, 8)))
            {
                whole.Add((f.Cell.X, f.Cell.Y, f.Cell.Z, f.Direction));
            }

            var split = new HashSet<(int, int, int, VoxelFaceDirection)>();
            int count = 0;
            for (int cx = 0; cx < 2; cx++)
            {
                for (int cy = 0; cy < 2; cy++)
                {
                    for (int cz = 0; cz < 2; cz++)
                    {
                        foreach (VoxelFace f in Mesh(Solid, new Int3(cx * 4, cy * 4, cz * 4), new Int3(4, 4, 4)))
                        {
                            split.Add((f.Cell.X, f.Cell.Y, f.Cell.Z, f.Direction));
                            count++;
                        }
                    }
                }
            }

            Assert.AreEqual(whole.Count, count, "청크 경계에서 면이 중복되거나 빠지면 안 된다");
            Assert.IsTrue(whole.SetEquals(split));
        }

        [Test]
        public void EveryFace_FacesAirAndBelongsToSolid()
        {
            bool Solid(int x, int y, int z) => y <= 1 || (x == 2 && z == 2 && y == 2);
            foreach (VoxelFace f in Mesh(Solid, new Int3(0, 0, 0), new Int3(5, 4, 5)))
            {
                Int3 n = VoxelFaceMesher.Normal(f.Direction);
                Assert.IsTrue(Solid(f.Cell.X, f.Cell.Y, f.Cell.Z));
                Assert.IsFalse(Solid(f.Cell.X + n.X, f.Cell.Y + n.Y, f.Cell.Z + n.Z));
            }
        }

        [Test]
        public void CutColumn_RemovesCellsAbovePlayerOnly()
        {
            var cut = new VoxelCutColumn(new Int3(10, 5, 10), new Int3(0, 1, 0), 3f, 2);

            Assert.IsTrue(cut.Contains(new Int3(10, 8, 10)), "머리 위 칸은 잘린다");
            Assert.IsTrue(cut.Contains(new Int3(12, 30, 10)), "반지름 안, 훨씬 위도 잘린다");
            Assert.IsFalse(cut.Contains(new Int3(10, 5, 10)), "발이 있는 칸은 안 잘린다");
            Assert.IsFalse(cut.Contains(new Int3(10, 6, 10)), "머리 높이까지는 안 잘린다");
            Assert.IsFalse(cut.Contains(new Int3(14, 20, 10)), "반지름 밖은 안 잘린다");
            Assert.IsFalse(cut.Contains(new Int3(10, 2, 10)), "아래는 안 잘린다");
        }

        [Test]
        public void CutColumn_WorksAlongNegativeAxis()
        {
            var cut = new VoxelCutColumn(new Int3(5, 5, 20), new Int3(0, 0, -1), 2f, 1);

            Assert.IsTrue(cut.Contains(new Int3(5, 5, 10)), "-Z 가 위인 면에서는 z 가 작은 쪽이 위");
            Assert.IsFalse(cut.Contains(new Int3(5, 5, 30)));
        }

        [Test]
        public void Region_ContainsAndIntersects()
        {
            var region = new VoxelRegion(new Int3(0, 0, 0), new Int3(9, 9, 9));

            Assert.IsTrue(region.Contains(new Int3(9, 0, 5)));
            Assert.IsFalse(region.Contains(new Int3(10, 0, 5)));
            Assert.IsTrue(region.Intersects(new Int3(9, 9, 9), new Int3(20, 20, 20)));
            Assert.IsFalse(region.Intersects(new Int3(10, 0, 0), new Int3(20, 9, 9)));
        }

        [Test]
        public void OwnerNormal_PicksFarthestAxisFromCubeCenter()
        {
            Assert.AreEqual(new Int3(0, 0, -1), VoxelRegion.OwnerNormal(new Int3(600, 500, 3), 1188));
            Assert.AreEqual(new Int3(1, 0, 0), VoxelRegion.OwnerNormal(new Int3(1180, 700, 600), 1188));
            Assert.AreEqual(new Int3(0, 1, 0), VoxelRegion.OwnerNormal(new Int3(594, 1187, 593), 1188));
        }

        [Test]
        public void CutColumn_Bounds_CoverTheCylinder()
        {
            var cut = new VoxelCutColumn(new Int3(10, 5, 10), new Int3(0, 1, 0), 3f, 2);
            cut.GetBounds(40, out Int3 min, out Int3 max);

            Assert.AreEqual(new Int3(7, 5, 7), min);
            Assert.AreEqual(new Int3(13, 45, 13), max);
        }

        [Test]
        public void CutColumn_AlongViewDirection_CutsOnlyCellsBetweenPlayerAndCamera()
        {
            // 위 = +y, 카메라는 플레이어의 +y·+z 쪽(시선 45도). 플레이어 발 칸 (0,0,0).
            var cut = new VoxelCutColumn(new Int3(0, 0, 0), new Int3(0, 1, 0), 3f, 2, 0f, 0.7071f, 0.7071f);
            Assert.IsTrue(cut.Contains(new Int3(0, 5, 5)), "시선 위의 칸은 잘린다");
            Assert.IsTrue(cut.Contains(new Int3(1, 8, 8)), "시선 반지름 안의 먼 칸도 잘린다");
            Assert.IsFalse(cut.Contains(new Int3(0, 5, -5)), "카메라 반대쪽은 안 잘린다");
            Assert.IsFalse(cut.Contains(new Int3(0, 1, 6)), "머리 높이 이하는 시선 위여도 안 잘린다(바닥 보존)");
            Assert.IsFalse(cut.Contains(new Int3(0, -2, 3)), "발 아래는 안 잘린다");
            Assert.IsFalse(cut.Contains(new Int3(9, 5, 5)), "시선에서 먼 칸은 안 잘린다");
        }

        [Test]
        public void CutColumn_AlongViewDirection_BoundsCoverTheSlantedCylinder()
        {
            var cut = new VoxelCutColumn(new Int3(10, 10, 10), new Int3(0, 1, 0), 3f, 2, 0f, 0.7071f, 0.7071f);
            cut.GetBounds(20, out Int3 min, out Int3 max);
            for (int t = 3; t <= 20; t++)
            {
                var cell = new Int3(10, 10 + (int)(t * 0.7071f), 10 + (int)(t * 0.7071f));
                if (cut.Contains(cell))
                {
                    Assert.IsTrue(cell.X >= min.X && cell.X <= max.X && cell.Y >= min.Y && cell.Y <= max.Y && cell.Z >= min.Z && cell.Z <= max.Z, cell.ToString());
                }
            }
        }

        [Test]
        public void CutColumn_SameAs_ComparesViewDirection()
        {
            var a = new VoxelCutColumn(new Int3(0, 0, 0), new Int3(0, 1, 0), 3f, 2, 0f, 0.7071f, 0.7071f);
            var b = new VoxelCutColumn(new Int3(0, 0, 0), new Int3(0, 1, 0), 3f, 2, 0.7071f, 0.7071f, 0f);
            Assert.IsFalse(a.SameAs(b));
            Assert.IsTrue(a.SameAs(new VoxelCutColumn(new Int3(0, 0, 0), new Int3(0, 1, 0), 3f, 2, 0f, 0.7071f, 0.7071f)));
        }
    }
}
