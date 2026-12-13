using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>환각에 빠진 적이 누구를 노리는가(docs/design/주무기-도감-개편.md 환각 피리).</summary>
    public static class EnemyInfighting
    {
        /// <summary>자기 자신을 뺀 가장 가까운 적의 자리. <paramref name="range"/> 안에 없으면 null.</summary>
        public static CombatVector? TargetFor(int selfId, CombatVector self, IEnumerable<(int Id, CombatVector Position)> others, float range)
        {
            CombatVector? nearest = null;
            float best = range;
            foreach ((int id, CombatVector position) in others)
            {
                float distance = (position - self).Length;
                if (id != selfId && distance <= best)
                {
                    best = distance;
                    nearest = position;
                }
            }

            return nearest;
        }
    }
}
