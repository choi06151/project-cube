using CUBE.Player;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class EightWayTests
    {
        [TestCase(1f, 0f, 0)]
        [TestCase(1f, 1f, 1)]
        [TestCase(0f, 1f, 2)]
        [TestCase(-1f, 1f, 3)]
        [TestCase(-1f, 0f, 4)]
        [TestCase(-1f, -1f, 5)]
        [TestCase(0f, -1f, 6)]
        [TestCase(1f, -1f, 7)]
        [TestCase(1f, 0.3f, 0)]
        [TestCase(1f, 0.5f, 1)]
        public void Index_PicksTheNearestOfEightDirections(float x, float y, int expected)
        {
            Assert.AreEqual(expected, EightWay.Index(x, y, 3));
        }

        [Test]
        public void Index_KeepsTheFallbackWithoutDirection()
        {
            Assert.AreEqual(5, EightWay.Index(0f, 0f, 5));
        }

        [Test]
        public void Vector_RoundTripsThroughIndex()
        {
            for (int i = 0; i < EightWay.Count; i++)
            {
                (float x, float y) = EightWay.Vector(i);
                Assert.AreEqual(1f, x * x + y * y, 0.001f);
                Assert.AreEqual(i, EightWay.Index(x, y, -1));
            }
        }

        [Test]
        public void FaceToward_RemembersADiagonalForTheBodyPicture()
        {
            var motion = new PlayerMotion();
            motion.FaceToward(1f, 1f);
            Assert.AreEqual(1, motion.DiagonalOctant);
            motion.FaceToward(-1f, 0f);
            Assert.AreEqual(-1, motion.DiagonalOctant);
        }

        // 게임은 카메라가 그대로여도 매 프레임 RotateView 를 부른다.
        [Test]
        public void RotateView_KeepsTheDiagonalWhileTheCameraStaysStill()
        {
            var motion = new PlayerMotion();
            motion.FaceToward(1f, 1f);
            motion.RotateView(0f);
            motion.Tick(default, 0.1f);
            Assert.AreEqual(1, motion.DiagonalOctant);
        }

        [Test]
        public void RotateView_TurnsTheDiagonalWithTheCamera()
        {
            var motion = new PlayerMotion();
            motion.FaceToward(1f, 1f);
            for (int i = 0; i < 10; i++)
            {
                motion.RotateView(9f);
            }

            Assert.AreEqual(3, motion.DiagonalOctant);
        }

        // 몸 그림은 4방향뿐이라 대각선은 옆모습을 쓴다.
        [TestCase(0, PlayerFacing.East)]
        [TestCase(1, PlayerFacing.East)]
        [TestCase(2, PlayerFacing.North)]
        [TestCase(3, PlayerFacing.West)]
        [TestCase(5, PlayerFacing.West)]
        [TestCase(6, PlayerFacing.South)]
        [TestCase(7, PlayerFacing.East)]
        public void BodyFacing_UsesTheSideViewForDiagonals(int index, PlayerFacing expected)
        {
            Assert.AreEqual(expected, EightWay.BodyFacing(index));
        }
    }
}
