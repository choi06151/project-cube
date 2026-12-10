namespace CUBE.Combat
{
    /// <summary>플레이어 기본 스탯 4종(PRD 확정: 체력·이동 속도·공격력·공격 속도).</summary>
    public readonly struct PlayerStats
    {
        // PROVISIONAL(확정 아님): 기본 스탯 시험값.
        public const int DefaultMaxHealth = 5;
        public const float DefaultMoveSpeed = 1.0f;
        public const int DefaultAttackPower = 0;
        public const float DefaultAttackSpeed = 1.0f;

        public PlayerStats(int maxHealth, float moveSpeed, int attackPower, float attackSpeed)
        {
            MaxHealth = maxHealth;
            MoveSpeed = moveSpeed;
            AttackPower = attackPower;
            AttackSpeed = attackSpeed;
        }

        public static PlayerStats Default => new(DefaultMaxHealth, DefaultMoveSpeed, DefaultAttackPower, DefaultAttackSpeed);

        /// <summary>최대 체력.</summary>
        public int MaxHealth { get; }

        /// <summary>이동 속도 배율(1.0 = 기본).</summary>
        public float MoveSpeed { get; }

        /// <summary>무기 기본 피해에 더하는 추가 공격력.</summary>
        public int AttackPower { get; }

        /// <summary>공격 속도 배율(1.0 = 기본).</summary>
        public float AttackSpeed { get; }
    }
}
