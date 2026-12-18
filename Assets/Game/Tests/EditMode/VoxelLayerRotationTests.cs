using System;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>층을 돌린 배치에서도 복셀 표면(스킨)·내부(큰 칸)·원본 지형 판정이 서로 어긋나지 않는다.</summary>
    public class VoxelLayerRotationTests
    {
        private const int Seed = 12345;
        private const int SlotCells = 132;

        private static readonly Int3[] Normals =
        {
            new Int3(1, 0, 0), new Int3(-1, 0, 0), new Int3(0, 1, 0), new Int3(0, -1, 0), new Int3(0, 0, 1), new Int3(0, 0, -1),
        };

        private static TerrainField CreateTerrain()
        {
            BiomeMap map = BiomeMap.ForSeed(Seed, (BiomeKind[])Enum.GetValues(typeof(BiomeKind)));
            return new TerrainField(Seed, SlotCells, map);
        }

        private static CubePlacement Rotated()
        {
            return CubePlacement.CreateInitial().RotateLayer(Axis.Y, 2, 1).RotateLayer(Axis.X, 0, -1);
        }

        [Test]
        public void CoarseSolid_EqualsTerrainSolidInWorld_AfterLayerRotation()
        {
            TerrainField terrain = CreateTerrain();
            CubePlacement placement = Rotated();
            int mismatch = 0;
            int solid = 0;
            foreach (Int3 normal in Normals)
            {
                var surface = new DetailSurface(terrain, placement, normal, 2) { LinearChart = true };
                for (int u = 150; u < 180; u++)
                {
                    for (int v = 150; v < 180; v++)
                    {
                        for (int h = surface.CoarseWidthInCells - 30; h < surface.CoarseWidthInCells + 4; h++)
                        {
                            Int3 world = surface.FaceCellToWorldCell(new Int3(u, h, v));
                            bool actual = surface.IsSolidWorldCellRaw(world);
                            bool expected = terrain.IsSolidInWorld(placement, world);
                            solid += expected ? 1 : 0;
                            mismatch += actual != expected ? 1 : 0;
                        }
                    }
                }
            }

            Assert.Greater(solid, 1000, "표본에 고체가 있어야 의미가 있다");
            Assert.AreEqual(0, mismatch, "층을 돌린 뒤에도 복셀 큰 칸 판정은 원본 지형 판정과 같아야 한다");
        }

        [Test]
        public void SkinSubCells_MatchOldFineSurface_AfterLayerRotation()
        {
            TerrainField terrain = CreateTerrain();
            CubePlacement placement = Rotated();
            int skinTotal = 0;
            foreach (Int3 normal in Normals)
            {
                var surface = new DetailSurface(terrain, placement, normal, 2) { LinearChart = true };
                FaceFrame fineFrame = FaceFrame.ForNormal(normal, surface.Width);
                for (int u = 150; u < 180; u++)
                {
                    for (int v = 150; v < 180; v++)
                    {
                        for (int h = surface.CoarseWidthInCells - 30; h < surface.CoarseWidthInCells + 4; h++)
                        {
                            Int3 world = surface.FaceCellToWorldCell(new Int3(u, h, v));
                            bool isSkin = surface.TrySkin(world, out int mask);
                            bool coarse = surface.IsSolidWorldCellRaw(world);
                            skinTotal += isSkin ? 1 : 0;
                            for (int s = 0; s < 8; s++)
                            {
                                var fine = new Int3((2 * world.X) + (s & 1), (2 * world.Y) + ((s >> 1) & 1), (2 * world.Z) + ((s >> 2) & 1));
                                bool expected = surface.IsSolid(fineFrame.ToFaceCell(fine));
                                bool actual = isSkin ? ((mask >> s) & 1) != 0 : coarse;
                                Assert.AreEqual(expected, actual, $"{normal} 칸 {world} 하위칸 {s}");
                            }
                        }
                    }
                }
            }

            Assert.Greater(skinTotal, 50, "층을 돌린 배치에도 표면 스킨 칸이 있어야 한다");
        }

        [Test]
        public void OrphanCleanup_OnlyRemovesSolids_AfterLayerRotation()
        {
            TerrainField terrain = CreateTerrain();
            CubePlacement placement = Rotated();
            foreach (Int3 normal in Normals)
            {
                var surface = new DetailSurface(terrain, placement, normal, 1) { LinearChart = true };
                for (int u = 150; u < 175; u++)
                {
                    for (int v = 150; v < 175; v++)
                    {
                        for (int h = surface.CoarseWidthInCells - 20; h < surface.CoarseWidthInCells + 4; h++)
                        {
                            Int3 world = surface.FaceCellToWorldCell(new Int3(u, h, v));
                            if (surface.IsSolidWorldCell(world))
                            {
                                Assert.IsTrue(surface.IsSolidWorldCellRaw(world), $"{normal} {world}: 정리는 고체를 더하지 않는다");
                            }
                        }
                    }
                }
            }
        }
    }
}
