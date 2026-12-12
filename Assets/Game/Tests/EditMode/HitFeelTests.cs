using System;
using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>타격·피격 순간의 멈춤과 화면 흔들림 계산.</summary>
    public class HitFeelTests
    {
        private const float Step = 0.01f;
        private static readonly CombatVector East = new(1f, 0f);

        private static float PlayedTime(HitFeel feel, float seconds, float step = Step)
        {
            float played = 0f;
            int steps = (int)Math.Round(seconds / step);
            for (int i = 0; i < steps; i++)
            {
                played += feel.Advance(step);
            }

            return played;
        }

        private static float PeakShake(HitFeelKind kind)
        {
            var feel = new HitFeel();
            feel.Trigger(kind, East);
            float peak = 0f;
            for (int i = 0; i < 100; i++)
            {
                feel.Advance(Step);
                peak = Math.Max(peak, Math.Abs(feel.Shake));
            }

            return peak;
        }

        [Test]
        public void WithoutHits_TimePassesUnchanged_AndNothingShakes()
        {
            var feel = new HitFeel();
            Assert.AreEqual(0.016f, feel.Advance(0.016f), 0.00001f);
            Assert.AreEqual(0f, feel.Shake);
        }

        [TestCase(0.01f)]
        [TestCase(0.04f)]
        [TestCase(0.25f)]
        public void Stop_TakesTheSameTimeAway_AtAnyFrameRate(float step)
        {
            var feel = new HitFeel();
            feel.Trigger(HitFeelKind.Melee, East);
            Assert.AreEqual(1f - HitFeel.StopSeconds(HitFeelKind.Melee), PlayedTime(feel, 1f, step), 0.0001f);
        }

        [Test]
        public void Stops_StayShort_AndHeavierMomentsStopLonger()
        {
            Assert.AreEqual(0f, HitFeel.StopSeconds(HitFeelKind.Scratch), "화상처럼 이어지는 피해로는 멈추지 않는다");
            Assert.Less(HitFeel.StopSeconds(HitFeelKind.Shot), HitFeel.StopSeconds(HitFeelKind.Melee));
            Assert.Less(HitFeel.StopSeconds(HitFeelKind.Melee), HitFeel.StopSeconds(HitFeelKind.Kill));
            Assert.Less(HitFeel.StopSeconds(HitFeelKind.Melee), HitFeel.StopSeconds(HitFeelKind.Hurt));
            Assert.LessOrEqual(HitFeel.StopSeconds(HitFeelKind.Hurt), 0.1f);
        }

        [Test]
        public void HittingSeveralAtOnce_DoesNotAddUp_AndTheLongestWins()
        {
            var feel = new HitFeel();
            feel.Trigger(HitFeelKind.Melee, East);
            feel.Trigger(HitFeelKind.Kill, East);
            feel.Trigger(HitFeelKind.Melee, East);
            Assert.AreEqual(1f - HitFeel.StopSeconds(HitFeelKind.Kill), PlayedTime(feel, 1f), 0.0001f);
        }

        [Test]
        public void RapidHits_NeverFreezeMoreThanHalfTheTime()
        {
            var feel = new HitFeel();
            float played = 0f;
            for (int i = 0; i < 200; i++)
            {
                feel.Trigger(HitFeelKind.Melee, East);
                played += feel.Advance(Step);
            }

            Assert.Greater(played, 1f);
        }

        [Test]
        public void BeingHurt_StillStops_RightAfterALighterStop()
        {
            var feel = new HitFeel();
            feel.Trigger(HitFeelKind.Shot, East);
            PlayedTime(feel, HitFeel.StopSeconds(HitFeelKind.Shot) + 0.01f);
            feel.Trigger(HitFeelKind.Hurt, East);
            Assert.AreEqual(0f, feel.Advance(Step), 0.00001f);
        }

        [Test]
        public void Shake_StartsWithThePush_SwingsBack_AndSettles()
        {
            var feel = new HitFeel();
            feel.Trigger(HitFeelKind.Hurt, new CombatVector(0f, 3f));
            feel.Advance(0.005f);
            Assert.Greater(feel.Shake, 0f, "맞은 방향으로 먼저 튄다");
            Assert.AreEqual(1f, feel.ShakeDirection.Z, 0.0001f);

            float lowest = 0f;
            for (int i = 0; i < 40; i++)
            {
                feel.Advance(Step);
                lowest = Math.Min(lowest, feel.Shake);
            }

            Assert.Less(lowest, 0f);
            Assert.AreEqual(0f, feel.Shake);
        }

        [Test]
        public void Shake_StaysSmall_AndBeingHurtShakesMoreThanHitting()
        {
            Assert.Greater(PeakShake(HitFeelKind.Scratch), 0f);
            Assert.Greater(PeakShake(HitFeelKind.Hurt), PeakShake(HitFeelKind.Melee));
            Assert.LessOrEqual(PeakShake(HitFeelKind.Death), 0.04f);
        }

        [Test]
        public void LighterHit_DoesNotCutAStrongShakeShort()
        {
            var feel = new HitFeel();
            feel.Trigger(HitFeelKind.Hurt, East);
            feel.Advance(0.005f);
            float before = feel.Shake;
            feel.Trigger(HitFeelKind.Scratch, new CombatVector(0f, 1f));
            Assert.AreEqual(before, feel.Shake, 0.00001f);
            Assert.AreEqual(1f, feel.ShakeDirection.X, 0.0001f);
        }

        [Test]
        public void Clear_EndsStopAndShake()
        {
            var feel = new HitFeel();
            feel.Trigger(HitFeelKind.Death, East);
            feel.Clear();
            Assert.AreEqual(Step, feel.Advance(Step), 0.00001f);
            Assert.AreEqual(0f, feel.Shake);
        }
    }
}
