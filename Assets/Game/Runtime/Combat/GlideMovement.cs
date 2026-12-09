using System;

namespace CUBE.Combat
{
    /// <summary>뿌리 발로 종종 걷는 이동. 늘 땅에 붙어 있다.</summary>
    public sealed class GlideMovement : IEnemyMovement
    {
        public bool Grounded => true;

        public float Height => 0f;

        public CombatVector Step(CombatVector from, CombatVector goal, float speed, float deltaTime)
        {
            CombatVector toGoal = goal - from;
            return toGoal.Normalized * Math.Min(toGoal.Length, speed * deltaTime);
        }

        public void Reset()
        {
        }
    }
}
