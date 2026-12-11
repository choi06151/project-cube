using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 주무기 54종의 고유 공격 계산(docs/design/군계별-주무기-개편안.md). 근접은 <c>WeaponArts.Melee.cs</c>, 투척은 <c>WeaponArts.Shots.cs</c>.
    /// 엔진 타입 없이 <see cref="IWeaponField"/> 만 보고, 남긴 구역은 <see cref="Zones"/> 로 화면에 알린다.
    /// </summary>
    public sealed partial class WeaponArts
    {
        // PROVISIONAL(확정 아님): 아래 시간·거리·비율은 모두 시험값이다.
        private const float PlantedSeconds = 8f;
        private const float LureRadiusOfPlanted = 5f;
        private const float SlowRefreshSeconds = 0.4f;
        private const float ThreadGatherHalfGap = 0.5f;
        private const float ShortStaggerSeconds = 0.6f;

        // 한 걸음 사이에 땅이 이만큼 솟으면 벽, 꺼지면 턱이다.
        private const float WallRise = 0.75f;
        private const float PushStep = 0.2f;

        private readonly IWeaponField _field;
        private readonly List<WeaponZone> _zones = new();
        private readonly List<(float Time, Action Run)> _pending = new();
        private readonly Dictionary<PlayerProjectile, WeaponZone> _followers = new();
        private float _time;

        public WeaponArts(IWeaponField field)
        {
            _field = field ?? throw new ArgumentNullException(nameof(field));
        }

        /// <summary>지금 땅·적에게 남아 있는 것. 화면이 읽어 그린다.</summary>
        public IReadOnlyList<WeaponZone> Zones => _zones;

        /// <summary>무기 자체가 뚫고 지나가는 적 수.</summary>
        public static int InnatePierces(Weapon weapon)
        {
            return weapon.EffectKind switch
            {
                WeaponEffectKind.LowGlide => 99,
                WeaponEffectKind.DownhillRoll => 99,
                WeaponEffectKind.SnowCore => 1,
                _ => 0,
            };
        }

        /// <summary>휘두르는 순간 적 탄을 조준한 쪽으로 되돌리는 무기인가. 나머지 근접 무기는 쳐내기만 한다.</summary>
        public static bool Reflects(Weapon weapon)
        {
            return weapon.EffectKind == WeaponEffectKind.MirrorReflect || weapon.EffectKind == WeaponEffectKind.FinSweepThrust;
        }

        /// <summary>남은 시간을 줄이고, 예약된 타격과 구역 효과를 진행한다.</summary>
        public void Tick(float deltaTime, CombatVector owner)
        {
            _time += deltaTime;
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

        /// <summary>무기가 손을 떠나 땅에 꽂혀 있는가(다음 공격이 거두기가 된다).</summary>
        public bool IsPlanted(Weapon weapon) => Planted(weapon) != null;

        /// <summary>무기를 내려놓았다. 손에 이어진 것(꽂은 무기·고랑·표식·실)은 사라지고, 이미 놓인 빛과 미끼는 남는다.</summary>
        public void Cancel(Weapon weapon)
        {
            _zones.RemoveAll(zone => zone.Weapon == weapon
                && zone.Kind != WeaponZoneKind.LightPool && zone.Kind != WeaponZoneKind.Decoy && zone.Kind != WeaponZoneKind.Puffball
                && !IsVisualOnly(zone.Kind));
        }

        /// <summary>새 판·장소 이동: 남은 것을 모두 지운다.</summary>
        public void Clear()
        {
            _zones.Clear();
            _pending.Clear();
            _followers.Clear();
        }

        private static bool IsVisualOnly(WeaponZoneKind kind)
        {
            return kind == WeaponZoneKind.Slash || kind == WeaponZoneKind.Ripple || kind == WeaponZoneKind.Beam || kind == WeaponZoneKind.EchoMark;
        }

        // 구역의 매 프레임 효과. false 면 시간이 남아도 사라진다.
        private bool TickZone(WeaponZone zone, CombatVector owner)
        {
            switch (zone.Kind)
            {
                case WeaponZoneKind.Anchor:
                    zone.End = owner;
                    return true;
                case WeaponZoneKind.Blizzard:
                    foreach (WeaponTarget target in Around(zone.Position, zone.Radius))
                    {
                        target.Brain.Status.ApplySlow(SlowRefreshSeconds);
                    }

                    return true;
                case WeaponZoneKind.Puffball:
                    if (Around(zone.Position, zone.Radius).Count == 0)
                    {
                        return true;
                    }

                    BurstSpores(zone.Weapon, zone.Position);
                    return false;
                case WeaponZoneKind.SporeMark:
                    if (TryFind(zone.TargetId, out WeaponTarget marked))
                    {
                        zone.Position = marked.Brain.Position;
                    }

                    return true;
                case WeaponZoneKind.Thread:
                    return TickThread(zone);
                default:
                    return true;
            }
        }

        private bool TickThread(WeaponZone thread)
        {
            if (!TryFind(thread.TargetId, out WeaponTarget first))
            {
                return false;
            }

            thread.Position = first.Brain.Position;
            thread.End = thread.Position;
            if (thread.SecondTargetId < 0)
            {
                return true;
            }

            if (!TryFind(thread.SecondTargetId, out WeaponTarget second))
            {
                return false;
            }

            thread.End = second.Brain.Position;
            CombatVector between = thread.End - thread.Position;
            if (between.Length <= thread.TautLength)
            {
                return true;
            }

            CombatVector middle = thread.Position + (between * 0.5f);
            CombatVector gap = between.Normalized * ThreadGatherHalfGap;
            AddZone(WeaponZoneKind.Beam, thread.Weapon, thread.Position, 0.1f, 0.25f).End = thread.End;
            Push(first, middle - gap - first.Brain.Position);
            Push(second, middle + gap - second.Brain.Position);
            first.Brain.Status.ApplyStagger(ShortStaggerSeconds);
            second.Brain.Status.ApplyStagger(ShortStaggerSeconds);
            return false;
        }

        private void BurstSpores(Weapon weapon, CombatVector center)
        {
            AddZone(WeaponZoneKind.Ripple, weapon, center, weapon.EffectRadius, 0.45f);
            foreach (WeaponTarget target in Around(center, weapon.EffectRadius))
            {
                target.Brain.Status.ApplySlow(weapon.EffectStrength);
            }
        }

        // ── 공용 도구 ──

        private WeaponZone AddZone(WeaponZoneKind kind, Weapon weapon, CombatVector position, float radius, float duration)
        {
            var zone = new WeaponZone(kind, weapon, position, radius, duration);
            _zones.Add(zone);
            return zone;
        }

        private WeaponZone Planted(Weapon weapon)
        {
            return _zones.Find(zone => zone.Weapon == weapon
                && (zone.Kind == WeaponZoneKind.Blizzard || zone.Kind == WeaponZoneKind.Anchor
                    || zone.Kind == WeaponZoneKind.EmberPool || zone.Kind == WeaponZoneKind.Lantern));
        }

        private WeaponZone Find(WeaponZoneKind kind) => _zones.Find(zone => zone.Kind == kind);

        private void After(float seconds, Action run) => _pending.Add((_time + seconds, run));

        private bool TryFind(int targetId, out WeaponTarget found)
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

        private List<WeaponTarget> Where(Predicate<WeaponTarget> match)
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

        private List<WeaponTarget> Around(CombatVector center, float radius)
        {
            return Where(target => (target.Brain.Position - center).Length <= radius + target.Radius);
        }

        private List<WeaponTarget> Along(CombatVector from, CombatVector to, float halfWidth)
        {
            return Where(target => CombatVector.DistanceToSegment(target.Brain.Position, from, to) <= halfWidth + target.Radius);
        }

        private bool IsWallBetween(CombatVector from, CombatVector to) => _field.HeightAt(to) - _field.HeightAt(from) > WallRise;

        private bool IsLedgeBetween(CombatVector from, CombatVector to) => _field.HeightAt(from) - _field.HeightAt(to) > WallRise;

        // 한 걸음씩 나아가 본다. 벽이나 턱이 사이에 있으면 파문이 건너지 못한다.
        private bool IsConnected(CombatVector from, CombatVector to)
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

        // 적을 민다. 벽 앞에서 멈췄으면 true.
        private bool Push(WeaponTarget target, CombatVector offset)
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
            return blocked;
        }

        private static CombatVector Away(WeaponTarget target, CombatVector origin, CombatVector fallback)
        {
            CombatVector away = (target.Brain.Position - origin).Normalized;
            return away.Length > 0.01f ? away : fallback;
        }

        private static CombatVector LeftOf(CombatVector direction) => new(-direction.Z, direction.X);

        private static CombatVector Rotate(CombatVector direction, float degrees)
        {
            double radians = degrees * Math.PI / 180.0;
            float cos = (float)Math.Cos(radians);
            float sin = (float)Math.Sin(radians);
            return new CombatVector((direction.X * cos) - (direction.Z * sin), (direction.X * sin) + (direction.Z * cos));
        }

        // 한 점에서 파편을 낸다. 각도는 정면 기준이고, ignored 는 방금 맞아 다시 맞지 않을 적이다.
        private void LaunchShards(
            Weapon weapon, CombatVector origin, CombatVector forward, float range, IEnumerable<WeaponTarget> ignored, params float[] degrees)
        {
            foreach (float angle in degrees)
            {
                var shard = new PlayerProjectile(
                    weapon, origin, Rotate(forward, angle), damage: 1, isShard: true, overrideRange: range, overrideSpeed: 9f);
                if (ignored != null)
                {
                    foreach (WeaponTarget target in ignored)
                    {
                        shard.Ignore(target.Id);
                    }
                }

                _field.Launch(shard);
            }
        }
    }
}
