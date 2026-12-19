using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 소품 군집·이웃 규칙: 계열(풀·꽃·버섯·돌)마다 매끄러운 밀도장을 가지며, 꽃은 풀 군집 쪽에, 버섯은 돌 군집 쪽에 몰린다.
    /// 전체 개수는 기존 수준을 지키고, 계열 사이 군집이 서로 다른 자리에 생긴다.
    /// </summary>
    public class PropClusterTests
    {
        private static readonly int[] Seeds = { 1, 12345, 777 };
        private static readonly PropSeries[] AllSeries = { PropSeries.Grass, PropSeries.Flower, PropSeries.Fungus, PropSeries.Ground };

        private const int Side = 128;
        private static readonly int[] PlaneYs = { 40, 80, 120, 160 };
        private const int PlaneY = 40;
        private static readonly double Total = PlaneYs.Length * Side * Side;

        private static IEnumerable<Int3> Cells()
        {
            foreach (int y in PlaneYs)
            {
                for (int x = 0; x < Side; x++)
                {
                    for (int z = 0; z < Side; z++)
                    {
                        yield return new Int3(x, y, z);
                    }
                }
            }
        }

        [Test]
        public void SeriesDensity_IsDeterministic_AndBounded([ValueSource(nameof(AllSeries))] PropSeries series)
        {
            var a = new DetailScatter(12345);
            var b = new DetailScatter(12345);
            foreach (Int3 cell in Cells())
            {
                int value = a.SeriesDensityPercent(cell, series);
                Assert.AreEqual(value, b.SeriesDensityPercent(cell, series));
                Assert.That(value, Is.InRange(10, 420));
            }
        }

        [Test]
        public void SeriesDensity_MeanStaysNearOneHundredPercent([ValueSource(nameof(AllSeries))] PropSeries series)
        {
            foreach (int seed in Seeds)
            {
                var scatter = new DetailScatter(seed);
                double sum = 0;
                foreach (Int3 cell in Cells())
                {
                    sum += scatter.SeriesDensityPercent(cell, series);
                }

                double mean = sum / Total;
                Assert.That(mean, Is.InRange(85.0, 125.0), $"{series} seed {seed}");
            }
        }

        [Test]
        public void SeriesDensity_ChangesSmoothlyBetweenNeighbors([ValueSource(nameof(AllSeries))] PropSeries series)
        {
            var scatter = new DetailScatter(12345);
            var steps = new List<int>();
            foreach (int y in PlaneYs)
            {
                for (int x = 0; x < Side - 1; x++)
                {
                    for (int z = 0; z < Side - 1; z++)
                    {
                        int here = scatter.SeriesDensityPercent(new Int3(x, y, z), series);
                        steps.Add(Math.Abs(here - scatter.SeriesDensityPercent(new Int3(x + 1, y, z), series)));
                        steps.Add(Math.Abs(here - scatter.SeriesDensityPercent(new Int3(x, y, z + 1), series)));
                    }
                }
            }

            steps.Sort();
            int p99 = steps[(int)(steps.Count * 0.99)];

            // 예전 7칸 블록 패치는 패치 경계마다 이웃 칸에서 330 → 30 으로 뛰어 99번째 백분위가 300 이었다.
            Assert.That(p99, Is.LessThanOrEqualTo(95), $"{series} jumps between neighbors");
        }

        [Test]
        public void SeriesDensity_HasBothDenseAndSparsePatches([ValueSource(nameof(AllSeries))] PropSeries series)
        {
            var scatter = new DetailScatter(12345);
            int dense = 0;
            int sparse = 0;
            foreach (Int3 cell in Cells())
            {
                int value = scatter.SeriesDensityPercent(cell, series);
                if (value >= 200)
                {
                    dense++;
                }

                if (value <= 60)
                {
                    sparse++;
                }
            }

            double total = Total;
            Assert.That(dense / total, Is.InRange(0.08, 0.40), $"{series} dense share");
            Assert.That(sparse / total, Is.InRange(0.15, 0.65), $"{series} sparse share");
        }

        [Test]
        public void GrassAndGround_PatchesAreIndependent()
        {
            var scatter = new DetailScatter(12345);
            int grassOnly = 0;
            int groundOnly = 0;
            foreach (Int3 cell in Cells())
            {
                int grass = scatter.SeriesDensityPercent(cell, PropSeries.Grass);
                int ground = scatter.SeriesDensityPercent(cell, PropSeries.Ground);
                if (grass >= 200 && ground <= 60)
                {
                    grassOnly++;
                }

                if (ground >= 200 && grass <= 60)
                {
                    groundOnly++;
                }
            }

            double total = Side * Side;
            Assert.That(grassOnly / total, Is.GreaterThan(0.02), "grass patches without stones");
            Assert.That(groundOnly / total, Is.GreaterThan(0.02), "stone patches without grass");
        }

        [TestCase(PropSeries.Flower, PropSeries.Grass)]
        [TestCase(PropSeries.Fungus, PropSeries.Ground)]
        public void Follower_DensityIsHigherInsideItsHostPatch(PropSeries follower, PropSeries host)
        {
            foreach (int seed in Seeds)
            {
                var scatter = new DetailScatter(seed);
                double insideSum = 0;
                int inside = 0;
                double outsideSum = 0;
                int outside = 0;
                foreach (Int3 cell in Cells())
                {
                    int hostValue = scatter.SeriesDensityPercent(cell, host);
                    int followerValue = scatter.SeriesDensityPercent(cell, follower);
                    if (hostValue >= 200)
                    {
                        insideSum += followerValue;
                        inside++;
                    }
                    else if (hostValue <= 60)
                    {
                        outsideSum += followerValue;
                        outside++;
                    }
                }

                Assert.That(inside, Is.GreaterThan(100));
                Assert.That(outside, Is.GreaterThan(100));
                Assert.That((insideSum / inside) / (outsideSum / outside), Is.GreaterThanOrEqualTo(1.3), $"{follower} near {host}, seed {seed}");
            }
        }

        [Test]
        public void Flowers_ActuallyGatherInsideGrassPatches_OnPlacedProps()
        {
            var scatter = new DetailScatter(12345);
            int insideFlowers = 0;
            int inside = 0;
            int outsideFlowers = 0;
            int outside = 0;
            for (int plane = 0; plane < 4; plane++)
            {
                for (int x = 0; x < Side; x++)
                {
                    for (int z = 0; z < Side; z++)
                    {
                        var cell = new Int3(x, PlaneY + (plane * 16), z);
                        int grass = scatter.SeriesDensityPercent(cell, PropSeries.Grass);
                        bool flower = BiomeProps.SeriesOf(scatter.PropAt(cell, BiomeKind.Grass, SurfaceZone.Plain)) == PropSeries.Flower;
                        if (grass >= 150)
                        {
                            inside++;
                            insideFlowers += flower ? 1 : 0;
                        }
                        else if (grass < 100)
                        {
                            outside++;
                            outsideFlowers += flower ? 1 : 0;
                        }
                    }
                }
            }

            double insideRate = insideFlowers / (double)inside;
            double outsideRate = outsideFlowers / (double)outside;
            Assert.That(insideRate / outsideRate, Is.GreaterThanOrEqualTo(1.3));
        }

        [TestCase(BiomeKind.Grass, SurfaceZone.Plain)]
        [TestCase(BiomeKind.Forest, SurfaceZone.Grove)]
        [TestCase(BiomeKind.Mushroom, SurfaceZone.MyceliumFloor)]
        public void TotalPropCount_StaysNearTheBaseline(BiomeKind biome, SurfaceZone zone)
        {
            var scatter = new DetailScatter(12345);
            int placed = 0;
            int cells = 0;
            for (int plane = 0; plane < 4; plane++)
            {
                for (int x = 0; x < Side; x++)
                {
                    for (int z = 0; z < Side; z++)
                    {
                        cells++;
                        if (scatter.PropAt(new Int3(x, PlaneY + (plane * 16), z), biome, zone) != BiomeProp.None)
                        {
                            placed++;
                        }
                    }
                }
            }

            int baseline = scatter.BasePropPermilleSum(biome);
            double expected = cells * baseline / 1000.0;
            Assert.That(placed, Is.InRange(expected * 0.75, expected * 1.30), $"{biome} placed {placed}, expected about {expected:F0}");
        }

        [Test]
        public void PropAt_IsDeterministic_AfterTheClusterChange()
        {
            var a = new DetailScatter(12345);
            var b = new DetailScatter(12345);
            foreach (Int3 cell in Cells())
            {
                Assert.AreEqual(a.PropAt(cell, BiomeKind.Forest, SurfaceZone.Grove), b.PropAt(cell, BiomeKind.Forest, SurfaceZone.Grove));
            }
        }
    }
}
