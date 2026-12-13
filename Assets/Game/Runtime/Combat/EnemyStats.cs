namespace CUBE.Combat
{
    /// <summary>
    /// 몬스터마다 다른 수치. 기본값은 모두 PROVISIONAL(확정 아님) 시험값이다.
    /// 공격 시작 거리·궤적·범위는 <see cref="IEnemyAttack"/> 가 갖는다.
    /// </summary>
    public sealed class EnemyStats
    {
        public int MaxHealth { get; set; } = 5;

        /// <summary>한 번 맞혔을 때 대상의 체력을 깎는 양.</summary>
        public int Damage { get; set; } = 1;

        public float WanderSpeed { get; set; } = 0.8f;

        public float ApproachSpeed { get; set; } = 2.4f;

        public float DetectRange { get; set; } = 4f;

        /// <summary>발견한 뒤 이 거리보다 멀어지면 배회로 돌아간다.</summary>
        public float LoseRange { get; set; } = 6.5f;

        /// <summary>접근할 때 대상에게 이 거리보다 가까이 파고들지 않는다.</summary>
        public float StopDistance { get; set; } = 1.6f;

        /// <summary>대상이 이 거리 안으로 붙으면 물러난다. 0 이면 물러나지 않는다.</summary>
        public float RetreatDistance { get; set; }

        /// <summary>계속 쫓겨도 이 시간 뒤에는 물러나기를 멈추고 공격한다.</summary>
        public float MaxRetreatSeconds { get; set; } = 0.8f;

        /// <summary>보호막 겹 수. 한 겹이 공격 한 번을 통째로 막고 깨진다.</summary>
        public int ShieldLayers { get; set; }

        /// <summary>몸으로 달려들다 벽에 막히면 이 시간만큼 비틀거린다. 0 이면 그냥 멈춘다.</summary>
        public float WallStunSeconds { get; set; }

        public float TelegraphSeconds { get; set; } = 0.7f;

        public float RecoverSeconds { get; set; } = 1.1f;

        public float WanderRadius { get; set; } = 1f;

        public float WanderPauseSeconds { get; set; } = 1.2f;

        public float HitFlashSeconds { get; set; } = 0.15f;

        /// <summary>맞았을 때 공격 반대쪽으로 밀리는 거리(m). 0 이면 밀리지 않는다.</summary>
        public float KnockbackDistance { get; set; } = 0.5f;

        public float KnockbackSeconds { get; set; } = 0.18f;

        /// <summary>맞은 순간 세로로 찌그러지는 정도(0.3 이면 70% 높이). 0 이면 찌그러지지 않는다.</summary>
        public float SquashAmount { get; set; } = 0.3f;

        public float SquashSeconds { get; set; } = 0.3f;
    }
}
