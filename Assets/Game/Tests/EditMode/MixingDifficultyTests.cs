using CUBE.Combat;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>
    /// PRD "혼합도에 따른 전투 난이도"(2026-12-14 확정): 배치 확정 시 혼합도가 높을수록 일반 적·중간보스·코어 보스의
    /// 최대 체력과 공격력이 모두 오른다. 회전 횟수는 보지 않고 최종 배치만 본다. 같은 배치로 복원하면 값도 돌아온다.
    /// 증가량·산식은 미정(PROVISIONAL).
    /// </summary>
    public sealed class MixingDifficultyTests
    {
        private const int Seed = 4242;

        [Test]
        public void CompletedLayout_HasZeroMixing()
        {
            RunLayout run = RunLayout.CompletedForSeed(Seed);
            Assert.AreEqual(0f, MixingDegree.Of(run.Biomes, run.Start));
        }

        [Test]
        public void ScrambledStart_IsMoreMixed_ThanOneQuarterTurn_ThanCompleted()
        {
            RunLayout done = RunLayout.CompletedForSeed(Seed);
            float oneTurn = MixingDegree.Of(done.Biomes, done.Start.RotateLayer(Axis.Y, 2, 1));
            Assert.Greater(oneTurn, 0f);

            for (int seed = 1; seed <= 20; seed++)
            {
                RunLayout run = RunLayout.ForSeed(seed);
                float scrambled = MixingDegree.Of(run.Biomes, run.Start);
                Assert.Greater(scrambled, oneTurn, $"seed {seed}");
                Assert.LessOrEqual(scrambled, 1f, $"seed {seed}");
            }
        }

        [Test]
        public void TurnCountIsIgnored_FourQuarterTurnsReturnToSameDegree()
        {
            RunLayout run = RunLayout.ForSeed(Seed);
            float before = MixingDegree.Of(run.Biomes, run.Start);
            CubePlacement placement = run.Start;
            for (int i = 0; i < 4; i++)
            {
                placement = placement.RotateLayer(Axis.X, 0, 1);
            }

            Assert.AreEqual(before, MixingDegree.Of(run.Biomes, placement));
        }

        [TestCase(EnemyTier.Normal)]
        [TestCase(EnemyTier.Miniboss)]
        [TestCase(EnemyTier.CoreBoss)]
        public void HigherMixing_RaisesBothHealthAndDamage_ForEveryTier(EnemyTier tier)
        {
            CombatStatScale low = MixingDifficulty.For(tier, 0.1f);
            CombatStatScale high = MixingDifficulty.For(tier, 0.9f);
            Assert.Greater(high.Health(20), low.Health(20), "체력");
            Assert.Greater(high.Damage(4), low.Damage(4), "공격력");
        }

        [Test]
        public void ZeroMixing_KeepsBaseValues_AndScaledValuesNeverDropBelowBase()
        {
            CombatStatScale none = MixingDifficulty.For(EnemyTier.Normal, 0f);
            Assert.AreEqual(7, none.Health(7));
            Assert.AreEqual(1, none.Damage(1));
            for (float d = 0f; d <= 1f; d += 0.05f)
            {
                CombatStatScale s = MixingDifficulty.For(EnemyTier.Normal, d);
                Assert.GreaterOrEqual(s.Health(1), 1);
                Assert.GreaterOrEqual(s.Damage(1), 1);
            }
        }

        [Test]
        public void RestoringThePlacement_RestoresBothStats()
        {
            RunLayout run = RunLayout.ForSeed(Seed);
            CubePlacement turned = run.Start.RotateLayer(Axis.Z, 1, 1);
            CubePlacement restored = turned.RotateLayer(Axis.Z, 1, -1);
            CombatStatScale original = MixingDifficulty.For(EnemyTier.Miniboss, MixingDegree.Of(run.Biomes, run.Start));
            CombatStatScale back = MixingDifficulty.For(EnemyTier.Miniboss, MixingDegree.Of(run.Biomes, restored));
            Assert.AreEqual(original.Health(40), back.Health(40));
            Assert.AreEqual(original.Damage(3), back.Damage(3));
        }

        [Test]
        public void MinibossAndCoreBoss_StartWithScaledHealth()
        {
            var origin = new CombatVector(0f, 0f);
            int minibossBase = new MinibossBrain(MinibossKind.LoomSpider, origin).Health.Max;
            int minibossHigh = new MinibossBrain(MinibossKind.LoomSpider, origin, MixingDifficulty.For(EnemyTier.Miniboss, 1f)).Health.Max;
            Assert.Greater(minibossHigh, minibossBase);

            BiomeKind[] six = { BiomeKind.Grass, BiomeKind.Forest, BiomeKind.Snow, BiomeKind.Ice, BiomeKind.Lake, BiomeKind.Desert };
            int coreBase = new CoreBossEncounter(six, 1).Health.Max;
            int coreHigh = new CoreBossEncounter(six, 1, MixingDifficulty.For(EnemyTier.CoreBoss, 1f)).Health.Max;
            Assert.Greater(coreHigh, coreBase);
        }

        [Test]
        public void ApplyTo_ScalesEnemyStatsHealthAndDamage()
        {
            var stats = new EnemyStats { MaxHealth = 10, Damage = 2 };
            MixingDifficulty.For(EnemyTier.Normal, 1f).ApplyTo(stats);
            Assert.Greater(stats.MaxHealth, 10);
            Assert.Greater(stats.Damage, 2);
        }
    }
}
