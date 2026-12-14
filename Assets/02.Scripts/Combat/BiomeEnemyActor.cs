using CUBE.Combat;

namespace CUBE.CombatView
{
    /// <summary>군계 일반 적 한 종. 수치·이동·공격은 <see cref="EnemyKind"/> 이 정하고 변이가 그 위에 덧씌워진다.</summary>
    public sealed class BiomeEnemyActor : EnemyActor
    {
        private EnemyKind _kind;
        private EnemyMutationSet _mutations;
        private CombatStatScale _difficulty = CombatStatScale.Identity;

        public override float BodyRadius => _kind.BodyRadius * EnemyMutations.SizeScale(_mutations);

        public string DisplayName => _mutations.Label(_kind.Name);

        public EnemyMutationSet Mutations => _mutations;

        /// <summary><see cref="EnemyActor.Respawn"/> 전에 불러 종과 변이를 정한다.</summary>
        public void Apply(EnemyKind kind, EnemyMutationSet mutations = default)
        {
            _kind = kind;
            _mutations = mutations;
        }

        /// <summary><see cref="EnemyActor.Respawn"/> 전에 불러 혼합도 난이도 배율(최대 체력·공격력)을 정한다.</summary>
        public void ApplyDifficulty(CombatStatScale difficulty)
        {
            _difficulty = difficulty;
        }

        protected override EnemyStats CreateStats()
        {
            EnemyStats stats = _kind.CreateStats();
            EnemyMutations.Apply(stats, _mutations);
            _difficulty.ApplyTo(stats);
            return stats;
        }

        protected override IEnemyMovement CreateMovement() => _kind.CreateMovement();

        protected override IEnemyAttack CreateAttack() => _kind.CreateAttack();
    }
}
