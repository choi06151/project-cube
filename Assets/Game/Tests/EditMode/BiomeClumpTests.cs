using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 군계 전용 풀·소품 무리(2026-12-14): 무리는 군계 전용이고, 닫힌 구역에는 서지 않으며, 패치로 몰린다.
    /// 확률·간격은 PROVISIONAL(확정 아님) 시험값이다.
    /// </summary>
    public class BiomeClumpTests
    {
        private static readonly BiomeKind[] ClumpBiomes =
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
        public void ClumpAt_SameSeedAndCell_IsDeterministic()
        {
            var a = new DetailScatter(12345);
            var b = new DetailScatter(12345);
            foreach (BiomeKind biome in ClumpBiomes)
            {
                foreach (Int3 cell in Cells())
                {
                    Assert.AreEqual(a.ClumpAt(cell, biome, OpenZone[biome]), b.ClumpAt(cell, biome, OpenZone[biome]));
                }
            }
        }

        [Test]
        public void ClumpAt_MeadowAndForest_NeverPlaceClumps()
        {
            var scatter = new DetailScatter(12345);
            foreach (Int3 cell in Cells())
            {
                Assert.AreEqual(BiomeClump.None, scatter.ClumpAt(cell, BiomeKind.Grass, SurfaceZone.Plain));
                Assert.AreEqual(BiomeClump.None, scatter.ClumpAt(cell, BiomeKind.Forest, SurfaceZone.Grove));
            }
        }

        [Test]
        public void ClumpAt_OnlyPlacesThatBiomesOwnKinds()
        {
            var scatter = new DetailScatter(777);
            foreach (BiomeKind biome in ClumpBiomes)
            {
                foreach (Int3 cell in Cells())
                {
                    BiomeClump clump = scatter.ClumpAt(cell, biome, OpenZone[biome]);
                    if (clump != BiomeClump.None)
                    {
                        Assert.AreEqual(biome, BiomeClumps.HomeBiome(clump), $"{clump} in {biome}");
                    }
                }
            }
        }

        [Test]
        public void ClumpAt_EveryBiome_UsesAllItsKinds()
        {
            var scatter = new DetailScatter(12345);
            foreach (BiomeKind biome in ClumpBiomes)
            {
                var seen = new HashSet<BiomeClump>();
                foreach (Int3 cell in Cells())
                {
                    seen.Add(scatter.ClumpAt(cell, biome, OpenZone[biome]));
                }

                seen.Remove(BiomeClump.None);
                Assert.That(seen, Is.EquivalentTo(BiomeClumps.KindsOf(biome)), $"{biome} clump kinds");
            }
        }

        [TestCase(BiomeKind.Ice, SurfaceZone.ShallowWater)]
        [TestCase(BiomeKind.Ice, SurfaceZone.DeepWater)]
        [TestCase(BiomeKind.Ice, SurfaceZone.FrostRim)]
        [TestCase(BiomeKind.Volcano, SurfaceZone.LavaGroove)]
        [TestCase(BiomeKind.Lake, SurfaceZone.ShallowWater)]
        [TestCase(BiomeKind.Lake, SurfaceZone.DeepWater)]
        [TestCase(BiomeKind.Mushroom, SurfaceZone.CapShelf)]
        public void ClumpAt_ClosedZones_NeverPlaceClumps(BiomeKind biome, SurfaceZone zone)
        {
            var scatter = new DetailScatter(12345);
            foreach (Int3 cell in Cells())
            {
                Assert.AreEqual(BiomeClump.None, scatter.ClumpAt(cell, biome, zone), $"{biome}/{zone}");
            }
        }

        [Test]
        public void ClumpAt_DesertSandstone_OnlyBonePiles()
        {
            var scatter = new DetailScatter(12345);
            foreach (Int3 cell in Cells())
            {
                BiomeClump clump = scatter.ClumpAt(cell, BiomeKind.Desert, SurfaceZone.Sandstone);
                Assert.That(clump == BiomeClump.None || clump == BiomeClump.DesertBonePile, $"{clump} on sandstone");
            }
        }

        [Test]
        public void ClumpAt_Density_IsNeitherEmptyNorFull()
        {
            var scatter = new DetailScatter(12345);
            foreach (BiomeKind biome in ClumpBiomes)
            {
                int total = 0;
                int placed = 0;
                foreach (Int3 cell in Cells())
                {
                    total++;
                    placed += scatter.ClumpAt(cell, biome, OpenZone[biome]) != BiomeClump.None ? 1 : 0;
                }

                Assert.That(placed / (double)total, Is.InRange(0.12, 0.45), $"{biome} clump rate");
            }
        }

        [Test]
        public void ClumpAt_GathersIntoPatches()
        {
            var scatter = new DetailScatter(12345);
            foreach (BiomeKind biome in ClumpBiomes)
            {
                int total = 0;
                int placed = 0;
                int pairs = 0;
                int nearPlaced = 0;
                foreach (Int3 cell in Cells())
                {
                    bool here = scatter.ClumpAt(cell, biome, OpenZone[biome]) != BiomeClump.None;
                    total++;
                    placed += here ? 1 : 0;
                    if (here)
                    {
                        pairs++;
                        nearPlaced += scatter.ClumpAt(new Int3(cell.X + 6, cell.Y, cell.Z), biome, OpenZone[biome]) != BiomeClump.None ? 1 : 0;
                    }
                }

                double rate = placed / (double)total;
                double nearRate = nearPlaced / (double)Math.Max(1, pairs);
                Assert.That(nearRate, Is.GreaterThan(rate * 1.4), $"{biome}: rate {rate:0.000}, near {nearRate:0.000}");
            }
        }
    }
}
