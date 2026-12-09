namespace CUBE.Combat
{
    /// <summary>몬스터별 공격의 궤적과 범위. 방향 고정·타격 횟수는 <see cref="EnemyBrain"/> 이 관리한다.</summary>
    public interface IEnemyAttack
    {
        /// <summary>대상이 이 거리 안이면 공격을 예고한다.</summary>
        float TriggerRange { get; }

        /// <summary>판정이 있는 구간의 길이(초).</summary>
        float Duration { get; }

        /// <summary>공격 시작점에서의 변위. <paramref name="direction"/> 은 고정된 공격 방향이다.</summary>
        CombatVector OffsetAt(CombatVector direction, float time);

        /// <summary>지면 위 높이.</summary>
        float HeightAt(float time);

        /// <summary>이번에 몸이 지나간 구간이 대상(원)에 닿는가.</summary>
        bool Touches(CombatVector sweepFrom, CombatVector sweepTo, CombatVector direction, CombatVector target, float targetRadius);
    }
}
