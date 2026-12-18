using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>꼭짓점 면 번갈이 완화: 방금 떠난 면으로 곧바로 되돌아가는 전환은 더 큰 여유를 요구한다.</summary>
    public class FaceOwnerGateTests
    {
        private static readonly Int3 FaceA = new Int3(0, 1, 0);
        private static readonly Int3 FaceB = new Int3(0, 0, 1);
        private static readonly Int3 FaceC = new Int3(1, 0, 0);

        [Test]
        public void WithoutPreviousSwitch_UsesBaseMargin()
        {
            var gate = new FaceOwnerGate();
            Assert.IsTrue(gate.ShouldSwitch(FaceC, 100f, 100f + FaceOwnerGate.BaseMargin + 0.1f, 0f, 0f, 0f));
            Assert.IsFalse(gate.ShouldSwitch(FaceC, 100f, 100f + FaceOwnerGate.BaseMargin - 0.1f, 0f, 0f, 0f));
        }

        [Test]
        public void ReturningToPreviousFace_RightAfterSwitch_NeedsExtraMargin()
        {
            var gate = new FaceOwnerGate();
            gate.NoteSwitch(FaceA, 10f, 10f, 10f);
            float extra = FaceOwnerGate.BaseMargin + FaceOwnerGate.ReturnExtraMargin;
            Assert.IsFalse(gate.ShouldSwitch(FaceA, 100f, 100f + FaceOwnerGate.BaseMargin + 1f, 11f, 10f, 10f));
            Assert.IsFalse(gate.ShouldSwitch(FaceA, 100f, 100f + extra - 0.1f, 11f, 10f, 10f));
            Assert.IsTrue(gate.ShouldSwitch(FaceA, 100f, 100f + extra + 0.1f, 11f, 10f, 10f));
        }

        [Test]
        public void ReturningToPreviousFace_AfterTravelling_UsesBaseMargin()
        {
            var gate = new FaceOwnerGate();
            gate.NoteSwitch(FaceA, 0f, 0f, 0f);
            float far = FaceOwnerGate.ReturnLockDistance + 1f;
            Assert.IsTrue(gate.ShouldSwitch(FaceA, 100f, 100f + FaceOwnerGate.BaseMargin + 0.1f, far, 0f, 0f));
        }

        [Test]
        public void SwitchingToAnotherFace_IsNotAffectedByPreviousSwitch()
        {
            var gate = new FaceOwnerGate();
            gate.NoteSwitch(FaceA, 0f, 0f, 0f);
            Assert.IsTrue(gate.ShouldSwitch(FaceB, 100f, 100f + FaceOwnerGate.BaseMargin + 0.1f, 1f, 0f, 0f));
            Assert.IsTrue(gate.ShouldSwitch(FaceC, 100f, 100f + FaceOwnerGate.BaseMargin + 0.1f, 1f, 0f, 0f));
        }

        [Test]
        public void Reset_ForgetsPreviousFace()
        {
            var gate = new FaceOwnerGate();
            gate.NoteSwitch(FaceA, 0f, 0f, 0f);
            gate.Reset();
            Assert.IsTrue(gate.ShouldSwitch(FaceA, 100f, 100f + FaceOwnerGate.BaseMargin + 0.1f, 1f, 0f, 0f));
        }

        [Test]
        public void VertexRoute_AToBToC_DoesNotBounceBackToB()
        {
            // 꼭짓점 부근 시뮬레이션: A 에서 B 로, B 에서 C 로 넘은 뒤 B 쪽 축이 C 보다 조금(여유보다 작게) 커져도 되돌아가지 않는다.
            var gate = new FaceOwnerGate();
            Assert.IsTrue(gate.ShouldSwitch(FaceB, 100f, 107f, 0f, 0f, 0f));
            gate.NoteSwitch(FaceA, 0f, 0f, 0f);
            Assert.IsTrue(gate.ShouldSwitch(FaceC, 100f, 107f, 2f, 0f, 0f));
            gate.NoteSwitch(FaceB, 2f, 0f, 0f);
            Assert.IsFalse(gate.ShouldSwitch(FaceB, 100f, 110f, 4f, 0f, 0f), "방금 떠난 면 B 로 작은 차이로 되돌아가면 안 된다");
        }
    }
}
