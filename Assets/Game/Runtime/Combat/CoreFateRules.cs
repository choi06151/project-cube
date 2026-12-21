using System;

namespace CUBE.Combat
{
    /// <summary>삼면 코어 오른면(운명 파츠) 패시브의 계산 규칙(성장-탐험-전면개편안 §3.1). 수치는 PROVISIONAL(확정 아님).</summary>
    public static class CoreFateRules
    {
        /// <summary>배후 타격이 더하는 피해(야행의 눈).</summary>
        public const int BackstabBonus = 2;

        /// <summary>젖은 적에게 더하는 피해(심해 진주).</summary>
        public const int WetBonus = 1;

        /// <summary>화상이 쌓이는 최대 겹(불씨 화로).</summary>
        public const int BurnStackCap = 3;

        /// <summary>황금 천칭이 더하는 공격력의 상한.</summary>
        public const int GoldPowerCap = 3;

        /// <summary>경험치 몇 당 공격력 1(황금 천칭).</summary>
        public const int GoldExperiencePerPower = 10;

        /// <summary>불에 탄 적의 시체가 터지는 반경(불씨 화로).</summary>
        public const float CorpseBlastRadius = 2.5f;

        /// <summary>시체 폭발 피해.</summary>
        public const int CorpseBlastDamage = 3;

        /// <summary>공격자가 대상의 뒤쪽(바라보는 방향의 반대 반구)에 있는가.</summary>
        public static bool IsBehind(CombatVector attacker, CombatVector target, CombatVector targetFacing)
        {
            return CombatVector.Dot(attacker - target, targetFacing) < 0f;
        }

        /// <summary>회복량을 1.5배로 올림한다(심해 진주). 0 이하는 그대로 0.</summary>
        public static int ScaleHeal(int amount)
        {
            return amount <= 0 ? 0 : (int)Math.Ceiling(amount * 1.5f);
        }

        /// <summary>가진 경험치에 비례하는 공격력 보너스(황금 천칭, 코어 조각이 아직 없어 경험치로 대신한다).</summary>
        public static int GoldPower(int experience)
        {
            return Math.Min(GoldPowerCap, Math.Max(0, experience) / GoldExperiencePerPower);
        }
    }
}
