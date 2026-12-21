using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 적 피격 공통 게임필: 뒤로 밀리는 넉백과 찌그러졌다 돌아오는 스쿼시(하얀 번쩍임은 <see cref="EnemyBrain.HitFlashRemaining"/>).
    /// 단독 규칙(<see cref="HitReaction"/>)과, 전투 사이클의 타이밍을 건드리지 않는지(<see cref="EnemyBrain"/>)를 본다.
    /// </summary>
    public class HitReactionTests
    {
        private const float Step = 1f / 60f;
        private const float Tolerance = 0.001f;

        private static readonly CombatVector Right = new CombatVector(1f, 0f);

        [Test]
        public void Idle_NoMovement_AndNoSquash()
        {
            var reaction = new HitReaction();

            CombatVector moved = reaction.Advance(1f);

            Assert.AreEqual(0f, moved.Length, 0.00001f);
            Assert.AreEqual(1f, reaction.ScaleY, 0.00001f);
            Assert.AreEqual(1f, reaction.ScaleXZ, 0.00001f);
            Assert.IsFalse(reaction.Active);
        }

        [Test]
        public void Knockback_TotalDisplacement_IsExactlyTheDistanceAlongTheDirection()
        {
            var reaction = new HitReaction();
            reaction.Trigger(Right, 0.6f, 0.2f, 0f, 0.3f);

            CombatVector total = Sum(reaction, 1f);

            Assert.AreEqual(0.6f, total.X, Tolerance);
            Assert.AreEqual(0f, total.Z, Tolerance);
        }

        [Test]
        public void Knockback_SameTotal_WhateverTheFrameLength()
        {
            var fine = new HitReaction();
            var coarse = new HitReaction();
            fine.Trigger(Right, 0.6f, 0.2f, 0f, 0.3f);
            coarse.Trigger(Right, 0.6f, 0.2f, 0f, 0.3f);

            CombatVector a = Sum(fine, 0.5f, 1f / 240f);
            CombatVector b = Sum(coarse, 0.5f, 0.07f);

            Assert.AreEqual(a.X, b.X, Tolerance);
        }

        [Test]
        public void Knockback_EasesOut_MoreThanHalfTheDistanceInTheFirstHalfOfTheTime()
        {
            var reaction = new HitReaction();
            reaction.Trigger(Right, 1f, 0.2f, 0f, 0.3f);

            CombatVector firstHalf = Sum(reaction, 0.1f);

            Assert.Greater(firstHalf.X, 0.7f);
            Assert.Less(firstHalf.X, 1f);
        }

        [Test]
        public void Knockback_StopsAfterItsDuration()
        {
            var reaction = new HitReaction();
            reaction.Trigger(Right, 1f, 0.2f, 0f, 0.3f);
            Sum(reaction, 0.25f);

            Assert.AreEqual(0f, reaction.Advance(Step).Length, 0.00001f);
        }

        [Test]
        public void Retrigger_RestartsFromTheNewHit_AndDropsTheUnfinishedPush()
        {
            var reaction = new HitReaction();
            reaction.Trigger(Right, 1f, 0.2f, 0f, 0.3f);
            Sum(reaction, 0.1f);

            reaction.Trigger(new CombatVector(0f, 1f), 0.5f, 0.2f, 0f, 0.3f);
            CombatVector total = Sum(reaction, 1f);

            Assert.AreEqual(0f, total.X, Tolerance);
            Assert.AreEqual(0.5f, total.Z, Tolerance);
        }

        [Test]
        public void ZeroDirection_NoKnockback_ButStillSquashes()
        {
            var reaction = new HitReaction();
            reaction.Trigger(new CombatVector(0f, 0f), 0.6f, 0.2f, 0.3f, 0.3f);

            Assert.Less(reaction.ScaleY, 1f);
            CombatVector total = Sum(reaction, 1f);

            Assert.AreEqual(0f, total.Length, 0.00001f);
        }

        [Test]
        public void Squash_JustAfterTheHit_IsFlatterAndWider_WithVolumeKept()
        {
            var reaction = new HitReaction();
            reaction.Trigger(Right, 0f, 0.2f, 0.3f, 0.3f);

            Assert.Less(reaction.ScaleY, 1f);
            Assert.Greater(reaction.ScaleXZ, 1f);
            Assert.AreEqual(1f, reaction.ScaleY * reaction.ScaleXZ * reaction.ScaleXZ, Tolerance);
        }

        [Test]
        public void Squash_VolumeIsKeptAtEveryMoment_AndItOvershootsIntoAStretch()
        {
            var reaction = new HitReaction();
            reaction.Trigger(Right, 0f, 0.2f, 0.3f, 0.3f);
            bool stretched = false;

            for (int i = 0; i < 40; i++)
            {
                reaction.Advance(Step);
                Assert.AreEqual(1f, reaction.ScaleY * reaction.ScaleXZ * reaction.ScaleXZ, Tolerance);
                stretched |= reaction.ScaleY > 1f;
            }

            Assert.IsTrue(stretched, "찌그러진 뒤 한 번 길게 늘어났다가 돌아온다");
        }

        [Test]
        public void Squash_SettlesBackToNormal_AfterItsDuration()
        {
            var reaction = new HitReaction();
            reaction.Trigger(Right, 0f, 0.2f, 0.3f, 0.3f);

            Sum(reaction, 0.31f);

            Assert.AreEqual(1f, reaction.ScaleY, 0.00001f);
            Assert.AreEqual(1f, reaction.ScaleXZ, 0.00001f);
            Assert.IsFalse(reaction.Active);
        }

        [Test]
        public void Clear_DropsEverythingAtOnce()
        {
            var reaction = new HitReaction();
            reaction.Trigger(Right, 1f, 0.2f, 0.3f, 0.3f);

            reaction.Clear();

            Assert.AreEqual(0f, reaction.Advance(Step).Length, 0.00001f);
            Assert.AreEqual(1f, reaction.ScaleY, 0.00001f);
        }

        // ---------------------------------------------------------------- 전투 사이클과 연결

        [Test]
        public void Brain_HitFromBehind_PushesTheEnemyAway_ByTheKnockbackDistance_WithoutChangingThePhaseClock()
        {
            EnemyBrain brain = Telegraphing();
            Run(brain, 0.2f);
            float before = brain.PhaseTime;
            CombatVector start = brain.Position;

            Assert.IsTrue(brain.TakeDamage(1, start + new CombatVector(-1f, 0f)));
            Run(brain, 0.4f);

            Assert.AreEqual(start.X + 0.5f, brain.Position.X, Tolerance);
            Assert.AreEqual(start.Z, brain.Position.Z, Tolerance);
            Assert.AreEqual(EnemyPhase.Telegraph, brain.Phase);
            Assert.AreEqual(before + 0.4f, brain.PhaseTime, Tolerance, "넉백은 예고 시간을 늘리거나 줄이지 않는다");
        }

        [Test]
        public void Brain_HitFromFront_PushesTowardTheAttackerSide_Backwards()
        {
            EnemyBrain brain = Telegraphing();
            CombatVector start = brain.Position;

            brain.TakeDamage(1, start + new CombatVector(1f, 0f));
            Run(brain, 0.4f);

            Assert.AreEqual(start.X - 0.5f, brain.Position.X, Tolerance);
        }

        [Test]
        public void Brain_HitWithoutASource_DoesNotMove_ButStillFlashes()
        {
            EnemyBrain brain = Telegraphing();
            CombatVector start = brain.Position;

            brain.TakeDamage(1);
            Run(brain, 0.4f);

            Assert.AreEqual(start.X, brain.Position.X, Tolerance);
            Assert.AreEqual(1f, brain.Reaction.ScaleY, 0.00001f, "원인 위치 없이 맞은 경우는 찌그러지지 않는다");
        }

        [Test]
        public void Brain_AfterAHit_SquashIsActive_AndFlashIsOn()
        {
            EnemyBrain brain = Telegraphing();

            brain.TakeDamage(1, brain.Position + new CombatVector(-1f, 0f));

            Assert.Less(brain.Reaction.ScaleY, 1f);
            Assert.Greater(brain.HitFlashRemaining, 0f);
        }

        [Test]
        public void Brain_LethalHit_DoesNotPush_SoTheBodyBreaksUpWhereItStood()
        {
            EnemyBrain brain = Telegraphing();
            CombatVector start = brain.Position;

            brain.TakeDamage(5, start + new CombatVector(-1f, 0f));
            Run(brain, 0.5f);

            Assert.AreEqual(EnemyPhase.Dead, brain.Phase);
            Assert.AreEqual(start.X, brain.Position.X, Tolerance);
            Assert.AreEqual(1f, brain.Reaction.ScaleY, 0.00001f);
        }

        [Test]
        public void Brain_HitDuringTheLeap_ShiftsTheWholeLeap_AndTheLeapStillEndsOnSchedule()
        {
            EnemyBrain brain = Telegraphing();
            CombatVector origin = brain.Position;
            RunUntil(brain, EnemyPhase.Attack);

            brain.TakeDamage(1, origin + new CombatVector(-1f, 0f));
            RunUntil(brain, EnemyPhase.Recover);

            Assert.AreEqual(origin.X + 2.8f + 0.5f, brain.Position.X, Tolerance);
        }

        [Test]
        public void Brain_HitsInQuickSuccession_RestartTheReaction_NotStackTheDistance()
        {
            EnemyBrain brain = Telegraphing();
            CombatVector start = brain.Position;
            CombatVector behind = start + new CombatVector(-1f, 0f);

            brain.TakeDamage(1, behind);
            Run(brain, 0.05f);
            CombatVector mid = brain.Position;
            brain.TakeDamage(1, behind);
            Run(brain, 0.5f);

            Assert.AreEqual(mid.X + 0.5f, brain.Position.X, Tolerance);
        }

        // 원점에서 +x 2m 의 대상을 보고 막 예고를 시작한 상태. 수치는 게임 임시값과 무관하게 여기서 고정한다.
        private static EnemyBrain Telegraphing()
        {
            var stats = new EnemyStats
            {
                MaxHealth = 5,
                DetectRange = 6f,
                LoseRange = 8.5f,
                StopDistance = 0.9f,
                TelegraphSeconds = 0.7f,
                RecoverSeconds = 1.1f,
                WanderRadius = 2f,
                KnockbackDistance = 0.5f,
                KnockbackSeconds = 0.2f,
                SquashAmount = 0.3f,
                SquashSeconds = 0.3f,
            };
            var brain = new EnemyBrain(stats, new HopMovement(), new LeapAttack(2.2f, 2.8f, 0.38f, 0.8f, 0.55f), default);
            brain.Tick(0f, new CombatVector(2f, 0f));
            Assert.AreEqual(EnemyPhase.Telegraph, brain.Phase);
            return brain;
        }

        private static void Run(EnemyBrain brain, float seconds)
        {
            for (float t = 0f; t < seconds - 0.0001f; t += Step)
            {
                brain.Tick(Step, new CombatVector(2f, 0f));
            }
        }

        private static void RunUntil(EnemyBrain brain, EnemyPhase phase)
        {
            for (int i = 0; i < 600 && brain.Phase != phase; i++)
            {
                brain.Tick(Step, new CombatVector(2f, 0f));
            }

            Assert.AreEqual(phase, brain.Phase);
        }

        [Test]
        public void Impact_DeepensTheSquash_UpToALimit()
        {
            var reaction = new HitReaction();
            reaction.Trigger(Right, 1f, 0.2f, 0.2f, 0.3f);

            reaction.Impact(1.5f, 0f, 0f);
            Assert.AreEqual(0.7f, reaction.ScaleY, Tolerance);

            reaction.Impact(10f, 0f, 0f);
            Assert.AreEqual(1f - HitReaction.MaxSquash, reaction.ScaleY, Tolerance);
        }

        [Test]
        public void Impact_PopsAMovableTargetUp_AndItLandsAgain()
        {
            var reaction = new HitReaction();
            reaction.Trigger(Right, 1f, 0.2f, 0.2f, 0.3f);
            reaction.Impact(1f, 0.4f, 0.2f);
            Assert.AreEqual(0f, reaction.Lift, Tolerance);

            reaction.Advance(0.1f);
            Assert.AreEqual(0.4f, reaction.Lift, Tolerance);

            reaction.Advance(0.3f);
            Assert.AreEqual(0f, reaction.Lift, Tolerance);
            Assert.IsFalse(reaction.Active);
        }

        [Test]
        public void Impact_DoesNotLiftAFixedTarget_NorReviveAClearedReaction()
        {
            var reaction = new HitReaction();
            reaction.Trigger(Right, 0f, 0.2f, 0.2f, 0.3f);
            reaction.Impact(1f, 0.4f, 0.2f);
            reaction.Advance(0.1f);
            Assert.AreEqual(0f, reaction.Lift, Tolerance);

            reaction.Trigger(Right, 1f, 0.2f, 0.2f, 0.3f);
            reaction.Clear();
            reaction.Impact(2f, 0.4f, 0.2f);
            reaction.Advance(0.1f);
            Assert.AreEqual(1f, reaction.ScaleY, Tolerance);
            Assert.AreEqual(0f, reaction.Lift, Tolerance);
        }

        private static CombatVector Sum(HitReaction reaction, float seconds, float step = Step)
        {
            CombatVector total = default;
            for (float t = 0f; t < seconds - 0.00001f; t += step)
            {
                total += reaction.Advance(System.Math.Min(step, seconds - t));
            }

            return total;
        }
    }
}
