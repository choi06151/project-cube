using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class ComboChainTests
    {
        private const float Window = 0.5f;

        [Test]
        public void Presses_WalkThroughTheStagesAndWrapAround()
        {
            var combo = new ComboChain(3, Window);
            foreach (int expected in new[] { 0, 1, 2, 0 })
            {
                combo.Press();
                Assert.AreEqual(expected, combo.Tick(false, 0.01f));
                Assert.AreEqual(-1, combo.Tick(true, 0.1f));
            }
        }

        [Test]
        public void PressDuringSwing_IsKeptOnceUntilTheSwingEnds()
        {
            var combo = new ComboChain(3, Window);
            combo.Press();
            Assert.AreEqual(0, combo.Tick(false, 0.01f));
            combo.Press();
            combo.Press();
            Assert.AreEqual(-1, combo.Tick(true, 2f));
            Assert.AreEqual(1, combo.Tick(false, 0.01f));
            Assert.AreEqual(-1, combo.Tick(false, 0.01f), "여러 번 눌러도 한 번만 예약한다");
        }

        [Test]
        public void WindowAfterSwing_ContinuesInsideAndRestartsOutside()
        {
            var combo = new ComboChain(3, Window);
            combo.Press();
            combo.Tick(false, 0.01f);
            combo.Tick(true, 0.3f);
            combo.Tick(false, Window - 0.1f);
            combo.Press();
            Assert.AreEqual(1, combo.Tick(false, 0.01f));

            combo.Tick(true, 0.3f);
            combo.Tick(false, Window + 0.1f);
            combo.Press();
            Assert.AreEqual(0, combo.Tick(false, 0.01f));
        }

        [Test]
        public void Interrupt_KeepsTheNextStageButDropsTheBufferedPress()
        {
            var combo = new ComboChain(3, Window);
            combo.Press();
            combo.Tick(false, 0.01f);
            combo.Press();
            combo.Interrupt();
            Assert.AreEqual(-1, combo.Tick(false, 0.01f), "끊기 전에 누른 것은 버린다");
            combo.Press();
            Assert.AreEqual(1, combo.Tick(false, 0.01f));
        }

        [Test]
        public void Interrupt_DoesNotReviveAnExpiredCombo()
        {
            var combo = new ComboChain(3, Window);
            combo.Press();
            combo.Tick(false, 0.01f);
            combo.Tick(false, Window + 0.1f);
            combo.Interrupt();
            combo.Press();
            Assert.AreEqual(0, combo.Tick(false, 0.01f));
        }

        [Test]
        public void Reset_DropsTheBufferedPressAndTheStage()
        {
            var combo = new ComboChain(3, Window);
            combo.Press();
            combo.Tick(false, 0.01f);
            combo.Press();
            combo.Reset();
            Assert.AreEqual(-1, combo.Tick(false, 0.01f));
            combo.Press();
            Assert.AreEqual(0, combo.Tick(false, 0.01f));
        }
    }
}
