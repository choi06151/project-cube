using System.Collections.Generic;
using CUBE.Loot;

namespace CUBE.Combat
{
    /// <summary>주무기 개편 도감 한 줄: 번호·이름·등급·유형·계열·공격 문장과 진화·각성.</summary>
    internal sealed class WeaponRosterEntry
    {
        internal WeaponRosterEntry(
            string id,
            string name,
            string biomeId,
            ItemGrade grade,
            WeaponBookKind kind,
            ItemFamily family,
            string attack,
            string evolvedName,
            string evolvedText,
            string awakenedName,
            string awakenedText,
            string[] keys)
        {
            Id = id;
            Name = name;
            BiomeId = biomeId;
            Grade = grade;
            Kind = kind;
            Family = family;
            Attack = attack;
            EvolvedName = evolvedName;
            EvolvedText = evolvedText;
            AwakenedName = awakenedName;
            AwakenedText = awakenedText;
            Keys = keys;
        }

        internal string Id { get; }

        internal string Name { get; }

        internal string BiomeId { get; }

        internal ItemGrade Grade { get; }

        internal WeaponBookKind Kind { get; }

        internal ItemFamily Family { get; }

        internal string Attack { get; }

        internal string EvolvedName { get; }

        internal string EvolvedText { get; }

        internal string AwakenedName { get; }

        internal string AwakenedText { get; }

        /// <summary>각성 열쇠 3종(아이템 ID). 첫째가 진화 열쇠다.</summary>
        internal IReadOnlyList<string> Keys { get; }
    }
}
