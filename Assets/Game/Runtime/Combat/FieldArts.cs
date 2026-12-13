using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 땅과 적에게 무언가를 남기는 효과의 공통 바탕: 구역·예약된 동작·미끼와, 범위 찾기·밀기 도구.
    /// 무기(<see cref="WeaponArts"/>)와 누적 아이템(<see cref="ItemArts"/>)이 같은 벽·턱 판정을 쓰게 한다.
    /// </summary>
    public abstract class FieldArts
    {
        // PROVISIONAL(확정 아님): 한 걸음 사이에 땅이 이만큼 솟으면 벽, 꺼지면 턱이다.
        private const float WallRise = 0.75f;
        protected const float PushStep = 0.2f;

        protected readonly IWeaponField _field;
        protected readonly List<WeaponZone> _zones = new();
        private readonly List<(float Time, Action Run)> _pending = new();
        protected float _time;

        // 이번 Tick 의 프레임 시간. 구역 효과가 시간에 비례해 끌 때 쓴다.
        protected float _deltaTime;

        protected FieldArts(IWeaponField field)
        {
            _field = field ?? throw new ArgumentNullException(nameof(field));
        }

        /// <summary>지금 땅·적에게 남아 있는 것. 화면이 읽어 그린다.</summary>
        public IReadOnlyList<WeaponZone> Zones => _zones;

        /// <summary>늦게 들어갈 타격이 아직 남아 있는가.</summary>
        public bool IsBusy => _pending.Count > 0;

        /// <summary>남은 시간을 줄이고, 예약된 타격과 구역 효과를 진행한다.</summary>
        public void Tick(float deltaTime, CombatVector owner)
        {
            _time += deltaTime;
            _deltaTime = deltaTime;
            for (int i = 0; i < _pending.Count; i++)
            {
                if (_pending[i].Time > _time)
                {
                    continue;
                }

                Action run = _pending[i].Run;
                _pending.RemoveAt(i--);
                run();
            }

            for (int i = _zones.Count - 1; i >= 0; i--)
            {
                if (i >= _zones.Count)
                {
                    // 앞선 구역의 효과가 다른 구역까지 치웠다.
                    continue;
                }

                WeaponZone zone = _zones[i];
                zone.Remaining -= deltaTime;
                if (zone.Remaining <= 0f || !TickZone(zone, owner))
                {
                    _zones.Remove(zone);
                }
            }
        }

        /// <summary>그 자리의 적이 플레이어 대신 바라볼 미끼. 없으면 null.</summary>
        public CombatVector? LureFor(CombatVector position)
        {
            CombatVector? best = null;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < _zones.Count; i++)
            {
                float distance = (_zones[i].Position - position).Length;
                if (_zones[i].LureRadius > 0f && distance <= _zones[i].LureRadius && distance < bestDistance)
                {
                    best = _zones[i].Position;
                    bestDistance = distance;
                }
            }

            return best;
        }

        /// <summary>두 자리 사이에 둘 중 높은 쪽보다 더 솟은 벽이 있어 몸이 닿는 공격이 막히는가.</summary>
        public bool IsWalledOff(CombatVector from, CombatVector to)
        {
            CombatVector delta = to - from;
            float top = Math.Max(_field.HeightAt(from), _field.HeightAt(to)) + WallRise;
            int steps = 1 + (int)(delta.Length / PushStep);
            for (int i = 1; i < steps; i++)
            {
                if (_field.HeightAt(from + (delta * (i / (float)steps))) > top)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>새 판·장소 이동: 남은 것을 모두 지운다.</summary>
        public virtual void Clear()
        {
            _zones.Clear();
            _pending.Clear();
        }

        /// <summary>구역의 매 프레임 효과. false 면 시간이 남아도 사라진다.</summary>
        protected abstract bool TickZone(WeaponZone zone, CombatVector owner);

        protected WeaponZone AddZone(WeaponZoneKind kind, Weapon weapon, CombatVector position, float radius, float duration)
        {
            var zone = new WeaponZone(kind, weapon, position, radius, duration);
            _zones.Add(zone);
            return zone;
        }

        protected WeaponZone Find(WeaponZoneKind kind) => _zones.Find(zone => zone.Kind == kind);

        protected void After(float seconds, Action run) => _pending.Add((_time + seconds, run));

        protected bool TryFind(int targetId, out WeaponTarget found)
        {
            foreach (WeaponTarget target in _field.Targets)
            {
                if (target.Id == targetId && !target.Brain.Health.IsDead)
                {
                    found = target;
                    return true;
                }
            }

            found = default;
            return false;
        }

        protected List<WeaponTarget> Where(Predicate<WeaponTarget> match)
        {
            var found = new List<WeaponTarget>();
            foreach (WeaponTarget target in _field.Targets)
            {
                if (!target.Brain.Health.IsDead && match(target))
                {
                    found.Add(target);
                }
            }

            return found;
        }

        protected List<WeaponTarget> Around(CombatVector center, float radius)
        {
            return Where(target => (target.Brain.Position - center).Length <= radius + target.Radius);
        }

        protected List<WeaponTarget> Along(CombatVector from, CombatVector to, float halfWidth)
        {
            return Where(target => CombatVector.DistanceToSegment(target.Brain.Position, from, to) <= halfWidth + target.Radius);
        }

        protected bool IsWallBetween(CombatVector from, CombatVector to) => _field.HeightAt(to) - _field.HeightAt(from) > WallRise;

        protected bool IsLedgeBetween(CombatVector from, CombatVector to) => _field.HeightAt(from) - _field.HeightAt(to) > WallRise;

        // 한 걸음씩 나아가 본다. 벽이나 턱이 사이에 있으면 파문이 건너지 못한다.
        protected bool IsConnected(CombatVector from, CombatVector to)
        {
            CombatVector delta = to - from;
            int steps = 1 + (int)(delta.Length / PushStep);
            CombatVector previous = from;
            for (int i = 1; i <= steps; i++)
            {
                CombatVector next = from + (delta * (i / (float)steps));
                if (IsWallBetween(previous, next) || IsLedgeBetween(previous, next))
                {
                    return false;
                }

                previous = next;
            }

            return true;
        }

        protected List<WeaponTarget> Reachable(List<WeaponTarget> targets, CombatVector from)
        {
            targets.RemoveAll(target => IsWalledOff(from, target.Brain.Position));
            return targets;
        }

        // 손으로 꽂거나 내려치는 자리는 벽 앞에서 멈춘다.
        protected CombatVector StopAtWall(CombatVector from, CombatVector to)
        {
            CombatVector delta = to - from;
            int steps = 1 + (int)(delta.Length / PushStep);
            CombatVector reached = from;
            for (int i = 1; i <= steps; i++)
            {
                CombatVector next = from + (delta * (i / (float)steps));
                if (IsWallBetween(reached, next))
                {
                    break;
                }

                reached = next;
            }

            return reached;
        }

        // 적을 민다. 벽 앞에서 멈췄으면 true.
        protected bool Push(WeaponTarget target, CombatVector offset)
        {
            CombatVector start = target.Brain.Position;
            CombatVector direction = offset.Normalized;
            int steps = Math.Max(1, (int)Math.Ceiling(offset.Length / PushStep));
            CombatVector reached = start;
            bool blocked = false;
            for (int i = 1; i <= steps; i++)
            {
                CombatVector next = start + (offset * (i / (float)steps));

                // 몸 반지름만큼 앞을 봐야 벽 속에 반쯤 파묻히지 않는다.
                if (IsWallBetween(reached, next + (direction * target.Radius)))
                {
                    blocked = true;
                    break;
                }

                reached = next;
            }

            target.Brain.ApplyPush(reached - start);
            if (blocked)
            {
                _field.HitWall(target);
            }

            return blocked;
        }

        protected static CombatVector Away(WeaponTarget target, CombatVector origin, CombatVector fallback)
        {
            CombatVector away = (target.Brain.Position - origin).Normalized;
            return away.Length > 0.01f ? away : fallback;
        }

        protected static CombatVector LeftOf(CombatVector direction) => new(-direction.Z, direction.X);

        protected static CombatVector Rotate(CombatVector direction, float degrees)
        {
            double radians = degrees * Math.PI / 180.0;
            float cos = (float)Math.Cos(radians);
            float sin = (float)Math.Sin(radians);
            return new CombatVector((direction.X * cos) - (direction.Z * sin), (direction.X * sin) + (direction.Z * cos));
        }
    }
}
