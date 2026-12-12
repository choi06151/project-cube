using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>작업장 벽·기둥·턱의 높이와 충돌(디렉터 요청 2026-12-12). 칸 크기 0.5 는 탐험 지형의 상세 블록과 같다.</summary>
    public sealed class ArenaBlocksTests
    {
        private const float Radius = 0.3f;
        private const float Reach = 0.5f;

        // x 2~3, z -4~4 에 선 높이 2 벽.
        private static ArenaBlocks Wall()
        {
            var blocks = new ArenaBlocks(-10f, -10f, 40, 40, 0.5f);
            blocks.Raise(new CombatVector(2f, -4f), new CombatVector(3f, 4f), 2f);
            return blocks;
        }

        [Test]
        public void Raise_FillsCoveredCells_AndLeavesTheRestFlat()
        {
            ArenaBlocks blocks = Wall();
            Assert.AreEqual(2f, blocks.HeightAt(new CombatVector(2.1f, 0f)));
            Assert.AreEqual(2f, blocks.HeightAt(new CombatVector(2.9f, 3.9f)));
            Assert.AreEqual(0f, blocks.HeightAt(new CombatVector(1.9f, 0f)));
            Assert.AreEqual(0f, blocks.HeightAt(new CombatVector(3.1f, 0f)));
            Assert.AreEqual(0f, blocks.HeightAt(new CombatVector(50f, 50f)), "범위 밖");
        }

        [Test]
        public void Raise_RoundsToWholeBlocks_AndOverlapKeepsTheHigher()
        {
            ArenaBlocks blocks = Wall();
            blocks.Raise(new CombatVector(2f, 0f), new CombatVector(4f, 1f), 1.1f);
            Assert.AreEqual(2f, blocks.HeightAt(new CombatVector(2.2f, 0.2f)));
            Assert.AreEqual(1f, blocks.HeightAt(new CombatVector(3.2f, 0.2f)));
        }

        [Test]
        public void Slide_StopsAtTheWallFace()
        {
            CombatVector end = Wall().Slide(new CombatVector(0f, 0f), new CombatVector(2.5f, 0f), Radius, Reach);
            Assert.AreEqual(2f - Radius, end.X, 0.01f);
            Assert.AreEqual(0f, end.Z, 0.01f);
        }

        [Test]
        public void Slide_LongStep_DoesNotPassThrough()
        {
            CombatVector end = Wall().Slide(new CombatVector(0f, 0.2f), new CombatVector(7f, 0.2f), Radius, Reach);
            Assert.AreEqual(2f - Radius, end.X, 0.01f);
        }

        [Test]
        public void Slide_AtAnAngle_KeepsMovingAlongTheWall()
        {
            CombatVector end = Wall().Slide(new CombatVector(1f, -2f), new CombatVector(3f, 1f), Radius, Reach);
            Assert.AreEqual(2f - Radius, end.X, 0.01f);
            Assert.AreEqual(1f, end.Z, 0.01f, "칸과 칸 사이 이음매에 걸리지 않는다");
        }

        [Test]
        public void Slide_OnOpenGround_ArrivesExactly()
        {
            CombatVector end = Wall().Slide(new CombatVector(-5f, -5f), new CombatVector(-3f, 2f), Radius, Reach);
            Assert.AreEqual(-3f, end.X, 0.001f);
            Assert.AreEqual(2f, end.Z, 0.001f);
        }

        [Test]
        public void Slide_OneBlockStep_IsWalkedOver_ButTwoIsNot()
        {
            var blocks = new ArenaBlocks(-10f, -10f, 40, 40, 0.5f);
            blocks.Raise(new CombatVector(2f, -4f), new CombatVector(4f, 0f), 0.5f);
            blocks.Raise(new CombatVector(2f, 0f), new CombatVector(4f, 4f), 1f);
            Assert.AreEqual(3f, blocks.Slide(new CombatVector(0f, -2f), new CombatVector(3f, -2f), Radius, Reach).X, 0.001f);
            Assert.AreEqual(2f - Radius, blocks.Slide(new CombatVector(0f, 2f), new CombatVector(3f, 2f), Radius, Reach).X, 0.01f);
            Assert.AreEqual(3f, blocks.Slide(new CombatVector(0f, 2f), new CombatVector(3f, 2f), Radius, 1.2f).X, 0.001f, "뛰어오르면 올라선다");
        }

        [Test]
        public void FloorUnder_StandsOnTheHighestReachableTop()
        {
            var blocks = new ArenaBlocks(-10f, -10f, 40, 40, 0.5f);
            blocks.Raise(new CombatVector(2f, -4f), new CombatVector(4f, 4f), 0.5f);
            blocks.Raise(new CombatVector(4f, -4f), new CombatVector(6f, 4f), 2f);
            Assert.AreEqual(0f, blocks.FloorUnder(new CombatVector(1f, 0f), 0.2f, Reach));
            Assert.AreEqual(0.5f, blocks.FloorUnder(new CombatVector(1.9f, 0f), 0.2f, Reach), "턱에 발이 걸치면 턱 위");
            Assert.AreEqual(0.5f, blocks.FloorUnder(new CombatVector(3.9f, 0f), 0.2f, 1f), "옆에 선 벽은 바닥이 아니다");
            Assert.AreEqual(2f, blocks.FloorUnder(new CombatVector(5f, 0f), 0.2f, 2.5f));
        }

        [Test]
        public void NearestOpen_MovesOutOfBlocks_ButKeepsAnOpenPoint()
        {
            ArenaBlocks blocks = Wall();
            var open = new CombatVector(-1.23f, 0.4f);
            Assert.AreEqual(open.X, blocks.NearestOpen(open, 0.5f, 0f).X);
            CombatVector moved = blocks.NearestOpen(new CombatVector(2.2f, 0f), 0.5f, 0f);
            Assert.IsTrue(blocks.IsOpen(moved, 0.5f, 0f));
            Assert.Less((moved - new CombatVector(2.2f, 0f)).Length, 1.6f);
        }

        [Test]
        public void Slide_FromInsideABlock_ComesOut()
        {
            ArenaBlocks blocks = Wall();
            CombatVector end = blocks.Slide(new CombatVector(2.5f, 0f), new CombatVector(2.6f, 0f), Radius, 0f);
            Assert.IsTrue(blocks.IsOpen(end, Radius - 0.01f, 0f));
        }

        [Test]
        public void BlocksFlight_HighWallStopsIt_LowLedgeDoesNot()
        {
            ArenaBlocks blocks = Wall();
            blocks.Raise(new CombatVector(-4f, -4f), new CombatVector(-3f, 4f), 0.5f);
            var origin = new CombatVector(0f, 0f);
            Assert.IsTrue(blocks.BlocksFlight(origin, new CombatVector(6f, 0f), 0.55f), "한 번에 벽을 지나가도 막힌다");
            Assert.IsFalse(blocks.BlocksFlight(origin, new CombatVector(1.9f, 0f), 0.55f));
            Assert.IsFalse(blocks.BlocksFlight(origin, new CombatVector(-6f, 0f), 0.55f), "낮은 턱은 넘어간다");
        }
    }
}
