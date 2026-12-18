using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>카메라 추적 따라잡기 속도 설정값 검증(<see cref="CameraFollowRate"/>): 잘못된 값은 진단과 함께 기본값으로 돌아간다.</summary>
    public class CameraFollowRateTests
    {
        [Test]
        public void DefaultValue_IsTheOriginalFive()
        {
            Assert.AreEqual(5f, CameraFollowRate.Default);
        }

        [Test]
        public void ValidValue_IsKept()
        {
            float rate = CameraFollowRate.Resolve(8f, out bool usedDefault);

            Assert.AreEqual(8f, rate);
            Assert.IsFalse(usedDefault);
        }

        [TestCase(0f)]
        [TestCase(-3f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        [TestCase(1000f)]
        public void InvalidValue_FallsBackToDefault(float value)
        {
            float rate = CameraFollowRate.Resolve(value, out bool usedDefault);

            Assert.AreEqual(CameraFollowRate.Default, rate);
            Assert.IsTrue(usedDefault);
        }

        [Test]
        public void BoundaryValues_AreAccepted()
        {
            Assert.AreEqual(CameraFollowRate.Min, CameraFollowRate.Resolve(CameraFollowRate.Min, out bool low));
            Assert.AreEqual(CameraFollowRate.Max, CameraFollowRate.Resolve(CameraFollowRate.Max, out bool high));
            Assert.IsFalse(low);
            Assert.IsFalse(high);
        }

        [Test]
        public void CatchUpFactor_MatchesTheExponentialFormulaUsedByTheCamera()
        {
            // 카메라가 쓰는 보간 비율: 1 - exp(-rate * dt). 기본값에서 한 프레임(1/60초)의 비율이 기존과 같아야 한다.
            float dt = 1f / 60f;

            Assert.AreEqual(1f - (float)System.Math.Exp(-5f * dt), CameraFollowRate.CatchUpFactor(CameraFollowRate.Default, dt), 1e-6f);
        }
    }
}
