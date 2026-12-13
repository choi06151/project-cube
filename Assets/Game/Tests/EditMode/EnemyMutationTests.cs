using CUBE.Combat;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 변이(docs/design/적-도감-개편.md "변이 · 10종"): 안정도에 따라 일반 적에 덧씌운다.
    /// 완전·안정은 없음, 부분 안정은 열에 하나, 불안정은 셋에 하나이고 일부는 둘이 겹친다(PROVISIONAL).
    /// </summary>
    public class EnemyMutationTests
    {
        private const int Samples = 4000;

        [Test]
        public void StableAndPerfect_NeverMutate()
        {
            for (int id = 0; id < Samples; id++)
            {
                Assert.IsFalse(EnemyMutationPlan.Roll(7, id, WorldStability.Perfect).Any);
                Assert.IsFalse(EnemyMutationPlan.Roll(7, id, WorldStability.Stable).Any);
            }
        }

        [Test]
        public void PartiallyStable_AboutOneInTen_NeverDouble()
        {
            int mutated = 0;
            for (int id = 0; id < Samples; id++)
            {
                EnemyMutationSet set = EnemyMutationPlan.Roll(7, id, WorldStability.PartiallyStable);
                mutated += set.Any ? 1 : 0;
                Assert.LessOrEqual(set.Count, 1);
            }

            Assert.That(mutated / (float)Samples, Is.InRange(0.07f, 0.13f));
        }

        [Test]
        public void Unstable_AboutOneInThree_SomeCarryTwoDifferentMutations()
        {
            int mutated = 0;
            int doubles = 0;
            for (int id = 0; id < Samples; id++)
            {
                EnemyMutationSet set = EnemyMutationPlan.Roll(7, id, WorldStability.Unstable);
                mutated += set.Any ? 1 : 0;
                if (set.Count == 2)
                {
                    doubles++;
                    Assert.AreNotEqual(set.First, set.Second);
                }
            }

            Assert.That(mutated / (float)Samples, Is.InRange(0.29f, 0.38f));
            Assert.That(doubles / (float)mutated, Is.InRange(0.15f, 0.35f));
        }

        [Test]
        public void Roll_IsDeterministic_AndOnlyUsesMutationsThatWork()
        {
            for (int id = 0; id < 500; id++)
            {
                EnemyMutationSet a = EnemyMutationPlan.Roll(99, id, WorldStability.Unstable);
                EnemyMutationSet b = EnemyMutationPlan.Roll(99, id, WorldStability.Unstable);
                Assert.AreEqual(a.First, b.First);
                Assert.AreEqual(a.Second, b.Second);
                if (a.Any)
                {
                    CollectionAssert.Contains(EnemyMutationPlan.Available, a.First);
                }

                if (a.Count == 2)
                {
                    CollectionAssert.Contains(EnemyMutationPlan.Available, a.Second);
                }
            }
        }

        [Test]
        public void Set_HasCountAndLabel()
        {
            var none = default(EnemyMutationSet);
            var giant = new EnemyMutationSet(EnemyMutation.Giant);
            var both = new EnemyMutationSet(EnemyMutation.Swift, EnemyMutation.Shielded);

            Assert.AreEqual(0, none.Count);
            Assert.AreEqual("풍차 골렘", none.Label("풍차 골렘"));
            Assert.AreEqual(1, giant.Count);
            Assert.IsTrue(giant.Has(EnemyMutation.Giant));
            Assert.IsFalse(giant.Has(EnemyMutation.Swift));
            Assert.AreEqual("거대 풍차 골렘", giant.Label("풍차 골렘"));
            Assert.AreEqual(2, both.Count);
            Assert.AreEqual("쾌속 방패 들쥐 도적단", both.Label("들쥐 도적단"));
        }

        [Test]
        public void Giant_HasFarMoreHealth_IsBigger_AndIsNotKnockedBack()
        {
            EnemyKind kind = EnemyCatalog.BySlug("gale_ram");
            EnemyStats plain = kind.CreateStats();
            EnemyStats giant = kind.CreateStats();

            EnemyMutations.Apply(giant, new EnemyMutationSet(EnemyMutation.Giant));

            Assert.GreaterOrEqual(giant.MaxHealth, plain.MaxHealth * 3);
            Assert.AreEqual(0f, giant.KnockbackDistance);
            Assert.Greater(EnemyMutations.SizeScale(new EnemyMutationSet(EnemyMutation.Giant)), 1.4f);
            Assert.AreEqual(1f, EnemyMutations.SizeScale(default));
        }

        [Test]
        public void Swift_MovesAndAttacksFaster_ButIsFrailer()
        {
            EnemyKind kind = EnemyCatalog.BySlug("gale_ram");
            EnemyStats plain = kind.CreateStats();
            EnemyStats swift = kind.CreateStats();

            EnemyMutations.Apply(swift, new EnemyMutationSet(EnemyMutation.Swift));

            Assert.Greater(swift.ApproachSpeed, plain.ApproachSpeed * 1.3f);
            Assert.Less(swift.TelegraphSeconds, plain.TelegraphSeconds);
            Assert.Less(swift.RecoverSeconds, plain.RecoverSeconds);
            Assert.Less(swift.MaxHealth, plain.MaxHealth);

            EnemyStats mouse = EnemyCatalog.BySlug("field_mouse").CreateStats();
            EnemyMutations.Apply(mouse, new EnemyMutationSet(EnemyMutation.Swift));
            Assert.GreaterOrEqual(mouse.MaxHealth, 1);
        }

        [Test]
        public void Shielded_FirstHitOnlyBreaksTheShield_ThenDamageLands()
        {
            EnemyKind kind = EnemyCatalog.BySlug("gale_ram");
            EnemyStats stats = kind.CreateStats();
            EnemyMutations.Apply(stats, new EnemyMutationSet(EnemyMutation.Shielded));
            var brain = new EnemyBrain(stats, kind.CreateMovement(), kind.CreateAttack(), default, 1);
            Assert.AreEqual(1, brain.ShieldLayers);

            bool first = brain.TakeDamage(5, new CombatVector(1f, 0f));

            Assert.IsFalse(first, "보호막이 깨지기 전에는 피해를 받지 않는다");
            Assert.AreEqual(stats.MaxHealth, brain.Health.Current);
            Assert.AreEqual(0, brain.ShieldLayers);
            Assert.Greater(brain.HitFlashRemaining, 0f, "막았다는 것이 보여야 한다");

            Assert.IsTrue(brain.TakeDamage(1));
            Assert.AreEqual(stats.MaxHealth - 1, brain.Health.Current);
        }

        [Test]
        public void TwoMutations_BothApply()
        {
            EnemyKind kind = EnemyCatalog.BySlug("yeti");
            EnemyStats plain = kind.CreateStats();
            EnemyStats stats = kind.CreateStats();

            EnemyMutations.Apply(stats, new EnemyMutationSet(EnemyMutation.Giant, EnemyMutation.Shielded));

            Assert.GreaterOrEqual(stats.MaxHealth, plain.MaxHealth * 3);
            Assert.AreEqual(1, stats.ShieldLayers);
        }
    }
}
