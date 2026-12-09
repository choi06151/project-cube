using CUBE.Combat;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>평원 슬라임: 폴짝 뛰며 접근하고, 고정한 방향으로 짧게 뛰어든다.</summary>
    public sealed class SlimeActor : EnemyActor
    {
        // PROVISIONAL(확정 아님): 아래 수치는 모두 시험값이다. 바꾼 뒤 R 로 다시 시작하면 반영된다.
        [Header("체력·이동")]
        [SerializeField] private int _maxHealth = 5;
        [SerializeField] private float _wanderSpeed = 0.8f;
        [SerializeField] private float _approachSpeed = 2.4f;
        [SerializeField] private float _bodyRadius = 0.55f;
        [SerializeField] private float _stopDistance = 1.6f;

        [Header("감지")]
        [SerializeField] private float _detectRange = 4f;
        [SerializeField] private float _loseRange = 6.5f;

        [Header("도약 공격")]
        [SerializeField] private float _triggerRange = 2.2f;
        [SerializeField] private float _telegraphSeconds = 0.7f;
        [SerializeField] private float _leapDistance = 2.8f;
        [SerializeField] private float _leapSeconds = 0.38f;
        [SerializeField] private float _leapHeight = 0.8f;
        [SerializeField] private float _recoverSeconds = 1.1f;

        public override float BodyRadius => _bodyRadius;

        protected override EnemyStats CreateStats()
        {
            return new EnemyStats
            {
                MaxHealth = _maxHealth,
                WanderSpeed = _wanderSpeed,
                ApproachSpeed = _approachSpeed,
                StopDistance = _stopDistance,
                DetectRange = _detectRange,
                LoseRange = _loseRange,
                TelegraphSeconds = _telegraphSeconds,
                RecoverSeconds = _recoverSeconds,
            };
        }

        protected override IEnemyMovement CreateMovement() => new HopMovement();

        protected override IEnemyAttack CreateAttack()
        {
            return new LeapAttack(_triggerRange, _leapDistance, _leapSeconds, _leapHeight, _bodyRadius);
        }
    }
}
