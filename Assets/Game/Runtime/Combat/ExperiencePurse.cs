using System;

namespace CUBE.Combat
{
    /// <summary>플레이어가 처치로 모은 경험치(무기 강화 재화). 음수가 되지 않는다.</summary>
    public sealed class ExperiencePurse
    {
        /// <summary>가진 경험치.</summary>
        public int Amount { get; private set; }

        /// <summary>지금까지 얻은 경험치 합계(쓴 만큼 줄지 않는다). 플레이어 레벨의 기준.</summary>
        public int TotalEarned { get; private set; }

        /// <summary>경험치를 더한다.</summary>
        public void Add(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            Amount += amount;
            TotalEarned += amount;
        }

        /// <summary>충분하면 쓰고 true, 부족하면 아무것도 하지 않고 false.</summary>
        public bool TrySpend(int amount)
        {
            if (amount < 0 || amount > Amount)
            {
                return false;
            }

            Amount -= amount;
            return true;
        }

        /// <summary>비운다(새 판).</summary>
        public void Clear()
        {
            Amount = 0;
            TotalEarned = 0;
        }
    }
}
