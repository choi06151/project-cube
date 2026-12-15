using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>플레이어 레벨(임시 규칙): 누적 획득 경험치로 정해지며, 강화로 경험치를 써도 내려가지 않는다.</summary>
    public class PlayerLevelTests
    {
        [Test]
        public void LevelFor_StartsAtOne_AndRisesAtThresholds()
        {
            Assert.AreEqual(1, PlayerLevel.LevelFor(0));
            Assert.AreEqual(1, PlayerLevel.LevelFor(PlayerLevel.TotalForLevel(2) - 1));
            Assert.AreEqual(2, PlayerLevel.LevelFor(PlayerLevel.TotalForLevel(2)));
            Assert.AreEqual(5, PlayerLevel.LevelFor(PlayerLevel.TotalForLevel(5)));
        }

        [Test]
        public void Progress_IsFractionInsideCurrentLevel()
        {
            int start = PlayerLevel.TotalForLevel(3);
            int span = PlayerLevel.TotalForLevel(4) - start;
            Assert.AreEqual(0f, PlayerLevel.Progress(start), 0.0001f);
            Assert.AreEqual(0.5f, PlayerLevel.Progress(start + span / 2), 0.1f);
        }

        [Test]
        public void SpendingExperience_DoesNotLowerTotalEarned()
        {
            var purse = new ExperiencePurse();
            purse.Add(20);
            Assert.IsTrue(purse.TrySpend(15));
            Assert.AreEqual(5, purse.Amount);
            Assert.AreEqual(20, purse.TotalEarned);
            purse.Clear();
            Assert.AreEqual(0, purse.TotalEarned);
        }
    }
}
