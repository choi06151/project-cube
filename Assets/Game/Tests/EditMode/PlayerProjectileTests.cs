using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class PlayerProjectileTests
    {
        [Test]
        public void RicochetAndPierce_ResolveExpectedHits()
        {
            Weapon plate = WeaponCatalog.ById("W008");
            var proj = new PlayerProjectile(
                plate,
                new CombatVector(0f, 0f),
                new CombatVector(1f, 0f),
                damage: 2,
                extraBounces: 1,
                extraPierces: 1,
                throwGeneration: 1);

            Assert.AreEqual(2, proj.RemainingBounces);
            Assert.AreEqual(1, proj.RemainingPierces);

            // 첫 벽 도탄
            Assert.IsTrue(proj.TryBounce(new CombatVector(-1f, 0f)));
            Assert.AreEqual(1, proj.RemainingBounces);
            Assert.IsTrue(proj.Alive);

            // 첫 적 관통, 두 번째 적에서 소멸
            Assert.IsTrue(proj.TryRegisterTargetHit(10));
            Assert.IsTrue(proj.Alive);
            Assert.IsFalse(proj.TryRegisterTargetHit(10));
            Assert.IsTrue(proj.TryRegisterTargetHit(11));
            Assert.IsFalse(proj.Alive);
        }

        [Test]
        public void EnemyStatus_SlowStaggerRootWet_ExpireAndAffectBehavior()
        {
            var stats = new EnemyStats();
            var brain = new EnemyBrain(stats, new GlideMovement(), new LeapAttack(2f, 2f, 0.3f, 0.5f, 0.5f), default, 1);
            brain.Status.ApplySlow(2f);
            Assert.AreEqual(0.5f, brain.Status.SpeedMultiplier, 0.01f);
            brain.Status.ApplyRoot(1f);
            Assert.AreEqual(0f, brain.Status.SpeedMultiplier, 0.01f);
            brain.Status.ApplyStagger(0.5f);
            Assert.IsTrue(brain.Status.IsStaggered);
            brain.Status.ApplyWet(3f);
            Assert.IsTrue(brain.Status.IsWet);

            brain.Tick(1.2f, new CombatVector(2f, 0f));
            Assert.IsFalse(brain.Status.IsStaggered);
            Assert.IsFalse(brain.Status.IsRooted);
            Assert.IsTrue(brain.Status.IsSlowed);
            Assert.IsTrue(brain.Status.IsWet);
        }
    }
}
