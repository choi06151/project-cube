using System;
using System.Collections.Generic;

namespace CUBE.Loot
{
    /// <summary>
    /// 중간보스 보상 규칙(PRD "아이템·적 개편 결정" 2026-12-12): 그 군계의 가치 높은 주무기나 누적 아이템 가운데 하나를 반반으로 준다.
    /// 이미 가진 누적 아이템과 들고 있는 무기는 빼고, 고른 쪽에 줄 것이 없으면 다른 쪽에서 준다.
    /// </summary>
    public static class MinibossRewardPlan
    {
        // PROVISIONAL(확정 아님): "가치 높은"의 기준은 영웅 등급 이상이다.
        public const ItemGrade MinGrade = ItemGrade.Epic;

        /// <summary>
        /// <paramref name="weaponIds"/>·<paramref name="itemIds"/> 는 그 군계 전용 목록이다(공용은 넣지 않는다).
        /// 등급을 모르는 것은 가치 높은 것으로 치지 않는다.
        /// </summary>
        public static MinibossReward Roll(
            int seed, string biomeId, IReadOnlyList<string> weaponIds, IReadOnlyList<string> itemIds,
            Func<string, ItemGrade?> weaponGradeOf, Func<string, ItemGrade?> itemGradeOf,
            Func<string, bool> isItemOwned, string heldWeaponId)
        {
            uint hash = Hash(seed, biomeId);
            bool weaponFirst = (hash & 1) == 0;

            // 먼저 가치 높은 것에서 찾고, 양쪽 다 남은 것이 없을 때만 등급을 가리지 않는다.
            for (int pass = 0; pass < 2; pass++)
            {
                bool anyGrade = pass == 1;
                List<string> weapons = Eligible(weaponIds, weaponGradeOf, id => id == heldWeaponId, anyGrade);
                List<string> items = Eligible(itemIds, itemGradeOf, isItemOwned, anyGrade);
                bool giveWeapon = weapons.Count > 0 && (weaponFirst || items.Count == 0);
                if (giveWeapon)
                {
                    return new MinibossReward(MinibossRewardKind.Weapon, weapons[(int)((hash >> 8) % (uint)weapons.Count)]);
                }

                if (items.Count > 0)
                {
                    return new MinibossReward(MinibossRewardKind.Item, items[(int)((hash >> 8) % (uint)items.Count)]);
                }
            }

            return new MinibossReward(MinibossRewardKind.None, null);
        }

        private static List<string> Eligible(
            IReadOnlyList<string> ids, Func<string, ItemGrade?> gradeOf, Func<string, bool> excluded, bool anyGrade)
        {
            var result = new List<string>();
            for (int i = 0; i < ids.Count; i++)
            {
                string id = ids[i];
                if (excluded != null && excluded(id))
                {
                    continue;
                }

                ItemGrade? grade = gradeOf(id);
                if (anyGrade || (grade.HasValue && grade.Value >= MinGrade))
                {
                    result.Add(id);
                }
            }

            return result;
        }

        private static uint Hash(int seed, string biomeId)
        {
            unchecked
            {
                uint x = (uint)seed * 0x9E3779B1u;
                if (biomeId != null)
                {
                    for (int i = 0; i < biomeId.Length; i++)
                    {
                        x = (x ^ biomeId[i]) * 16777619u;
                    }
                }

                x ^= x >> 16;
                x *= 0x7FEB352Du;
                x ^= x >> 15;
                x *= 0x846CA68Bu;
                x ^= x >> 16;
                return x;
            }
        }
    }
}
