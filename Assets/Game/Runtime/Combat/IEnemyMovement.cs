namespace CUBE.Combat
{
    /// <summary>몬스터별 이동 방식(접근·배회 공통). 단계 전환은 <see cref="EnemyBrain"/> 이 정한다.</summary>
    public interface IEnemyMovement
    {
        /// <summary>발이 땅에 있는가. 공격 예고는 땅에 있을 때만 시작한다.</summary>
        bool Grounded { get; }

        /// <summary>지면 위 높이(외형용).</summary>
        float Height { get; }

        /// <summary>목표를 향해 한 프레임 움직인 변위를 돌려준다. 목표를 지나치지 않는다.</summary>
        CombatVector Step(CombatVector from, CombatVector goal, float speed, float deltaTime);

        /// <summary>이동 도중의 상태를 버리고 땅에 선다.</summary>
        void Reset();
    }
}
