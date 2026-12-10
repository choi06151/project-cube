using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 높은 곳에서 걸어 내려가면 막히지 않고 떨어지며, 떨어진 높이만큼 피해를 입는다(디렉터 요청 2026-12-10).
    /// 수치(안전 높이, 피해 단위)는 PROVISIONAL 이다.
    /// </summary>
    public class FallDamageTests
    {
        [TestCase(1, 0, 0)]
        [TestCase(1, 4, 0)]
        [TestCase(1, 5, 1)]
        [TestCase(1, 8, 1)]
        [TestCase(1, 9, 2)]
        [TestCase(1, 13, 3)]
        [TestCase(2, 8, 0)]
        [TestCase(2, 9, 0)]
        [TestCase(2, 10, 1)]
        [TestCase(2, 18, 2)]
        [TestCase(1, -5, 0)]
        public void ForDrop_GrowsWithRealHeight(int scale, int dropBlocks, int expected)
        {
            Assert.AreEqual(expected, FallDamage.ForDrop(dropBlocks, scale));
        }

        private const int Size = 40;
        private const int Ground = 20;

        // u < 5 는 지면 높이 Ground, u >= 5 는 지면 높이 pitGround 인 열. hollowFrom..hollowTo 는 u >= 5 열 속 빈 칸(동굴).
        private static FaceWalker Make(int scale, int pitGround, int hollowFrom = -1, int hollowTo = -1)
        {
            bool Solid(Int3 cell)
            {
                if (cell.X < 5)
                {
                    return cell.Y < Ground;
                }

                if (cell.Y >= hollowFrom && cell.Y <= hollowTo)
                {
                    return false;
                }

                return cell.Y < pitGround;
            }

            return new FaceWalker(FaceFrame.ForNormal(new Int3(0, 1, 0), Size), Solid, 64, scale);
        }

        [Test]
        public void TryDrop_StepsOffALedgeDeeperThanTheWalkLimit()
        {
            FaceWalker walker = Make(1, Ground - 10);

            Assert.IsFalse(walker.TryStand(8.5f, 10.5f, Ground, out _));
            Assert.IsTrue(walker.TryDrop(8.5f, 10.5f, Ground, out int landing));
            Assert.AreEqual(Ground - 10, landing);
        }

        [Test]
        public void TryDrop_DoesNotWalkIntoAWallEvenWhenACaveLiesBelowIt()
        {
            // u >= 5 는 Ground + 5 높이의 벽이고 그 속 5..8 이 비어 있다. 벽을 뚫고 속 동굴로 떨어지면 안 된다.
            FaceWalker walker = Make(1, Ground + 5, 5, 8);

            Assert.IsFalse(walker.TryDrop(8.5f, 10.5f, Ground, out _));
        }

        [Test]
        public void TryDrop_FailsWhenThereIsNothingToLandOn()
        {
            FaceWalker walker = Make(1, 0);

            Assert.IsFalse(walker.TryDrop(8.5f, 10.5f, Ground, out _));
        }

        [Test]
        public void TryDrop_ScalesNothingExtra_AnyDepthIsAllowed()
        {
            FaceWalker walker = Make(2, 2);

            Assert.IsTrue(walker.TryDrop(8.5f, 10.5f, Ground, out int landing));
            Assert.AreEqual(2, landing);
        }
    }
}
