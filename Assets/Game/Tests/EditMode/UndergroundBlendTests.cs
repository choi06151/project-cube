using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>지하 조명 비율(<see cref="UndergroundBlend"/>): 단면 상태와 별개로 "지하 조명을 원하는가"만 받아 0~1 로 서서히 옮긴다.</summary>
    public class UndergroundBlendTests
    {
        private const float Fade = 0.8f;

        [Test]
        public void New_IsSurfaceLit()
        {
            var blend = new UndergroundBlend();

            Assert.AreEqual(0f, blend.Value);
            Assert.IsFalse(blend.IsUnderground);
        }

        [Test]
        public void Step_WantingUnderground_RisesLinearlyAndStopsAtOne()
        {
            var blend = new UndergroundBlend();

            blend.Step(true, 0.4f, Fade);
            Assert.AreEqual(0.5f, blend.Value, 1e-5f);
            Assert.IsTrue(blend.IsUnderground);

            blend.Step(true, 5f, Fade);
            Assert.AreEqual(1f, blend.Value);
        }

        [Test]
        public void Step_NotWanting_FallsBackToZero()
        {
            var blend = new UndergroundBlend();
            blend.Snap(true);

            blend.Step(false, 0.4f, Fade);
            Assert.AreEqual(0.5f, blend.Value, 1e-5f);

            blend.Step(false, 5f, Fade);
            Assert.AreEqual(0f, blend.Value);
            Assert.IsFalse(blend.IsUnderground);
        }

        [Test]
        public void Snap_JumpsWithoutFade()
        {
            var blend = new UndergroundBlend();

            blend.Snap(true);
            Assert.AreEqual(1f, blend.Value);

            blend.Snap(false);
            Assert.AreEqual(0f, blend.Value);
        }
    }
}
