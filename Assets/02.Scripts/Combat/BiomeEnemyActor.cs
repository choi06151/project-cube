using CUBE.Combat;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>군계 일반 적 한 종. 수치와 공격 방식은 <see cref="BiomeEnemySpec"/> 이 정하고, 이동·공격 규칙은 기존 것을 재사용한다.</summary>
    public sealed class BiomeEnemyActor : EnemyActor
    {
        private BiomeEnemySpec _spec;

        public override float BodyRadius => _spec.BodyRadius;

        public string DisplayName => _spec.Name;

        /// <summary><see cref="EnemyActor.Respawn"/> 전에 불러 종을 정한다.</summary>
        public void Apply(BiomeEnemySpec spec)
        {
            _spec = spec;
        }

        protected override EnemyStats CreateStats()
        {
            return new EnemyStats
            {
                MaxHealth = _spec.MaxHealth,
                ApproachSpeed = _spec.ApproachSpeed,
                WanderSpeed = _spec.ApproachSpeed * 0.35f,
                StopDistance = _spec.StopDistance,
                RetreatDistance = _spec.RetreatDistance,
                DetectRange = _spec.Ranged ? 6f : 5f,
                LoseRange = _spec.Ranged ? 8.5f : 7.5f,
                TelegraphSeconds = _spec.Telegraph,
                RecoverSeconds = _spec.Recover,
            };
        }

        protected override IEnemyMovement CreateMovement()
        {
            return _spec.Move == BiomeEnemyMove.Hop ? new HopMovement() : new GlideMovement();
        }

        protected override IEnemyAttack CreateAttack()
        {
            return _spec.Ranged ? new SeedShot(4.5f, 7f, 6.5f, 0.2f, 0.25f) : _spec.Leap;
        }
    }
}
