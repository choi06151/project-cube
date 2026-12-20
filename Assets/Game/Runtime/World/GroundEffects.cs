namespace CUBE.World
{
    /// <summary>지표 구역·날씨에서 노면 효과를 정하는 순수 규칙(2026-12-11 명세). PROVISIONAL(확정 아님).</summary>
    public static class GroundEffects
    {
        /// <summary>초원 수레길 가속 배율(+12%).</summary>
        public const float CartPathBoost = 1.12f;

        /// <summary>설원 신설 구역 감속 배율(-15%).</summary>
        public const float DeepSnowSlow = 0.85f;

        /// <summary>깊은 물에서 헤엄칠 때 감속 배율(-15%, 디렉터 결정 2026-12-15).</summary>
        public const float SwimSlow = 0.85f;

        /// <summary>사구 미끄럼면을 거슬러 오를 때 배율.</summary>
        public const float DuneClimbSlow = 0.6f;

        /// <summary>사구 미끄럼면을 내려갈 때 배율(슬라이드).</summary>
        public const float DuneSlide = 1.35f;

        /// <summary>용암 홈 접촉 화상 피해(초당). 시험값.</summary>
        public const float LavaBurnPerSecond = 6f;

        /// <summary>비 웅덩이를 밟을 때 감속 배율(-30%, 디렉터 요청 2026-12-15). PROVISIONAL(확정 아님): 수치는 시험값.</summary>
        public const float PuddleSlow = 0.7f;

        /// <summary>
        /// 비 웅덩이 위에 서 있을 때의 노면 효과. 느려지고 젖으며 물결 잔상이 남는다.
        /// 빙판·막힌 곳·물·모래·수관 아래처럼 이미 따로 정해진 노면은 그대로 돌려준다.
        /// </summary>
        public static GroundEffect WithPuddle(GroundEffect baseEffect)
        {
            if (baseEffect.Slippery || baseEffect.Blocked || baseEffect.Floating || baseEffect.RainBlocked
                || baseEffect.BurnPerSecond > 0f || baseEffect.Trail != TrailKind.None)
            {
                return baseEffect;
            }

            return new GroundEffect(
                baseEffect.SpeedMultiplier * PuddleSlow,
                false,
                false,
                0f,
                true,
                baseEffect.Shaded,
                baseEffect.ConcealsSmallEnemies,
                baseEffect.Footprints,
                baseEffect.RainBlocked,
                false,
                TrailKind.Water);
        }

        /// <summary>
        /// 구역·날씨에 따른 노면 효과.
        /// </summary>
        /// <param name="zone">발밑 구역.</param>
        /// <param name="weather">그 자리의 날씨.</param>
        /// <param name="slope">이동 방향의 경사: 양수 = 오르막, 음수 = 내리막, 0 = 평지(사구 효과에만 쓴다).</param>
        /// <param name="solidifiedLava">비로 굳은 용암 홈이면 true(이미 굳은 상태 기억용).</param>
        /// <param name="inTallGrass">초원 일반 바닥 중 키 큰 풀 패치 안이면 true. 일반 바닥 전체가 은신 구역은 아니다.</param>
        /// <param name="onBeach">호수 물가 모래 띠 위면 true. 호수 군계 마른 바닥(Shore 구역) 전체가 모래는 아니라서 따로 받는다.</param>
        public static GroundEffect Evaluate(SurfaceZone zone, WeatherKind weather, float slope = 0f, bool solidifiedLava = false, bool inTallGrass = false, bool onBeach = false)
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
                case SurfaceZone.DeepWater:
                    speed = SwimSlow;
                    break;
                case SurfaceZone.DuneSlip:
                    // 비에 젖어 굳은 모래는 정상 속도. 마른 모래는 오르막 감속, 내리막 슬라이드.
                    speed = rain || slope == 0f ? 1f : slope > 0f ? DuneClimbSlow : DuneSlide;
                    break;
            }

            // 디렉터 결정 2026-12-15: 깊은 물은 막지 않고 들어가면 둥둥 뜬다. 막히는 곳은 빙판 물틈뿐이다.
            bool blocked = zone == SurfaceZone.Crevasse;
            bool floating = zone == SurfaceZone.DeepWater;
            float burn = zone == SurfaceZone.LavaGroove && !lavaCooled ? LavaBurnPerSecond : 0f;
            bool wet = zone == SurfaceZone.ShallowWater || floating || (rain && !grove);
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
                grove,
                floating,
                TrailFor(zone, onBeach));
        }

        /// <summary>밟으면 남는 잔상. 깊은 눈·마른 모래·물만 남기고, 비에 굳은 모래와 맨 암반은 남기지 않는다(디렉터 요청 2026-12-15).</summary>
        private static TrailKind TrailFor(SurfaceZone zone, bool onBeach)
        {
            switch (zone)
            {
                case SurfaceZone.DeepSnow:
                    return TrailKind.Snow;
                case SurfaceZone.DuneWindward:
                case SurfaceZone.DuneSlip:
                    // 비에 굳어도 사막은 발자국이 어느 정도 남는다(디렉터 요청 2026-12-15). 옅게 그리는 것은 뷰의 일이다.
                    return TrailKind.Sand;
                case SurfaceZone.Shore:
                    // 물가 젖은 모래 띠: 비가 와도 남는다(디렉터 요청 2026-12-15). 마른 바닥 나머지는 남기지 않는다.
                    return onBeach ? TrailKind.Sand : TrailKind.None;
                case SurfaceZone.Plain:
                    // 사막 평지(2026-12-20 디렉터 요청): 모래 평지도 발자국이 남는다. 호출자가 사막 평지일 때만 onBeach 를 켠다.
                    return onBeach ? TrailKind.Sand : TrailKind.None;
                case SurfaceZone.ShallowWater:
                case SurfaceZone.DeepWater:
                    return TrailKind.Water;
                default:
                    return TrailKind.None;
            }
        }

        /// <summary>얕은 용암 홈이 이 날씨에 굳어 임시 발판이 되는가.</summary>
        public static bool LavaCoolsInWeather(WeatherKind weather)
        {
            return weather == WeatherKind.Rain;
        }
    }
}
