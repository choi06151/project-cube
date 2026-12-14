using CUBE.Loot;

namespace CUBE.Combat
{
    /// <summary>강화로 무기에 붙은 파츠 하나와 그 고유 능력치.</summary>
    public readonly struct WeaponPart
    {
        public WeaponPart(string displayName, ItemStat stat, float amount)
        {
            DisplayName = displayName;
            Stat = stat;
            Amount = amount;
        }

        /// <summary>파츠 이름.</summary>
        public string DisplayName { get; }

        /// <summary>오르는 스탯.</summary>
        public ItemStat Stat { get; }

        /// <summary>오르는 양(공격력·체력은 정수 덧셈, 속도는 배율 덧셈).</summary>
        public float Amount { get; }
    }
}
