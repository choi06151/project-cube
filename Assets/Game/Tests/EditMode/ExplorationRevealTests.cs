using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>
    /// 미니맵 밝히기(디렉터 요청 2026-12-14): 플레이어가 지나가며 본 곳은 밝혀지고, 아직 안 간 곳은 어둡다.
    /// 면마다 따로 기록하고 한 번 밝혀진 곳은 판 동안 계속 밝다. 반경·칸 크기는 PROVISIONAL.
    /// </summary>
    public sealed class ExplorationRevealTests
    {
        private const int Width = 2376;
        private const int Cell = 24;

        [Test]
        public void Initially_NothingIsRevealed()
        {
            var reveal = new ExplorationReveal(Width, Cell);
            Assert.AreEqual(Width / Cell, reveal.CellsPerSide);
            Assert.IsFalse(reveal.IsRevealed(0, 10, 10));
            Assert.AreEqual(0f, reveal.RevealedFraction(0));
        }

        [Test]
        public void Reveal_CoversCellsInsideRadius_AndNotFarOnes()
        {
            var reveal = new ExplorationReveal(Width, Cell);
            reveal.Reveal(2, 1188f, 1188f, 60f);
            int center = 1188 / Cell;
            Assert.IsTrue(reveal.IsRevealed(2, center, center));
            Assert.IsTrue(reveal.IsRevealed(2, center + 2, center));
            Assert.IsFalse(reveal.IsRevealed(2, center + 5, center), "반경 밖");
            Assert.IsFalse(reveal.IsRevealed(2, center + 3, center + 3), "대각선 반경 밖");
        }

        [Test]
        public void Faces_AreIndependent_AndRevealIsPermanent()
        {
            var reveal = new ExplorationReveal(Width, Cell);
            reveal.Reveal(0, 100f, 100f, 40f);
            reveal.Reveal(0, 2000f, 2000f, 40f);
            Assert.IsTrue(reveal.IsRevealed(0, 100 / Cell, 100 / Cell), "지나온 곳은 계속 밝다");
            Assert.IsFalse(reveal.IsRevealed(1, 100 / Cell, 100 / Cell), "다른 면은 따로");
        }

        [Test]
        public void Version_ChangesOnlyWhenNewCellsAreRevealed()
        {
            var reveal = new ExplorationReveal(Width, Cell);
            int before = reveal.Version(3);
            reveal.Reveal(3, 500f, 500f, 40f);
            int after = reveal.Version(3);
            Assert.Greater(after, before);
            reveal.Reveal(3, 500f, 500f, 40f);
            Assert.AreEqual(after, reveal.Version(3), "같은 자리를 다시 밝히면 바뀌지 않는다");
        }

        [Test]
        public void Reveal_OutsideFace_IsClampedAndDoesNotThrow()
        {
            var reveal = new ExplorationReveal(Width, Cell);
            Assert.DoesNotThrow(() => reveal.Reveal(5, -50f, 3000f, 60f));
            Assert.IsFalse(reveal.IsRevealed(5, -1, 0));
            Assert.IsFalse(reveal.IsRevealed(9, 0, 0), "없는 면 번호는 밝혀지지 않음");
        }

        [Test]
        public void Clear_ForgetsEverything()
        {
            var reveal = new ExplorationReveal(Width, Cell);
            reveal.Reveal(0, 100f, 100f, 40f);
            reveal.Clear();
            Assert.AreEqual(0f, reveal.RevealedFraction(0));
        }
    }
}
