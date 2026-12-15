using System;

namespace CUBE.Combat
{
    /// <summary>처치 기본 보상(PRD 2026-12-14): 플레이어 경험치와, 처치한 주무기의 숙련도가 한 번씩 오른다.</summary>
    public static class KillReward
    {
        // PROVISIONAL(확정 아님): 처치당 경험치.
        public const int ExperiencePerKill = 1;

        /// <summary>
        /// 적 하나를 처치했을 때의 경험치. 숙련 점수도 이 값과 같다(디렉터 2026-12-15: 일단 레벨 경험치 비율을 따른다).
        /// 적 특성(역할·체력 등)에 따라 다르게 줄 때 이 자리만 바꾼다. PROVISIONAL(확정 아님): 지금은 모든 적이 같다.
        /// </summary>
        public static int ExperienceFor(EnemyKind enemy) => ExperiencePerKill;

        /// <summary>처치 하나의 보상을 준다. <paramref name="experience"/> 만큼 경험치가 오르고 숙련도도 같은 점수만큼 찬다.</summary>
        public static void Grant(ExperiencePurse purse, WeaponMasteryBook mastery, string weaponId, WeaponStage stage, int experience = ExperiencePerKill)
        {
            if (purse == null)
            {
                throw new ArgumentNullException(nameof(purse));
            }

            if (mastery == null)
            {
                throw new ArgumentNullException(nameof(mastery));
            }

            purse.Add(experience);
            mastery.RecordKill(weaponId, stage, experience);
        }
    }
}
