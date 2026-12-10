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
