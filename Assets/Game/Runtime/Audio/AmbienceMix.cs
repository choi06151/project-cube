using CUBE.World;

namespace CUBE.Audio
{
    /// <summary>
    /// 지금 깔 환경음: 바탕 층 하나와 그 음량, 군계 층 음량(군계 클립은 서 있는 군계로 고른다).
    /// PROVISIONAL(확정 아님): 음량 값은 2026-12-15 시험값.
    /// </summary>
    public readonly struct AmbienceMix
    {
        // 클립 크기는 파일에서 같게 맞췄다(RMS -30dB). 발소리가 묻히지 않도록 환경음은 절반 아래로 깐다.
        private const float DayBase = 0.3f;
        private const float DayBiome = 0.55f;
        private const float NightBase = 0.5f;
        private const float NightBiome = 0.25f;
        private const float StormBase = 0.6f;
        private const float StormBiome = 0.25f;
        private const float CaveBase = 0.6f;

        private AmbienceMix(AmbienceBase baseLayer, float baseVolume, float biomeVolume)
        {
            Base = baseLayer;
            BaseVolume = baseVolume;
            BiomeVolume = biomeVolume;
        }

        /// <summary>바탕 층.</summary>
        public AmbienceBase Base { get; }

        /// <summary>바탕 층 음량(0~1).</summary>
        public float BaseVolume { get; }

        /// <summary>군계 층 음량(0~1). 동굴 안에서는 0.</summary>
        public float BiomeVolume { get; }

        /// <summary>동굴 → 폭풍 → 밤 → 낮 순으로 바탕 층을 정한다.</summary>
        public static AmbienceMix Evaluate(DayPeriod period, WeatherKind weather, bool inCave)
        {
            if (inCave)
            {
                return new AmbienceMix(AmbienceBase.Cave, CaveBase, 0f);
            }

            if (weather == WeatherKind.WindStorm || weather == WeatherKind.LightningStorm)
            {
                return new AmbienceMix(AmbienceBase.WindStrong, StormBase, StormBiome);
            }

            if (period == DayPeriod.Night || period == DayPeriod.Dawn)
            {
                return new AmbienceMix(AmbienceBase.Night, NightBase, NightBiome);
            }

            return new AmbienceMix(AmbienceBase.DayCalm, DayBase, DayBiome);
        }
    }
}
