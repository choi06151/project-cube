using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>비 웅덩이: 셰이더와 같은 노이즈로 발밑이 웅덩이인지 정하고, 웅덩이면 느려지고 물결 잔상이 남는다(디렉터 요청 2026-12-15).</summary>
    public class PuddleFieldTests
    {
        private const float Step = 0.125f;

        [Test]
        public void Dry_HasNoPuddle()
        {
            for (int i = 0; i < 400; i++)
            {
                Assert.That(PuddleField.Contains(i * 0.37f, i * 0.91f, Step, 0f), Is.False);
            }
        }

        [Test]
        public void Soaked_HasSomePuddles_ButMostGroundIsDry()
        {
            int wet = 0;
            const int total = 100 * 100;
            for (int x = 0; x < 100; x++)
            {
                for (int z = 0; z < 100; z++)
                {
                    if (PuddleField.Contains(x * 0.5f, z * 0.5f, Step, 1f))
                    {
                        wet++;
                    }
                }
            }

            Assert.That(wet, Is.GreaterThan(total / 50));
            Assert.That(wet, Is.LessThan(total / 2));
        }

        [Test]
        public void SameCell_GivesSameAnswer_AndMoreRainMeansMorePuddle()
        {
            float cellStart = 12f;
            Assert.That(PuddleField.Contains(cellStart + (Step * 0.2f), 7.7f, Step, 1f), Is.EqualTo(PuddleField.Contains(cellStart + (Step * 0.8f), 7.7f, Step, 1f)));
            int light = 0;
            int heavy = 0;
            for (int i = 0; i < 4000; i++)
            {
                float u = (i % 63) * 0.9f;
                float v = (i / 63) * 0.9f;
                light += PuddleField.Contains(u, v, Step, 0.4f) ? 1 : 0;
                heavy += PuddleField.Contains(u, v, Step, 1f) ? 1 : 0;
            }

            Assert.That(heavy, Is.GreaterThan(light));
        }

        [Test]
        public void WithPuddle_SlowsAndLeavesRipples_ButNotOnIceWaterOrSand()
        {
            GroundEffect plain = GroundEffects.Evaluate(SurfaceZone.Plain, WeatherKind.Rain);
            GroundEffect puddle = GroundEffects.WithPuddle(plain);
            Assert.That(puddle.SpeedMultiplier, Is.EqualTo(plain.SpeedMultiplier * GroundEffects.PuddleSlow).Within(1e-5));
            Assert.That(puddle.Trail, Is.EqualTo(TrailKind.Water));
            Assert.That(puddle.Wet, Is.True);

            GroundEffect ice = GroundEffects.Evaluate(SurfaceZone.SmoothIce, WeatherKind.Rain);
            Assert.That(GroundEffects.WithPuddle(ice).SpeedMultiplier, Is.EqualTo(ice.SpeedMultiplier));
            GroundEffect water = GroundEffects.Evaluate(SurfaceZone.DeepWater, WeatherKind.Rain);
            Assert.That(GroundEffects.WithPuddle(water).SpeedMultiplier, Is.EqualTo(water.SpeedMultiplier));
            GroundEffect sand = GroundEffects.Evaluate(SurfaceZone.DuneWindward, WeatherKind.Rain);
            Assert.That(GroundEffects.WithPuddle(sand).Trail, Is.EqualTo(TrailKind.Sand));
        }
    }
}
