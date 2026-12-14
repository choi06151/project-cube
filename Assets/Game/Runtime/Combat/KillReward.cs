using System;

namespace CUBE.Combat
{
    /// <summary>처치 기본 보상(PRD 2026-12-14): 플레이어 경험치와, 처치한 주무기의 숙련도가 한 번씩 오른다.</summary>
    public static class KillReward
    {
        // PROVISIONAL(확정 아님): 처치당 경험치.
        public const int ExperiencePerKill = 1;

        /// <summary>처치 하나의 보상을 준다.</summary>
        public static void Grant(ExperiencePurse purse, WeaponMasteryBook mastery, string weaponId, WeaponStage stage)
        {
            if (purse == null)
            {
                throw new ArgumentNullException(nameof(purse));
            }

            if (mastery == null)
            {
                throw new ArgumentNullException(nameof(mastery));
            }

            purse.Add(ExperiencePerKill);
            mastery.RecordKill(weaponId, stage);
        }
    }
}
