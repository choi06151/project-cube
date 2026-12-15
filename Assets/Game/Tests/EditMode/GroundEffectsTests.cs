using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>9군계 발밑 기믹 3단계: 노면별 속도 배율·빙판 관성·용암 화상과 비 냉각·호수 통행·수관 그늘·광맥 점등·거울 반사·포자 연막.</summary>
    public class GroundEffectsTests
    {
        [Test]
        public void CartPath_IsTwelvePercentFaster_PlainGrassIsNormal()
        {
            Assert.That(GroundEffects.Evaluate(SurfaceZone.CartPath, WeatherKind.Clear).SpeedMultiplier, Is.EqualTo(1.12f).Within(1e-5));
            Assert.That(GroundEffects.Evaluate(SurfaceZone.Plain, WeatherKind.Clear).SpeedMultiplier, Is.EqualTo(1f));
        }

        [Test]
        public void DeepSnow_SlowsByFifteenPercent_AndLeavesFootprints_PackedDoesNot()
        {
            GroundEffect deep = GroundEffects.Evaluate(SurfaceZone.DeepSnow, WeatherKind.Clear);
            Assert.That(deep.SpeedMultiplier, Is.EqualTo(0.85f).Within(1e-5));
            Assert.That(deep.Footprints, Is.True);
            GroundEffect packed = GroundEffects.Evaluate(SurfaceZone.PackedSnow, WeatherKind.Clear);
            Assert.That(packed.SpeedMultiplier, Is.EqualTo(1f));
            Assert.That(packed.Footprints, Is.False);
        }

        [Test]
        public void SmoothIce_IsSlippery_ButFrostRimGrips_AndCrevasseIsBlocked()
        {
            Assert.That(GroundEffects.Evaluate(SurfaceZone.SmoothIce, WeatherKind.Clear).Slippery, Is.True);
            Assert.That(GroundEffects.Evaluate(SurfaceZone.FrostRim, WeatherKind.Clear).Slippery, Is.False);
            Assert.That(GroundEffects.Evaluate(SurfaceZone.Crevasse, WeatherKind.Clear).Blocked, Is.True);
        }

        [Test]
        public void IceMomentum_ReachesTargetSlowlyOnIce_AndQuicklyOnGrip()
        {
            float onIce = IceMomentum.Step(0f, 5f, true, 0.1f);
            float onGrip = IceMomentum.Step(0f, 5f, false, 0.1f);
            Assert.That(onIce, Is.GreaterThan(0f).And.LessThan(2f));
            Assert.That(onGrip, Is.EqualTo(5f).Within(1e-5));
        }

        [Test]
        public void IceMomentum_KeepsSlidingAfterInputStops()
        {
            float v = 5f;
            for (int i = 0; i < 3; i++)
            {
                v = IceMomentum.Step(v, 0f, true, 0.1f);
            }

            Assert.That(v, Is.GreaterThan(1.5f), "inertia should persist");
            for (int i = 0; i < 100; i++)
            {
                v = IceMomentum.Step(v, 0f, true, 0.1f);
            }

            Assert.That(v, Is.EqualTo(0f).Within(1e-5), "eventually stops");
        }

        [Test]
        public void Lava_Burns_ButBasaltDoesNot_AndRainCoolsTheGrooveIntoAWalkableCrust()
        {
            Assert.That(GroundEffects.Evaluate(SurfaceZone.LavaGroove, WeatherKind.Clear).BurnPerSecond, Is.GreaterThan(0f));
            Assert.That(GroundEffects.Evaluate(SurfaceZone.Basalt, WeatherKind.Clear).BurnPerSecond, Is.EqualTo(0f));
            Assert.That(GroundEffects.LavaCoolsInWeather(WeatherKind.Rain), Is.True);
            Assert.That(GroundEffects.LavaCoolsInWeather(WeatherKind.Clear), Is.False);
            GroundEffect cooled = GroundEffects.Evaluate(SurfaceZone.LavaGroove, WeatherKind.Rain);
            Assert.That(cooled.BurnPerSecond, Is.EqualTo(0f));
            Assert.That(cooled.Blocked, Is.False);
        }

        [Test]
        public void Lake_ShallowIsWalkableAndWets_DeepIsEnterableAndFloats()
        {
            // 디렉터 결정 2026-12-15: 깊은 물도 막지 않고 들어가면 물에 둥둥 뜬다(전에는 도보 진입 불가였다).
            GroundEffect shallow = GroundEffects.Evaluate(SurfaceZone.ShallowWater, WeatherKind.Clear);
            Assert.That(shallow.Blocked, Is.False);
            Assert.That(shallow.Wet, Is.True);
            Assert.That(shallow.Floating, Is.False);
            GroundEffect deep = GroundEffects.Evaluate(SurfaceZone.DeepWater, WeatherKind.Clear);
            Assert.That(deep.Blocked, Is.False);
            Assert.That(deep.Floating, Is.True);
            Assert.That(deep.Wet, Is.True);
            // 디렉터 결정 2026-12-15: 헤엄 중에는 감속하고, 얕은 물은 그대로다.
            Assert.That(deep.SpeedMultiplier, Is.EqualTo(GroundEffects.SwimSlow).Within(0.0001f));
            Assert.That(GroundEffects.SwimSlow, Is.EqualTo(0.85f).Within(0.0001f));
            Assert.That(shallow.SpeedMultiplier, Is.EqualTo(1f));
            Assert.That(GroundEffects.Evaluate(SurfaceZone.Shore, WeatherKind.Clear).Wet, Is.False);
            Assert.That(GroundEffects.Evaluate(SurfaceZone.Crevasse, WeatherKind.Clear).Floating, Is.False);
        }

        [Test]
        public void ForestGrove_IsAlwaysShaded_AndBlocksRain_ClearingDoesNot()
        {
            GroundEffect grove = GroundEffects.Evaluate(SurfaceZone.Grove, WeatherKind.Rain);
            Assert.That(grove.Shaded, Is.True);
            Assert.That(grove.RainBlocked, Is.True);
            Assert.That(grove.Wet, Is.False);
            GroundEffect clearing = GroundEffects.Evaluate(SurfaceZone.Clearing, WeatherKind.Rain);
            Assert.That(clearing.Shaded, Is.False);
            Assert.That(clearing.RainBlocked, Is.False);
            Assert.That(clearing.Wet, Is.True);
        }

        [Test]
        public void DuneSlip_SlowsUphill_SlidesDownhill_ButRainHardensTheSand()
        {
            Assert.That(GroundEffects.Evaluate(SurfaceZone.DuneSlip, WeatherKind.Clear, 1f).SpeedMultiplier, Is.EqualTo(0.6f).Within(1e-5));
            Assert.That(GroundEffects.Evaluate(SurfaceZone.DuneSlip, WeatherKind.Clear, -1f).SpeedMultiplier, Is.EqualTo(1.35f).Within(1e-5));
            Assert.That(GroundEffects.Evaluate(SurfaceZone.DuneSlip, WeatherKind.Rain, 1f).SpeedMultiplier, Is.EqualTo(1f));
            Assert.That(GroundEffects.Evaluate(SurfaceZone.Sandstone, WeatherKind.Clear, 1f).SpeedMultiplier, Is.EqualTo(1f));
        }

        [Test]
        public void TallGrassConcealment_Needs_PlainGrass_OnlyOnGrassPlain_NotCartPath()
        {
            // 초원 일반 바닥 전체가 아니라 키 큰 풀 패치 안에서만 은신한다.
            Assert.That(GroundEffects.Evaluate(SurfaceZone.Plain, WeatherKind.Clear).ConcealsSmallEnemies, Is.False, "plain meadow is not tall grass");
            Assert.That(GroundEffects.Evaluate(SurfaceZone.Plain, WeatherKind.Clear, 0f, false, true).ConcealsSmallEnemies, Is.True);
            Assert.That(GroundEffects.Evaluate(SurfaceZone.Plain, WeatherKind.WindStorm, 0f, false, true).ConcealsSmallEnemies, Is.False, "wind exposes");
            Assert.That(GroundEffects.Evaluate(SurfaceZone.CartPath, WeatherKind.Clear, 0f, false, true).ConcealsSmallEnemies, Is.False);
            Assert.That(GroundEffects.Evaluate(SurfaceZone.DeepSnow, WeatherKind.Clear, 0f, false, true).ConcealsSmallEnemies, Is.False);
        }

        [Test]
        public void VeinChain_LightsCellsInOrderOverTime_AndCapsAtLength()
        {
            Assert.That(VeinChain.LitCount(10, 0f), Is.EqualTo(0));
            Assert.That(VeinChain.LitCount(10, 0.11f), Is.EqualTo(2));
            Assert.That(VeinChain.LitCount(10, 100f), Is.EqualTo(10));
        }

        [Test]
        public void MirrorReflect_FlipsTheNormalComponent()
        {
            (float x, float z) = VeinChain.Reflect(1f, -1f, 0f, 1f);
            Assert.That(x, Is.EqualTo(1f).Within(1e-5));
            Assert.That(z, Is.EqualTo(1f).Within(1e-5));
        }

        [Test]
        public void SporeCloud_ExistsInClear_SettlesInRain_AndFadesWithDistance()
        {
            Assert.That(SporeCloud.Radius(WeatherKind.Clear), Is.EqualTo(SporeCloud.BaseRadius));
            Assert.That(SporeCloud.Radius(WeatherKind.Rain), Is.EqualTo(0f));
            Assert.That(SporeCloud.Density(0f, WeatherKind.Clear), Is.EqualTo(1f).Within(1e-5));
            Assert.That(SporeCloud.Density(SporeCloud.BaseRadius, WeatherKind.Clear), Is.EqualTo(0f).Within(1e-5));
            Assert.That(SporeCloud.Density(0f, WeatherKind.Rain), Is.EqualTo(0f));
        }
    }
}
