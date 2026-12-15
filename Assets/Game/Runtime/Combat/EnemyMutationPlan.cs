using System.Collections.Generic;
using CUBE.World;

namespace CUBE.Combat
{
    /// <summary>안정도에 따라 적 하나가 어떤 변이를 갖는지 정한다. 같은 시드·적이면 늘 같다.</summary>
    public static class EnemyMutationPlan
    {
        // PROVISIONAL(확정 아님): 변이 확률(부분 안정 1/10, 불안정 1/3, 그중 1/4 은 둘이 겹침).
        private const uint PartialPerThousand = 100;
        private const uint UnstablePerThousand = 333;
        private const uint DoublePerHundred = 25;

        // 효과가 구현된 변이만 나온다. 나머지는 효과를 만든 뒤에 더한다(겉모습만 있는 변이를 내보내지 않는다).
        private static readonly EnemyMutation[] Working = 
        {
            EnemyMutation.Giant, EnemyMutation.Swift, EnemyMutation.Shielded,
            EnemyMutation.Splitting, EnemyMutation.Healing, EnemyMutation.Shadow,
        };

        /// <summary>지금 나올 수 있는 변이.</summary>
        public static IReadOnlyList<EnemyMutation> Available => Working;

        /// <summary>안정도별 변이 몬스터 출현 확률(%). HUD 표시용이며 <see cref="Roll"/> 과 같은 값에서 나온다.</summary>
        public static int MutationPercent(WorldStability stability)
        {
            return stability == WorldStability.Unstable ? (int)(UnstablePerThousand / 10)
                : stability == WorldStability.PartiallyStable ? (int)(PartialPerThousand / 10)
                : 0;
        }

        public static EnemyMutationSet Roll(int seed, int enemyHash, WorldStability stability)
        {
            uint chance = stability == WorldStability.Unstable ? UnstablePerThousand
                : stability == WorldStability.PartiallyStable ? PartialPerThousand
                : 0;
            uint hash = Hash(seed, enemyHash);
            if (hash % 1000 >= chance)
            {
                return default;
            }

            int first = (int)((hash >> 10) % (uint)Working.Length);
            bool twice = stability == WorldStability.Unstable && (hash >> 16) % 100 < DoublePerHundred && Working.Length > 1;
            if (!twice)
            {
                return new EnemyMutationSet(Working[first]);
            }

            int second = (first + 1 + (int)((hash >> 24) % (uint)(Working.Length - 1))) % Working.Length;
            return new EnemyMutationSet(Working[first], Working[second]);
        }

        private static uint Hash(int seed, int enemyHash)
        {
            unchecked
            {
                uint x = ((uint)seed * 0x9E3779B1u) ^ ((uint)enemyHash * 0x85EBCA77u) ^ 0xC2B2AE3Du;
                x ^= x >> 16;
                x *= 0x7FEB352Du;
                x ^= x >> 15;
                x *= 0x846CA68Bu;
                x ^= x >> 16;
                return x;
            }
        }
    }
}
