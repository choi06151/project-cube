using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 주무기 54종의 고유 공격 계산(docs/design/군계별-주무기-개편안.md). 근접은 <c>WeaponArts.Melee.cs</c>, 투척은 <c>WeaponArts.Shots.cs</c>.
    /// 엔진 타입 없이 <see cref="IWeaponField"/> 만 보고, 남긴 구역은 <see cref="Zones"/> 로 화면에 알린다.
    /// </summary>
    public sealed partial class WeaponArts : FieldArts
    {
        // PROVISIONAL(확정 아님): 아래 시간·거리·비율은 모두 시험값이다.
        private const float PlantedSeconds = 8f;
        private const float LureRadiusOfPlanted = 5f;
        private const float SlowRefreshSeconds = 0.4f;
        private const float ThreadGatherHalfGap = 0.5f;
        private const float ShortStaggerSeconds = 0.6f;

        private readonly Dictionary<PlayerProjectile, WeaponZone> _followers = new();

        public WeaponArts(IWeaponField field)
            : base(field)
        {
        }

        /// <summary>무기 자체가 뚫고 지나가는 적 수.</summary>
        public static int InnatePierces(Weapon weapon)
        {
            if (IsBookWeapon(weapon, "W043"))
            {
                // 모래 병사는 길 위의 적을 모두 밀고 지나간다.
                return RollingPierces;
            }

            int forest = ForestPierces(weapon);
            if (forest >= 0)
            {
                return forest;
            }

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

        /// <summary>무기가 손을 떠나 땅에 꽂혀 있는가(다음 공격이 거두기가 된다).</summary>
        public bool IsPlanted(Weapon weapon) => Planted(weapon) != null;

        /// <summary>무기를 내려놓았다. 손에 이어진 것(꽂은 무기·고랑·표식·실)은 사라지고, 이미 놓인 빛과 미끼는 남는다.</summary>
        public void Cancel(Weapon weapon)
        {
            _zones.RemoveAll(zone => zone.Weapon == weapon
                && zone.Kind != WeaponZoneKind.LightPool && zone.Kind != WeaponZoneKind.Decoy && zone.Kind != WeaponZoneKind.Puffball
                && zone.Kind != WeaponZoneKind.LavaPool && zone.Kind != WeaponZoneKind.SandSoldier
                && zone.Kind != WeaponZoneKind.SporeCloud && zone.Kind != WeaponZoneKind.Mushroom && zone.Kind != WeaponZoneKind.DeathMark
                && !IsVisualOnly(zone.Kind));
        }

        /// <inheritdoc/>
        public override void Clear()
        {
            base.Clear();
            _followers.Clear();
            _stageSwings.Clear();
            _turned.Clear();
            _chill.Clear();
            _bannerStages.Clear();
            _skewered.Clear();
            _trailFrom.Clear();
            _blasts.Clear();
            _fireballs.Clear();
            _fireTrails.Clear();
            _anchorStages.Clear();
            _stingers.Clear();
            _risenSuns.Clear();
            _soldierCooldowns.Clear();
            _soldierStages.Clear();
            _stoppedCuts.Clear();
            ClearCrystal();
            ClearMushroom();
        }

        private static bool IsVisualOnly(WeaponZoneKind kind)
        {
            return kind == WeaponZoneKind.Slash || kind == WeaponZoneKind.Ripple || kind == WeaponZoneKind.Beam || kind == WeaponZoneKind.EchoMark;
        }

        // 구역의 매 프레임 효과. false 면 시간이 남아도 사라진다.
        protected override bool TickZone(WeaponZone zone, CombatVector owner)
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
                case WeaponZoneKind.HuntMark:
                    if (!TryFind(zone.TargetId, out WeaponTarget hunted))
                    {
                        return false;
                    }

                    zone.Position = hunted.Brain.Position;
                    return true;
                case WeaponZoneKind.SporeMark:
                    if (TryFind(zone.TargetId, out WeaponTarget marked))
                    {
                        zone.Position = marked.Brain.Position;
                    }

                    return true;
                case WeaponZoneKind.Thread:
                    return TickThread(zone);
                case WeaponZoneKind.IceTrail:
                    Around(zone.Position, zone.Radius).ForEach(target => target.Brain.Status.ApplySlow(SlowRefreshSeconds));
                    return true;
                case WeaponZoneKind.Whirlpool:
                    Swirl(zone.Position, zone.Radius);
                    return true;
                case WeaponZoneKind.SeaAnchor:
                    return TickSeaAnchor(zone, owner);
                case WeaponZoneKind.SandSoldier:
                    return TickSandSoldier(zone);
                case WeaponZoneKind.SporeCloud:
                    TickSporeCloud(zone);
                    return true;
                case WeaponZoneKind.DeathMark:
                    return TickDeathMark(zone);
                case WeaponZoneKind.LavaPool:
                    Around(zone.Position, zone.Radius).ForEach(target => target.Brain.Status.ApplyBurn(LavaBurnSeconds));
                    return true;
                case WeaponZoneKind.Pool:
                    TickPuddle(zone);
                    return true;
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

        private WeaponZone Planted(Weapon weapon)
        {
            // 폭풍의 창이 지나간 길에 남긴 눈보라는 꽂아 둔 것이 아니다(근접 무기만 꽂는다).
            return _zones.Find(zone => zone.Weapon == weapon
                && ((zone.Kind == WeaponZoneKind.Blizzard && weapon.AttackKind == WeaponAttackKind.Melee) || zone.Kind == WeaponZoneKind.Anchor
                    || zone.Kind == WeaponZoneKind.EmberPool || zone.Kind == WeaponZoneKind.Lantern
                    || zone.Kind == WeaponZoneKind.SeaAnchor));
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
