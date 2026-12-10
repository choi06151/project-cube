using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 모서리 넘기(디렉터 요청 2026-12-09): 면 가장자리에서 옆면으로 걸어 넘어갈 때 어느 면의 어디에 서고 카메라를 몇 도 돌릴지.
    /// </summary>
    public class FaceCrossingTests
    {
        private const int Size = 396;
        private const int Width = Size * 2; // 해상도 배율 2
        private const float Inset = 0.5f;

        private static FaceCrossing Plan(Int3 normal, Int3 direction, float u, float v)
        {
            return FaceCrossing.Plan(FaceFrame.ForNormal(normal, Size), direction, u, v, Width, Inset);
        }

        [Test]
        public void TopToEast_PreservesThePositionAroundTheRoundedEdge()
        {
            FaceCrossing c = Plan(new Int3(0, 1, 0), new Int3(1, 0, 0), Width - 0.5f, 300f);

            Assert.AreEqual(new Int3(1, 0, 0), c.NewNormal);
            Assert.AreEqual(0.5f, c.U, 0.001f);
            Assert.AreEqual(300f, c.V, 0.001f);
            Assert.AreEqual(0f, c.HeadingDelta, 0.001f);
        }

        [Test]
        public void TopToNorth_PreservesThePositionAroundTheRoundedEdge()
        {
            FaceCrossing c = Plan(new Int3(0, 1, 0), new Int3(0, 0, 1), 250f, Width - 0.5f);

            Assert.AreEqual(new Int3(0, 0, 1), c.NewNormal);
            Assert.AreEqual(250f, c.U, 0.001f);
            Assert.AreEqual(0.5f, c.V, 0.001f);
            Assert.AreEqual(0f, c.HeadingDelta, 0.001f);
        }

        [Test]
        public void EastToNorth_TurnsTheCameraByAQuarter()
        {
            // 동쪽 면의 v 끝(+z)에서 북쪽 면으로: 걷던 방향(+v)이 새 면에서는 -u 쪽이다.
            FaceCrossing c = Plan(new Int3(1, 0, 0), new Int3(0, 0, 1), 200f, Width - 0.5f);

            Assert.AreEqual(new Int3(0, 0, 1), c.NewNormal);
            Assert.AreEqual(-90f, c.HeadingDelta, 0.001f);
            Assert.AreEqual(Width - 0.5f, c.U, 0.001f);
            Assert.AreEqual(200f, c.V, 0.001f);
        }

        [Test]
        public void CrossingAndComingBack_ReturnsNearTheStart()
        {
            Int3 top = new Int3(0, 1, 0);
            FaceCrossing there = Plan(top, new Int3(-1, 0, 0), 0.5f, 123f);
            // 새 면에서 되돌아가는 방향 = 원래 면의 법선 쪽.
            FaceCrossing back = Plan(there.NewNormal, top, 0f + Inset, there.V);
            // 되돌아가려면 새 면의 가장자리(원래 면과 만나는 변)에 있어야 하므로 그 변의 좌표로 다시 계산한다.
            FaceFrame frame = FaceFrame.ForNormal(there.NewNormal, Size);
            float edgeU = frame.Right.Y != 0 ? (frame.Right.Y > 0 ? Width - 0.5f : 0.5f) : there.U;
            back = Plan(there.NewNormal, top, edgeU, there.V);

            Assert.AreEqual(top, back.NewNormal);
            Assert.AreEqual(123f, back.V, 0.001f);
        }

        [Test]
        public void FaceCrossing_OnlyChangesFaceWithinOneBlockOfTheBoundary()
        {
            FaceFrame top = FaceFrame.ForNormal(new Int3(0, 1, 0), Size);

            Assert.That(FaceCrossing.IsAtBoundary(top, new Int3(1, 0, 0), Width - 120f, Width * 0.5f, Width, 1f), Is.False);
            Assert.That(FaceCrossing.IsAtBoundary(top, new Int3(1, 0, 0), Width - 0.5f, Width * 0.5f, Width, 1f), Is.True);
            Assert.That(FaceCrossing.IsAtBoundary(top, new Int3(-1, 0, 0), 0.5f, Width * 0.5f, Width, 1f), Is.True);
        }

        [Test]
        public void DirectionNotPerpendicularToTheFace_Throws()
        {
            Assert.Throws<System.ArgumentException>(() => Plan(new Int3(0, 1, 0), new Int3(0, 1, 0), 10f, 10f));
            Assert.Throws<System.ArgumentException>(() => Plan(new Int3(0, 1, 0), new Int3(1, 1, 0), 10f, 10f));
        }
    }
}
