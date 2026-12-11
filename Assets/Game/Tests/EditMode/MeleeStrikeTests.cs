using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>시험용 플레이어 근접 공격: 휘두르기 한 번에 타격 한 번, 바라보는 부채꼴 안만 맞는다. 이동 패턴의 평균 속도도 확인한다.</summary>
    public class MeleeStrikeTests
    {
        [Test]
        public void OneSwing_StrikesExactlyOnce_AtOrAfterTheStrikeFrame()
        {
            var strike = new MeleeStrike();

            Assert.IsFalse(strike.Update(true, 0, 2));
            Assert.IsFalse(strike.Update(true, 1, 2));
            Assert.IsTrue(strike.Update(true, 3, 2), "프레임을 건너뛰어도 한 번은 맞는다");
            Assert.IsFalse(strike.Update(true, 4, 2));
            Assert.IsFalse(strike.Update(false, 0, 2));
            Assert.IsTrue(strike.Update(true, 2, 2));
        }

        [Test]
        public void BackToBackSwings_StrikeOnceEach_WithoutAnIdleFrameBetween()
        {
            var strike = new MeleeStrike();

            Assert.IsTrue(strike.Update(true, 2, 2));
            Assert.IsFalse(strike.Update(true, 5, 2));
            Assert.IsFalse(strike.Update(true, 0, 2));
            Assert.IsTrue(strike.Update(true, 2, 2));
        }

        [Test]
        public void InArc_FrontWithinRange_ButNotBehindSideOrFar()
        {
            var facing = new CombatVector(1f, 0f);

            Assert.IsTrue(MeleeStrike.InArc(default, facing, 1.4f, 70f, new CombatVector(1.5f, 0.3f), 0.5f));
            Assert.IsFalse(MeleeStrike.InArc(default, facing, 1.4f, 70f, new CombatVector(-1f, 0f), 0.5f));
            Assert.IsFalse(MeleeStrike.InArc(default, facing, 1.4f, 70f, new CombatVector(0f, 1.5f), 0.5f));
            Assert.IsFalse(MeleeStrike.InArc(default, facing, 1.4f, 70f, new CombatVector(2.2f, 0f), 0.5f));
        }

        [Test]
        public void HopMovement_AveragesTheRequestedSpeed_AndDoesNotOvershoot()
        {
            var hop = new HopMovement();
            var position = default(CombatVector);
            var goal = new CombatVector(100f, 0f);
            for (int i = 0; i < 480; i++)
            {
                position += hop.Step(position, goal, 2f, 1f / 100f);
            }

            Assert.AreEqual(9.6f, position.X, 0.05f);

            var close = new CombatVector(position.X + 0.05f, 0f);
            for (int i = 0; i < 200; i++)
            {
                position += hop.Step(position, close, 2f, 1f / 100f);
            }

            Assert.AreEqual(close.X, position.X, 0.001f);
        }
    }
}
