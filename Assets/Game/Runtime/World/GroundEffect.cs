namespace CUBE.World
{
    /// <summary>발밑 노면이 플레이어·적에게 주는 효과 묶음. PROVISIONAL(확정 아님): 수치는 시험값이다.</summary>
    public readonly struct GroundEffect
    {
        public GroundEffect(float speedMultiplier, bool slippery, bool blocked, float burnPerSecond, bool wet, bool shaded, bool concealsSmallEnemies, bool footprints, bool rainBlocked, bool floating = false, TrailKind trail = TrailKind.None)
        {
            Trail = trail;
            Floating = floating;
            SpeedMultiplier = speedMultiplier;
            Slippery = slippery;
            Blocked = blocked;
            BurnPerSecond = burnPerSecond;
            Wet = wet;
            Shaded = shaded;
            ConcealsSmallEnemies = concealsSmallEnemies;
            Footprints = footprints;
            RainBlocked = rainBlocked;
        }

        /// <summary>이동 속도 배율(1 = 기본).</summary>
        public float SpeedMultiplier { get; }

        /// <summary>관성 미끄러짐(빙판).</summary>
        public bool Slippery { get; }

        /// <summary>물 위에 둥둥 떠 있다(깊은 물). 들어갈 수는 있지만 적 생성·전투 시작 자리로는 쓰지 않는다.</summary>
        public bool Floating { get; }

        /// <summary>도보 진입 불가(빙판 물틈).</summary>
        public bool Blocked { get; }

        /// <summary>접촉 중 초당 화상 피해(0 = 없음).</summary>
        public float BurnPerSecond { get; }

        /// <summary>젖음 상태 부여.</summary>
        public bool Wet { get; }

        /// <summary>상시 그늘(숲 수관 아래).</summary>
        public bool Shaded { get; }

        /// <summary>소형 적 은신(키 큰 풀).</summary>
        public bool ConcealsSmallEnemies { get; }

        /// <summary>밟으면 남는 잔상 종류(눈 발자국·모래 발자국·물결). 디렉터 요청 2026-12-15.</summary>
        public TrailKind Trail { get; }

        /// <summary>발자국 흔적이 남는다.</summary>
        public bool Footprints { get; }

        /// <summary>비가 닿지 않는다(수관 아래).</summary>
        public bool RainBlocked { get; }
    }
}
