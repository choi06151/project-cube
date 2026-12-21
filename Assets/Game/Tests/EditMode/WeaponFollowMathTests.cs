using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class WeaponFollowMathTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void Spring_PassesTheTarget_ThenSettlesOnIt()
        {
            float position = 0f;
            float velocity = 0f;
            float peak = 0f;
            for (int i = 0; i < 240; i++)
            {
                WeaponFollowMath.Spring(ref position, ref velocity, 1f, 9f, 0.55f, 1f / 60f);
                peak = System.Math.Max(peak, position);
            }

            Assert.Greater(peak, 1.05f);
            Assert.AreEqual(1f, position, 0.01f);
        }

        [Test]
        public void Spring_LongFrame_MovesLikeManyShortOnes()
        {
            float one = 0f;
            float oneVelocity = 0f;
            float many = 0f;
            float manyVelocity = 0f;
            WeaponFollowMath.Spring(ref one, ref oneVelocity, 1f, 9f, 0.55f, 0.1f);
            for (int i = 0; i < 12; i++)
            {
                WeaponFollowMath.Spring(ref many, ref manyVelocity, 1f, 9f, 0.55f, 1f / 120f);
            }

            Assert.AreEqual(many, one, Tolerance);
        }

        [Test]
        public void ArriveLeft_StartsFull_OvershootsPastZero_AndEndsAtZero()
        {
            Assert.AreEqual(1f, WeaponFollowMath.ArriveLeft(0f, 1.7f), Tolerance);
            Assert.Less(WeaponFollowMath.ArriveLeft(0.7f, 1.7f), 0f);
            Assert.AreEqual(0f, WeaponFollowMath.ArriveLeft(1f, 1.7f), Tolerance);
        }

        [Test]
        public void TurnLeft_UnwindsSmoothlyWithTheGlide()
        {
            Assert.AreEqual(1f, WeaponFollowMath.TurnLeft(0f), Tolerance);
            Assert.AreEqual(0.5f, WeaponFollowMath.TurnLeft(0.5f), Tolerance);
            Assert.AreEqual(0f, WeaponFollowMath.TurnLeft(1f), Tolerance);
        }
    }
}
