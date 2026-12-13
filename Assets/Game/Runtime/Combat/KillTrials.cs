using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 처치 계열 시련(docs/design/주무기-진화-방식.md 1절 시련표). 맞기 직전 적의 상태와 날씨로 어떤 시련이 오르는지 고른다.
    /// </summary>
    public static class KillTrials
    {
        /// <summary>
        /// <paramref name="status"/>(맞기 직전 상태)인 적을 쓰러뜨렸을 때 오르는 시련을 <paramref name="deeds"/>에 더한다.
        /// </summary>
        public static void Collect(EnemyStatus status, bool raining, ICollection<WeaponDeed> deeds)
        {
            if (status != null)
            {
                if (status.IsWet)
                {
                    deeds.Add(WeaponDeed.WetKill);
                }

                if (status.IsFrozen)
                {
                    deeds.Add(WeaponDeed.FrozenKill);
                }

                if (status.IsBurning)
                {
                    deeds.Add(WeaponDeed.BurnKill);
                }

                if (status.IsPoisoned)
                {
                    deeds.Add(WeaponDeed.PoisonKill);
                }
            }

            if (raining)
            {
                deeds.Add(WeaponDeed.WeatherKill);
            }
        }
    }
}
