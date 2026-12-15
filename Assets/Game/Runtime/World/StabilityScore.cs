using System;

namespace CUBE.World
{
    /// <summary>
    /// 슬롯 54개의 안정도 분포를 HUD 에 보일 퍼센트(0~100)로 줄인다.
    /// 슬롯마다 점수를 주고 평균을 낸다. 완성된 면이 하나만 남아도 0 이 되지 않고, 완전일 때만 100 이다.
    /// </summary>
    public static class StabilityScore
    {
        // PROVISIONAL(확정 아님): 가중치(천분율). 안정·완전 1.0 / 부분 안정 0.6 / 불안정 0.1.
        private const int PerfectWeight = 1000;
        private const int StableWeight = 1000;
        private const int PartialWeight = 600;
        private const int UnstableWeight = 100;

        /// <summary>
        /// <paramref name="counts"/> 는 <see cref="WorldStability"/> 값 순서(불안정, 부분 안정, 안정, 완전)의 슬롯 수다.
        /// 완전이 아니면 최대 99 로 내린다(반올림으로 100 처럼 보이지 않게).
        /// </summary>
        public static int Percent(int[] counts)
        {
            if (counts == null || counts.Length < 4)
            {
                throw new ArgumentException("counts must have 4 entries.", nameof(counts));
            }

            int total = counts[0] + counts[1] + counts[2] + counts[3];
            if (total <= 0)
            {
                return 0;
            }

            if (counts[(int)WorldStability.Perfect] == total)
            {
                return 100;
            }

            long sum = ((long)counts[(int)WorldStability.Unstable] * UnstableWeight)
                + ((long)counts[(int)WorldStability.PartiallyStable] * PartialWeight)
                + ((long)counts[(int)WorldStability.Stable] * StableWeight)
                + ((long)counts[(int)WorldStability.Perfect] * PerfectWeight);
            int percent = (int)(sum * 100 / (total * 1000L));
            return Math.Min(99, percent);
        }
    }
}
