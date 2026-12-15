using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>밟으면 잔상이 남는 바닥(눈·모래·물)의 규칙. 디렉터 요청 2026-12-15, PROVISIONAL(확정 아님).</summary>
    public class GroundTrailTests
    {
        [Test]
        public void DeepSnow_LeavesSnowPrints_PackedSnowLeavesNone()
        {
            Assert.That(GroundEffects.Evaluate(SurfaceZone.DeepSnow, WeatherKind.Clear).Trail, Is.EqualTo(TrailKind.Snow));
            Assert.That(GroundEffects.Evaluate(SurfaceZone.PackedSnow, WeatherKind.Clear).Trail, Is.EqualTo(TrailKind.None));
        }

        [Test]
        public void DesertSand_LeavesSandPrints_EvenInRain_RockDoesNot()
        {
            // 디렉터 요청 2026-12-15: 사막은 비가 올 때도 어느 정도 남아야 한다(표시가 옅어지는 것은 뷰의 일).
            Assert.That(GroundEffects.Evaluate(SurfaceZone.DuneWindward, WeatherKind.Clear).Trail, Is.EqualTo(TrailKind.Sand));
            Assert.That(GroundEffects.Evaluate(SurfaceZone.DuneSlip, WeatherKind.Clear).Trail, Is.EqualTo(TrailKind.Sand));
            Assert.That(GroundEffects.Evaluate(SurfaceZone.DuneWindward, WeatherKind.Rain).Trail, Is.EqualTo(TrailKind.Sand));
            Assert.That(GroundEffects.Evaluate(SurfaceZone.DuneSlip, WeatherKind.Rain).Trail, Is.EqualTo(TrailKind.Sand));
            Assert.That(GroundEffects.Evaluate(SurfaceZone.Sandstone, WeatherKind.Clear).Trail, Is.EqualTo(TrailKind.None), "bare rock keeps no print");
        }

        [Test]
        public void ShallowAndDeepWater_LeaveRipples_IceDoesNot()
        {
            Assert.That(GroundEffects.Evaluate(SurfaceZone.ShallowWater, WeatherKind.Clear).Trail, Is.EqualTo(TrailKind.Water));
            Assert.That(GroundEffects.Evaluate(SurfaceZone.DeepWater, WeatherKind.Clear).Trail, Is.EqualTo(TrailKind.Water));
            Assert.That(GroundEffects.Evaluate(SurfaceZone.SmoothIce, WeatherKind.Clear).Trail, Is.EqualTo(TrailKind.None));
        }

        [Test]
        public void LakeBeach_LeavesSandPrints_EvenInRain_ButGrassyShoreFloorDoesNot()
        {
            // 디렉터 요청 2026-12-15: 물가 옆 모래도 잔상이 남아야 자연스럽다. 젖은 모래라 비가 와도 남는다.
            // 호수 군계의 마른 바닥(Shore 구역) 전체가 모래는 아니므로, 물가 모래 띠(onBeach)일 때만 남긴다.
            Assert.That(GroundEffects.Evaluate(SurfaceZone.Shore, WeatherKind.Clear, 0f, false, false, true).Trail, Is.EqualTo(TrailKind.Sand));
            Assert.That(GroundEffects.Evaluate(SurfaceZone.Shore, WeatherKind.Rain, 0f, false, false, true).Trail, Is.EqualTo(TrailKind.Sand));
            Assert.That(GroundEffects.Evaluate(SurfaceZone.Shore, WeatherKind.Clear).Trail, Is.EqualTo(TrailKind.None));
        }
    }
}
