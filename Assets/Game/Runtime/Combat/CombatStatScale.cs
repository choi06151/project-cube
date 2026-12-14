using System;

namespace CUBE.Combat
{
    /// <summary>최대 체력과 공격력에 곱하는 배율 한 쌍. 결과는 반올림하며 원래 값보다 작아지지 않는다.</summary>
    public readonly struct CombatStatScale
    {
        public CombatStatScale(float health, float damage)
        {
            HealthMultiplier = health;
            DamageMultiplier = damage;
        }

        /// <summary>배율 1(변화 없음).</summary>
        public static CombatStatScale Identity => new(1f, 1f);

        /// <summary>최대 체력 배율.</summary>
        public float HealthMultiplier { get; }

        /// <summary>공격력 배율.</summary>
        public float DamageMultiplier { get; }

        /// <summary>배율을 적용한 최대 체력.</summary>
        public int Health(int baseValue) => Scale(baseValue, HealthMultiplier);

        /// <summary>배율을 적용한 공격력.</summary>
        public int Damage(int baseValue) => Scale(baseValue, DamageMultiplier);

        /// <summary>적 수치에 배율을 적용한다.</summary>
        public void ApplyTo(EnemyStats stats)
        {
            if (stats == null)
            {
                throw new ArgumentNullException(nameof(stats));
            }

            stats.MaxHealth = Health(stats.MaxHealth);
            stats.Damage = Damage(stats.Damage);
        }

        private static int Scale(int baseValue, float multiplier)
        {
            return Math.Max(baseValue, (int)Math.Round(baseValue * multiplier, MidpointRounding.AwayFromZero));
        }
    }
}
