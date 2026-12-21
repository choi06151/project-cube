using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class SwingRulesTests
    {
        [Test]
        public void Swinging_EndsWhereTheReturnFramesBegin()
        {
            Assert.IsTrue(SwingRules.IsSwinging(4, 13, 8));
            Assert.IsFalse(SwingRules.IsSwinging(5, 13, 8));
        }

        [Test]
        public void JumpCuts_FromTheFrameAfterTheLastHit_AndWalkingOneLater()
        {
            Assert.IsFalse(SwingRules.CanJumpCut(2, 2));
            Assert.IsTrue(SwingRules.CanJumpCut(3, 2));
            Assert.IsFalse(SwingRules.CanWalkCut(3, 2));
            Assert.IsTrue(SwingRules.CanWalkCut(4, 2));
        }
    }
}
