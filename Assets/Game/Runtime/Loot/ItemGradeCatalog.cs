using System;
using System.Collections.Generic;

namespace CUBE.Loot
{
    /// <summary>
    /// 아이템 종류·고유 ID별 등급(docs/design/아이템-등장-등급-외곽선.md). 획득처나 추첨 결과로 등급을 다시 정하지 않는다.
    /// </summary>
    public static class ItemGradeCatalog
    {
        private const string BareHandsId = "W000";
        private const int FirstCommonWeapon = 1;
        private const int LastCommonWeapon = 9;
        private const int LastOldWeapon = 27;

        // 기존 27종 중 개편 54종(docs/design/군계별-주무기-개편안.md)과 이름·군계가 같은 무기만 연결한다.
        // 나머지 군계 무기는 이름이 달라 같은 무기인지 확인되지 않았다.
        private static readonly Dictionary<string, ItemGrade> WeaponGrades = new(StringComparer.Ordinal)
        {
            ["W010"] = ItemGrade.Common, // 초원 보리 도리깨
            ["W016"] = ItemGrade.Common, // 빙판 유빙 송곳
            ["W024"] = ItemGrade.Rare, // 수정 지대 종지기 음차
        };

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
            return weaponId != null && WeaponGrades.TryGetValue(weaponId, out grade);
        }

        /// <summary>등급선을 생략하는 이유를 작업장에 따로 보여 주기 위한 분류.</summary>
        public static WeaponGradeStatus WeaponGradeStatusOf(string weaponId)
        {
            if (string.IsNullOrEmpty(weaponId) || weaponId == BareHandsId)
            {
                return WeaponGradeStatus.NotAWeapon;
            }

            if (WeaponGrades.ContainsKey(weaponId))
            {
                return WeaponGradeStatus.Assigned;
            }

            if (weaponId.Length != 4 || weaponId[0] != 'W' || !int.TryParse(weaponId.Substring(1), out int number))
            {
                return WeaponGradeStatus.NotAWeapon;
            }

            if (number >= FirstCommonWeapon && number <= LastCommonWeapon)
            {
                return WeaponGradeStatus.CommonUndecided;
            }

            return number > LastCommonWeapon && number <= LastOldWeapon ? WeaponGradeStatus.Unmapped : WeaponGradeStatus.NotAWeapon;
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
    }
}
