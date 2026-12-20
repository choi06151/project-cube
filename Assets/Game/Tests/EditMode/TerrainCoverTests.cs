using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 지형을 따라가는 식생(호수·빙판 2026-12-12 채택, 설원·사막 2026-12-12 채택, 화산·수정 2026-12-12 채택, 초원·숲·버섯 시안): 물가와 턱 발치·물틈 가장자리·용암 곁·광맥 발치에는 무리 지어 모이고
    /// 너른 바닥과 징검길은 이동·전투 공간으로 비워 둔다. 문턱값은 PROVISIONAL(확정 아님)이다.
    /// </summary>
    public class TerrainCoverTests
    {
        private const int Step = 2;

        private static readonly int[] Seeds = { 1, 12345, 777 };

        private static readonly BiomeKind[] FaceSet =
        {
            BiomeKind.Grass, BiomeKind.Forest, BiomeKind.Snow, BiomeKind.Ice, BiomeKind.Volcano, BiomeKind.Lake,
        };

        private static readonly BiomeKind[] DesertFaceSet =
        {
            BiomeKind.Desert, BiomeKind.Crystal, BiomeKind.Mushroom, BiomeKind.Grass, BiomeKind.Lake, BiomeKind.Forest,
        };

        private static readonly Dictionary<(int Seed, bool Desert), TerrainField> Fields = new();

        private static readonly Dictionary<(int Seed, BiomeKind Biome), Sample[,]> Maps = new();

        [OneTimeTearDown]
        public void ReleaseFields()
        {
            Fields.Clear();
            Maps.Clear();
        }

        [Test]
        public void LakePlaces_FollowWaterAndCauseway([ValueSource(nameof(Seeds))] int seed)
        {
            TerrainField field = FieldOf(seed);
            var counts = new Dictionary<CoverPlace, int>();
            foreach (Sample s in MapOf(seed, BiomeKind.Lake))
            {
                counts[s.Place] = counts.TryGetValue(s.Place, out int n) ? n + 1 : 1;
                if (field.IsCausewayAt(s.Cell))
                {
                    Assert.AreEqual(CoverPlace.None, s.Place, $"징검길 {s.Cell}");
                }
                else if (s.Zone == SurfaceZone.DeepWater)
                {
                    Assert.That(s.Place, Is.EqualTo(CoverPlace.None).Or.EqualTo(CoverPlace.DeepEdge).Or.EqualTo(CoverPlace.OpenWater), $"깊은 물 {s.Cell}");
                }
                else if (s.Place == CoverPlace.Waterline || s.Place == CoverPlace.Shallows)
                {
                    Assert.AreEqual(SurfaceZone.ShallowWater, s.Zone, $"{s.Place} {s.Cell}");
                }
                else if (s.Place != CoverPlace.None)
                {
                    Assert.AreEqual(SurfaceZone.Shore, s.Zone, $"{s.Place} {s.Cell}");
                }
            }

            foreach (CoverPlace place in new[] { CoverPlace.Open, CoverPlace.Waterline, CoverPlace.Shallows, CoverPlace.Beach, CoverPlace.Bank, CoverPlace.DeepEdge, CoverPlace.OpenWater })
            {
                Assert.That(counts.TryGetValue(place, out int n) ? n : 0, Is.GreaterThan(500), $"시드 {seed}: {place} 자리가 거의 없다");
            }
        }

        [Test]
        public void IcePlaces_FollowLedgesAndCracks([ValueSource(nameof(Seeds))] int seed)
        {
            var counts = new Dictionary<CoverPlace, int>();
            int total = 0;
            foreach (Sample s in MapOf(seed, BiomeKind.Ice))
            {
                bool water = s.Zone == SurfaceZone.ShallowWater || s.Zone == SurfaceZone.DeepWater;
                if (!water)
                {
                    total++;
                }

                counts[s.Place] = counts.TryGetValue(s.Place, out int n) ? n + 1 : 1;
                Assert.AreEqual(water, s.Place == CoverPlace.None, $"물만 비운다 {s.Cell}");
                Assert.AreEqual(s.Zone == SurfaceZone.FrostRim, s.Place == CoverPlace.CrackRim, $"서리 테두리 {s.Cell}");
            }

            // 빙판은 북극 해빙처럼 납작해(디렉터 요청 2026-12-20) 높은 절벽 턱이 거의 없다. 물가 서리 테두리만 넓게 남아야 한다.
            foreach (CoverPlace place in new[] { CoverPlace.CrackRim })
            {
                Assert.That(counts.TryGetValue(place, out int n) ? n : 0, Is.GreaterThan(500), $"시드 {seed}: {place} 자리가 거의 없다");
            }

            Assert.That(counts[CoverPlace.Open] / (double)total, Is.GreaterThan(0.5), $"시드 {seed}: 물 밖에 너른 얼음판이 남아야 한다");
        }

        [Test]
        public void LedgeFoot_IsBelowAWall_AndLedgeTopAboveOne(
            [ValueSource(nameof(Seeds))] int seed,
            [Values(BiomeKind.Ice, BiomeKind.Snow, BiomeKind.Desert, BiomeKind.Volcano, BiomeKind.Crystal)] BiomeKind biome)
        {
            TerrainField field = FieldOf(seed, biome);
            int ledges = 0;
            foreach (Sample s in MapOf(seed, biome))
            {
                if (s.Place != CoverPlace.LedgeFoot && s.Place != CoverPlace.LedgeTop)
                {
                    continue;
                }

                ledges++;
                int here = field.ElevationAt(s.Cell);
                int extreme = 0;
                for (int du = -4; du <= 4; du++)
                {
                    for (int dv = -4; dv <= 4; dv++)
                    {
                        int difference = field.ElevationAt(CellOn(field, s.Face, s.U + du, s.V + dv)) - here;
                        extreme = s.Place == CoverPlace.LedgeFoot ? Math.Max(extreme, difference) : Math.Max(extreme, -difference);
                    }
                }

                Assert.That(extreme, Is.GreaterThanOrEqualTo(2), $"{s.Place} {s.Cell} 곁에 벽이 없다");
            }

            Assert.That(ledges, Is.GreaterThan(1000), $"시드 {seed}: {biome} 턱 자리가 거의 없다");
        }

        [Test]
        public void VolcanoPlaces_FollowLava([ValueSource(nameof(Seeds))] int seed)
        {
            TerrainField field = FieldOf(seed, BiomeKind.Volcano);
            var counts = new Dictionary<CoverPlace, int>();
            int total = 0;
            int near = 0;
            foreach (Sample s in MapOf(seed, BiomeKind.Volcano))
            {
                total++;
                counts[s.Place] = counts.TryGetValue(s.Place, out int n) ? n + 1 : 1;
                if (s.Zone == SurfaceZone.LavaGroove)
                {
                    Assert.AreEqual(CoverPlace.None, s.Place, $"용암 위는 비운다 {s.Cell}");
                }
                else if (s.Place == CoverPlace.LavaRim)
                {
                    near += IsZoneNear(field, s, SurfaceZone.LavaGroove, 40) ? 1 : 0;
                }
            }

            Assert.That(counts.TryGetValue(CoverPlace.LavaRim, out int rim) ? rim : 0, Is.GreaterThan(1000), $"시드 {seed}: 용암 곁 자리가 거의 없다");

            // 용암이 고이다 만 얕은 웅덩이 자국은 곁에 용암이 없을 수 있다.
            Assert.That(near / (double)rim, Is.GreaterThan(0.9), $"시드 {seed}: 용암에서 먼 자리가 많다");
            Assert.That(counts[CoverPlace.Open] / (double)total, Is.GreaterThan(0.35), $"시드 {seed}: 너른 바닥이 남아야 한다");
        }

        [Test]
        public void CrystalPlaces_FollowVeins([ValueSource(nameof(Seeds))] int seed)
        {
            TerrainField field = FieldOf(seed, BiomeKind.Crystal);
            var counts = new Dictionary<CoverPlace, int>();
            int total = 0;
            int near = 0;
            foreach (Sample s in MapOf(seed, BiomeKind.Crystal))
            {
                total++;
                counts[s.Place] = counts.TryGetValue(s.Place, out int n) ? n + 1 : 1;
                Assert.AreEqual(s.Zone == SurfaceZone.CrystalVein, s.Place == CoverPlace.VeinTop, $"광맥 위 {s.Cell}");
                if (s.Place == CoverPlace.VeinRim)
                {
                    near += IsZoneNear(field, s, SurfaceZone.CrystalVein, 40) ? 1 : 0;
                }
            }

            Assert.That(counts.TryGetValue(CoverPlace.VeinRim, out int rim) ? rim : 0, Is.GreaterThan(1000), $"시드 {seed}: 광맥 발치 자리가 거의 없다");

            // 한두 칸으로 가늘어진 광맥 끝은 여러 방향으로 찾아도 놓칠 수 있다.
            Assert.That(near / (double)rim, Is.GreaterThan(0.9), $"시드 {seed}: 광맥에서 먼 자리가 많다");
            Assert.That(counts[CoverPlace.Open] / (double)total, Is.GreaterThan(0.35), $"시드 {seed}: 너른 바닥이 남아야 한다");
        }

        [TestCase(BiomeKind.Lake, CoverPlace.Waterline)]
        [TestCase(BiomeKind.Lake, CoverPlace.Bank)]
        [TestCase(BiomeKind.Ice, CoverPlace.LedgeFoot)]
        [TestCase(BiomeKind.Ice, CoverPlace.CrackRim)]
        [TestCase(BiomeKind.Snow, CoverPlace.LedgeFoot)]
        [TestCase(BiomeKind.Desert, CoverPlace.LedgeFoot)]
        [TestCase(BiomeKind.Volcano, CoverPlace.LavaRim)]
        [TestCase(BiomeKind.Volcano, CoverPlace.LedgeFoot)]
        [TestCase(BiomeKind.Crystal, CoverPlace.VeinRim)]
        [TestCase(BiomeKind.Crystal, CoverPlace.VeinTop)]
        [TestCase(BiomeKind.Grass, CoverPlace.Waterline)]
        [TestCase(BiomeKind.Forest, CoverPlace.Waterline)]
        [TestCase(BiomeKind.Mushroom, CoverPlace.LedgeFoot)]
        public void EdgePlaces_AreMuchDenserThanOpenGround(BiomeKind biome, CoverPlace place)
        {
            foreach (int seed in Seeds)
            {
                double edge = Density(seed, biome, place);
                double open = Density(seed, biome, CoverPlace.Open);
                Assert.That(edge, Is.GreaterThanOrEqualTo(0.15), $"시드 {seed}: {biome}/{place} 가 비어 보인다");
                Assert.That(edge, Is.GreaterThanOrEqualTo(open * 2.5), $"시드 {seed}: {biome}/{place} 밀도 {edge:0.000}, 너른 바닥 {open:0.000}");
            }
        }

        [TestCase(BiomeKind.Lake)]
        [TestCase(BiomeKind.Ice)]
        [TestCase(BiomeKind.Snow)]
        [TestCase(BiomeKind.Desert)]
        [TestCase(BiomeKind.Volcano)]
        [TestCase(BiomeKind.Crystal)]
        [TestCase(BiomeKind.Mushroom)]
        public void OpenGround_StaysOpen(BiomeKind biome)
        {
            foreach (int seed in Seeds)
            {
                Assert.That(Density(seed, biome, CoverPlace.Open), Is.InRange(0.03, 0.12), $"시드 {seed}: {biome} 너른 바닥");
            }
        }

        [TestCase(BiomeKind.Lake, CoverPlace.Waterline)]
        [TestCase(BiomeKind.Lake, CoverPlace.Shallows)]
        [TestCase(BiomeKind.Ice, CoverPlace.CrackRim)]
        [TestCase(BiomeKind.Snow, CoverPlace.LedgeFoot)]
        [TestCase(BiomeKind.Desert, CoverPlace.LedgeFoot)]
        [TestCase(BiomeKind.Volcano, CoverPlace.LavaRim)]
        [TestCase(BiomeKind.Crystal, CoverPlace.VeinRim)]
        [TestCase(BiomeKind.Mushroom, CoverPlace.LedgeFoot)]
        [TestCase(BiomeKind.Forest, CoverPlace.Open)]
        public void Cover_GrowsInClumpsWithGaps(BiomeKind biome, CoverPlace place)
        {
            const int Window = 5;
            foreach (int seed in Seeds)
            {
                Sample[,] map = MapOf(seed, biome);
                int windows = 0;
                int empty = 0;
                int packed = 0;
                for (int u = 0; u + Window <= map.GetLength(0); u += Window)
                {
                    for (int v = 0; v + Window <= map.GetLength(1); v += Window)
                    {
                        int cells = 0;
                        int props = 0;
                        for (int du = 0; du < Window; du++)
                        {
                            for (int dv = 0; dv < Window; dv++)
                            {
                                Sample s = map[u + du, v + dv];
                                cells += s.Place == place ? 1 : 0;
                                props += s.Place == place && s.Prop != BiomeProp.None ? 1 : 0;
                            }
                        }

                        if (cells < 6)
                        {
                            continue;
                        }

                        windows++;
                        empty += props <= cells * 0.1 ? 1 : 0;
                        packed += props >= cells * 0.35 ? 1 : 0;
                    }
                }

                Assert.That(windows, Is.GreaterThan(50), $"시드 {seed}: {place} 표본이 모자라다");
                Assert.That(empty / (double)windows, Is.GreaterThanOrEqualTo(0.2), $"시드 {seed}: {biome}/{place} 에 드나들 빈틈이 없다");
                Assert.That(packed / (double)windows, Is.GreaterThanOrEqualTo(0.15), $"시드 {seed}: {biome}/{place} 에 무리가 없다");
            }
        }

        [TestCase(BiomeKind.Lake)]
        [TestCase(BiomeKind.Ice)]
        [TestCase(BiomeKind.Snow)]
        [TestCase(BiomeKind.Desert)]
        [TestCase(BiomeKind.Volcano)]
        [TestCase(BiomeKind.Crystal)]
        [TestCase(BiomeKind.Grass)]
        [TestCase(BiomeKind.Forest)]
        [TestCase(BiomeKind.Mushroom)]
        public void Cover_KeepsOwnBiomeAndForbiddenGround(BiomeKind biome)
        {
            var seen = new HashSet<BiomeProp>();
            foreach (int seed in Seeds)
            {
                var scatter = new DetailScatter(seed);
                foreach (Sample s in MapOf(seed, biome))
                {
                    TreeKind tree = scatter.TreeAt(s.Cell, biome, s.Zone, s.Place);
                    if (s.Place == CoverPlace.None)
                    {
                        Assert.AreEqual(BiomeProp.None, s.Prop, $"비울 자리 {s.Cell}");
                        Assert.AreEqual(TreeKind.None, tree, $"비울 자리 {s.Cell}");
                    }

                    if (s.Prop != BiomeProp.None)
                    {
                        seen.Add(s.Prop);
                        // 연못 갈대·수련은 초원과 숲이 같이 쓴다.
                        bool pond = s.Prop == BiomeProp.PondReed || s.Prop == BiomeProp.PondLily;
                        Assert.AreEqual(pond ? BiomeKind.Grass : biome, BiomeProps.HomeBiome(s.Prop), $"{s.Prop}");
                        Assert.AreNotEqual(PropSeries.None, BiomeProps.SeriesOf(s.Prop), $"{s.Prop}");
                    }

                    Assert.That(LargeOf(biome), Does.Contain(tree), $"{biome} {s.Cell}");
                }
            }

            BiomeProp[] added = biome switch
            {
                BiomeKind.Ice => new[] { BiomeProp.IceRubble },
                BiomeKind.Snow => new[] { BiomeProp.SnowBush, BiomeProp.SnowRock },
                BiomeKind.Desert => new[] { BiomeProp.DesertPear, BiomeProp.DesertRock },
                BiomeKind.Volcano => new[] { BiomeProp.VolcanoRock },
                BiomeKind.Crystal => new[] { BiomeProp.CrystalCluster, BiomeProp.CrystalRock },
                BiomeKind.Grass or BiomeKind.Forest => new[] { BiomeProp.PondReed, BiomeProp.PondLily },
                BiomeKind.Mushroom => new[] { BiomeProp.MushroomCapWart },
                _ => new[] { BiomeProp.LakeBush, BiomeProp.LakeDriftwood, BiomeProp.LakeRock },
            };
            Assert.That(seen, Is.SupersetOf(added), $"{biome} 새 소품이 나오지 않는다");
        }

        [Test]
        public void DeepWater_HoldsOnlyFloatingOrStandingThings([ValueSource(nameof(Seeds))] int seed)
        {
            var scatter = new DetailScatter(seed);
            foreach (Sample s in MapOf(seed, BiomeKind.Lake))
            {
                if (s.Zone != SurfaceZone.DeepWater)
                {
                    continue;
                }

                Assert.That(s.Prop, Is.EqualTo(BiomeProp.None).Or.EqualTo(BiomeProp.LakeLily).Or.EqualTo(BiomeProp.LakeRock), $"{s.Cell}");
                Assert.AreEqual(TreeKind.None, scatter.TreeAt(s.Cell, BiomeKind.Lake, s.Zone, s.Place), $"{s.Cell}");
            }

            Assert.That(Density(seed, BiomeKind.Lake, CoverPlace.OpenWater), Is.InRange(0.01, 0.10), $"시드 {seed}: 호수 가운데");
            Assert.That(Density(seed, BiomeKind.Lake, CoverPlace.DeepEdge), Is.InRange(0.06, 0.35), $"시드 {seed}: 여울 밖");
        }

        [TestCase(BiomeKind.Lake, SurfaceZone.DeepWater)]
        [TestCase(BiomeKind.Ice, SurfaceZone.SmoothIce)]
        [TestCase(BiomeKind.Snow, SurfaceZone.DeepSnow)]
        [TestCase(BiomeKind.Desert, SurfaceZone.DuneSlip)]
        [TestCase(BiomeKind.Volcano, SurfaceZone.Basalt)]
        [TestCase(BiomeKind.Crystal, SurfaceZone.HostRock)]
        [TestCase(BiomeKind.Grass, SurfaceZone.Plain)]
        [TestCase(BiomeKind.Forest, SurfaceZone.Grove)]
        [TestCase(BiomeKind.Mushroom, SurfaceZone.MyceliumFloor)]
        public void WideGround_IsBrokenIntoTones_EverywhereYouLook(BiomeKind biome, SurfaceZone zone)
        {
            // 화면에 보이는 크기(약 40칸) 안에는 거의 항상 두 가지 이상의 바닥이 보여야 한다.
            const int Window = 20;
            foreach (int seed in Seeds)
            {
                TerrainField field = FieldOf(seed, biome);
                var scatter = new DetailScatter(seed);
                Sample[,] map = MapOf(seed, biome);
                var counts = new Dictionary<GroundTone, int>();
                int total = 0;
                int windows = 0;
                int varied = 0;
                for (int u = 0; u + Window <= map.GetLength(0); u += Window)
                {
                    for (int v = 0; v + Window <= map.GetLength(1); v += Window)
                    {
                        var seen = new Dictionary<GroundTone, int>();
                        int cells = 0;
                        for (int i = 0; i < Window * Window; i++)
                        {
                            Sample s = map[u + (i / Window), v + (i % Window)];
                            GroundTone tone = scatter.GroundToneAt(s.Cell, s.Zone, field.WaterDepthAt(s.Cell));
                            if (s.Zone != zone)
                            {
                                if (biome == BiomeKind.Ice && s.Zone == SurfaceZone.DeepWater)
                                {
                                    continue;
                                }

                                Assert.AreEqual(GroundTone.Base, tone, $"{s.Zone} 은 뜻이 있는 색이라 바꾸지 않는다 {s.Cell}");
                                continue;
                            }

                            cells++;
                            total++;
                            seen[tone] = seen.TryGetValue(tone, out int n) ? n + 1 : 1;
                            counts[tone] = counts.TryGetValue(tone, out int m) ? m + 1 : 1;
                        }

                        if (cells < Window * Window / 2)
                        {
                            continue;
                        }

                        windows++;
                        int clear = 0;
                        foreach (int n in seen.Values)
                        {
                            clear += n >= cells * 0.04 ? 1 : 0;
                        }

                        varied += clear >= 2 ? 1 : 0;
                    }
                }

                Assert.That(counts.Count, Is.EqualTo(biome == BiomeKind.Lake || biome == BiomeKind.Ice || biome == BiomeKind.Desert ? 4 : 3), $"시드 {seed}: {biome} 무늬 종류");
                foreach (KeyValuePair<GroundTone, int> pair in counts)
                {
                    Assert.That(pair.Value / (double)total, Is.InRange(0.015, 0.70), $"시드 {seed}: {biome} {pair.Key}");
                }

                Assert.That(varied / (double)windows, Is.GreaterThanOrEqualTo(0.85), $"시드 {seed}: {biome} 한 색으로만 보이는 화면이 많다");
            }
        }

        [TestCase(BiomeKind.Lake, CoverPlace.Bank)]
        [TestCase(BiomeKind.Ice, CoverPlace.LedgeTop)]
        [TestCase(BiomeKind.Desert, CoverPlace.LedgeFoot)]
        [TestCase(BiomeKind.Volcano, CoverPlace.LavaRim)]
        [TestCase(BiomeKind.Crystal, CoverPlace.VeinRim)]
        [TestCase(BiomeKind.Mushroom, CoverPlace.LedgeFoot)]
        public void LargeObjects_GatherAtTheEdge_NotOnOpenGround(BiomeKind biome, CoverPlace place)
        {
            foreach (int seed in Seeds)
            {
                var scatter = new DetailScatter(seed);
                int edge = 0;
                int edgeCells = 0;
                int open = 0;
                int openCells = 0;
                foreach (Sample s in MapOf(seed, biome))
                {
                    bool tree = scatter.TreeAt(s.Cell, biome, s.Zone, s.Place) != TreeKind.None;
                    edgeCells += s.Place == place ? 1 : 0;
                    edge += s.Place == place && tree ? 1 : 0;
                    openCells += s.Place == CoverPlace.Open ? 1 : 0;
                    open += s.Place == CoverPlace.Open && tree ? 1 : 0;
                }

                Assert.That(edge / (double)edgeCells, Is.GreaterThanOrEqualTo(3.0 * open / openCells), $"시드 {seed}: {biome}/{place}");
                Assert.That(edge, Is.GreaterThan(0), $"시드 {seed}: {biome}/{place}");
            }
        }

        [Test]
        public void SnowPines_StandInGrovesWithClearings([ValueSource(nameof(Seeds))] int seed)
        {
            const int Window = 12;
            var scatter = new DetailScatter(seed);
            Sample[,] map = MapOf(seed, BiomeKind.Snow);
            int windows = 0;
            int clear = 0;
            int grove = 0;
            int pines = 0;
            for (int u = 0; u + Window <= map.GetLength(0); u += Window)
            {
                for (int v = 0; v + Window <= map.GetLength(1); v += Window)
                {
                    int trees = 0;
                    for (int i = 0; i < Window * Window; i++)
                    {
                        Sample s = map[u + (i / Window), v + (i % Window)];
                        trees += scatter.TreeAt(s.Cell, BiomeKind.Snow, s.Zone, s.Place) != TreeKind.None ? 1 : 0;
                    }

                    windows++;
                    pines += trees;
                    clear += trees <= Window * Window * 0.03 ? 1 : 0;
                    grove += trees >= Window * Window * 0.18 ? 1 : 0;
                }
            }

            Assert.That(clear / (double)windows, Is.InRange(0.35, 0.80), $"시드 {seed}: 빈 눈밭");
            Assert.That(grove / (double)windows, Is.GreaterThanOrEqualTo(0.12), $"시드 {seed}: 침엽수 무리");
            Assert.That(pines / (double)(windows * Window * Window), Is.InRange(0.04, 0.14), $"시드 {seed}: 나무 총량");
        }

        [Test]
        public void Cover_IsDeterministic()
        {
            TerrainField first = FieldOf(777);
            var second = new TerrainField(777, SlotScale.DefaultSlotCells, BiomeMap.ForSeed(777, FaceSet));
            var scatter = new DetailScatter(777);
            foreach (BiomeKind biome in new[] { BiomeKind.Lake, BiomeKind.Ice })
            {
                int face = FaceOf(first, biome);
                for (int u = 3; u < first.WorldSize; u += 29)
                {
                    for (int v = 3; v < first.WorldSize; v += 29)
                    {
                        Int3 cell = CellOn(first, face, u, v);
                        CoverPlace place = second.CoverPlaceAt(cell);
                        Assert.AreEqual(first.CoverPlaceAt(cell), place);
                        Assert.AreEqual(scatter.PropAt(cell, biome, first.ZoneAt(cell), place), new DetailScatter(777).PropAt(cell, biome, second.ZoneAt(cell), place));
                    }
                }
            }
        }

        // 초원 풀밭의 작은 식생은 장소 규칙(§59)이 이미 나눠 두었으므로 연못에서 먼 곳은 예전 배치 그대로다.
        [Test]
        public void GrassAwayFromPonds_KeepsItsCurrentSmallCover()
        {
            var scatter = new DetailScatter(12345);
            for (int x = 0; x < 300; x += 7)
            {
                var cell = new Int3(x, 1187, x * 3);
                Assert.AreEqual(scatter.PropAt(cell, BiomeKind.Grass, SurfaceZone.Plain), scatter.PropAt(cell, BiomeKind.Grass, SurfaceZone.Plain, CoverPlace.Open));
                Assert.AreEqual(scatter.PropAt(cell, BiomeKind.Grass, SurfaceZone.Plain), scatter.PropAt(cell, BiomeKind.Grass, SurfaceZone.Plain, CoverPlace.LedgeFoot));
            }
        }

        [Test]
        public void PondPlaces_FollowTheWater([ValueSource(nameof(Seeds))] int seed)
        {
            foreach (BiomeKind biome in new[] { BiomeKind.Grass, BiomeKind.Forest })
            {
                TerrainField field = FieldOf(seed, biome);
                var scatter = new DetailScatter(seed);
                int waterline = 0;
                foreach (Sample s in MapOf(seed, biome))
                {
                    bool water = field.WaterDepthAt(s.Cell) > 0;
                    TreeKind tree = scatter.TreeAt(s.Cell, biome, s.Zone, s.Place);
                    if (water)
                    {
                        Assert.That(s.Place, Is.EqualTo(CoverPlace.Waterline).Or.EqualTo(CoverPlace.Shallows), $"{biome} 물 {s.Cell}");
                        Assert.That(s.Prop, Is.EqualTo(BiomeProp.None).Or.EqualTo(BiomeProp.PondReed).Or.EqualTo(BiomeProp.PondLily), $"{biome} 물 {s.Cell}");
                        waterline += s.Place == CoverPlace.Waterline ? 1 : 0;
                    }
                    else if (field.IsShoreAt(s.Cell))
                    {
                        Assert.AreEqual(CoverPlace.Beach, s.Place, $"{biome} 물가 {s.Cell}");
                    }

                    if (water || s.Place == CoverPlace.Beach)
                    {
                        Assert.AreEqual(TreeKind.None, tree, $"{biome} 물·물가에 나무 {s.Cell}");
                    }
                }

                Assert.That(waterline, Is.GreaterThan(100), $"시드 {seed}: {biome} 연못 물가가 거의 없다");
            }
        }

        [Test]
        public void GrassTrees_StandInGrovesWithMeadows([ValueSource(nameof(Seeds))] int seed)
        {
            const int Window = 12;
            var scatter = new DetailScatter(seed);
            Sample[,] map = MapOf(seed, BiomeKind.Grass);
            int windows = 0;
            int clear = 0;
            int grove = 0;
            int trees = 0;
            for (int u = 0; u + Window <= map.GetLength(0); u += Window)
            {
                for (int v = 0; v + Window <= map.GetLength(1); v += Window)
                {
                    int count = 0;
                    for (int i = 0; i < Window * Window; i++)
                    {
                        Sample s = map[u + (i / Window), v + (i % Window)];
                        count += scatter.TreeAt(s.Cell, BiomeKind.Grass, s.Zone, s.Place) != TreeKind.None ? 1 : 0;
                    }

                    windows++;
                    trees += count;
                    clear += count <= Window * Window * 0.01 ? 1 : 0;
                    grove += count >= Window * Window * 0.08 ? 1 : 0;
                }
            }

            Assert.That(clear / (double)windows, Is.InRange(0.30, 0.85), $"시드 {seed}: 트인 풀밭");
            Assert.That(grove / (double)windows, Is.GreaterThanOrEqualTo(0.10), $"시드 {seed}: 나무 무리");
            Assert.That(trees / (double)(windows * Window * Window), Is.InRange(0.02, 0.08), $"시드 {seed}: 나무 총량");
        }

        [Test]
        public void MushroomCaps_CarryWarts_ButNoGiants([ValueSource(nameof(Seeds))] int seed)
        {
            var scatter = new DetailScatter(seed);
            int caps = 0;
            int props = 0;
            int warts = 0;
            foreach (Sample s in MapOf(seed, BiomeKind.Mushroom))
            {
                if (s.Zone != SurfaceZone.CapShelf)
                {
                    continue;
                }

                caps++;
                props += s.Prop != BiomeProp.None ? 1 : 0;
                warts += s.Prop == BiomeProp.MushroomCapWart ? 1 : 0;
                Assert.AreEqual(TreeKind.None, scatter.TreeAt(s.Cell, BiomeKind.Mushroom, s.Zone, s.Place), $"갓 위 거대 버섯 {s.Cell}");
            }

            Assert.That(caps, Is.GreaterThan(1000), $"시드 {seed}: 갓 표본");
            Assert.That(props / (double)caps, Is.InRange(0.05, 0.25), $"시드 {seed}: 갓 위 소품 밀도");
            Assert.That(warts / (double)props, Is.GreaterThan(0.5), $"시드 {seed}: 갓 위는 대부분 흰 혹");
        }

        private static bool IsZoneNear(TerrainField field, Sample sample, SurfaceZone zone, int reach)
        {
            for (int distance = 1; distance <= reach; distance++)
            {
                for (int i = 0; i < 16; i++)
                {
                    double angle = i * Math.PI / 8;
                    Int3 cell = CellOn(field, sample.Face, sample.U + (int)Math.Round(distance * Math.Cos(angle)), sample.V + (int)Math.Round(distance * Math.Sin(angle)));
                    if (field.ZoneAt(cell) == zone)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static double Density(int seed, BiomeKind biome, CoverPlace place)
        {
            int cells = 0;
            int props = 0;
            foreach (Sample s in MapOf(seed, biome))
            {
                cells += s.Place == place ? 1 : 0;
                props += s.Place == place && s.Prop != BiomeProp.None ? 1 : 0;
            }

            return cells == 0 ? 0 : props / (double)cells;
        }

        // 면 가운데 슬롯을 포함한 안쪽만 본다(둥근 모서리는 다른 면과 섞여 자리 뜻이 흐려진다).
        private static Sample[,] MapOf(int seed, BiomeKind biome)
        {
            if (Maps.TryGetValue((seed, biome), out Sample[,] map))
            {
                return map;
            }

            TerrainField field = FieldOf(seed, biome);
            var scatter = new DetailScatter(seed);
            int face = FaceOf(field, biome);
            int margin = field.WorldSize / 12;
            int size = (field.WorldSize - (2 * margin)) / Step;
            map = new Sample[size, size];
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    int u = margin + (i * Step);
                    int v = margin + (j * Step);
                    Int3 cell = CellOn(field, face, u, v);
                    SurfaceZone zone = field.ZoneAt(cell);
                    CoverPlace place = field.CoverPlaceAt(cell);
                    map[i, j] = new Sample(cell, face, u, v, zone, place, scatter.PropAt(cell, biome, zone, place));
                }
            }

            Maps[(seed, biome)] = map;
            return map;
        }

        private static TerrainField FieldOf(int seed, BiomeKind biome = BiomeKind.Lake)
        {
            bool desert = biome == BiomeKind.Desert || biome == BiomeKind.Crystal || biome == BiomeKind.Mushroom;
            if (!Fields.TryGetValue((seed, desert), out TerrainField field))
            {
                field = new TerrainField(seed, SlotScale.DefaultSlotCells, BiomeMap.ForSeed(seed, desert ? DesertFaceSet : FaceSet));
                Fields[(seed, desert)] = field;
            }

            return field;
        }

        private static TreeKind[] LargeOf(BiomeKind biome)
        {
            return biome switch
            {
                BiomeKind.Ice => new[] { TreeKind.None, TreeKind.IceRib },
                BiomeKind.Snow => new[] { TreeKind.None, TreeKind.Pine },
                BiomeKind.Desert => new[] { TreeKind.None, TreeKind.Saguaro, TreeKind.SandstonePillar },
                BiomeKind.Volcano => new[] { TreeKind.None, TreeKind.ObsidianPillar, TreeKind.CharredSnag },
                BiomeKind.Crystal => new[] { TreeKind.None, TreeKind.CrystalSpire },
                BiomeKind.Grass => new[] { TreeKind.None, TreeKind.Round },
                BiomeKind.Forest => new[] { TreeKind.None, TreeKind.Round, TreeKind.Tall },
                BiomeKind.Mushroom => new[] { TreeKind.None, TreeKind.GiantMushroom },
                _ => new[] { TreeKind.None, TreeKind.Willow },
            };
        }

        private static int FaceOf(TerrainField field, BiomeKind biome)
        {
            for (int face = 0; face < FaceSlots.FaceCount; face++)
            {
                if (field.Biomes.FaceBiomes[face] == biome)
                {
                    return face;
                }
            }

            throw new InvalidOperationException($"{biome} 면이 없다");
        }

        private static Int3 CellOn(TerrainField field, int face, int u, int v)
        {
            int along = (face % 2) == 0 ? 0 : field.WorldSize - 1;
            int axis = face / 2;
            return axis == 0 ? new Int3(along, u, v) : axis == 1 ? new Int3(v, along, u) : new Int3(u, v, along);
        }

        private readonly struct Sample
        {
            public Sample(Int3 cell, int face, int u, int v, SurfaceZone zone, CoverPlace place, BiomeProp prop)
            {
                Cell = cell;
                Face = face;
                U = u;
                V = v;
                Zone = zone;
                Place = place;
                Prop = prop;
            }

            public Int3 Cell { get; }

            public int Face { get; }

            public int U { get; }

            public int V { get; }

            public SurfaceZone Zone { get; }

            public CoverPlace Place { get; }

            public BiomeProp Prop { get; }
        }
    }
}
