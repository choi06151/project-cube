namespace CUBE.Loot
{
    /// <summary>모은 아이템들의 스탯 한 줄 합계. 값은 비율이다(0.1 = +10%).</summary>
    public readonly struct ItemStatBonus
    {
        public ItemStatBonus(float attackPower, float attackSpeed, float maxHealth, float moveSpeed)
        {
            AttackPower = attackPower;
            AttackSpeed = attackSpeed;
            MaxHealth = maxHealth;
            MoveSpeed = moveSpeed;
        }

        /// <summary>공격력 증가 비율.</summary>
        public float AttackPower { get; }

        /// <summary>공격 속도 증가 비율.</summary>
        public float AttackSpeed { get; }

        /// <summary>최대 체력 증가 비율.</summary>
        public float MaxHealth { get; }

        /// <summary>이동 속도 증가 비율.</summary>
        public float MoveSpeed { get; }
    }
}
