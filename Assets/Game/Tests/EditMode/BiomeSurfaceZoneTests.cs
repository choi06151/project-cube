using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 9군계 시각 정체성 1단계: 군계별 지표 특수 구역(수레길·물틈·용암 홈·2단 수면·사암 기둥·광맥 등)의 판정과
    /// 그에 따른 고도 변화. 비율 범위는 PROVISIONAL(확정 아님) 시험값이다.
    /// </summary>
    public class BiomeSurfaceZoneTests
    {
        private const int Seed = 12345;
        private const int Step = 3;

        private static readonly BiomeKind[] SetA =
        {
            BiomeKind.Grass, BiomeKind.Forest, BiomeKind.Snow, BiomeKind.Ice, BiomeKind.Volcano, BiomeKind.Lake,
        };

        private static readonly BiomeKind[] SetB =
        {
            BiomeKind.Desert, BiomeKind.Crystal, BiomeKind.Mushroom, BiomeKind.Grass, BiomeKind.Lake, BiomeKind.Forest,
        };

        private static readonly Dictionary<BiomeKind, SurfaceZone[]> Allowed = new()
        {
            // 초원·숲의 얕은 물은 작은 연못이다(디렉터 결정 2026-12-12).
            { BiomeKind.Grass, new[] { SurfaceZone.Plain, SurfaceZone.CartPath, SurfaceZone.ShallowWater } },
            { BiomeKind.Forest, new[] { SurfaceZone.Grove, SurfaceZone.Clearing, SurfaceZone.ShallowWater } },
            { BiomeKind.Snow, new[] { SurfaceZone.PackedSnow, SurfaceZone.DeepSnow } },
            // 빙판은 얼음판과 진짜 물이 섞인다(디렉터 결정 2026-12-20: 검은 물틈 구덩이 대신 호수와 같은 물). 물틈(Crevasse)은 더 만들지 않는다.
            { BiomeKind.Ice, new[] { SurfaceZone.SmoothIce, SurfaceZone.FrostRim, SurfaceZone.ShallowWater, SurfaceZone.DeepWater } },
            { BiomeKind.Volcano, new[] { SurfaceZone.Basalt, SurfaceZone.LavaGroove } },
            { BiomeKind.Lake, new[] { SurfaceZone.Shore, SurfaceZone.ShallowWater, SurfaceZone.DeepWater } },
            { BiomeKind.Desert, new[] { SurfaceZone.DuneWindward, SurfaceZone.DuneSlip, SurfaceZone.Sandstone } },
            { BiomeKind.Crystal, new[] { SurfaceZone.HostRock, SurfaceZone.CrystalVein } },
            { BiomeKind.Mushroom, new[] { SurfaceZone.MyceliumFloor, SurfaceZone.CapShelf } },
        };

        private sealed class Sample
        {
            public int Total;
            public readonly Dictionary<SurfaceZone, int> Zones = new();
            public readonly Dictionary<SurfaceZone, long> ElevationSum = new();

            public double Fraction(SurfaceZone zone) => Total == 0 ? 0 : (Zones.TryGetValue(zone, out int n) ? n : 0) / (double)Total;

            public double MeanElevation(SurfaceZone zone) => Zones.TryGetValue(zone, out int n) && n > 0 ? ElevationSum[zone] / (double)n : double.NaN;
        }

        private static Sample Collect(BiomeKind[] set, BiomeKind biome, out TerrainField field)
        {
            BiomeMap map = BiomeMap.ForSeed(Seed, set);
            field = new TerrainField(Seed, SlotScale.BaselineSlotCells, map);
            var sample = new Sample();
            int last = field.WorldSize - 1;
            int margin = field.SlotSize / 8;
            for (int face = 0; face < 6; face++)
            {
                int axis = face / 2;
                int along = (face % 2) == 0 ? 0 : last;
                for (int u = margin; u < last - margin; u += Step)
                {
                    for (int v = margin; v < last - margin; v += Step)
                    {
                        Int3 cell = axis == 0 ? new Int3(along, u, v) : axis == 1 ? new Int3(v, along, u) : new Int3(u, v, along);
                        if (field.BiomeAt(cell) != biome)
                        {
                            continue;
                        }

                        SurfaceZone zone = field.ZoneAt(cell);
                        sample.Total++;
                        sample.Zones[zone] = (sample.Zones.TryGetValue(zone, out int n) ? n : 0) + 1;
                        sample.ElevationSum[zone] = (sample.ElevationSum.TryGetValue(zone, out long s) ? s : 0) + field.ElevationAt(cell);
                    }
                }
            }

            return sample;
        }

        private static BiomeKind[] SetOf(BiomeKind biome)
        {
            return Array.IndexOf(SetA, biome) >= 0 ? SetA : SetB;
        }

        [TestCase(BiomeKind.Grass, SurfaceZone.CartPath, 0.04, 0.30)]
        [TestCase(BiomeKind.Forest, SurfaceZone.Clearing, 0.10, 0.45)]
        [TestCase(BiomeKind.Snow, SurfaceZone.PackedSnow, 0.08, 0.50)]
        [TestCase(BiomeKind.Volcano, SurfaceZone.LavaGroove, 0.03, 0.30)]
        [TestCase(BiomeKind.Desert, SurfaceZone.Sandstone, 0.03, 0.30)]
        [TestCase(BiomeKind.Crystal, SurfaceZone.CrystalVein, 0.03, 0.40)]
        [TestCase(BiomeKind.Mushroom, SurfaceZone.CapShelf, 0.15, 0.70)]
        public void SignatureZone_AppearsInPlausibleShare(BiomeKind biome, SurfaceZone zone, double min, double max)
        {
            Sample sample = Collect(SetOf(biome), biome, out _);
            Assert.That(sample.Total, Is.GreaterThan(500), $"{biome} sample too small");
            double fraction = sample.Fraction(zone);
            Assert.That(fraction, Is.InRange(min, max), $"{biome}/{zone} share {fraction:F3}");
        }

        [TestCaseSource(nameof(AllBiomes))]
        public void Zones_BelongToTheirBiome(BiomeKind biome)
        {
            Sample sample = Collect(SetOf(biome), biome, out _);
            Assert.That(sample.Total, Is.GreaterThan(500));
            foreach (SurfaceZone zone in sample.Zones.Keys)
            {
                Assert.That(Allowed[biome], Does.Contain(zone), $"{biome} produced foreign zone {zone}");
            }
        }

        [Test]
        public void LakeSlots_AreMostlyWater_WithBothShallowAndDeep()
        {
            Sample sample = Collect(SetA, BiomeKind.Lake, out _);
            double water = sample.Fraction(SurfaceZone.ShallowWater) + sample.Fraction(SurfaceZone.DeepWater);
            Assert.That(water, Is.GreaterThanOrEqualTo(0.50), $"water share {water:F3}");
            Assert.That(sample.Fraction(SurfaceZone.ShallowWater), Is.GreaterThan(0.05));
            Assert.That(sample.Fraction(SurfaceZone.DeepWater), Is.GreaterThan(0.05));
        }

        [Test]
        public void IceSlots_MixRealWaterAndIce_WithBothShallowAndDeep()
        {
            // 호수처럼 한쪽이 물인 것이 아니라 물과 얼음판이 섞인 땅. 물이 대부분은 아니고(호수와 구분), 얼음판도 넓게 남는다.
            Sample sample = Collect(SetA, BiomeKind.Ice, out _);
            double water = sample.Fraction(SurfaceZone.ShallowWater) + sample.Fraction(SurfaceZone.DeepWater);
            Assert.That(water, Is.InRange(0.20, 0.50), $"water share {water:F3}");
            Assert.That(sample.Fraction(SurfaceZone.ShallowWater), Is.GreaterThan(0.03));
            Assert.That(sample.Fraction(SurfaceZone.DeepWater), Is.GreaterThan(0.03));
            Assert.That(sample.Fraction(SurfaceZone.SmoothIce), Is.GreaterThan(0.25), "얼음판이 넓게 남아야 한다");
            Assert.That(sample.Fraction(SurfaceZone.Crevasse), Is.EqualTo(0.0));
        }

        [Test]
        public void IceWater_IsLowerThanIcePlates_AndLavaGroove_IsLowerThanBasalt()
        {
            Sample ice = Collect(SetA, BiomeKind.Ice, out _);
            Assert.That(ice.MeanElevation(SurfaceZone.ShallowWater), Is.LessThan(ice.MeanElevation(SurfaceZone.SmoothIce) - 1.0));
            Assert.That(ice.MeanElevation(SurfaceZone.DeepWater), Is.LessThan(ice.MeanElevation(SurfaceZone.SmoothIce) - 1.0));
            Sample volcano = Collect(SetA, BiomeKind.Volcano, out _);
            Assert.That(volcano.MeanElevation(SurfaceZone.LavaGroove), Is.LessThan(volcano.MeanElevation(SurfaceZone.Basalt) - 1.0));
        }

        [Test]
        public void SandstoneMesas_StandAboveTheDunes()
        {
            Sample desert = Collect(SetB, BiomeKind.Desert, out _);
            double dunes = (desert.MeanElevation(SurfaceZone.DuneWindward) + desert.MeanElevation(SurfaceZone.DuneSlip)) / 2.0;
            Assert.That(desert.MeanElevation(SurfaceZone.Sandstone), Is.GreaterThan(dunes + 2.0));
        }

        [Test]
        public void SameSeed_GivesIdenticalZones()
        {
            Sample a = Collect(SetA, BiomeKind.Ice, out _);
            Sample b = Collect(SetA, BiomeKind.Ice, out _);
            foreach (KeyValuePair<SurfaceZone, int> pair in a.Zones)
            {
                Assert.That(b.Zones[pair.Key], Is.EqualTo(pair.Value));
            }
        }

        private static IEnumerable<BiomeKind> AllBiomes()
        {
            foreach (BiomeKind biome in Enum.GetValues(typeof(BiomeKind)))
            {
                yield return biome;
            }
        }
    }
}
