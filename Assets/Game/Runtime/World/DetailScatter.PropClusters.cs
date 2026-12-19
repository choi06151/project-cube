using System;

namespace CUBE.World
{
    /// <summary>
    /// 소품 군집·이웃 규칙(순수 계산). 계열(풀·꽃·버섯·돌)마다 매끄러운 밀도장을 따로 가져 군집이 서로 다른 자리에 생기고 경계가 번진다.
    /// 꽃은 풀 군집 쪽에, 버섯은 돌 군집 쪽에 더 많이 선다(덤불 옆에 꽃, 돌 옆에 이끼·버섯).
    /// 이전에는 7칸 블록 패치 하나를 네 계열이 똑같이 나눠 써서 군집 경계가 각지고 모든 소품이 같은 자리에 몰렸다.
    /// PROVISIONAL(확정 아님): 군집 크기·밀도 단계·친화 배율은 모두 시험값이다.
    /// </summary>
    public sealed partial class DetailScatter
    {
        private const int SaltSeriesDensity = 120;

        // 계열별 군집 크기(칸). 인덱스는 PropSeries 값(0 은 쓰지 않는다).
        private static readonly int[] SeriesPeriod = { 0, 16, 13, 12, 14 };

        // 한 계열의 노이즈(0..999)를 밀도(%)로 옮기는 매끄러운 경사: 문턱 아래는 성기고 위는 빽빽하다.
        private const double DensityFloor = 25.0;
        private const double DensityCeiling = 330.0;
        private const double RampLow = 420.0;
        private const double RampHigh = 800.0;

        // 따라가는 계열의 배율 범위: 주인 계열 군집 밖은 HostFar, 안은 HostNear.
        private const double HostFar = 0.70;
        private const double HostNear = 1.50;

        private const int DensityMin = 10;
        private const int DensityMax = 420;

        /// <summary>
        /// 그 칸에서 그 계열 소품의 상대 밀도(%, 100 = 기준). 군집 안은 높고 밖은 낮으며 이웃 칸과 매끄럽게 이어진다.
        /// 꽃은 풀 군집, 버섯은 돌 군집의 영향을 함께 받는다.
        /// </summary>
        public int SeriesDensityPercent(Int3 source, PropSeries series)
        {
            if (series == PropSeries.None)
            {
                return 100;
            }

            double percent = DensityFloor + ((DensityCeiling - DensityFloor) * Ramp(SeriesNoise(source, series)));
            PropSeries host = HostOf(series);
            if (host != PropSeries.None)
            {
                double near = Ramp(SeriesNoise(source, host));
                percent *= HostFar + ((HostNear - HostFar) * near);
            }

            return Math.Min(DensityMax, Math.Max(DensityMin, (int)Math.Round(percent)));
        }

        /// <summary>그 군계의 계열 기준 확률(1/1000) 합. 군집 보정 전 기대 소품 비율이다.</summary>
        public int BasePropPermilleSum(BiomeKind biome)
        {
            int sum = 0;
            foreach (int value in PropPermille[(int)biome])
            {
                sum += value;
            }

            return sum;
        }

        // 계열이 따르는 주인 계열. 없으면 None.
        private static PropSeries HostOf(PropSeries series)
        {
            switch (series)
            {
                case PropSeries.Flower: return PropSeries.Grass;
                case PropSeries.Fungus: return PropSeries.Ground;
                default: return PropSeries.None;
            }
        }

        private int SeriesNoise(Int3 source, PropSeries series)
        {
            int index = (int)series;
            return SmoothNoise1000(source, SeriesPeriod[index], SaltSeriesDensity + index);
        }

        // 노이즈를 0..1 로 옮기는 smoothstep 경사.
        private static double Ramp(int noise)
        {
            double t = (noise - RampLow) / (RampHigh - RampLow);
            t = Math.Min(1.0, Math.Max(0.0, t));
            return t * t * (3.0 - (2.0 * t));
        }
    }
}
