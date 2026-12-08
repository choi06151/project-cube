using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 90° 단위 방향 행렬의 기본 성질.
    /// </summary>
    public class OrientationTests
    {
        [Test]
        public void Rotation_OneQuarterTurnAboutX_MapsYToZ()
        {
            Int3 result = Orientation.Rotation(Axis.X, 1).Apply(new Int3(0, 1, 0));

            Assert.AreEqual(new Int3(0, 0, 1), result);
        }

        [Test]
        public void Rotation_OneQuarterTurnAboutY_MapsZToX()
        {
            Int3 result = Orientation.Rotation(Axis.Y, 1).Apply(new Int3(0, 0, 1));

            Assert.AreEqual(new Int3(1, 0, 0), result);
        }

        [Test]
        public void Rotation_OneQuarterTurnAboutZ_MapsXToY()
        {
            Int3 result = Orientation.Rotation(Axis.Z, 1).Apply(new Int3(1, 0, 0));

            Assert.AreEqual(new Int3(0, 1, 0), result);
        }

        [Test]
        public void Rotation_FourQuarterTurns_IsIdentityForEveryAxis()
        {
            foreach (Axis axis in new[] { Axis.X, Axis.Y, Axis.Z })
            {
                Orientation four = Orientation.Rotation(axis, 1)
                    .Then(Orientation.Rotation(axis, 1))
                    .Then(Orientation.Rotation(axis, 1))
                    .Then(Orientation.Rotation(axis, 1));

                Assert.AreEqual(Orientation.Identity, four, $"축 {axis}");
                Assert.AreEqual(Orientation.Identity, Orientation.Rotation(axis, 4), $"축 {axis} 4회전");
            }
        }

        [Test]
        public void Rotation_NegativeTurn_IsInverseOfPositiveTurn()
        {
            foreach (Axis axis in new[] { Axis.X, Axis.Y, Axis.Z })
            {
                Assert.AreEqual(Orientation.Rotation(axis, 1).Inverse(), Orientation.Rotation(axis, -1), $"축 {axis}");
                Assert.AreEqual(Orientation.Rotation(axis, 3), Orientation.Rotation(axis, -1), $"축 {axis} 3회전");
            }
        }

        [Test]
        public void Then_WithInverse_IsIdentity()
        {
            Orientation mixed = Orientation.Rotation(Axis.X, 1).Then(Orientation.Rotation(Axis.Y, 2));

            Assert.AreEqual(Orientation.Identity, mixed.Then(mixed.Inverse()));
        }
    }
}
