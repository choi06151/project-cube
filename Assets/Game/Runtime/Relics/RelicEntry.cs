using CUBE.Loot;

namespace CUBE.Relics
{
    /// <summary>유물 하나의 도감 줄(정예 유물 도감 v2).</summary>
    public sealed class RelicEntry
    {
        public RelicEntry(string id, string name, ItemGrade grade, string tags, string effect)
        {
            Id = id;
            Name = name;
            Grade = grade;
            Tags = tags;
            Effect = effect;
        }

        public string Id { get; }

        public string Name { get; }

        public ItemGrade Grade { get; }

        /// <summary>시너지 태그. 여럿이면 가운뎃점으로 잇는다.</summary>
        public string Tags { get; }

        public string Effect { get; }
    }
}
