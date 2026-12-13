using System.Collections.Generic;
using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>
    /// 처치 계열 시련(docs/design/주무기-진화-방식.md 1절 시련표): 맞기 직전 적의 상태와 날씨로 어떤 시련이 오르는지.
    /// </summary>
    public sealed class KillTrialsTests
    {
        private static List<WeaponDeed> Collect(EnemyStatus status, bool raining)
        {
            var deeds = new List<WeaponDeed>();
            KillTrials.Collect(status, raining, deeds);
            return deeds;
        }

        [Test]
        public void APlainEnemyInClearWeather_CountsNoTrial()
        {
            Assert.That(Collect(new EnemyStatus(), false), Is.Empty);
        }

        [Test]
        public void ABurningEnemy_CountsABurnKill()
        {
            var status = new EnemyStatus();
            status.ApplyBurn(3f);

            Assert.That(Collect(status, false), Is.EqualTo(new[] { WeaponDeed.BurnKill }));
        }

        [Test]
        public void APoisonedEnemy_CountsAPoisonKill()
        {
            var status = new EnemyStatus();
            status.ApplyPoison(2);

            Assert.That(Collect(status, false), Is.EqualTo(new[] { WeaponDeed.PoisonKill }));
        }

        [Test]
        public void EveryStateAndRain_CountTogether()
        {
            var status = new EnemyStatus();
            status.ApplyWet(3f);
            status.ApplyFreeze(3f);
            status.ApplyBurn(3f);
            status.ApplyPoison();

            Assert.That(Collect(status, true), Is.EquivalentTo(new[]
            {
                WeaponDeed.WetKill, WeaponDeed.FrozenKill, WeaponDeed.BurnKill, WeaponDeed.PoisonKill, WeaponDeed.WeatherKill,
            }));
        }
    }
}
