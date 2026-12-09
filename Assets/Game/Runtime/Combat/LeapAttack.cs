using System;

namespace CUBE.Combat
{
    /// <summary>고정한 방향으로 짧게 뛰어드는 공격. 몸이 지나가는 자리가 타격 범위다.</summary>
    public sealed class LeapAttack : IEnemyAttack
    {
        private readonly float _distance;
        private readonly float _apexHeight;
        private readonly float _hitRadius;

        // PROVISIONAL(확정 아님): 거리·시간·높이·몸 반지름은 시험값이다.
        public LeapAttack(
            float triggerRange = 2.2f, float distance = 2.8f, float duration = 0.38f, float apexHeight = 0.8f, float hitRadius = 0.55f)
        {
            TriggerRange = triggerRange;
            Duration = duration;
            _distance = distance;
            _apexHeight = apexHeight;
            _hitRadius = hitRadius;
        }

        public float TriggerRange { get; }

        public float Duration { get; }

        public CombatVector OffsetAt(CombatVector direction, float time) => direction * (_distance * Progress(time));

        public float HeightAt(float time)
        {
            float u = Progress(time);
            return 4f * _apexHeight * u * (1f - u);
        }

        public bool Touches(CombatVector sweepFrom, CombatVector sweepTo, CombatVector direction, CombatVector target, float targetRadius)
        {
            return CombatVector.DistanceToSegment(target, sweepFrom, sweepTo) <= _hitRadius + targetRadius;
        }

        private float Progress(float time) => Duration > 0f ? Math.Max(0f, Math.Min(1f, time / Duration)) : 1f;
    }
}
