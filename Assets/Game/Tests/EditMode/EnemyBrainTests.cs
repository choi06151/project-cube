using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 공통 전투 규칙: 예고 시작 때 방향 고정, 비치명 피격은 공격을 끊지 않음, 체력 0 은 즉시 사망, 공격당 대상 하나에 한 번 타격.
    /// </summary>
    public class EnemyBrainTests
    {
        private const float Step = 1f / 60f;
        private const int Player = 1;
        private const float PlayerRadius = 0.35f;

        private static readonly CombatVector Ahead = new CombatVector(2f, 0f);

        [Test]
        public void Wander_TargetOutOfDetectRange_StaysWandering_NearHome()
        {
            EnemyBrain brain = Create();

            Run(brain, 20f, new CombatVector(50f, 0f));

            Assert.AreEqual(EnemyPhase.Wander, brain.Phase);
            Assert.LessOrEqual(brain.Position.Length, brain.Stats.WanderRadius + 0.01f);
        }

        [Test]
        public void Cycle_DetectApproachTelegraphAttackRecover_ThenTelegraphsAgainIfStillClose()
        {
            EnemyBrain brain = Create();
            var target = new CombatVector(5f, 0f);

            brain.Tick(Step, target);
            Assert.AreEqual(EnemyPhase.Approach, brain.Phase);

            RunUntil(brain, EnemyPhase.Telegraph, target);
            Assert.LessOrEqual((target - brain.Position).Length, 2.2f + 0.001f);

            RunUntil(brain, EnemyPhase.Attack, target);
            RunUntil(brain, EnemyPhase.Recover, target);
            CombatVector near = brain.Position + new CombatVector(0f, 1.5f);
            RunUntil(brain, EnemyPhase.Telegraph, near);
            Assert.AreEqual(1f, brain.AttackDirection.Z, 0.001f, "다음 공격은 새 위치를 향한다");
        }

        [Test]
        public void Recover_TargetFartherThanAttackRange_ApproachesAgain()
        {
            EnemyBrain brain = Telegraphing();
            RunUntil(brain, EnemyPhase.Recover, Ahead);

            RunUntil(brain, EnemyPhase.Approach, brain.Position + new CombatVector(5f, 0f));
        }

        [Test]
        public void Direction_IsLockedAtTelegraph_AndTargetMovingAsideOrBehindDoesNotTurnIt()
        {
            EnemyBrain brain = Telegraphing();
            CombatVector origin = brain.Position;
            var locked = brain.AttackDirection;
            Assert.AreEqual(1f, locked.X, 0.001f);

            Run(brain, 0.3f, new CombatVector(0f, 3f));
            Run(brain, 0.2f, new CombatVector(-3f, 0f));
            Assert.AreEqual(1f, brain.Facing.X, 0.001f);

            RunUntil(brain, EnemyPhase.Recover, new CombatVector(0f, -3f));

            Assert.AreEqual(1f, brain.AttackDirection.X, 0.001f);
            Assert.AreEqual(1f, brain.Facing.X, 0.001f, "회복이 끝날 때까지 방향 유지");
            Assert.AreEqual(origin.X + 2.8f, brain.Position.X, 0.001f);
            Assert.AreEqual(origin.Z, brain.Position.Z, 0.001f);
        }

        [Test]
        public void NonLethalHit_DuringTelegraph_KeepsDirectionAndTiming()
        {
            EnemyBrain brain = Telegraphing();
            Run(brain, 0.3f, Ahead);
            float before = brain.PhaseTime;

            Assert.IsTrue(brain.TakeDamage(1));

            Assert.AreEqual(4, brain.Health.Current);
            Assert.Greater(brain.HitFlashRemaining, 0f);
            Assert.AreEqual(EnemyPhase.Telegraph, brain.Phase);
            Assert.AreEqual(before, brain.PhaseTime, 0.0001f);
            Assert.AreEqual(1f, brain.AttackDirection.X, 0.001f);

            Run(brain, 0.7f - before - 0.02f, Ahead);
            Assert.AreEqual(EnemyPhase.Telegraph, brain.Phase);
            Run(brain, 0.04f, Ahead);
            Assert.AreEqual(EnemyPhase.Attack, brain.Phase, "맞지 않았을 때와 같은 시점에 뛴다");
        }

        [Test]
        public void NonLethalHit_DuringAttack_TheAttackStillHits()
        {
            EnemyBrain brain = Telegraphing();
            RunUntil(brain, EnemyPhase.Attack, Ahead);

            brain.TakeDamage(1);

            Assert.AreEqual(1, CountHits(brain, Ahead));
            Assert.AreEqual(EnemyPhase.Recover, brain.Phase);
        }

        [TestCase(EnemyPhase.Wander)]
        [TestCase(EnemyPhase.Approach)]
        [TestCase(EnemyPhase.Telegraph)]
        [TestCase(EnemyPhase.Attack)]
        [TestCase(EnemyPhase.Recover)]
        public void OrdinaryDamageReachingZero_KillsImmediately_InEveryPhase(EnemyPhase phase)
        {
            EnemyBrain brain = Create();
            CombatVector target = phase == EnemyPhase.Wander ? new CombatVector(50f, 0f)
                : phase == EnemyPhase.Approach ? new CombatVector(5f, 0f)
                : Ahead;
            RunUntil(brain, phase, target);

            for (int i = 0; i < 4; i++)
            {
                brain.TakeDamage(1);
                Assert.AreEqual(phase, brain.Phase);
            }

            brain.TakeDamage(1);

            Assert.AreEqual(EnemyPhase.Dead, brain.Phase);
            Assert.AreEqual(0, brain.Health.Current);
            Assert.IsFalse(brain.TakeDamage(1));
        }

        [Test]
        public void KilledDuringTelegraph_NeverAttacks()
        {
            EnemyBrain brain = Telegraphing();
            CombatVector origin = brain.Position;

            brain.TakeDamage(5);

            int hits = 0;
            for (int i = 0; i < 180; i++)
            {
                brain.Tick(Step, Ahead);
                hits += brain.TryHit(Player, Ahead, PlayerRadius) ? 1 : 0;
                hits += brain.TryHit(Player, origin, PlayerRadius) ? 1 : 0;
                Assert.AreEqual(EnemyPhase.Dead, brain.Phase);
            }

            Assert.AreEqual(0, hits);
            Assert.AreEqual(origin.X, brain.Position.X, 0.0001f);
        }

        [Test]
        public void KilledDuringAttack_RemainingHitIsCancelled_EvenInTheSameFrame()
        {
            EnemyBrain brain = Telegraphing();
            RunUntil(brain, EnemyPhase.Attack, Ahead);
            Run(brain, 0.1f, Ahead);
            CombatVector where = brain.Position;

            brain.TakeDamage(5);

            Assert.IsFalse(brain.TryHit(Player, where, PlayerRadius));
            brain.Tick(Step, Ahead);
            Assert.IsFalse(brain.TryHit(Player, where, PlayerRadius));
            Assert.AreEqual(where.X, brain.Position.X, 0.0001f);
        }

        [Test]
        public void OneLeap_HitsTheSameTargetOnlyOnce_AndTheNextLeapCanHitAgain()
        {
            EnemyBrain brain = Telegraphing();

            Assert.AreEqual(1, CountHits(brain, Ahead));

            CombatVector next = brain.Position + new CombatVector(-1.5f, 0f);
            RunUntil(brain, EnemyPhase.Telegraph, next);
            Assert.AreEqual(1, CountHits(brain, next));
        }

        [Test]
        public void OneLeap_HitsEachDifferentTargetOnce()
        {
            EnemyBrain brain = Telegraphing();
            int first = 0;
            int second = 0;
            for (int i = 0; i < 120; i++)
            {
                brain.Tick(Step, Ahead);
                first += brain.TryHit(1, Ahead, PlayerRadius) ? 1 : 0;
                second += brain.TryHit(2, Ahead, PlayerRadius) ? 1 : 0;
            }

            Assert.AreEqual(1, first);
            Assert.AreEqual(1, second);
        }

        [Test]
        public void TargetThatStepsAside_IsNotHit_AndNothingHitsOutsideTheLeap()
        {
            EnemyBrain brain = Telegraphing();
            var aside = new CombatVector(2f, 1.2f);

            Assert.IsFalse(brain.TryHit(Player, brain.Position, PlayerRadius), "예고 중에는 겹쳐도 피해가 없다");
            Assert.AreEqual(0, CountHits(brain, aside));
            brain.Tick(Step, aside); // 착지한 프레임의 판정까지는 도약이다
            Assert.IsFalse(brain.TryHit(Player, brain.Position, PlayerRadius), "회복 중에는 겹쳐도 피해가 없다");
        }

        [Test]
        public void LongFrame_DoesNotTunnelThroughTheTarget_OrDelayTheCycle()
        {
            EnemyBrain brain = Telegraphing();

            brain.Tick(0.7f + 0.38f + 0.5f, Ahead);

            Assert.AreEqual(EnemyPhase.Recover, brain.Phase);
            Assert.AreEqual(0.5f, brain.PhaseTime, 0.001f);
            Assert.IsTrue(brain.TryHit(Player, new CombatVector(1.4f, 0f), PlayerRadius));
        }

        [Test]
        public void TelegraphStartedBySightingTheTarget_IsNotShortenedByThatFramesLength()
        {
            EnemyBrain brain = Create();

            brain.Tick(0.3f, Ahead);

            Assert.AreEqual(EnemyPhase.Telegraph, brain.Phase);
            Assert.AreEqual(0f, brain.PhaseTime, 0.0001f);
        }

        // 모닥불 점화(PRD 2026-12-14): 구역 안 적은 하던 공격을 버리고 바깥으로 빠르게 달아난다.
        [Test]
        public void RunToward_CancelsAttack_MovesAtSpeed_AndDoesNotOvershoot()
        {
            EnemyBrain brain = Telegraphing();
            var far = new CombatVector(-20f, 0f);
            brain.RunToward(far, 6f, 0.5f);
            Assert.AreEqual(EnemyPhase.Wander, brain.Phase);
            Assert.AreEqual(-3f, brain.Position.X, 0.0001f);
            Assert.AreEqual(-1f, brain.Facing.X, 0.0001f);

            brain.RunToward(far, 6f, 10f);
            Assert.AreEqual(-20f, brain.Position.X, 0.0001f);
        }

        [Test]
        public void RunToward_DeadEnemyStaysPut()
        {
            EnemyBrain brain = Create();
            brain.TakeDamage(999);
            brain.RunToward(new CombatVector(10f, 0f), 6f, 1f);
            Assert.AreEqual(0f, brain.Position.X, 0.0001f);
        }

        private static EnemyBrain Create()
        {
            // 게임의 임시값을 조정해도 규칙 테스트가 흔들리지 않게 수치를 여기서 고정한다.
            var stats = new EnemyStats
            {
                MaxHealth = 5,
                WanderSpeed = 0.8f,
                ApproachSpeed = 2.4f,
                DetectRange = 6f,
                LoseRange = 8.5f,
                StopDistance = 0.9f,
                TelegraphSeconds = 0.7f,
                RecoverSeconds = 1.1f,
                WanderRadius = 2f,
            };
            return new EnemyBrain(stats, new HopMovement(), new LeapAttack(2.2f, 2.8f, 0.38f, 0.8f, 0.55f), default);
        }

        // 원점에서 +x 2m 의 대상을 보고 막 예고를 시작한 상태.
        private static EnemyBrain Telegraphing()
        {
            EnemyBrain brain = Create();
            brain.Tick(0f, Ahead);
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

        // 이번 공격이 끝나 회복에 들어갈 때까지의 타격 횟수. 대상은 제자리에 있다.
        private static int CountHits(EnemyBrain brain, CombatVector target)
        {
            int hits = 0;
            for (int i = 0; i < 600 && brain.Phase != EnemyPhase.Recover; i++)
            {
                brain.Tick(Step, target);
                hits += brain.TryHit(Player, target, PlayerRadius) ? 1 : 0;
            }

            Assert.AreEqual(EnemyPhase.Recover, brain.Phase);
            return hits;
        }
    }
}
