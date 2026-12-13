using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 슬롯 하나의 순찰 조우 구성: 떼 한 무리 + 돌격이나 사수 한둘 + 가끔 중장 하나.
    /// 자리를 지형에 올리는 일은 화면 쪽이 한다.
    /// </summary>
    public static class EnemyPackPlan
    {
        // PROVISIONAL(확정 아님): 떼 수·퍼짐·중장 빈도는 시험값이다.
        public const int MinSwarm = 6;
        public const int MaxSwarm = 12;
        public const float SwarmSpread = 2.2f;

        private const int SwarmVariation = 4;
        private const float EscortDistance = 3.6f;
        private const int HeavyEvery = 3;
        private const float GoldenAngle = 2.39996323f;

        /// <summary>
        /// <paramref name="swarmBonus"/> 는 플레이어가 강해질수록 떼에 더하는 수다. 합은 <see cref="MaxSwarm"/> 을 넘지 않는다.
        /// </summary>
        public static IReadOnlyList<EnemyPackMember> Patrol(int seed, int slotId, int swarmBonus = 0)
        {
            uint hash = Hash(seed, slotId);
            var members = new List<EnemyPackMember>();

            int swarm = Math.Min(MaxSwarm, MinSwarm + (int)(hash % SwarmVariation) + Math.Max(0, swarmBonus));
            float turn = (hash >> 4) % 628 / 100f;
            for (int i = 0; i < swarm; i++)
            {
                float radius = SwarmSpread * (float)Math.Sqrt((i + 0.5f) / swarm);
                members.Add(new EnemyPackMember(members.Count, EnemyRole.Swarm, 0, Polar(radius, turn + i * GoldenAngle)));
            }

            int escorts = 1 + (int)((hash >> 8) % 2);
            for (int i = 0; i < escorts; i++)
            {
                EnemyRole role = ((hash >> (10 + i)) & 1) == 0 ? EnemyRole.Charger : EnemyRole.Shooter;
                members.Add(new EnemyPackMember(members.Count, role, 0, Polar(EscortDistance, turn + 1.3f + i * (float)Math.PI)));
            }

            if ((hash >> 16) % HeavyEvery == 0)
            {
                members.Add(new EnemyPackMember(members.Count, EnemyRole.Heavy, 1, default));
            }

            return members;
        }

        private static CombatVector Polar(float radius, float angle)
        {
            return new CombatVector((float)Math.Cos(angle) * radius, (float)Math.Sin(angle) * radius);
        }

        private static uint Hash(int seed, int slotId)
        {
            unchecked
            {
                uint x = ((uint)seed * 2654435761u) ^ ((uint)(slotId + 1) * 40503u * 73856093u);
                x ^= x >> 15;
                x *= 0x2C1B3C6Du;
                x ^= x >> 12;
                x *= 0x297A2D39u;
                x ^= x >> 15;
                return x;
            }
        }
    }
}
