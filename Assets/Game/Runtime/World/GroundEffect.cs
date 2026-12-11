namespace CUBE.World
{
    /// <summary>발밑 노면이 플레이어·적에게 주는 효과 묶음. PROVISIONAL(확정 아님): 수치는 시험값이다.</summary>
    public readonly struct GroundEffect
    {
        public GroundEffect(float speedMultiplier, bool slippery, bool blocked, float burnPerSecond, bool wet, bool shaded, bool concealsSmallEnemies, bool footprints, bool rainBlocked)
        {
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

        /// <summary>도보 진입 불가(깊은 물, 물틈).</summary>
        public bool Blocked { get; }

        /// <summary>접촉 중 초당 화상 피해(0 = 없음).</summary>
        public float BurnPerSecond { get; }

        /// <summary>젖음 상태 부여.</summary>
        public bool Wet { get; }

        /// <summary>상시 그늘(숲 수관 아래).</summary>
        public bool Shaded { get; }

        /// <summary>소형 적 은신(키 큰 풀).</summary>
        public bool ConcealsSmallEnemies { get; }

        /// <summary>발자국 흔적이 남는다.</summary>
        public bool Footprints { get; }

        /// <summary>비가 닿지 않는다(수관 아래).</summary>
        public bool RainBlocked { get; }
    }
}
