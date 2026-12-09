using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 씨앗 뱉는 꽃: 거리를 두고 쏜다. 공통 규칙(방향 고정, 피격 시 유지, 예고 중 사망이면 발사 없음)을 따르되,
    /// 이미 발사한 씨앗은 쏜 꽃이 죽어도 계속 날아간다(디렉터 결정 2026-12-09).
    /// </summary>
    public class RangedEnemyTests
    {
        private const float Step = 1f / 60f;
        private const float PlayerRadius = 0.35f;

        private static readonly CombatVector InRange = new CombatVector(4f, 0f);

        [Test]
        public void TargetBeyondRange_Approaches_ThenTelegraphsAtShootingRange()
        {
            EnemyBrain brain = Create();
            var target = new CombatVector(5.5f, 0f);

            brain.Tick(Step, target);
            Assert.AreEqual(EnemyPhase.Approach, brain.Phase);
            RunUntil(brain, EnemyPhase.Telegraph, target);

            Assert.AreEqual(4.5f, (target - brain.Position).Length, 0.05f);
        }

        [Test]
        public void TargetTooClose_BacksAway_FacingTheTarget_ThenShoots()
        {
            EnemyBrain brain = Create();
            var target = new CombatVector(1.5f, 0f);

            Run(brain, 0.2f, target);

            Assert.AreEqual(EnemyPhase.Approach, brain.Phase);
            Assert.Less(brain.Position.X, -0.2f);
            Assert.AreEqual(1f, brain.Facing.X, 0.001f);
            RunUntil(brain, EnemyPhase.Telegraph, target);
            Assert.GreaterOrEqual((target - brain.Position).Length, 2.2f - 0.05f);
        }

        [Test]
        public void ChasedForTooLong_StopsRetreating_AndShoots()
        {
            EnemyBrain brain = Create();
            int ticks = 0;
            while (brain.Phase != EnemyPhase.Telegraph && ticks < 600)
            {
                brain.Tick(Step, brain.Position + new CombatVector(1f, 0f));
                ticks++;
            }

            Assert.AreEqual(EnemyPhase.Telegraph, brain.Phase);
            Assert.AreEqual(0.8f, ticks * Step, 0.05f);
        }

        [Test]
        public void AfterRecover_TargetTooClose_RetreatsInsteadOfShootingAtOnce()
        {
            EnemyBrain brain = Telegraphing();
            RunUntil(brain, EnemyPhase.Recover, InRange);
            CombatVector near = brain.Position + new CombatVector(1f, 0f);

            Run(brain, 1.4f + 0.05f, near);

            Assert.AreEqual(EnemyPhase.Approach, brain.Phase);
        }

        [Test]
        public void FiresExactlyOneSeedPerAttack_InTheDirectionLockedAtTelegraph()
        {
            EnemyBrain brain = Telegraphing();
            var aside = new CombatVector(0f, 4f);
            int shots = 0;
            Projectile seed = null;
            for (int i = 0; i < 200 && brain.Phase != EnemyPhase.Recover; i++)
            {
                brain.Tick(Step, aside);
                if (brain.TryTakeShot(out Projectile shot))
                {
                    shots++;
                    seed = shot;
                }
            }

            Assert.AreEqual(1, shots);
            Assert.AreEqual(1f, seed.Direction.X, 0.001f);
            Assert.AreEqual(0f, seed.Direction.Z, 0.001f);
            Assert.IsFalse(brain.TryTakeShot(out _));
        }

        [Test]
        public void NonLethalHit_DuringTelegraph_StillFiresOnTime()
        {
            EnemyBrain brain = Telegraphing();
            Run(brain, 0.3f, InRange);
            brain.TakeDamage(1);

            Run(brain, 0.8f - 0.3f - 0.02f, InRange);
            Assert.IsFalse(brain.TryTakeShot(out _));
            brain.Tick(0.04f, InRange);

            Assert.IsTrue(brain.TryTakeShot(out _));
        }

        [Test]
        public void KilledDuringTelegraph_FiresNothing()
        {
            EnemyBrain brain = Telegraphing();
            brain.TakeDamage(3);

            for (int i = 0; i < 180; i++)
            {
                brain.Tick(Step, InRange);
                Assert.IsFalse(brain.TryTakeShot(out _));
            }
        }

        [Test]
        public void SeedKeepsFlyingAndHits_AfterTheShooterDies()
        {
            EnemyBrain brain = Telegraphing();
            RunUntil(brain, EnemyPhase.Attack, InRange);
            Assert.IsTrue(brain.TryTakeShot(out Projectile seed));

            brain.TakeDamage(3);

            Assert.AreEqual(1, CountHits(seed, InRange));
        }

        [Test]
        public void FlowerBody_NeverDamagesOnContact()
        {
            EnemyBrain brain = Telegraphing();
            for (int i = 0; i < 200; i++)
            {
                brain.Tick(Step, InRange);
                Assert.IsFalse(brain.TryHit(1, brain.Position, PlayerRadius));
            }
        }

        [Test]
        public void Projectile_HitsOnce_ThenIsGone()
        {
            var seed = new Projectile(default, new CombatVector(1f, 0f), 7f, 6f, 0.2f);

            Assert.AreEqual(1, CountHits(seed, new CombatVector(3f, 0.4f)));
            Assert.IsTrue(seed.Expired);
        }

        [Test]
        public void Projectile_MissesATargetOffItsPath_AndExpiresAtItsRange()
        {
            var seed = new Projectile(default, new CombatVector(1f, 0f), 7f, 6f, 0.2f);

            Assert.AreEqual(0, CountHits(seed, new CombatVector(3f, 0.7f)));
            Assert.IsTrue(seed.Expired);
            Assert.AreEqual(6f, seed.Position.X, 0.001f);
        }

        [Test]
        public void Projectile_LongFrame_DoesNotTunnelThroughTheTarget()
        {
            var seed = new Projectile(default, new CombatVector(1f, 0f), 7f, 6f, 0.2f);

            seed.Tick(1f);

            Assert.IsTrue(seed.TryHit(new CombatVector(2f, 0f), PlayerRadius));
        }

        [Test]
        public void Swing_FacingTheSeed_KnocksItAway_SoItNeverHits()
        {
            var seed = new Projectile(new CombatVector(2f, 0f), new CombatVector(-1f, 0f), 7f, 6f, 0.2f);
            seed.Tick(0.1f);

            Assert.IsTrue(seed.TryDeflect(default, new CombatVector(1f, 0f), 1.3f, 70f));

            Assert.IsTrue(seed.Expired);
            Assert.AreEqual(0, CountHits(seed, default));
            Assert.IsFalse(seed.TryDeflect(default, new CombatVector(1f, 0f), 1.3f, 70f));
        }

        [TestCase(-1f, 1.3f)]
        [TestCase(1f, 0.6f)]
        public void Swing_FacingAway_OrTooShort_MissesTheSeed(float facingX, float range)
        {
            var seed = new Projectile(new CombatVector(2f, 0f), new CombatVector(-1f, 0f), 7f, 6f, 0.2f);
            seed.Tick(0.1f);

            Assert.IsFalse(seed.TryDeflect(default, new CombatVector(facingX, 0f), range, 70f));
            Assert.IsFalse(seed.Expired);
        }

        [Test]
        public void Swing_LongFrame_StillCatchesTheSeedThatPassedThrough()
        {
            var seed = new Projectile(new CombatVector(4f, 0.5f), new CombatVector(-1f, 0f), 7f, 8f, 0.2f);
            seed.Tick(1f);

            Assert.IsTrue(seed.TryDeflect(default, new CombatVector(1f, 0f), 1.3f, 70f));
        }

        [Test]
        public void AttackReach_OfAShooter_IsTheSeedRange()
        {
            Assert.AreEqual(6.5f, Create().AttackReach, 0.001f);
        }

        [Test]
        public void Confine_KeepsTheEnemyInsideTheArena()
        {
            EnemyBrain brain = Create();
            Run(brain, 0.5f, new CombatVector(1f, 0f));

            brain.Confine(0.1f);

            Assert.AreEqual(-0.1f, brain.Position.X, 0.001f);
        }

        private static EnemyBrain Create()
        {
            var stats = new EnemyStats
            {
                MaxHealth = 3,
                ApproachSpeed = 1.8f,
                DetectRange = 6f,
                LoseRange = 8f,
                StopDistance = 3.5f,
                RetreatDistance = 2.2f,
                MaxRetreatSeconds = 0.8f,
                TelegraphSeconds = 0.8f,
                RecoverSeconds = 1.4f,
            };
            return new EnemyBrain(stats, new GlideMovement(), new SeedShot(4.5f, 7f, 6.5f, 0.2f, 0.25f), default);
        }

        private static EnemyBrain Telegraphing()
        {
            EnemyBrain brain = Create();
            brain.Tick(0f, InRange);
            Assert.AreEqual(EnemyPhase.Telegraph, brain.Phase);
            return brain;
        }

        private static void Run(EnemyBrain brain, float seconds, CombatVector target)
        {
            while (seconds > 0.00001f)
            {
                float step = seconds < Step ? seconds : Step;
                brain.Tick(step, target);
                seconds -= step;
            }
        }

        private static void RunUntil(EnemyBrain brain, EnemyPhase phase, CombatVector target)
        {
            for (int i = 0; i < 1200 && brain.Phase != phase; i++)
            {
                brain.Tick(Step, target);
            }

            Assert.AreEqual(phase, brain.Phase);
        }

        private static int CountHits(Projectile seed, CombatVector target)
        {
            int hits = 0;
            for (int i = 0; i < 300; i++)
            {
                seed.Tick(Step);
                hits += seed.TryHit(target, PlayerRadius) ? 1 : 0;
            }

            return hits;
        }
    }
}
