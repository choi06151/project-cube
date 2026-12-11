using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 9군계 시각 정체성 2단계: 탐험 뷰 대형 오브젝트(수목류)와 소품 4종은 군계 전용이고, 금지 목록과 금지 구역을 지킨다.
    /// 확률·밀도는 PROVISIONAL(확정 아님) 시험값이다.
    /// </summary>
    public class BiomeVegetationTests
    {
        private static readonly int[] Seeds = { 12345, 777 };

        private static readonly Dictionary<BiomeKind, SurfaceZone[]> LandZones = new()
        {
            { BiomeKind.Grass, new[] { SurfaceZone.Plain, SurfaceZone.CartPath } },
            { BiomeKind.Forest, new[] { SurfaceZone.Grove, SurfaceZone.Clearing } },
            { BiomeKind.Snow, new[] { SurfaceZone.PackedSnow, SurfaceZone.DeepSnow } },
            { BiomeKind.Ice, new[] { SurfaceZone.SmoothIce, SurfaceZone.Crevasse, SurfaceZone.FrostRim } },
            { BiomeKind.Volcano, new[] { SurfaceZone.Basalt, SurfaceZone.LavaGroove } },
            { BiomeKind.Lake, new[] { SurfaceZone.Shore, SurfaceZone.ShallowWater, SurfaceZone.DeepWater } },
            { BiomeKind.Desert, new[] { SurfaceZone.DuneWindward, SurfaceZone.DuneSlip, SurfaceZone.Sandstone } },
            { BiomeKind.Crystal, new[] { SurfaceZone.HostRock, SurfaceZone.CrystalVein } },
            { BiomeKind.Mushroom, new[] { SurfaceZone.MyceliumFloor, SurfaceZone.CapShelf } },
        };

        private static IEnumerable<BiomeKind> AllBiomes => (BiomeKind[])Enum.GetValues(typeof(BiomeKind));

        private static IEnumerable<Int3> Cells()
        {
            for (int x = 0; x < 420; x += 3)
            {
                for (int z = 0; z < 420; z += 3)
                {
                    yield return new Int3(x, 1187, z);
                }
            }
        }

        [Test]
        public void Props_AreDeterministic()
        {
            var a = new DetailScatter(12345);
            var b = new DetailScatter(12345);
            foreach (Int3 cell in Cells())
            {
                Assert.AreEqual(a.PropAt(cell, BiomeKind.Forest, SurfaceZone.Grove), b.PropAt(cell, BiomeKind.Forest, SurfaceZone.Grove));
                Assert.AreEqual(a.TreeAt(cell, BiomeKind.Lake, SurfaceZone.Shore), b.TreeAt(cell, BiomeKind.Lake, SurfaceZone.Shore));
            }
        }

        [TestCaseSource(nameof(AllBiomes))]
        public void EveryProp_BelongsToItsOwnBiome_NoRecoloredMeadowProps(BiomeKind biome)
        {
            int placed = 0;
            foreach (int seed in Seeds)
            {
                var scatter = new DetailScatter(seed);
                foreach (SurfaceZone zone in LandZones[biome])
                {
                    foreach (Int3 cell in Cells())
                    {
                        BiomeProp prop = scatter.PropAt(cell, biome, zone);
                        if (prop == BiomeProp.None)
                        {
                            continue;
                        }

                        placed++;
                        Assert.That(BiomeProps.HomeBiome(prop), Is.EqualTo(biome), $"{prop} appeared in {biome}/{zone}");
                    }
                }
            }

            Assert.That(placed, Is.GreaterThan(300), $"{biome} has too few props");
        }

        [TestCaseSource(nameof(AllBiomes))]
        public void EveryBiome_HasAllFourPropSeries(BiomeKind biome)
        {
            var seen = new HashSet<PropSeries>();
            var scatter = new DetailScatter(12345);
            foreach (SurfaceZone zone in LandZones[biome])
            {
                foreach (Int3 cell in Cells())
                {
                    PropSeries series = BiomeProps.SeriesOf(scatter.PropAt(cell, biome, zone));
                    if (series != PropSeries.None)
                    {
                        seen.Add(series);
                    }
                }
            }

            Assert.That(seen, Is.EquivalentTo(new[] { PropSeries.Grass, PropSeries.Flower, PropSeries.Fungus, PropSeries.Ground }), $"{biome} must define all four series");
        }

        [TestCase(BiomeKind.Snow)]
        [TestCase(BiomeKind.Volcano)]
        [TestCase(BiomeKind.Crystal)]
        [TestCase(BiomeKind.Desert)]
        public void NoMushrooms_InSnowVolcanoCrystalDesert(BiomeKind biome)
        {
            foreach (int seed in Seeds)
            {
                var scatter = new DetailScatter(seed);
                foreach (SurfaceZone zone in LandZones[biome])
                {
                    foreach (Int3 cell in Cells())
                    {
                        BiomeProp prop = scatter.PropAt(cell, biome, zone);
                        Assert.That(BiomeProps.IsMushroom(prop), Is.False, $"{prop} is a mushroom in {biome}");
                        Assert.That(scatter.TreeAt(cell, biome, zone), Is.Not.EqualTo(TreeKind.GiantMushroom), $"giant mushroom in {biome}");
                    }
                }
            }
        }

        [TestCase(BiomeKind.Volcano)]
        [TestCase(BiomeKind.Crystal)]
        public void NoOrdinaryGrassOrFlowers_InVolcanoAndCrystal(BiomeKind biome)
        {
            foreach (int seed in Seeds)
            {
                var scatter = new DetailScatter(seed);
                foreach (SurfaceZone zone in LandZones[biome])
                {
                    foreach (Int3 cell in Cells())
                    {
                        BiomeProp prop = scatter.PropAt(cell, biome, zone);
                        Assert.That(BiomeProps.IsOrdinaryGrassOrFlower(prop), Is.False, $"{prop} in {biome}");
                    }
                }
            }
        }

        [TestCase(BiomeKind.Crystal)]
        [TestCase(BiomeKind.Ice)]
        public void NoTrees_InCrystalAndIce(BiomeKind biome)
        {
            foreach (int seed in Seeds)
            {
                var scatter = new DetailScatter(seed);
                foreach (SurfaceZone zone in LandZones[biome])
                {
                    foreach (Int3 cell in Cells())
                    {
                        Assert.That(BiomeProps.IsLeafyTree(scatter.TreeAt(cell, biome, zone)), Is.False, $"leafy tree in {biome}/{zone}");
                    }
                }
            }
        }

        [TestCase(BiomeKind.Grass, SurfaceZone.CartPath)]
        [TestCase(BiomeKind.Lake, SurfaceZone.DeepWater)]
        [TestCase(BiomeKind.Ice, SurfaceZone.Crevasse)]
        [TestCase(BiomeKind.Volcano, SurfaceZone.LavaGroove)]
        public void ForbiddenZones_HoldNoTreesOrProps(BiomeKind biome, SurfaceZone zone)
        {
            foreach (int seed in Seeds)
            {
                var scatter = new DetailScatter(seed);
                foreach (Int3 cell in Cells())
                {
                    Assert.That(scatter.TreeAt(cell, biome, zone), Is.EqualTo(TreeKind.None), $"tree on {biome}/{zone}");
                    Assert.That(scatter.PropAt(cell, biome, zone), Is.EqualTo(BiomeProp.None), $"prop on {biome}/{zone}");
                }
            }
        }

        [Test]
        public void LargeObjects_AreBiomeSpecific()
        {
            var scatter = new DetailScatter(12345);
            var expected = new Dictionary<BiomeKind, TreeKind[]>
            {
                { BiomeKind.Grass, new[] { TreeKind.Round } },
                { BiomeKind.Forest, new[] { TreeKind.Round, TreeKind.Tall } },
                { BiomeKind.Snow, new[] { TreeKind.Pine } },
                { BiomeKind.Ice, new[] { TreeKind.IceRib } },
                { BiomeKind.Volcano, new[] { TreeKind.ObsidianPillar, TreeKind.CharredSnag } },
                { BiomeKind.Lake, new[] { TreeKind.Willow } },
                { BiomeKind.Desert, new[] { TreeKind.Saguaro } },
                { BiomeKind.Crystal, new[] { TreeKind.CrystalSpire } },
                { BiomeKind.Mushroom, new[] { TreeKind.GiantMushroom } },
            };

            foreach (BiomeKind biome in AllBiomes)
            {
                var seen = new HashSet<TreeKind>();
                foreach (SurfaceZone zone in LandZones[biome])
                {
                    foreach (Int3 cell in Cells())
                    {
                        TreeKind kind = scatter.TreeAt(cell, biome, zone);
                        if (kind != TreeKind.None)
                        {
                            seen.Add(kind);
                        }
                    }
                }

                Assert.That(seen, Is.EquivalentTo(expected[biome]), $"{biome} large objects");
            }
        }

        [Test]
        public void MushroomForest_ReplacesTreesWithGiantMushrooms_AndDeserts_SparseCacti()
        {
            var scatter = new DetailScatter(12345);
            int mushroom = 0;
            int cactus = 0;
            int total = 0;
            foreach (Int3 cell in Cells())
            {
                total++;
                mushroom += scatter.TreeAt(cell, BiomeKind.Mushroom, SurfaceZone.MyceliumFloor) == TreeKind.GiantMushroom ? 1 : 0;
                cactus += scatter.TreeAt(cell, BiomeKind.Desert, SurfaceZone.DuneWindward) == TreeKind.Saguaro ? 1 : 0;
            }

            Assert.That(mushroom / (double)total, Is.InRange(0.08, 0.40));
            Assert.That(cactus / (double)total, Is.InRange(0.005, 0.08));
        }
    }
}
