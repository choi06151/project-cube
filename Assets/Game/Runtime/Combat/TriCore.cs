using System;
using CUBE.World;

namespace CUBE.Combat
{
    /// <summary>삼면 코어에 끼운 파츠. 면마다 군계 파츠 하나이고, 새 판은 세 면이 모두 비어 있다.</summary>
    public sealed class TriCore
    {
        private readonly BiomeKind?[] _parts = new BiomeKind?[3];

        /// <summary>그 면에 끼운 파츠의 군계. 비어 있으면 null.</summary>
        public BiomeKind? this[TriCoreFace face] => _parts[(int)face];

        /// <summary>그 면의 파츠만 바꾸고, 빠진 파츠(없었으면 null)를 돌려준다.</summary>
        public BiomeKind? Equip(TriCoreFace face, BiomeKind part)
        {
            BiomeKind? previous = _parts[(int)face];
            _parts[(int)face] = part;
            return previous;
        }

        /// <summary>공중에서 더 뛸 수 있는 횟수. 초원 기동 파츠(바람 도약)가 1을 준다.</summary>
        public int AirJumps => HasWindLeap ? 1 : 0;

        /// <summary>낙하 피해를 받지 않는가(바람 도약).</summary>
        public bool PreventsFallDamage => HasWindLeap;

        /// <summary>왼면(스킬) 파츠의 군계. 비어 있으면 null이고 R 스킬을 쓸 수 없다.</summary>
        public BiomeKind? SkillBiome => this[TriCoreFace.Skill];

        /// <summary>오른면(운명) 파츠의 군계. 비어 있으면 null이고 패시브가 없다.</summary>
        public BiomeKind? FateBiome => this[TriCoreFace.Fate];

        /// <summary>돌풍 방출(초원 스킬 파츠)을 쓸 수 있는가.</summary>
        public bool HasWindBurst => this[TriCoreFace.Skill] == BiomeKind.Grass;

        private bool HasWindLeap => this[TriCoreFace.Mobility] == BiomeKind.Grass;

        /// <summary>세 면을 모두 비운다.</summary>
        public void Clear() => Array.Clear(_parts, 0, _parts.Length);
    }
}
