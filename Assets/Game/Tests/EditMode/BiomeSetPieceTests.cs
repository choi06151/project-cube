using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 군계 전용 중간 크기 구조물(2026-12-14): 군계 전용이고, 닫힌 구역에는 서지 않으며, 종류가 모두 나온다.
    /// 확률은 PROVISIONAL(확정 아님) 시험값이다.
    /// </summary>
    public class BiomeSetPieceTests
    {
        private static readonly BiomeKind[] PieceBiomes =
        {
            BiomeKind.Snow, BiomeKind.Ice, BiomeKind.Volcano, BiomeKind.Lake, BiomeKind.Desert, BiomeKind.Crystal, BiomeKind.Mushroom,
        };

        private static readonly Dictionary<BiomeKind, SurfaceZone> OpenZone = new()
        {
            { BiomeKind.Snow, SurfaceZone.PackedSnow },
            { BiomeKind.Ice, SurfaceZone.SmoothIce },
            { BiomeKind.Volcano, SurfaceZone.Basalt },
            { BiomeKind.Lake, SurfaceZone.Shore },
            { BiomeKind.Desert, SurfaceZone.DuneWindward },
            { BiomeKind.Crystal, SurfaceZone.HostRock },
            { BiomeKind.Mushroom, SurfaceZone.MyceliumFloor },
        };

        private static IEnumerable<Int3> Cells()
        {
            for (int x = 0; x < 480; x += 3)
            {
                for (int z = 0; z < 480; z += 3)
                {
                    yield return new Int3(x, 1187, z);
                }
            }
        }

        [Test]
        public void SetPieceAt_SameSeedAndCell_IsDeterministic()
        {
            var a = new DetailScatter(12345);
            var b = new DetailScatter(12345);
            foreach (BiomeKind biome in PieceBiomes)
            {
                foreach (Int3 cell in Cells())
                {
                    Assert.AreEqual(a.SetPieceAt(cell, biome, OpenZone[biome]), b.SetPieceAt(cell, biome, OpenZone[biome]));
                }
            }
        }

        [Test]
        public void SetPieceAt_MeadowAndForest_NeverPlace()
        {
            var scatter = new DetailScatter(12345);
            foreach (Int3 cell in Cells())
            {
                Assert.AreEqual(BiomeSetPiece.None, scatter.SetPieceAt(cell, BiomeKind.Grass, SurfaceZone.Plain));
                Assert.AreEqual(BiomeSetPiece.None, scatter.SetPieceAt(cell, BiomeKind.Forest, SurfaceZone.Grove));
            }
        }

        [Test]
        public void SetPieceAt_OnlyPlacesThatBiomesOwnKinds()
        {
            var scatter = new DetailScatter(777);
            foreach (BiomeKind biome in PieceBiomes)
            {
                foreach (Int3 cell in Cells())
                {
                    BiomeSetPiece piece = scatter.SetPieceAt(cell, biome, OpenZone[biome]);
                    if (piece != BiomeSetPiece.None)
                    {
                        Assert.AreEqual(biome, BiomeSetPieces.HomeBiome(piece), $"{piece} in {biome}");
                    }
                }
            }
        }

        [Test]
        public void SetPieceAt_EveryBiome_UsesAllItsKinds()
        {
            var scatter = new DetailScatter(12345);
            foreach (BiomeKind biome in PieceBiomes)
            {
                var seen = new HashSet<BiomeSetPiece>();
                foreach (Int3 cell in Cells())
                {
                    seen.Add(scatter.SetPieceAt(cell, biome, OpenZone[biome]));
                }

                seen.Remove(BiomeSetPiece.None);
                Assert.That(seen, Is.EquivalentTo(BiomeSetPieces.KindsOf(biome)), $"{biome} set pieces");
            }
        }

        [TestCase(BiomeKind.Ice, SurfaceZone.ShallowWater)]
        [TestCase(BiomeKind.Ice, SurfaceZone.DeepWater)]
        [TestCase(BiomeKind.Ice, SurfaceZone.FrostRim)]
        [TestCase(BiomeKind.Volcano, SurfaceZone.LavaGroove)]
        [TestCase(BiomeKind.Lake, SurfaceZone.ShallowWater)]
        [TestCase(BiomeKind.Lake, SurfaceZone.DeepWater)]
        [TestCase(BiomeKind.Mushroom, SurfaceZone.CapShelf)]
        public void SetPieceAt_ClosedZones_NeverPlace(BiomeKind biome, SurfaceZone zone)
        {
            var scatter = new DetailScatter(12345);
            foreach (Int3 cell in Cells())
            {
                Assert.AreEqual(BiomeSetPiece.None, scatter.SetPieceAt(cell, biome, zone), $"{biome}/{zone}");
            }
        }

        [Test]
        public void SetPieceAt_Density_IsRareButPresent()
        {
            var scatter = new DetailScatter(12345);
            foreach (BiomeKind biome in PieceBiomes)
            {
                int total = 0;
                int placed = 0;
                foreach (Int3 cell in Cells())
                {
                    total++;
                    placed += scatter.SetPieceAt(cell, biome, OpenZone[biome]) != BiomeSetPiece.None ? 1 : 0;
                }

                Assert.That(placed / (double)total, Is.InRange(0.15, 0.50), $"{biome} set piece rate");
            }
        }

        [Test]
        public void IsSolid_FlatPieces_AreWalkable_AndSolidOnesHaveExtent()
        {
            foreach (BiomeKind biome in PieceBiomes)
            {
                foreach (BiomeSetPiece piece in BiomeSetPieces.KindsOf(biome))
                {
                    Assert.AreEqual(BiomeSetPieces.IsSolid(piece), BiomeSetPieces.SolidHalfExtent(piece) > 0f, $"{piece} extent");
                }
            }
        }
    }
}
