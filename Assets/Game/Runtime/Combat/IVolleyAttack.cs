namespace CUBE.Combat
{
    /// <summary>한 번의 공격에 탄을 여러 발 쏘는 공격. 몇 번째 탄이 언제 어느 쪽으로 나가는지만 정한다.</summary>
    public interface IVolleyAttack : IProjectileAttack
    {
        int ShotCount { get; }

        /// <summary>공격을 시작한 뒤 <paramref name="index"/> 번째 탄이 나가는 시각(초).</summary>
        float ShotTimeOf(int index);

        /// <summary><paramref name="locked"/> 는 예고 때 고정한 방향이다.</summary>
        CombatVector DirectionOf(int index, CombatVector locked);
    }
}
