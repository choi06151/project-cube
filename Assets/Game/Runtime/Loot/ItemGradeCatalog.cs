using System;
using System.Collections.Generic;

namespace CUBE.Loot
{
    /// <summary>
    /// 아이템 종류·고유 ID별 등급(docs/design/아이템-등장-등급-외곽선.md). 획득처나 추첨 결과로 등급을 다시 정하지 않는다.
    /// </summary>
    public static class ItemGradeCatalog
    {
        private const int FirstCommonWeapon = 1;
        private const int LastCommonWeapon = 9;
        private const int LastBiomeWeapon = 54;
        private const int GradesPerBiome = 5;

        private static Dictionary<string, ItemGrade> _itemGrades;

        /// <summary>누적 아이템 <paramref name="itemId"/> 의 등급. 등급이 없거나 모르는 ID면 false.</summary>
        public static bool TryGetItemGrade(string itemId, out ItemGrade grade)
        {
            grade = ItemGrade.Common;
            if (string.IsNullOrEmpty(itemId))
            {
                return false;
            }

            if (_itemGrades == null)
            {
                var grades = new Dictionary<string, ItemGrade>(ItemGradeData.Items.Length, StringComparer.Ordinal);
                foreach ((string id, ItemGrade value) in ItemGradeData.Items)
                {
                    grades.Add(id, value);
                }

                _itemGrades = grades;
            }

            return _itemGrades.TryGetValue(itemId, out grade);
        }

        /// <summary>주무기 <paramref name="weaponId"/> 의 등급. <see cref="WeaponGradeStatus.Assigned"/> 일 때만 true.</summary>
        public static bool TryGetWeaponGrade(string weaponId, out ItemGrade grade)
        {
            grade = ItemGrade.Common;
            if (WeaponGradeStatusOf(weaponId) != WeaponGradeStatus.Assigned)
            {
                return false;
            }

            // 군계 무기 번호는 개편안 표(docs/design/군계별-주무기-개편안.md) 순서라 군계마다 일반 → 신화가 되풀이된다.
            grade = (ItemGrade)((NumberOf(weaponId) - LastCommonWeapon - 1) % GradesPerBiome);
            return true;
        }

        /// <summary>등급선을 생략하는 이유를 작업장에 따로 보여 주기 위한 분류.</summary>
        public static WeaponGradeStatus WeaponGradeStatusOf(string weaponId)
        {
            int number = NumberOf(weaponId);
            if (number < FirstCommonWeapon || number > LastBiomeWeapon)
            {
                return WeaponGradeStatus.NotAWeapon;
            }

            return number <= LastCommonWeapon ? WeaponGradeStatus.CommonUndecided : WeaponGradeStatus.Assigned;
        }

        /// <summary>안내 문구에 붙이는 등급 이름.</summary>
        public static string DisplayName(ItemGrade grade)
        {
            return grade switch
            {
                ItemGrade.Rare => "고급",
                ItemGrade.Epic => "영웅",
                ItemGrade.Legendary => "전설",
                ItemGrade.Mythic => "신화",
                _ => "일반",
            };
        }

        // "W012" → 12. 주무기 ID 모양이 아니면 0(맨손 W000 과 같다).
        private static int NumberOf(string weaponId)
        {
            return weaponId != null && weaponId.Length == 4 && weaponId[0] == 'W'
                && int.TryParse(weaponId.Substring(1), out int number) ? number : 0;
        }
    }
}
