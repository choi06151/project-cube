using System.Collections.Generic;
using CUBE.Inventory;

namespace CUBE.Loot
{
    /// <summary>
    /// 모든 누적 아이템에 붙는 스탯 한 줄(docs/design/누적-아이템-개편안.md 1절).
    /// 아이템의 첫 계열이 스탯 종류를, 등급이 크기를 정하고 같은 스탯끼리 더한다.
    /// </summary>
    public static class ItemStatLine
    {
        // PROVISIONAL(확정 아님): 등급별 증가 비율. 실제 값은 적 체력과 함께 조정한다.
        private const float CommonFraction = 0.04f;
        private const float RareFraction = 0.06f;
        private const float EpicFraction = 0.09f;
        private const float LegendaryFraction = 0.13f;
        private const float MythicFraction = 0.20f;

        /// <summary>계열이 올리는 스탯.</summary>
        public static ItemStat StatOf(ItemFamily family)
        {
            return family switch
            {
                ItemFamily.Strike or ItemFamily.Bind or ItemFamily.Hunt => ItemStat.AttackSpeed,
                ItemFamily.Guard or ItemFamily.Lantern => ItemStat.MaxHealth,
                ItemFamily.Glide or ItemFamily.Pilgrim => ItemStat.MoveSpeed,
                _ => ItemStat.AttackPower,
            };
        }

        /// <summary>등급별 증가 비율(0.04 = +4%).</summary>
        public static float FractionOf(ItemGrade grade)
        {
            return grade switch
            {
                ItemGrade.Rare => RareFraction,
                ItemGrade.Epic => EpicFraction,
                ItemGrade.Legendary => LegendaryFraction,
                ItemGrade.Mythic => MythicFraction,
                _ => CommonFraction,
            };
        }

        /// <summary>모은 아이템의 스탯 한 줄 합계. 모르는 아이템은 건너뛴다.</summary>
        public static ItemStatBonus Sum(CollectedItems items)
        {
            float attackPower = 0f;
            float attackSpeed = 0f;
            float maxHealth = 0f;
            float moveSpeed = 0f;
            for (int i = 0; i < items.Count; i++)
            {
                string id = items[i].Id;
                IReadOnlyList<ItemFamily> families = ThreeBiomeCatalogData.FamiliesOf(id);
                if (families.Count == 0 || !ThreeBiomeCatalogData.TryGetGrade(id, out ItemGrade grade))
                {
                    continue;
                }

                float fraction = FractionOf(grade);
                switch (StatOf(families[0]))
                {
                    case ItemStat.AttackSpeed:
                        attackSpeed += fraction;
                        break;
                    case ItemStat.MaxHealth:
                        maxHealth += fraction;
                        break;
                    case ItemStat.MoveSpeed:
                        moveSpeed += fraction;
                        break;
                    default:
                        attackPower += fraction;
                        break;
                }
            }

            return new ItemStatBonus(attackPower, attackSpeed, maxHealth, moveSpeed);
        }
    }
}
