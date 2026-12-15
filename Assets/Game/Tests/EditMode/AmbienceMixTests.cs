using CUBE.Audio;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>환경음 바탕 층 고르기와 군계 층 음량.</summary>
    public class AmbienceMixTests
    {
        [Test]
        public void ClearDay_UsesDayCalm_AndBiomeIsLouderThanBase()
        {
            AmbienceMix mix = AmbienceMix.Evaluate(DayPeriod.Day, WeatherKind.Clear, false);
            Assert.That(mix.Base, Is.EqualTo(AmbienceBase.DayCalm));
            Assert.That(mix.BiomeVolume, Is.GreaterThan(mix.BaseVolume));
        }

        [TestCase(DayPeriod.Night)]
        [TestCase(DayPeriod.Dawn)]
        public void NightAndDawn_UseNight_AndQuietTheBiome(DayPeriod period)
        {
            AmbienceMix day = AmbienceMix.Evaluate(DayPeriod.Day, WeatherKind.Clear, false);
            AmbienceMix night = AmbienceMix.Evaluate(period, WeatherKind.Clear, false);
            Assert.That(night.Base, Is.EqualTo(AmbienceBase.Night));
            Assert.That(night.BiomeVolume, Is.LessThan(day.BiomeVolume));
        }

        [Test]
        public void Evening_StillUsesDayCalm()
        {
            Assert.That(AmbienceMix.Evaluate(DayPeriod.Evening, WeatherKind.Clear, false).Base, Is.EqualTo(AmbienceBase.DayCalm));
        }

        [TestCase(WeatherKind.WindStorm)]
        [TestCase(WeatherKind.LightningStorm)]
        public void Storms_UseStrongWind_DayOrNight(WeatherKind weather)
        {
            Assert.That(AmbienceMix.Evaluate(DayPeriod.Day, weather, false).Base, Is.EqualTo(AmbienceBase.WindStrong));
            Assert.That(AmbienceMix.Evaluate(DayPeriod.Night, weather, false).Base, Is.EqualTo(AmbienceBase.WindStrong));
        }

        [Test]
        public void Rain_DoesNotSwitchToStrongWind()
        {
            Assert.That(AmbienceMix.Evaluate(DayPeriod.Day, WeatherKind.Rain, false).Base, Is.EqualTo(AmbienceBase.DayCalm));
        }

        [Test]
        public void InCave_UsesCave_AndMutesBiome_EvenInAStorm()
        {
            AmbienceMix mix = AmbienceMix.Evaluate(DayPeriod.Day, WeatherKind.LightningStorm, true);
            Assert.That(mix.Base, Is.EqualTo(AmbienceBase.Cave));
            Assert.That(mix.BiomeVolume, Is.EqualTo(0f));
            Assert.That(mix.BaseVolume, Is.GreaterThan(0f));
        }

        [Test]
        public void Volumes_StayBetweenZeroAndOne()
        {
            foreach (DayPeriod period in System.Enum.GetValues(typeof(DayPeriod)))
            {
                foreach (WeatherKind weather in System.Enum.GetValues(typeof(WeatherKind)))
                {
                    foreach (bool cave in new[] { false, true })
                    {
                        AmbienceMix mix = AmbienceMix.Evaluate(period, weather, cave);
                        Assert.That(mix.BaseVolume, Is.InRange(0f, 1f));
                        Assert.That(mix.BiomeVolume, Is.InRange(0f, 1f));
                    }
                }
            }
        }
    }
}
