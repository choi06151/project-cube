using System;

namespace CUBE.Combat
{
    /// <summary>
    /// 혼합도 → 적 대상군별 체력·공격력 배율(PRD "혼합도에 따른 전투 난이도", 2026-12-14 확정).
    /// 혼합도가 높을수록 두 능력치가 모두 오른다. 증가량은 미정이다.
    /// </summary>
    public static class MixingDifficulty
    {
        // PROVISIONAL(확정 아님): 혼합도 1일 때의 추가 배율(체력, 공격력). 배율 = 1 + 계수 × 혼합도.
        private const float NormalHealth = 0.6f;
        private const float NormalDamage = 0.5f;
        private const float MinibossHealth = 0.5f;
        private const float MinibossDamage = 0.4f;
        private const float CoreBossHealth = 0.4f;
        private const float CoreBossDamage = 0.3f;

        /// <summary>대상군과 혼합도(0~1)의 배율.</summary>
        public static CombatStatScale For(EnemyTier tier, float mixingDegree)
        {
            float d = Math.Clamp(mixingDegree, 0f, 1f);
            switch (tier)
            {
                case EnemyTier.Miniboss:
                    return new CombatStatScale(1f + (MinibossHealth * d), 1f + (MinibossDamage * d));
                case EnemyTier.CoreBoss:
                    return new CombatStatScale(1f + (CoreBossHealth * d), 1f + (CoreBossDamage * d));
                default:
                    return new CombatStatScale(1f + (NormalHealth * d), 1f + (NormalDamage * d));
            }
        }
    }
}
