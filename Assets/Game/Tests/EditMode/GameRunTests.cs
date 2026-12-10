using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 규칙: 슬롯에 들어가 탐험을 시작한 뒤에는 시드를 초기화할 수 없고, 새 게임에서만 초기화할 수 있다.
    /// </summary>
    public class GameRunTests
    {
        [Test]
        public void NewRun_HasSeed_NotExploring_AndCanReset()
        {
            var run = new GameRun(100);

            Assert.AreEqual(100, run.Seed);
            Assert.IsFalse(run.IsExploring);
            Assert.IsTrue(run.CanResetSeed);
        }

        [Test]
        public void TryResetSeed_BeforeExploring_ChangesTheSeed()
        {
            var run = new GameRun(100);

            Assert.IsTrue(run.TryResetSeed(200));
            Assert.AreEqual(200, run.Seed);
            Assert.IsTrue(run.TryResetSeed(300));
            Assert.AreEqual(300, run.Seed);
        }

        [Test]
        public void AfterBeginExploration_CannotResetSeed()
        {
            var run = new GameRun(100);
            run.BeginExploration();

            Assert.IsTrue(run.IsExploring);
            Assert.IsFalse(run.CanResetSeed);
            for (int attempt = 1; attempt <= 5; attempt++)
            {
                Assert.IsFalse(run.TryResetSeed(100 + attempt), $"{attempt}번째 시도");
                Assert.AreEqual(100, run.Seed, "거부된 초기화가 시드를 바꿨다");
            }
        }

        [Test]
        public void BeginExploration_Twice_StaysExploring()
        {
            var run = new GameRun(7);
            run.BeginExploration();
            run.BeginExploration();

            Assert.IsTrue(run.IsExploring);
            Assert.IsFalse(run.TryResetSeed(8));
        }

        [Test]
        public void NewGame_AfterExploring_StartsFreshWithNewSeed_AndUnlocksReset()
        {
            var run = new GameRun(100);
            run.BeginExploration();

            run.NewGame(555);

            Assert.AreEqual(555, run.Seed);
            Assert.IsFalse(run.IsExploring);
            Assert.IsTrue(run.CanResetSeed);
            Assert.IsTrue(run.TryResetSeed(556));
        }

        [Test]
        public void ConfirmPlacement_LocksSeed_AndTransitionsPhases()
        {
            var run = new GameRun(77);
            Assert.AreEqual(RunPhase.Arranging, run.Phase);
            Assert.IsFalse(run.TryEnterCoreBoss());
            Assert.IsFalse(run.TryCompleteVictory());
            Assert.IsFalse(run.TryCompleteDefeat());

            run.BeginExploration();
            Assert.AreEqual(RunPhase.Exploring, run.Phase);
            Assert.IsFalse(run.CanResetSeed);
            Assert.IsFalse(run.TryCompleteVictory());

            Assert.IsTrue(run.TryEnterCoreBoss());
            Assert.AreEqual(RunPhase.CoreBoss, run.Phase);
            Assert.IsTrue(run.TryCompleteVictory());
            Assert.AreEqual(RunPhase.Victory, run.Phase);
            Assert.IsFalse(run.TryCompleteDefeat());

            run.NewGame(88);
            Assert.AreEqual(RunPhase.Arranging, run.Phase);
            Assert.IsTrue(run.CanResetSeed);
            run.BeginExploration();
            Assert.IsTrue(run.TryCompleteDefeat());
            Assert.AreEqual(RunPhase.Defeat, run.Phase);
        }
    }
}
