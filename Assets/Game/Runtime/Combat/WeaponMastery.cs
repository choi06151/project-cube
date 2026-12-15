using System;
using CUBE.Loot;

namespace CUBE.Combat
{
    /// <summary>
    /// 주무기 숙련 단계(PRD 2026-12-14): 처치 수로 단계가 오르고, 이름 앞 접두어와 무기 특성에 맞는 스탯이 함께 바뀐다.
    /// 접두어는 디렉터 예시('어색한 → 적응된 → 능숙한 → 숙련된')를 그대로 쓴다.
    /// </summary>
    public static class WeaponMastery
    {
        // PROVISIONAL(확정 아님): 단계별 누적 처치 수.
        private static readonly int[] KillThresholds = { 0, 10, 30, 60 };

        private static readonly string[] Prefixes = { "어색한", "적응된", "능숙한", "숙련된" };

        // PROVISIONAL(확정 아님): 단계당 증가량. 근접 = 공격력 +1, 투척 = 공격 속도 +8%.
        private const float MeleePowerPerLevel = 1f;
        private const float ThrowSpeedPerLevel = 0.08f;

        /// <summary>단계 수.</summary>
        public static int LevelCount => KillThresholds.Length;

        /// <summary>그 단계에 도달하는 누적 처치 수.</summary>
        public static int KillsForLevel(int level) => KillThresholds[Math.Clamp(level, 0, LevelCount - 1)];

        /// <summary>누적 처치 수의 단계(0부터).</summary>
        public static int LevelFor(float kills)
        {
            int level = 0;
            for (int i = 1; i < KillThresholds.Length; i++)
            {
                if (kills >= KillThresholds[i])
                {
                    level = i;
                }
            }

            return level;
        }

        /// <summary>지금 단계에서 다음 단계까지 찬 비율(0~100, %). 최고 단계는 100.</summary>
        public static float ProgressPercent(float points)
        {
            int level = LevelFor(points);
            if (level + 1 >= LevelCount)
            {
                return 100f;
            }

            int from = KillThresholds[level];
            return Math.Clamp((points - from) / (KillThresholds[level + 1] - from), 0f, 1f) * 100f;
        }

        /// <summary>단계 접두어.</summary>
        public static string Prefix(int level) => Prefixes[Math.Clamp(level, 0, LevelCount - 1)];

        /// <summary>접두어를 붙인 무기 이름.</summary>
        public static string PrefixedName(string weaponName, int level) => $"{Prefix(level)} {weaponName}";

        /// <summary>무기 유형과 단계의 스탯 보너스. 첫 단계는 0.</summary>
        public static MasteryBonus BonusFor(WeaponAttackKind kind, int level)
        {
            int steps = Math.Clamp(level, 0, LevelCount - 1);
            return kind == WeaponAttackKind.Throw
                ? new MasteryBonus(ItemStat.AttackSpeed, ThrowSpeedPerLevel * steps)
                : new MasteryBonus(ItemStat.AttackPower, MeleePowerPerLevel * steps);
        }
    }
}
