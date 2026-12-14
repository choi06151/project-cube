using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>
    /// PRD "낮과 밤, 적 등장과 모닥불"(2026-12-14 확정): 낮과 밤이 순환하고, 장소의 어둠은 시간과 장소(지상·숲 수관·동굴)로 정한다.
    /// 하루 길이·어둠 기준 수치는 미정(PROVISIONAL).
    /// </summary>
    public sealed class DayCycleTests
    {
        [Test]
        public void Morning_IsDay_AndAdvancingHalfADayReachesEvening()
        {
            var clock = new DayClock(dayLengthSeconds: 100f);
            Assert.AreEqual(1, clock.Day);
            Assert.AreEqual(DayPeriod.Day, clock.Period);
            Assert.AreEqual(1f, clock.Daylight, 1e-4f);

            clock.Advance(60f);
            Assert.AreNotEqual(DayPeriod.Day, clock.Period);
            Assert.Less(clock.Daylight, 1f);
        }

        [Test]
        public void Daylight_FallsThroughEvening_AndIsLowestAtNight()
        {
            var clock = new DayClock(100f);
            float noon = Sample(clock, 0.30f);
            float dusk = Sample(clock, 0.58f);
            float night = Sample(clock, 0.75f);
            Assert.Greater(noon, dusk);
            Assert.Greater(dusk, night);
            Assert.AreEqual(DayPeriod.Night, clock.Period);
        }

        [Test]
        public void FullDay_WrapsToNextMorning()
        {
            var clock = new DayClock(100f);
            clock.Advance(250f);
            Assert.AreEqual(3, clock.Day);
            Assert.AreEqual(0.5f, clock.TimeOfDay, 1e-4f);
        }

        [Test]
        public void SkipToMorning_StartsNextDayAtDawn()
        {
            var clock = new DayClock(100f);
            clock.Advance(75f);
            clock.SkipToMorning();
            Assert.AreEqual(2, clock.Day);
            Assert.AreEqual(0f, clock.TimeOfDay);
            Assert.AreEqual(DayPeriod.Day, clock.Period);
        }

        [Test]
        public void SameTime_BrightGround_IsNotDark_ButCaveIsDark()
        {
            var clock = new DayClock(100f);
            Assert.IsFalse(Darkness.IsDark(clock.Daylight, PlaceCover.OpenGround));
            Assert.IsTrue(Darkness.IsDark(clock.Daylight, PlaceCover.Cave));
        }

        [Test]
        public void Daytime_DenseCanopy_IsDark_ButLightCanopyIsNot()
        {
            var clock = new DayClock(100f);
            Assert.IsTrue(Darkness.IsDark(clock.Daylight, PlaceCover.DenseCanopy));
            Assert.IsFalse(Darkness.IsDark(clock.Daylight, PlaceCover.OpenGround));
        }

        [Test]
        public void SameOpenGround_BecomesDark_AtNight()
        {
            var clock = new DayClock(100f);
            Assert.IsFalse(Darkness.IsDark(clock.Daylight, PlaceCover.OpenGround));
            clock.Advance(75f);
            Assert.IsTrue(Darkness.IsDark(clock.Daylight, PlaceCover.OpenGround));
        }

        private static float Sample(DayClock clock, float timeOfDay)
        {
            clock.SetTimeOfDay(timeOfDay);
            return clock.Daylight;
        }
    }
}
