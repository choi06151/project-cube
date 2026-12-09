namespace CUBE.Combat
{
    /// <summary>몸이 아니라 발사체로 때리는 공격. 발사체는 한 번 나가면 쏜 적과 무관하게 날아간다.</summary>
    public interface IProjectileAttack : IEnemyAttack
    {
        /// <summary>적의 중심에서 발사체가 사라지는 곳까지의 거리.</summary>
        float Range { get; }

        /// <summary>고정된 방향으로 발사체 하나를 만든다.</summary>
        Projectile Launch(CombatVector origin, CombatVector direction);
    }
}
