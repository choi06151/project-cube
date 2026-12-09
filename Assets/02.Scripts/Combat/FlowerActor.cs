using CUBE.Combat;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>평원 씨앗꽃: 거리를 두고, 너무 붙으면 잠깐 물러나며, 고정한 방향으로 씨앗을 뱉는다.</summary>
    public sealed class FlowerActor : EnemyActor
    {
        // PROVISIONAL(확정 아님): 아래 수치는 모두 시험값이다. 바꾼 뒤 R 로 다시 시작하면 반영된다.
        [Header("체력·이동")]
        [SerializeField] private int _maxHealth = 3;
        [SerializeField] private float _wanderSpeed = 0.5f;
        [SerializeField] private float _approachSpeed = 1.8f;
        [SerializeField] private float _bodyRadius = 0.4f;
        [SerializeField] private float _stopDistance = 3.5f;
        [SerializeField] private float _retreatDistance = 2.2f;
        [SerializeField] private float _maxRetreatSeconds = 0.8f;

        [Header("감지")]
        [SerializeField] private float _detectRange = 6f;
        [SerializeField] private float _loseRange = 8.5f;

        [Header("씨앗 공격")]
        [SerializeField] private float _triggerRange = 4.5f;
        [SerializeField] private float _telegraphSeconds = 0.8f;
        [SerializeField] private float _seedSpeed = 7f;
        [SerializeField] private float _seedRange = 6.5f;
        [SerializeField] private float _seedRadius = 0.2f;
        [SerializeField] private float _spitSeconds = 0.25f;
        [SerializeField] private float _recoverSeconds = 1.4f;

        public override float BodyRadius => _bodyRadius;

        protected override EnemyStats CreateStats()
        {
            return new EnemyStats
            {
                MaxHealth = _maxHealth,
                WanderSpeed = _wanderSpeed,
                ApproachSpeed = _approachSpeed,
                StopDistance = _stopDistance,
                RetreatDistance = _retreatDistance,
                MaxRetreatSeconds = _maxRetreatSeconds,
                DetectRange = _detectRange,
                LoseRange = _loseRange,
                TelegraphSeconds = _telegraphSeconds,
                RecoverSeconds = _recoverSeconds,
            };
        }

        protected override IEnemyMovement CreateMovement() => new GlideMovement();

        protected override IEnemyAttack CreateAttack()
        {
            return new SeedShot(_triggerRange, _seedSpeed, _seedRange, _seedRadius, _spitSeconds);
        }
    }
}
