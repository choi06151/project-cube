using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>
    /// 안정도 퍼센트(HUD 표시용). 슬롯 54개의 판정 분포를 한 숫자로 줄인다.
    /// 층 하나만 돌려도 0 으로 곤두박질치지 않고, 완전일 때만 100 이다.
    /// </summary>
    public sealed class StabilityScoreTests
    {
        private const int Seed = 4242;

        private static int[] Count(WorldStability[] all)
        {
            var counts = new int[4];
            foreach (WorldStability s in all)
            {
                counts[(int)s]++;
            }

            return counts;
        }

        [Test]
        public void Perfect_IsExactly100()
        {
            RunLayout run = RunLayout.CompletedForSeed(Seed);
            int[] counts = Count(StabilityJudge.JudgeAll(run.Biomes, run.Start));
            Assert.AreEqual(100, StabilityScore.Percent(counts));
        }

        [Test]
        public void AllUnstable_IsLow_ButNotNegative()
        {
            var counts = new int[4];
            counts[(int)WorldStability.Unstable] = FaceSlots.Count;
            int percent = StabilityScore.Percent(counts);
            Assert.GreaterOrEqual(percent, 0);
            Assert.Less(percent, 20);
        }

        [Test]
        public void OneLayerQuarterTurn_StaysMidRange_NotZero_NotFull()
        {
            RunLayout run = RunLayout.CompletedForSeed(Seed);
            var placement = run.Start.RotateLayer(Axis.Y, 2, 1);
            int percent = StabilityScore.Percent(Count(StabilityJudge.JudgeAll(run.Biomes, placement)));
            Assert.Greater(percent, 50);
            Assert.Less(percent, 100);
        }

        [Test]
        public void NotPerfect_NeverShows100_EvenWhenAlmostAllStable()
        {
            var counts = new int[4];
            counts[(int)WorldStability.Stable] = FaceSlots.Count - 1;
            counts[(int)WorldStability.PartiallyStable] = 1;
            Assert.AreEqual(99, StabilityScore.Percent(counts));
        }

        [Test]
        public void MoreStableSlots_NeverLowersThePercent()
        {
            var worse = new int[4];
            worse[(int)WorldStability.Unstable] = 40;
            worse[(int)WorldStability.PartiallyStable] = 14;
            var better = new int[4];
            better[(int)WorldStability.Unstable] = 40;
            better[(int)WorldStability.Stable] = 14;
            Assert.GreaterOrEqual(StabilityScore.Percent(better), StabilityScore.Percent(worse));
        }
    }
}
