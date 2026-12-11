namespace CUBE.World
{
    /// <summary>지표 구역·날씨에서 노면 효과를 정하는 순수 규칙(2026-12-11 명세). PROVISIONAL(확정 아님).</summary>
    public static class GroundEffects
    {
        /// <summary>초원 수레길 가속 배율(+12%).</summary>
        public const float CartPathBoost = 1.12f;

        /// <summary>설원 신설 구역 감속 배율(-15%).</summary>
        public const float DeepSnowSlow = 0.85f;

        /// <summary>사구 미끄럼면을 거슬러 오를 때 배율.</summary>
        public const float DuneClimbSlow = 0.6f;

        /// <summary>사구 미끄럼면을 내려갈 때 배율(슬라이드).</summary>
        public const float DuneSlide = 1.35f;

        /// <summary>용암 홈 접촉 화상 피해(초당). 시험값.</summary>
        public const float LavaBurnPerSecond = 6f;

        /// <summary>
        /// 구역·날씨에 따른 노면 효과.
        /// </summary>
        /// <param name="zone">발밑 구역.</param>
        /// <param name="weather">그 자리의 날씨.</param>
        /// <param name="slope">이동 방향의 경사: 양수 = 오르막, 음수 = 내리막, 0 = 평지(사구 효과에만 쓴다).</param>
        /// <param name="solidifiedLava">비로 굳은 용암 홈이면 true(이미 굳은 상태 기억용).</param>
        /// <param name="inTallGrass">초원 일반 바닥 중 키 큰 풀 패치 안이면 true. 일반 바닥 전체가 은신 구역은 아니다.</param>
        public static GroundEffect Evaluate(SurfaceZone zone, WeatherKind weather, float slope = 0f, bool solidifiedLava = false, bool inTallGrass = false)
        {
            bool rain = weather == WeatherKind.Rain;
            bool grove = zone == SurfaceZone.Grove;
            bool lavaCooled = zone == SurfaceZone.LavaGroove && (solidifiedLava || LavaCoolsInWeather(weather));

            float speed = 1f;
            switch (zone)
            {
                case SurfaceZone.CartPath:
                    speed = CartPathBoost;
                    break;
                case SurfaceZone.DeepSnow:
                    speed = DeepSnowSlow;
                    break;
                case SurfaceZone.DuneSlip:
                    // 비에 젖어 굳은 모래는 정상 속도. 마른 모래는 오르막 감속, 내리막 슬라이드.
                    speed = rain || slope == 0f ? 1f : slope > 0f ? DuneClimbSlow : DuneSlide;
                    break;
            }

            bool blocked = zone == SurfaceZone.DeepWater || zone == SurfaceZone.Crevasse;
            float burn = zone == SurfaceZone.LavaGroove && !lavaCooled ? LavaBurnPerSecond : 0f;
            bool wet = zone == SurfaceZone.ShallowWater || (rain && !grove);
            bool concealed = zone == SurfaceZone.Plain && inTallGrass && weather != WeatherKind.WindStorm;
            return new GroundEffect(
                speed,
                zone == SurfaceZone.SmoothIce,
                blocked,
                burn,
                wet,
                grove,
                concealed,
                zone == SurfaceZone.DeepSnow,
                grove);
        }

        /// <summary>얕은 용암 홈이 이 날씨에 굳어 임시 발판이 되는가.</summary>
        public static bool LavaCoolsInWeather(WeatherKind weather)
        {
            return weather == WeatherKind.Rain;
        }
    }
}
