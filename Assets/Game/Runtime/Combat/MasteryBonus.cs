using CUBE.Loot;

namespace CUBE.Combat
{
    /// <summary>숙련 단계가 주는 스탯 한 줄.</summary>
    public readonly struct MasteryBonus
    {
        public MasteryBonus(ItemStat stat, float amount)
        {
            Stat = stat;
            Amount = amount;
        }

        /// <summary>오르는 스탯.</summary>
        public ItemStat Stat { get; }

        /// <summary>오르는 양(공격력은 정수 덧셈, 속도는 배율 덧셈).</summary>
        public float Amount { get; }
    }
}
