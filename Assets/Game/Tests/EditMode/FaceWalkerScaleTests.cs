using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 블록이 잘아져도(scale) 걷는 사람의 실제 크기는 그대로다: 내려갈 수 있는 높이와 머리 위 공간, 발 크기는 scale 배가 되고
    /// 한 번에 오를 수 있는 높이는 블록 하나 그대로다.
    /// </summary>
    public class FaceWalkerScaleTests
    {
        private const int Size = 40;
        private const int Ground = 20;

        private static FaceWalker Make(int scale, int dropAtU5, int ceilingY = -1)
        {
            // u < 5 는 지면 높이 Ground, u >= 5 는 그보다 dropAtU5 낮은 지면. ceilingY 가 0 이상이면 모든 열에 그 높이의 막힘 칸이 있다.
            bool Solid(Int3 cell)
            {
                int ground = cell.X < 5 ? Ground : Ground - dropAtU5;
                return cell.Y < ground || cell.Y == ceilingY;
            }

            return new FaceWalker(FaceFrame.ForNormal(new Int3(0, 1, 0), Size), Solid, 64, scale);
        }

        [TestCase(1, 3, true)]
        [TestCase(1, 4, false)]
        [TestCase(2, 6, true)]
        [TestCase(2, 7, false)]
        public void MaxDrop_ScalesWithBlockSize(int scale, int drop, bool expected)
        {
            FaceWalker walker = Make(scale, drop);
            Assert.AreEqual(expected, walker.TryStand(8.5f, 10.5f, Ground, out _));
        }

        [TestCase(1, false)]
        [TestCase(2, true)]
        public void Headroom_ScalesWithBlockSize(int scale, bool blocked)
        {
            // 발 높이 Ground 의 바닥 칸(Ground - 1) 위로 Ground + 3 에 막힘이 있다: 머리 위 2칸에는 없고 4칸에는 있다.
            FaceWalker walker = Make(scale, 0, Ground + 3);
            Assert.AreEqual(!blocked, walker.TryStand(10.5f, 10.5f, Ground, out _));
        }

        // u = 5 너머는 올라설 수 없을 만큼 깊다. 경계에서 0.4 떨어진 자리(u = 4.6)에 서면 발 반지름 0.35 는 닿지 않고 0.7 은 넘는다.
        [TestCase(1, true)]
        [TestCase(2, false)]
        public void FootRadius_ScalesWithBlockSize(int scale, bool canStand)
        {
            FaceWalker walker = Make(scale, 100);
            Assert.AreEqual(canStand, walker.TryStand(4.6f, 10.5f, Ground, out _));
        }

        [Test]
        public void FaceBoundary_CanStandWithHalfFootOverhangingTheEdge()
        {
            FaceWalker walker = Make(2, 0);

            Assert.That(walker.TryStandAtFaceBoundary(Size, 10.5f, Ground, out int feet));
            Assert.AreEqual(Ground, feet);
        }
    }
}
