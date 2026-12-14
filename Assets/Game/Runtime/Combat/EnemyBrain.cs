using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 일반 적의 공통 전투 사이클: 대기·배회 → 접근(너무 붙으면 후퇴) → 예고 → 공격 → 회복.
    /// 방향 고정, 피격, 사망, 공격당 단일 타격을 여기서 관리하고 몬스터별 차이는 이동·공격 구현이 갖는다.
    /// </summary>
    public sealed class EnemyBrain
    {
        private const float Epsilon = 0.00001f;

        private readonly IEnemyMovement _movement;
        private readonly IEnemyAttack _attack;
        private readonly CombatVector _home;
        private readonly Random _random;
        private readonly HashSet<int> _hitTargets = new();

        private CombatVector _wanderGoal;
        private bool _hasWanderGoal;
        private float _wanderPause;
        private CombatVector _attackOrigin;
        private CombatVector _sweepFrom;
        private CombatVector _sweepTo;
        private bool _hasSweep;
        private bool _attackFinished;
        private float _retreatTime;
        private readonly Queue<Projectile> _pendingShots = new();
        private int _volleyNext;
        private VolleyToken _volleyToken;

        public EnemyBrain(EnemyStats stats, IEnemyMovement movement, IEnemyAttack attack, CombatVector home, int seed = 0)
        {
            Stats = stats ?? throw new ArgumentNullException(nameof(stats));
            _movement = movement ?? throw new ArgumentNullException(nameof(movement));
            _attack = attack ?? throw new ArgumentNullException(nameof(attack));
            _home = home;
            _random = new Random(seed);
            _wanderPause = stats.WanderPauseSeconds;
            Health = new Health(stats.MaxHealth);
            ShieldLayers = stats.ShieldLayers;
            Position = home;
            Facing = new CombatVector(0f, -1f);
        }

        public EnemyStats Stats { get; }

        /// <summary>피격 넉백·스쿼시. 외형이 <see cref="HitReaction.ScaleY"/>·<see cref="HitReaction.ScaleXZ"/> 를 읽어 그린다.</summary>
        public HitReaction Reaction { get; } = new();

        /// <summary>둔화·비틀거림·고정·젖음 상태.</summary>
        public EnemyStatus Status { get; } = new();

        public Health Health { get; }

        /// <summary>남은 보호막 겹 수. 남아 있는 동안은 피해를 받지 않는다.</summary>
        public int ShieldLayers { get; private set; }

        /// <summary>공격 판정 구간의 길이(초). 외형이 궤적 안의 위치를 알 때 쓴다.</summary>
        public float AttackSeconds => _attack.Duration;

        /// <summary>공격 시작점에서 착지점(발사체면 사라지는 곳)까지의 거리. 예고 표시가 쓴다.</summary>
        public float AttackReach => _attack is IProjectileAttack shooter
            ? shooter.Range
            : _attack.OffsetAt(new CombatVector(1f, 0f), _attack.Duration).Length;

        public EnemyPhase Phase { get; private set; } = EnemyPhase.Wander;

        public CombatVector Position { get; private set; }

        /// <summary>바라보는 방향. 예고부터 회복이 끝날 때까지 <see cref="AttackDirection"/> 과 같다.</summary>
        public CombatVector Facing { get; private set; }

        public CombatVector AttackDirection { get; private set; }

        /// <summary>현재 단계에서 지난 시간(초).</summary>
        public float PhaseTime { get; private set; }

        public float Height { get; private set; }

        /// <summary>방금 몸 공격을 끝까지 했지만 아무도 맞히지 못하고 숨을 고르는 중인가. 탄을 쏘는 적은 해당하지 않는다.</summary>
        public bool JustWhiffed => Phase == EnemyPhase.Recover && _attackFinished && _hitTargets.Count == 0 && !(_attack is IProjectileAttack);

        /// <summary>마지막 <see cref="Tick"/> 에 몸 공격이 지나갔는가. 공격의 마지막 순간은 <see cref="Phase"/> 가 이미 회복이라 단계로는 알 수 없다.</summary>
        public bool IsStriking => _hasSweep;

        /// <summary>방금 달려들다 벽에 박혀 비틀거리는 중인가. 다음 행동을 시작하면 꺼진다.</summary>
        public bool HitWall { get; private set; }

        /// <summary>피격 표시가 남은 시간(초).</summary>
        public float HitFlashRemaining { get; private set; }

        /// <summary>시간을 진행한다. 대상이 없으면(사망 등) null 을 준다.</summary>
        public void Tick(float deltaTime, CombatVector? target)
        {
            _hasSweep = false;
            HitFlashRemaining = Math.Max(0f, HitFlashRemaining - deltaTime);
            if (Phase == EnemyPhase.Dead)
            {
                PhaseTime += deltaTime;
                return;
            }

            Status.Tick(deltaTime);
            int burn = Status.TakeLingeringDamage();
            if (burn > 0 && TakeDamage(burn) && Health.IsDead)
            {
                return;
            }

            // 넉백은 몸 전체를 옮긴다. 도약 중이면 궤적의 시작점도 같이 옮겨, 공격 모양과 끝나는 시점은 그대로다.
            CombatVector pushed = Reaction.Advance(deltaTime);
            Position += pushed;
            _attackOrigin += pushed;

            // 동결도 진행 중이던 공격을 끊는다(비틀거림으로 세지는 않는다).
            if (Status.IsStaggered || Status.IsFrozen)
            {
                if (Phase == EnemyPhase.Telegraph || Phase == EnemyPhase.Attack)
                {
                    Enter(EnemyPhase.Recover);
                    Height = 0f;
                    _movement.Reset();
                }

                return;
            }

            float speedScale = Status.SpeedMultiplier;
            float moveTime = deltaTime * speedScale;
            float remaining = deltaTime;

            // 긴 프레임에서도 다음 단계로 남은 시간을 넘겨 공격 시점이 밀리지 않게 한다. 횟수 상한은 설정값이 0 일 때의 보호다.
            for (int transitions = 0; transitions < 8; transitions++)
            {
                switch (Phase)
                {
                    case EnemyPhase.Wander:
                        if (!Within(target, Stats.DetectRange))
                        {
                            Wander(moveTime);
                            return;
                        }

                        Enter(EnemyPhase.Approach);
                        break;

                    case EnemyPhase.Approach:
                        if (!Within(target, Stats.LoseRange))
                        {
                            Enter(EnemyPhase.Wander);
                            break;
                        }

                        if (!CanTelegraph(target.Value))
                        {
                            Approach(target.Value, moveTime);
                            remaining = 0f;
                            if (!CanTelegraph(target.Value))
                            {
                                return;
                            }
                        }

                        // 지금 위치를 보고 시작하는 예고라 지난 프레임 시간을 넘기지 않는다(플레이어가 볼 예고가 짧아진다).
                        remaining = 0f;
                        BeginTelegraph(target.Value);
                        break;

                    case EnemyPhase.Telegraph:
                        if (!Advance(Stats.TelegraphSeconds, ref remaining, out _))
                        {
                            return;
                        }

                        BeginAttack();
                        break;

                    case EnemyPhase.Attack:
                        bool finished = Advance(_attack.Duration, ref remaining, out float time);
                        MoveAlongAttack(time);
                        if (!finished)
                        {
                            return;
                        }

                        Height = 0f;
                        _attackFinished = true;
                        Enter(EnemyPhase.Recover);
                        break;

                    case EnemyPhase.Recover:
                        if (!Advance(Stats.RecoverSeconds, ref remaining, out _))
                        {
                            return;
                        }

                        if (!Within(target, Stats.LoseRange))
                        {
                            Enter(EnemyPhase.Wander);
                        }
                        else if (Within(target, _attack.TriggerRange) && !ShouldRetreat(target.Value))
                        {
                            BeginTelegraph(target.Value);
                        }
                        else
                        {
                            Enter(EnemyPhase.Approach);
                        }

                        break;
                }
            }
        }

        /// <summary>외부 힘(밀려남·끌림)으로 적의 위치를 즉시 이동시킨다.</summary>
        public void ApplyPush(CombatVector offset)
        {
            if (Phase == EnemyPhase.Dead)
            {
                return;
            }

            Position += offset;
            _attackOrigin += offset;
        }

        /// <summary>다가가는 중이면 <paramref name="destination"/> 으로 즉시 옮긴다(그림자 변이). 예고·공격·회복 중이거나 죽었으면 옮기지 않는다.</summary>
        public bool TryBlink(CombatVector destination)
        {
            if (Phase != EnemyPhase.Approach)
            {
                return false;
            }

            Position = destination;
            return true;
        }

        /// <summary>벽에 막혀 <paramref name="position"/> 에서 멈췄다. 배회 중이면 벽 너머의 목적지를 버리고 잠시 뒤 새로 고른다.</summary>
        public void StopAtWall(CombatVector position)
        {
            Position = position;

            // 달려들다 박으면 공격이 거기서 끝나고 한참 비틀거린다(돌격의 빈틈).
            if (Phase == EnemyPhase.Attack && Stats.WallStunSeconds > 0f && !(_attack is IProjectileAttack))
            {
                Height = 0f;
                _hasSweep = false;
                _attackFinished = true;
                Enter(EnemyPhase.Recover);
                HitWall = true;
                Status.ApplyStagger(Stats.WallStunSeconds);
                return;
            }

            if (Phase == EnemyPhase.Wander && _hasWanderGoal)
            {
                _hasWanderGoal = false;
                _wanderPause = Stats.WanderPauseSeconds;
            }
        }

        /// <summary>달아난다(모닥불 점화). 하던 예고·공격을 버리고 목표 쪽으로 speed 로 곧장 움직인다. 죽었으면 그대로.</summary>
        public void RunToward(CombatVector target, float speed, float deltaTime)
        {
            if (Phase == EnemyPhase.Dead)
            {
                return;
            }

            if (Phase != EnemyPhase.Wander)
            {
                Height = 0f;
                _hasSweep = false;
                _movement.Reset();
                Enter(EnemyPhase.Wander);
            }

            _hasWanderGoal = false;
            CombatVector toTarget = target - Position;
            float distance = toTarget.Length;
            if (distance <= Epsilon)
            {
                return;
            }

            Facing = toTarget.Normalized;
            float step = Math.Min(distance, Math.Max(0f, speed) * deltaTime);
            Position += Facing * step;
        }

        /// <summary>이번 공격에서 발사한 것을 하나씩 넘겨준다. 여러 발을 쏘는 적이 있으므로 false 가 나올 때까지 부른다.</summary>
        public bool TryTakeShot(out Projectile shot)
        {
            if (_pendingShots.Count == 0)
            {
                shot = null;
                return false;
            }

            shot = _pendingShots.Dequeue();
            return true;
        }

        /// <summary>시험 장면 바닥 밖으로 나가지 않게 한다.</summary>
        public void Confine(float halfExtent)
        {
            Position = new CombatVector(
                Math.Max(-halfExtent, Math.Min(halfExtent, Position.X)),
                Math.Max(-halfExtent, Math.Min(halfExtent, Position.Z)));
        }

        /// <summary>가운데가 <paramref name="center"/> 인 한 변 2×<paramref name="halfExtent"/> 정사각형 밖으로 나가지 않게 한다.</summary>
        public void Confine(CombatVector center, float halfExtent)
        {
            Position = new CombatVector(
                Math.Max(center.X - halfExtent, Math.Min(center.X + halfExtent, Position.X)),
                Math.Max(center.Z - halfExtent, Math.Min(center.Z + halfExtent, Position.Z)));
        }

        /// <summary>
        /// 피해를 적용했으면 true. 살아 있으면 단계·방향·타이밍을 바꾸지 않는다.
        /// <paramref name="attacker"/> 를 주면 그 반대쪽으로 밀리고 찌그러진다(<see cref="Reaction"/>). 치명타는 제자리에서 부서진다.
        /// </summary>
        public bool TakeDamage(int amount, CombatVector? attacker = null)
        {
            if (ShieldLayers > 0 && amount > 0 && Phase != EnemyPhase.Dead)
            {
                // 보호막이 한 번을 통째로 막고 깨진다. 막았다는 것은 피격 표시로 보인다.
                ShieldLayers--;
                HitFlashRemaining = Stats.HitFlashSeconds;
                return false;
            }

            if (!Health.TryDamage(amount))
            {
                return false;
            }

            HitFlashRemaining = Stats.HitFlashSeconds;
            if (Health.IsDead)
            {
                Enter(EnemyPhase.Dead);
                _hasSweep = false;
                Height = 0f;
                _movement.Reset();
                Reaction.Clear();
            }
            else if (attacker.HasValue)
            {
                Reaction.Trigger(
                    Position - attacker.Value, Stats.KnockbackDistance, Stats.KnockbackSeconds,
                    Stats.SquashAmount, Stats.SquashSeconds);
            }

            return true;
        }

        /// <summary>이번 <see cref="Tick"/> 의 공격 판정이 대상에 처음 닿았으면 true. 같은 공격은 같은 대상에 한 번만 true.</summary>
        public bool TryHit(int targetId, CombatVector targetPosition, float targetRadius)
        {
            if (!_hasSweep || _hitTargets.Contains(targetId)
                || !_attack.Touches(_sweepFrom, _sweepTo, AttackDirection, targetPosition, targetRadius))
            {
                return false;
            }

            _hitTargets.Add(targetId);
            return true;
        }

        private bool Within(CombatVector? target, float range)
        {
            return target.HasValue && (target.Value - Position).Length <= range;
        }

        private bool CanTelegraph(CombatVector target)
        {
            return _movement.Grounded && (target - Position).Length <= _attack.TriggerRange && !ShouldRetreat(target);
        }

        // 계속 쫓기면 영영 쏘지 못하므로 후퇴 시간에 상한을 둔다. 상한은 다음 예고를 시작할 때 다시 찬다.
        private bool ShouldRetreat(CombatVector target)
        {
            return (target - Position).Length < Stats.RetreatDistance && _retreatTime < Stats.MaxRetreatSeconds - Epsilon;
        }

        private void Enter(EnemyPhase phase)
        {
            Phase = phase;
            PhaseTime = 0f;
            if (phase != EnemyPhase.Recover)
            {
                HitWall = false;
            }

            // 공격이 끊기면(비틀거림·사망) 아직 쏘지 않은 탄은 나가지 않는다.
            if (phase != EnemyPhase.Attack)
            {
                _volleyNext = int.MaxValue;
            }

            if (phase == EnemyPhase.Wander || phase == EnemyPhase.Telegraph)
            {
                _retreatTime = 0f;
            }
        }

        // 시간제 단계를 진행한다. time 은 단계 안의 경과 시간(단계 길이를 넘지 않음), 단계가 끝났으면 true.
        private bool Advance(float duration, ref float remaining, out float time)
        {
            float used = Math.Min(remaining, Math.Max(0f, duration - PhaseTime));
            PhaseTime += used;
            remaining -= used;
            time = PhaseTime;
            return PhaseTime >= duration - Epsilon;
        }

        private void Wander(float deltaTime)
        {
            PhaseTime += deltaTime;
            if (!_hasWanderGoal)
            {
                _wanderPause -= deltaTime;
                if (_wanderPause > 0f)
                {
                    return;
                }

                double angle = _random.NextDouble() * Math.PI * 2.0;
                float radius = Stats.WanderRadius * (float)Math.Sqrt(_random.NextDouble());
                _wanderGoal = _home + new CombatVector((float)Math.Cos(angle), (float)Math.Sin(angle)) * radius;
                _hasWanderGoal = true;
            }

            CombatVector toGoal = _wanderGoal - Position;
            if (toGoal.Length > 0.05f)
            {
                Facing = toGoal.Normalized;
            }

            Position += _movement.Step(Position, _wanderGoal, Stats.WanderSpeed, deltaTime);
            Height = _movement.Height;
            if ((_wanderGoal - Position).Length <= 0.05f && _movement.Grounded)
            {
                _hasWanderGoal = false;
                _wanderPause = Stats.WanderPauseSeconds;
            }
        }

        private void Approach(CombatVector target, float deltaTime)
        {
            PhaseTime += deltaTime;
            CombatVector toTarget = target - Position;
            Facing = toTarget.Length > Epsilon ? toTarget.Normalized : Facing;
            CombatVector goal = toTarget.Length > Stats.StopDistance ? target - Facing * Stats.StopDistance : Position;
            if (ShouldRetreat(target))
            {
                _retreatTime += deltaTime;
                goal = target - Facing * Math.Max(Stats.StopDistance, Stats.RetreatDistance);
            }

            Position += _movement.Step(Position, goal, Stats.ApproachSpeed, deltaTime);
            Height = _movement.Height;
        }

        private void BeginTelegraph(CombatVector target)
        {
            CombatVector direction = (target - Position).Normalized;
            AttackDirection = direction.Length > 0f ? direction : Facing;
            Facing = AttackDirection;
            _movement.Reset();
            _hasWanderGoal = false;
            _attackFinished = false;
            Height = 0f;
            Enter(EnemyPhase.Telegraph);
        }

        private void BeginAttack()
        {
            _attackOrigin = Position;
            _hitTargets.Clear();
            _hasSweep = false;
            Enter(EnemyPhase.Attack);
            _volleyNext = 0;
            _volleyToken = new VolleyToken();
            if (_attack is IProjectileAttack shooter && !(_attack is IVolleyAttack))
            {
                _pendingShots.Enqueue(shooter.Launch(Position, AttackDirection));
            }
        }

        private void MoveAlongAttack(float time)
        {
            if (!_hasSweep)
            {
                _sweepFrom = Position;
                _hasSweep = true;
            }

            Position = _attackOrigin + _attack.OffsetAt(AttackDirection, time);
            Height = _attack.HeightAt(time);
            _sweepTo = Position;
            if (_attack is IVolleyAttack volley)
            {
                while (_volleyNext < volley.ShotCount && time >= volley.ShotTimeOf(_volleyNext) - Epsilon)
                {
                    Projectile shot = volley.Launch(Position, volley.DirectionOf(_volleyNext, AttackDirection));
                    shot.JoinVolley(_volleyToken);
                    _pendingShots.Enqueue(shot);
                    _volleyNext++;
                }
            }
        }
    }
}
