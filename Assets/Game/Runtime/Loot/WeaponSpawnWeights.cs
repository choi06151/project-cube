using System;
using System.Collections.Generic;
using CUBE.Combat;

namespace CUBE.Loot
{
    /// <summary>바닥 주무기를 고를 때 등급별 비중. 신화가 가장 드물다는 것만 기획이고 숫자는 PROVISIONAL(확정 아님)이다.</summary>
    public static class WeaponSpawnWeights
    {
        private const int UndecidedWeight = 50;

        /// <summary>무기 하나의 비중. 등급이 정해지지 않은 공용 무기는 일반과 같게 본다.</summary>
        public static int Of(Weapon weapon)
        {
            if (!ItemGradeCatalog.TryGetWeaponGrade(weapon.Id, out ItemGrade grade))
            {
                return UndecidedWeight;
            }

            return grade switch
            {
                ItemGrade.Rare => 30,
                ItemGrade.Epic => 15,
                ItemGrade.Legendary => 6,
                ItemGrade.Mythic => 1,
                _ => 50,
            };
        }

        public static int Total(IReadOnlyList<Weapon> pool)
        {
            int total = 0;
            for (int i = 0; i < pool.Count; i++)
            {
                total += Of(pool[i]);
            }

            return total;
        }

        /// <summary>0 이상 <see cref="Total"/> 미만의 값으로 하나를 고른다.</summary>
        public static Weapon Pick(IReadOnlyList<Weapon> pool, int roll)
        {
            for (int i = 0; i < pool.Count; i++)
            {
                roll -= Of(pool[i]);
                if (roll < 0)
                {
                    return pool[i];
                }
            }

            throw new ArgumentOutOfRangeException(nameof(roll));
        }
    }
}
