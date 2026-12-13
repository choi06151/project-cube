using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 살아 있는 동안·죽을 때 일하는 변이(docs/design/적-도감-개편.md "변이 · 10종"):
    /// 분열은 죽을 때 작은 개체 둘로 갈라지고, 치유는 주변 적을 조금씩 회복시키고, 그림자는 잠깐씩 사라졌다 등 뒤에 나타난다.
    /// </summary>
    public class EnemyMutationAuraTests
    {
        [Test]
        public void Plan_OffersSplittingHealingAndShadow()
        {
            CollectionAssert.Contains(EnemyMutationPlan.Available, EnemyMutation.Splitting);
            CollectionAssert.Contains(EnemyMutationPlan.Available, EnemyMutation.Healing);
            CollectionAssert.Contains(EnemyMutationPlan.Available, EnemyMutation.Shadow);
        }

        [Test]
        public void Fragment_IsASmallerWeakerCopy_ThatStillFights()
        {
            foreach (EnemyKind kind in EnemyCatalog.All)
            {
                EnemyKind piece = kind.Fragment();

                Assert.AreEqual(kind.Slug, piece.Slug);
                Assert.AreEqual(kind.Role, piece.Role);
                Assert.Less(piece.Size, kind.Size);
                Assert.Less(piece.BodyRadius, kind.BodyRadius);
                Assert.GreaterOrEqual(piece.MaxHealth, 1);
                Assert.LessOrEqual(piece.MaxHealth, kind.MaxHealth);
                Assert.AreEqual(kind.Ranged, piece.Ranged);
                Assert.AreEqual(kind.CreateAttack().GetType(), piece.CreateAttack().GetType());
            }

            EnemyKind golem = EnemyCatalog.BySlug("windmill_golem");
            Assert.Less(golem.Fragment().MaxHealth * EnemyMutations.SplitCount, golem.MaxHealth, "조각 둘을 합쳐도 원래보다 약하다");
        }

        [Test]
        public void Split_PutsTheTwoPiecesOnOppositeSides()
        {
            Assert.AreEqual(2, EnemyMutations.SplitCount);
            CombatVector left = EnemyMutations.SplitOffset(0, 0.5f);
            CombatVector right = EnemyMutations.SplitOffset(1, 0.5f);

            Assert.AreEqual(0.5f, left.Length, 0.001f);
            Assert.AreEqual(0f, (left + right).Length, 0.001f);
        }

        [Test]
        public void Death_IsTakenOnce_AndOnlySplittingSplits()
        {
            var splitting = new EnemyMutationAura(new EnemyMutationSet(EnemyMutation.Splitting, EnemyMutation.Giant));
            var plain = new EnemyMutationAura(new EnemyMutationSet(EnemyMutation.Giant));

            Assert.IsTrue(splitting.Splits);
            Assert.IsFalse(plain.Splits);
            Assert.IsTrue(splitting.TakeDeath());
            Assert.IsFalse(splitting.TakeDeath(), "죽음은 한 번만 처리한다");
        }

        [Test]
        public void Healing_PulsesOnAnInterval_OthersNever()
        {
            var healer = new EnemyMutationAura(new EnemyMutationSet(EnemyMutation.Healing));
            var plain = new EnemyMutationAura(new EnemyMutationSet(EnemyMutation.Swift));
            int pulses = 0;
            int plainPulses = 0;
            float step = EnemyMutations.HealIntervalSeconds / 10f;
            for (int i = 0; i < 35; i++)
            {
                pulses += healer.TickHeal(step) ? 1 : 0;
                plainPulses += plain.TickHeal(step) ? 1 : 0;
            }

            Assert.AreEqual(3, pulses);
            Assert.AreEqual(0, plainPulses);
        }

        [Test]
        public void HealNearby_RestoresWoundedAlliesInRange_NotFarOnes_NotTheDead()
        {
            EnemyKind kind = EnemyCatalog.BySlug("gale_ram");
            EnemyBrain near = Brain(kind, new CombatVector(1f, 0f));
            EnemyBrain far = Brain(kind, new CombatVector(EnemyMutations.HealRadius + 1f, 0f));
            EnemyBrain dead = Brain(kind, new CombatVector(0.5f, 0f));
            EnemyBrain whole = Brain(kind, new CombatVector(0f, 1f));
            near.TakeDamage(2);
            far.TakeDamage(2);
            dead.TakeDamage(999);
            int max = near.Health.Max;

            Assert.IsTrue(EnemyMutations.TryHealNearby(default, near));
            Assert.IsFalse(EnemyMutations.TryHealNearby(default, far));
            Assert.IsFalse(EnemyMutations.TryHealNearby(default, dead));
            Assert.IsFalse(EnemyMutations.TryHealNearby(default, whole));

            Assert.AreEqual(max - 2 + EnemyMutations.HealAmount, near.Health.Current);
            Assert.AreEqual(max - 2, far.Health.Current);
            Assert.IsTrue(dead.Health.IsDead);
        }

        [Test]
        public void Shadow_BlinksOnlyWhileApproaching_OnAnInterval()
        {
            var shadow = new EnemyMutationAura(new EnemyMutationSet(EnemyMutation.Shadow));
            var plain = new EnemyMutationAura(new EnemyMutationSet(EnemyMutation.Giant));
            float wait = EnemyMutations.BlinkIntervalSeconds + 0.1f;

            Assert.IsFalse(shadow.TickBlink(wait, EnemyPhase.Wander));
            Assert.IsFalse(shadow.TickBlink(wait, EnemyPhase.Telegraph));
            Assert.IsFalse(shadow.TickBlink(wait, EnemyPhase.Attack));
            Assert.IsFalse(plain.TickBlink(wait, EnemyPhase.Approach));

            Assert.IsFalse(shadow.TickBlink(wait * 0.5f, EnemyPhase.Approach));
            Assert.IsTrue(shadow.TickBlink(wait * 0.5f, EnemyPhase.Approach));
            Assert.IsFalse(shadow.TickBlink(0.1f, EnemyPhase.Approach), "방금 옮겼으면 다시 기다린다");
        }

        [Test]
        public void BlinkDestination_IsBehindTheTarget_SeenFromTheEnemy()
        {
            var enemy = new CombatVector(-4f, 0f);
            var target = new CombatVector(1f, 0f);

            CombatVector to = EnemyMutations.BlinkDestination(enemy, target);

            Assert.AreEqual(1f + EnemyMutations.BlinkDistance, to.X, 0.001f);
            Assert.AreEqual(0f, to.Z, 0.001f);
        }

        [Test]
        public void Brain_BlinksOnlyWhileApproaching()
        {
            EnemyKind kind = EnemyCatalog.BySlug("gale_ram");
            EnemyBrain brain = Brain(kind, default);
            // 감지(5) 안, 도약 시작(4.6) 밖이라야 예고로 바로 넘어가지 않고 접근 단계에 머문다.
            var target = new CombatVector(4.9f, 0f);
            var destination = new CombatVector(5f, 0f);

            Assert.IsFalse(brain.TryBlink(destination), "배회 중에는 옮기지 않는다");

            for (int i = 0; i < 20 && brain.Phase != EnemyPhase.Approach; i++)
            {
                brain.Tick(0.05f, target);
            }

            Assert.AreEqual(EnemyPhase.Approach, brain.Phase);
            Assert.IsTrue(brain.TryBlink(destination));
            Assert.AreEqual(5f, brain.Position.X, 0.001f);

            brain.TakeDamage(999);
            Assert.IsFalse(brain.TryBlink(default));
        }

        private static EnemyBrain Brain(EnemyKind kind, CombatVector at)
        {
            return new EnemyBrain(kind.CreateStats(), kind.CreateMovement(), kind.CreateAttack(), at, 1);
        }
    }
}
