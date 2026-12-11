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
        }

        public Weapon Weapon { get; }

        public CombatVector Position { get; private set; }

        public CombatVector Direction { get; private set; }

        public int Damage { get; }

        public float Speed { get; }

        public float MaxRange { get; }

        public float Traveled { get; private set; }

        public float Radius { get; }

        public int RemainingBounces { get; private set; }

        public int RemainingPierces { get; private set; }

        /// <summary>지금까지 대상을 뚫고 지나간 횟수.</summary>
        public int PiercesUsed { get; private set; }

        public int ThrowGeneration { get; }

        public bool IsShard { get; }

        public bool Returning { get; private set; }

        public bool ReturnedToOwner { get; private set; }

        public bool Alive { get; private set; }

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
                if (Weapon.ConsumeKind == WeaponConsumeKind.Returnable && !IsShard)
                {
                    Returning = true;
                    _hitTargets.Clear();
                }
                else
                {
                    Alive = false;
                }
            }
        }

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
            return true;
        }

        /// <summary>대상과 닿았을 때 중복 타격을 막고 관통 횟수를 처리한다.</summary>
        public bool TryRegisterTargetHit(int targetId)
        {
            if (!Alive || !_hitTargets.Add(targetId))
            {
                return false;
            }

            if (Weapon.ConsumeKind == WeaponConsumeKind.Returnable && !IsShard)
            {
                Returning = true;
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

        /// <summary>외부에서 즉시 소멸시킨다.</summary>
        public void Kill()
        {
            Alive = false;
        }
    }
}
