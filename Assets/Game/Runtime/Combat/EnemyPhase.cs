namespace CUBE.Combat
{
    /// <summary>일반 적의 공통 전투 단계.</summary>
    public enum EnemyPhase
    {
        /// <summary>대기·배회.</summary>
        Wander,

        /// <summary>플레이어를 발견해 접근 중.</summary>
        Approach,

        /// <summary>공격 예고. 시작하는 순간 공격 방향이 고정된다.</summary>
        Telegraph,

        /// <summary>공격 판정이 있는 구간.</summary>
        Attack,

        /// <summary>공격 뒤 빈틈.</summary>
        Recover,

        /// <summary>사망.</summary>
        Dead,
    }
}
