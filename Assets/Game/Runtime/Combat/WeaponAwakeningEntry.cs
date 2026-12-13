using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>무기 하나의 각성 조합과 도감에 적힌 별.</summary>
    internal sealed class WeaponAwakeningEntry
    {
        internal WeaponAwakeningEntry(string weaponId, int bookStars, AwakeningRequirement[] requirements)
        {
            WeaponId = weaponId;
            BookStars = bookStars;
            Requirements = requirements;
        }

        internal string WeaponId { get; }

        internal int BookStars { get; }

        internal IReadOnlyList<AwakeningRequirement> Requirements { get; }
    }
}
