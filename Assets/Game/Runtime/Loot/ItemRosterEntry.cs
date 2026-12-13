using System.Collections.Generic;

namespace CUBE.Loot
{
    /// <summary>개편 도감 표 한 줄: 번호·이름·등급·계열·효과 문장.</summary>
    internal sealed class ItemRosterEntry
    {
        internal ItemRosterEntry(string id, string bookNumber, string name, ItemGrade grade, ItemFamily[] families, ItemPool pool, string biomeId, string effect)
        {
            Id = id;
            BookNumber = bookNumber;
            Name = name;
            Grade = grade;
            Families = families;
            Pool = pool;
            BiomeId = biomeId;
            Effect = effect;
        }

        internal string Id { get; }

        internal string BookNumber { get; }

        internal string Name { get; }

        internal ItemGrade Grade { get; }

        internal IReadOnlyList<ItemFamily> Families { get; }

        internal ItemPool Pool { get; }

        internal string BiomeId { get; }

        internal string Effect { get; }
    }
}
