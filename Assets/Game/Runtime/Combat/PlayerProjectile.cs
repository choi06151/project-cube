using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 플레이어가 던진 주무기·파편 투사체 계산.
    /// 직선 비행, 도탄(벽 반사), 관통, 회수(감긴 줄돌 왕복), 바람 휨을 엔진 무관 순수 로직으로 처리한다.
    /// </summary>
    public sealed class PlayerProjectile
    {
        private const float DefaultRadius = 0.25f;
        private readonly HashSet<int> _hitTargets = new();
        private float _hoverRemaining;

        public PlayerProjectile(
            Weapon weapon,
            CombatVector origin,
            CombatVector direction,
            int damage,
            int extraBounces = 0,
            int extraPierces = 0,
            int throwGeneration = 0,
            bool isShard = false,
            float overrideRange = 0f,
            float overrideSpeed = 0f)
        {
            Weapon = weapon ?? throw new ArgumentNullException(nameof(weapon));
            Position = origin;
            Origin = origin;
            Direction = direction.Normalized;
            if (Direction.Length < 0.0001f)
            {
                Direction = new CombatVector(0f, -1f);
            }

            Damage = Math.Max(1, damage);
            Speed = overrideSpeed > 0f ? overrideSpeed : weapon.ThrowSpeed;
            MaxRange = overrideRange > 0f ? overrideRange : weapon.Range;
            RemainingBounces = Math.Max(0, weapon.InnateBounces + extraBounces);
            RemainingPierces = Math.Max(0, extraPierces);
            ThrowGeneration = throwGeneration;
            IsShard = isShard;
            Radius = isShard ? 0.16f : DefaultRadius;
            Alive = true;
            if (weapon.EffectKind == WeaponEffectKind.HoverReturn && !isShard)
            {
                _hoverRemaining = weapon.EffectStrength;
            }
        }

        public Weapon Weapon { get; }

        /// <summary>던진 자리.</summary>
        public CombatVector Origin { get; }

        public CombatVector Position { get; private set; }

        public CombatVector Direction { get; private set; }

        public int Damage { get; }

        public float Speed { get; }

        public float MaxRange { get; }

        public float Traveled { get; private set; }

        /// <summary>맞는 폭(m). 날아가며 벌어지는 그물은 도중에 커진다.</summary>
        public float Radius { get; internal set; }

        public int RemainingBounces { get; private set; }

        /// <summary>지금까지 벽에서 튕긴 횟수.</summary>
        public int BouncesUsed { get; private set; }

        public int RemainingPierces { get; private set; }

        /// <summary>지금까지 대상을 뚫고 지나간 횟수.</summary>
        public int PiercesUsed { get; private set; }

        /// <summary>지금까지 맞힌 대상 수(뚫은 것과 멈춘 것 모두).</summary>
        public int HitCount { get; private set; }

        public int ThrowGeneration { get; }

        public bool IsShard { get; }

        public bool Returning { get; private set; }

        public bool ReturnedToOwner { get; private set; }

        public bool Alive { get; private set; }

        /// <summary>던질 때 무기의 진화·각성 단계. 바뀐 던지기는 <see cref="WeaponArts"/> 가 이 값을 본다.</summary>
        public WeaponStage Stage { get; private set; }

        /// <summary>회수형이 아니어도 끝(튐을 다 쓴 뒤)에서 손으로 돌아온다(진화한 물 단지·양철 원반).</summary>
        public bool ReturnsHome { get; private set; }

        // 회수형처럼 오가는 무기인가. 파편은 돌아오지 않는다.
        private bool ComesBack => !IsShard && (Weapon.ConsumeKind == WeaponConsumeKind.Returnable || ReturnsHome);

        /// <summary>회수형이지만 벽에서 튐을 다 쓴 뒤에 돌아온다(얼음 고리).</summary>
        public bool BouncesBeforeReturning { get; private set; }

        /// <summary>벽에 닿으면 바로 돌아오지 않고 먼저 튀게 한다.</summary>
        public void BounceBeforeReturning()
        {
            BouncesBeforeReturning = true;
        }

        /// <summary>던질 때 단계와 돌아오는지를 정한다.</summary>
        public void SetStage(WeaponStage stage, bool returnsHome)
        {
            Stage = stage;
            ReturnsHome = returnsHome;
        }

        /// <summary>한 프레임 이동한다. 회수형 무기는 최대 사거리 도달 후 <paramref name="ownerPosition"/> 으로 되돌아온다.</summary>
        public void Tick(float deltaTime, CombatVector ownerPosition, CombatVector windDrift = default)
        {
            if (!Alive || deltaTime <= 0f)
            {
                return;
            }

            if (Returning)
            {
                CombatVector toOwner = ownerPosition - Position;
                float step = Speed * 1.25f * deltaTime;
                if (toOwner.Length <= step + 0.35f)
                {
                    Position = ownerPosition;
                    ReturnedToOwner = true;
                    Alive = false;
                    return;
                }

                Direction = toOwner.Normalized;
                Position += Direction * step;
                return;
            }

            if (windDrift.Length > 0.0001f)
            {
                Direction = (Direction + (windDrift * deltaTime)).Normalized;
            }

            float move = Speed * deltaTime;
            Position += Direction * move;
            Traveled += move;
            if (Traveled >= MaxRange)
            {
                if (ComesBack)
                {
                    if (_hoverRemaining > 0f)
                    {
                        // 일식환은 끝에서 제자리에 머문 뒤에야 돌아온다.
                        Position -= Direction * Math.Min(move, Traveled - MaxRange);
                        Traveled = MaxRange;
                        _hoverRemaining -= deltaTime;
                        return;
                    }

                    Returning = true;
                    _hitTargets.Clear();
                }
                else
                {
                    Alive = false;
                }
            }
        }

        /// <summary>남은 사거리를 줄이거나(양수) 늘린다(음수). 비탈을 구르는 수레날이 쓴다.</summary>
        public void Spend(float distance)
        {
            Traveled = Math.Max(0f, Traveled + distance);
        }

        /// <summary>벽에 닿았다. 회수형은 거기서 돌아서고, 도탄이 남았으면 튕기고, 아니면 멈춘다.</summary>
        /// <param name="contact">벽 바로 앞 자리.</param>
        /// <returns>튕겨서 계속 날아가면 true.</returns>
        public bool HitWall(CombatVector contact, CombatVector surfaceNormal)
        {
            Position = contact;

            // 회수형은 벽에서 바로 돌아온다. 돌아오는 원반은 튐을 다 쓴 뒤에 돌아온다.
            if (ComesBack && ((Weapon.ConsumeKind == WeaponConsumeKind.Returnable && !BouncesBeforeReturning) || RemainingBounces <= 0))
            {
                Traveled = Math.Max(Traveled, MaxRange);
                return false;
            }

            return TryBounce(surfaceNormal);
        }

        /// <summary>이 대상은 맞히지 않는다(파편이 방금 맞은 적에게서 튀어나올 때).</summary>
        public void Ignore(int targetId)
        {
            _hitTargets.Add(targetId);
        }

        /// <summary>이번에 이미 맞힌(또는 무시하는) 대상인가.</summary>
        public bool HasHit(int targetId) => _hitTargets.Contains(targetId);

        /// <summary>벽/지형에 부딪혔을 때 도탄 가능하면 방향을 반사하고 true.</summary>
        public bool TryBounce(CombatVector surfaceNormal)
        {
            if (!Alive || RemainingBounces <= 0)
            {
                Alive = false;
                return false;
            }

            CombatVector n = surfaceNormal.Normalized;
            if (n.Length < 0.0001f)
            {
                n = Direction * -1f;
            }

            float dot = (Direction.X * n.X) + (Direction.Z * n.Z);
            Direction = new CombatVector(Direction.X - (2f * dot * n.X), Direction.Z - (2f * dot * n.Z)).Normalized;
            RemainingBounces--;
            BouncesUsed++;
            return true;
        }

        /// <summary>대상과 닿았을 때 중복 타격을 막고 관통 횟수를 처리한다.</summary>
        public bool TryRegisterTargetHit(int targetId)
        {
            if (!Alive || !_hitTargets.Add(targetId))
            {
                return false;
            }

            HitCount++;
            if (ComesBack)
            {
                // 일식환은 오가는 길 모두 뚫고 지나간다.
                Returning |= Weapon.EffectKind != WeaponEffectKind.HoverReturn;
                return true;
            }

            if (RemainingPierces > 0)
            {
                RemainingPierces--;
                PiercesUsed++;
                return true;
            }

            Alive = false;
            return true;
        }

        /// <summary>날아가던 방향을 튼다.</summary>
        public void Turn(CombatVector direction)
        {
            CombatVector turned = direction.Normalized;
            if (turned.Length > 0.0001f)
            {
                Direction = turned;
            }
        }

        /// <summary>외부에서 즉시 소멸시킨다.</summary>
        public void Kill()
        {
            Alive = false;
        }
    }
}
