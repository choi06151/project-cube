using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class WeatherMapTests
    {
        [Test]
        public void ForSeed_IsDeterministic_AndIncludesAllFourWeathers()
        {
            WeatherMap first = WeatherMap.ForSeed(12345);
            WeatherMap second = WeatherMap.ForSeed(12345);

            int clear = 0;
            int rain = 0;
            int wind = 0;
            int lightning = 0;
            for (int x = 0; x < CubePlacement.AxisLength; x++)
            {
                for (int y = 0; y < CubePlacement.AxisLength; y++)
                {
                    for (int z = 0; z < CubePlacement.AxisLength; z++)
                    {
                        var cell = new Int3(x, y, z);
                        WeatherKind kind = first.AtWorldCell(cell);
                        Assert.AreEqual(kind, second.AtWorldCell(cell));
                        if (x == 1 && y == 1 && z == 1)
                        {
                            continue;
                        }

                        if (kind == WeatherKind.Clear)
                        {
                            clear++;
                        }
                        else if (kind == WeatherKind.Rain)
                        {
                            rain++;
                        }
                        else if (kind == WeatherKind.WindStorm)
                        {
                            wind++;
                        }
                        else if (kind == WeatherKind.LightningStorm)
                        {
                            lightning++;
                        }
                    }
                }
            }

            Assert.Greater(clear, 0);
            Assert.Greater(rain, 0);
            Assert.Greater(wind, 0);
            Assert.Greater(lightning, 0);
            Assert.AreEqual(26, clear + rain + wind + lightning);
        }

        // 군집화(디렉터 결정 2026-12-15): 같은 날씨는 면으로 맞닿은 한 덩어리를 이루고, 덩어리 위치는 시드로 정해진다.
        [Test]
        public void ForSeed_StormZonesAreEachOneConnectedCluster_ForManySeeds()
        {
            WeatherKind[] storms = { WeatherKind.Rain, WeatherKind.WindStorm, WeatherKind.LightningStorm };
            int[] expected = { 6, 5, 4 };
            for (int seed = 1; seed <= 300; seed++)
            {
                WeatherMap weather = WeatherMap.ForSeed(seed);
                for (int i = 0; i < storms.Length; i++)
                {
                    var cells = new System.Collections.Generic.List<Int3>();
                    ForEachOuterCell(cell =>
                    {
                        if (weather.AtWorldCell(cell) == storms[i])
                        {
                            cells.Add(cell);
                        }
                    });

                    Assert.AreEqual(expected[i], cells.Count, $"seed {seed} {storms[i]} count");
                    Assert.IsTrue(IsConnected(cells), $"seed {seed} {storms[i]} is split into several pieces");
                }
            }
        }

        // 둥근 덩어리(디렉터 결정 2026-12-15): 직선·가지 모양이 아니라, 면으로 맞닿은 짝 수가 셀 수 이상이어야 한다
        // (사슬·가지 모양은 셀 수 - 1 쌍뿐이고, 2×2 고리가 하나라도 있으면 셀 수 이상이 된다).
        [Test]
        public void ForSeed_StormZonesAreCompactBlobs_NotLines_ForManySeeds()
        {
            WeatherKind[] storms = { WeatherKind.Rain, WeatherKind.WindStorm, WeatherKind.LightningStorm };
            for (int seed = 1; seed <= 300; seed++)
            {
                WeatherMap weather = WeatherMap.ForSeed(seed);
                for (int i = 0; i < storms.Length; i++)
                {
                    var cells = new System.Collections.Generic.List<Int3>();
                    ForEachOuterCell(cell =>
                    {
                        if (weather.AtWorldCell(cell) == storms[i])
                        {
                            cells.Add(cell);
                        }
                    });

                    int pairs = 0;
                    for (int a = 0; a < cells.Count; a++)
                    {
                        for (int b = a + 1; b < cells.Count; b++)
                        {
                            int distance = System.Math.Abs(cells[a].X - cells[b].X)
                                + System.Math.Abs(cells[a].Y - cells[b].Y)
                                + System.Math.Abs(cells[a].Z - cells[b].Z);
                            if (distance == 1)
                            {
                                pairs++;
                            }
                        }
                    }

                    Assert.GreaterOrEqual(pairs, cells.Count, $"seed {seed} {storms[i]} is a line or branch, not a round blob");
                }
            }
        }

        [Test]
        public void ForSeed_DifferentSeedsGiveDifferentLayouts()
        {
            var layouts = new System.Collections.Generic.HashSet<string>();
            for (int seed = 1; seed <= 40; seed++)
            {
                WeatherMap weather = WeatherMap.ForSeed(seed);
                var text = new System.Text.StringBuilder();
                ForEachOuterCell(cell => text.Append((int)weather.AtWorldCell(cell)));
                layouts.Add(text.ToString());
            }

            Assert.Greater(layouts.Count, 20);
        }

        private static void ForEachOuterCell(System.Action<Int3> action)
        {
            for (int z = 0; z < CubePlacement.AxisLength; z++)
            {
                for (int y = 0; y < CubePlacement.AxisLength; y++)
                {
                    for (int x = 0; x < CubePlacement.AxisLength; x++)
                    {
                        var cell = new Int3(x, y, z);
                        if (!(cell.X == 1 && cell.Y == 1 && cell.Z == 1))
                        {
                            action(cell);
                        }
                    }
                }
            }
        }

        private static bool IsConnected(System.Collections.Generic.List<Int3> cells)
        {
            if (cells.Count == 0)
            {
                return true;
            }

            var seen = new System.Collections.Generic.HashSet<int> { 0 };
            var queue = new System.Collections.Generic.Queue<int>();
            queue.Enqueue(0);
            while (queue.Count > 0)
            {
                Int3 a = cells[queue.Dequeue()];
                for (int i = 0; i < cells.Count; i++)
                {
                    Int3 b = cells[i];
                    int distance = System.Math.Abs(a.X - b.X) + System.Math.Abs(a.Y - b.Y) + System.Math.Abs(a.Z - b.Z);
                    if (distance == 1 && seen.Add(i))
                    {
                        queue.Enqueue(i);
                    }
                }
            }

            return seen.Count == cells.Count;
        }

        [Test]
        public void Weather_StaysFixedToWorldCellOnRotation()
        {
            WeatherMap weather = WeatherMap.ForSeed(999);
            CubePlacement placement = CubePlacement.CreateInitial();
            var worldCell = new Int3(2, 2, 0);
            WeatherKind before = weather.AtWorldCell(worldCell);

            placement = placement.RotateLayer(Axis.Y, 2, 1);
            placement = placement.RotateLayer(Axis.X, 2, -1);

            Assert.AreEqual(before, weather.AtWorldCell(worldCell));
        }

        [Test]
        public void WindDirection_IsNormalizedHorizontalVector()
        {
            SurfaceVector3 dir = WeatherMap.WindDirectionForSeed(12345, new Int3(2, 2, 1));
            float lenSq = (dir.X * dir.X) + (dir.Z * dir.Z);
            Assert.AreEqual(0f, dir.Y, 0.0001f);
            Assert.AreEqual(1f, lenSq, 0.01f);
            Assert.AreEqual("맑음", WeatherMap.DisplayName(WeatherKind.Clear));
            Assert.AreEqual("비", WeatherMap.DisplayName(WeatherKind.Rain));
            Assert.AreEqual("바람 폭풍", WeatherMap.DisplayName(WeatherKind.WindStorm));
            Assert.AreEqual("번개 폭풍", WeatherMap.DisplayName(WeatherKind.LightningStorm));
        }
    }
}
