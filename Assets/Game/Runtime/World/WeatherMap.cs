using System;

namespace CUBE.World
{
    /// <summary>
    /// 시드 기반으로 3×3×3 월드 격자 위치에 공통 날씨 4종을 고정 배정한다.
    /// 층을 회전해도 날씨는 월드 좌표에 그대로 남는다(PRD 확정).
    /// </summary>
    public sealed class WeatherMap
    {
        // PROVISIONAL(확정 아님): 26개 바깥 월드 셀의 날씨 분포(맑음 11, 비 6, 바람 폭풍 5, 번개 폭풍 4).
        private const int ClearCount = 11;
        private const int RainCount = 6;
        private const int WindCount = 5;

        private readonly WeatherKind[] _cellWeathers;

        private WeatherMap(int seed, WeatherKind[] cellWeathers)
        {
            Seed = seed;
            _cellWeathers = cellWeathers;
        }

        /// <summary>이 날씨 배치를 만든 월드 시드.</summary>
        public int Seed { get; }

        /// <summary>시드로 27개 월드 격자 셀의 고정 날씨를 생성한다.</summary>
        public static WeatherMap ForSeed(int seed)
        {
            var outerIndices = new int[CubePlacement.SlotCount - 1];
            int cursor = 0;
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                if (id != CubePlacement.CoreSlotId)
                {
                    outerIndices[cursor++] = id;
                }
            }

            uint state = (uint)seed ^ 0xA24BAED5u;
            if (state == 0u)
            {
                state = 0x7F4A7C15u;
            }

            for (int i = outerIndices.Length - 1; i > 0; i--)
            {
                state = NextUint(state);
                int j = (int)(state % (uint)(i + 1));
                (outerIndices[i], outerIndices[j]) = (outerIndices[j], outerIndices[i]);
            }

            var weathers = new WeatherKind[CubePlacement.SlotCount];
            weathers[CubePlacement.CoreSlotId] = WeatherKind.Clear;
            for (int i = 0; i < outerIndices.Length; i++)
            {
                WeatherKind kind = i < ClearCount
                    ? WeatherKind.Clear
                    : i < ClearCount + RainCount
                        ? WeatherKind.Rain
                        : i < ClearCount + RainCount + WindCount
                            ? WeatherKind.WindStorm
                            : WeatherKind.LightningStorm;
                weathers[outerIndices[i]] = kind;
            }

            return new WeatherMap(seed, weathers);
        }

        /// <summary>월드 격자 위치(0..2)의 고정 날씨를 돌려준다.</summary>
        public WeatherKind AtWorldCell(Int3 worldGridCell)
        {
            int max = CubePlacement.AxisLength - 1;
            int x = Math.Max(0, Math.Min(max, worldGridCell.X));
            int y = Math.Max(0, Math.Min(max, worldGridCell.Y));
            int z = Math.Max(0, Math.Min(max, worldGridCell.Z));
            return _cellWeathers[CubePlacement.IdOf(new Int3(x, y, z))];
        }

        /// <summary>HUD 표기용 한글 날씨 이름.</summary>
        public static string DisplayName(WeatherKind weather)
        {
            return weather switch
            {
                WeatherKind.Rain => "비",
                WeatherKind.WindStorm => "바람 폭풍",
                WeatherKind.LightningStorm => "번개 폭풍",
                _ => "맑음",
            };
        }

        /// <summary>바람 폭풍 구역의 결정적 수평 바람 단위 벡터(Y=0).</summary>
        public static SurfaceVector3 WindDirectionForSeed(int seed, Int3 worldGridCell)
        {
            uint hash = (uint)seed * 2654435761u;
            hash ^= (uint)(worldGridCell.X * 73856093);
            hash ^= (uint)(worldGridCell.Y * 19349663);
            hash ^= (uint)(worldGridCell.Z * 83492791);
            hash = NextUint(hash);
            double radians = (hash % 3600u) * (Math.PI / 1800.0);
            return new SurfaceVector3((float)Math.Cos(radians), 0f, (float)Math.Sin(radians));
        }

        private static uint NextUint(uint x)
        {
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            return x;
        }
    }
}
