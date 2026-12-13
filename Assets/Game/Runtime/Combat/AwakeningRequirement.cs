using CUBE.Loot;

namespace CUBE.Combat
{
    /// <summary>각성 재료 하나. 희생은 <see cref="WeaponDeed.Sacrifice"/> 행동 재료로 센다.</summary>
    public sealed class AwakeningRequirement
    {
        private AwakeningRequirement(AwakeningRequirementKind kind, string itemId, int count, WeaponDeed deed, float chance, bool consecutive, ItemGrade grade)
        {
            Kind = kind;
            ItemId = itemId;
            Count = count;
            Deed = deed;
            Chance = chance;
            Consecutive = consecutive;
            Grade = grade;
        }

        public AwakeningRequirementKind Kind { get; }

        /// <summary>열쇠 아이템 ID.</summary>
        public string ItemId { get; }

        /// <summary>계열 개수, 행동 횟수, 운 성공 횟수, 바칠 체력.</summary>
        public int Count { get; }

        /// <summary>행동 재료의 행동, 운 재료의 굴리는 때.</summary>
        public WeaponDeed Deed { get; }

        /// <summary>운 재료의 성공 확률(0~1).</summary>
        public float Chance { get; }

        /// <summary>운 재료가 연속 성공을 요구하는가.</summary>
        public bool Consecutive { get; }

        /// <summary>대가 아이템의 최소 등급.</summary>
        public ItemGrade Grade { get; }

        public static AwakeningRequirement Key(string itemId) => new(AwakeningRequirementKind.Key, itemId, 1, default, 0f, false, default);

        public static AwakeningRequirement Family(int count) => new(AwakeningRequirementKind.Family, null, count, default, 0f, false, default);

        public static AwakeningRequirement Sacrifice(int count) => new(AwakeningRequirementKind.Deed, null, count, WeaponDeed.Sacrifice, 0f, false, default);

        public static AwakeningRequirement Deeds(WeaponDeed deed, int count) => new(AwakeningRequirementKind.Deed, null, count, deed, 0f, false, default);

        public static AwakeningRequirement Luck(WeaponDeed trigger, float chance, int successes, bool consecutive) =>
            new(AwakeningRequirementKind.Luck, null, successes, trigger, chance, consecutive, default);

        public static AwakeningRequirement PriceHealth(int amount) => new(AwakeningRequirementKind.PriceHealth, null, amount, default, 0f, false, default);

        public static AwakeningRequirement PriceItem(ItemGrade grade) => new(AwakeningRequirementKind.PriceItem, null, 1, default, 0f, false, grade);
    }
}
