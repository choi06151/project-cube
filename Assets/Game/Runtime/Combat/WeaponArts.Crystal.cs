using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 수정 지대 주무기 5종(W045~W049)의 도감 공격과 진화·각성 공격(docs/design/주무기-도감-개편.md).
    /// 수정 단검의 "맞으면 양옆으로 파편"은 옛 고유 공격(SideSplit)을 그대로 쓰고 여러 자루 던지기를 더한다.
    /// 성좌의 지팡이의 광선은 날아가는 탄이 아니라 던진 순간 벽에서 꺾이며 끝까지 닿는 선이고, 누르고 있는 동안 계속 나간다.
    /// </summary>
    public sealed partial class WeaponArts
    {
        // PROVISIONAL(확정 아님): 아래 거리·시간·세기는 모두 시험값이다.
        private const float FanDegrees = 15f;
        private const float StormFanDegrees = 12f;
        private const float StormDelay = 0.3f;
        private const float DaggerStormRadius = 1.5f;
        private const float StormShardRange = 3f;
        private const int SparkEvery = 3;
        private const float SparkStaggerSeconds = 0.3f;
        private const float ConductorHalfWidth = 0.5f;
        private const float ChainRange = 4f;
        private const float PrismFanDegrees = 12f;
        private const float RainbowFanDegrees = 8f;
        private const float RisingCrystalShare = 0.7f;
        private const float RisingCrystalRadius = 0.8f;
        private const float ResonanceCrystalSeconds = 10f;
        private const float ResonanceCrystalDrawRadius = 0.45f;
        private const int ResonateEvery = 3;
        private const float ResonateDelay = 0.2f;
        private const float ResonateRadius = 1.6f;
        private const float ResonanceRippleRadius = 3.5f;
        private const int HeavenShards = 12;
        private const float HeavenBurstDelay = 0.4f;
        private const float HeavenBurstRadius = 1.2f;
        private const float BeamHalfWidth = 0.45f;
        private const float BeamSeconds = 0.4f;
        private const float BeamStep = 0.1f;
        private const float TwinBeamDegrees = 5f;
        private const int TwinBeamBends = 2;
        private const float StarGap = 1.5f;
        private const float StarDelay = 0.15f;
        private const float StarRadius = 0.8f;

        private readonly HashSet<PlayerProjectile> _fanBlades = new();
        private readonly Dictionary<PlayerProjectile, DaggerVolley> _volleys = new();
        private readonly HashSet<PlayerProjectile> _prismArrows = new();
        private readonly HashSet<PlayerProjectile> _chasers = new();

        /// <summary>좌클릭을 누르고 있는 동안 계속 쏘는 무기인가(성좌의 지팡이 광선).</summary>
        public static bool Streams(Weapon weapon) => IsBookWeapon(weapon, "W049");

        // 수정 지대 근접 무기. 처리했으면 true.
        private bool TrySwingCrystal(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            if (IsBookWeapon(weapon, "W046"))
            {
                StrikeTheFork(weapon, stage, origin, facing, damage);
                return true;
            }

            if (IsBookWeapon(weapon, "W048"))
            {
                CutResonance(weapon, stage, origin, facing, damage);
                return true;
            }

            return false;
        }

        // 번개 음차: 칠 때마다 방전하고 세 번째에 번개가 옆 적으로 번진다. 진화하면 매번 번지고,
        // 각성하면 휘두른 방향으로 번개 줄기가 화면을 가로지르고 닿은 적마다 끝없이 옮겨 붙는다.
        private void StrikeTheFork(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> struck = Slash(weapon, origin, facing, damage);
            foreach (WeaponTarget target in struck)
            {
                AddZone(WeaponZoneKind.Ripple, weapon, target.Brain.Position, 0.5f, 0.2f);
                target.Brain.Status.ApplyStagger(SparkStaggerSeconds);
            }

            bool spreads = stage != WeaponStage.Base || CountSwing(weapon, SparkEvery);
            if (spreads)
            {
                struck.ForEach(target => Fork(weapon, target, struck));
            }

            if (stage != WeaponStage.Awakened)
            {
                return;
            }

            CombatVector end = StopAtWall(origin, origin + (facing * ScreenRadius));
            AddZone(WeaponZoneKind.Beam, weapon, origin, ConductorHalfWidth, 0.4f).End = end;
            List<WeaponTarget> lit = Reachable(Along(origin, end, ConductorHalfWidth), origin);
            lit.RemoveAll(target => Contains(struck, target));
            StrikeAll(weapon, lit, damage, origin, melee: false);
            ChainWithoutEnd(weapon, lit, struck);
        }

        // 번개가 닿은 적마다 가장 가까운 새 적으로 옮겨 붙는다. 한 적은 한 번만 맞는다.
        private void ChainWithoutEnd(Weapon weapon, List<WeaponTarget> sources, List<WeaponTarget> spared)
        {
            var visited = new HashSet<int>();
            sources.ForEach(source => visited.Add(source.Id));
            spared.ForEach(source => visited.Add(source.Id));
            var front = new Queue<WeaponTarget>(sources);
            while (front.Count > 0)
            {
                WeaponTarget from = front.Dequeue();
                List<WeaponTarget> near = Around(from.Brain.Position, ChainRange);
                near.RemoveAll(target => visited.Contains(target.Id));
                if (near.Count == 0)
                {
                    continue;
                }

                SortByDistance(near, from.Brain.Position);
                WeaponTarget next = near[0];
                visited.Add(next.Id);
                AddZone(WeaponZoneKind.Beam, weapon, from.Brain.Position, 0.1f, 0.3f).End = next.Brain.Position;
                _field.Strike(weapon, next, 1, from.Brain.Position, melee: false);
                front.Enqueue(next);
                front.Enqueue(from);
            }
        }

        // 공명 대검: 벨 때마다 땅에서 수정이 솟고 세 번째에 솟은 수정이 전부 공명하며 터진다.
        // 진화하면 터질 때 파문이 지면을 타고 번지고, 각성하면 검이 열두 조각으로 흩어져 화면 안의 적에 꽂힌 뒤 함께 터진다.
        private void CutResonance(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> cut = Slash(weapon, origin, facing, damage);
            CombatVector spot = StopAtWall(origin, origin + (facing * (weapon.Range * RisingCrystalShare)));
            AddZone(WeaponZoneKind.Crystal, weapon, spot, ResonanceCrystalDrawRadius, ResonanceCrystalSeconds);
            AddZone(WeaponZoneKind.Ripple, weapon, spot, RisingCrystalRadius, 0.25f);
            List<WeaponTarget> lifted = Reachable(Around(spot, RisingCrystalRadius), spot);
            lifted.RemoveAll(target => Contains(cut, target));
            StrikeAll(weapon, lifted, 1, spot, melee: false);
            if (!CountSwing(weapon, ResonateEvery))
            {
                return;
            }

            List<WeaponZone> crystals = _zones.FindAll(zone => zone.Kind == WeaponZoneKind.Crystal && zone.Weapon == weapon);
            After(ResonateDelay, () => crystals.ForEach(crystal => Resonate(weapon, stage, crystal, damage)));
            if (stage == WeaponStage.Awakened)
            {
                ScatterTheBlade(weapon, origin, damage);
            }
        }

        private void Resonate(Weapon weapon, WeaponStage stage, WeaponZone crystal, int damage)
        {
            if (!_zones.Remove(crystal))
            {
                return;
            }

            CombatVector at = crystal.Position;
            AddZone(WeaponZoneKind.Ripple, weapon, at, ResonateRadius, 0.4f);
            List<WeaponTarget> shattered = Reachable(Around(at, ResonateRadius), at);
            StrikeAll(weapon, shattered, damage, at, melee: false);
            if (stage != WeaponStage.Base)
            {
                Ripple(weapon, at, ResonanceRippleRadius, shattered);
            }
        }

        // 열두 조각이 화면 안의 적에게 고루 나뉘어 꽂히고, 잠시 뒤 꽂힌 자리에서 함께 터진다.
        private void ScatterTheBlade(Weapon weapon, CombatVector origin, int damage)
        {
            List<WeaponTarget> prey = Around(origin, ScreenRadius);
            if (prey.Count == 0)
            {
                return;
            }

            SortByDistance(prey, origin);
            for (int i = 0; i < HeavenShards; i++)
            {
                WeaponTarget target = prey[i % prey.Count];
                AddZone(WeaponZoneKind.Beam, weapon, origin, 0.08f, 0.3f).End = target.Brain.Position;
                _field.Strike(weapon, target, 1, origin, melee: false);
            }

            After(HeavenBurstDelay, () =>
            {
                foreach (WeaponTarget target in prey)
                {
                    if (TryFind(target.Id, out WeaponTarget pierced))
                    {
                        Burst(weapon, pierced.Brain.Position, damage, HeavenBurstRadius);
                    }
                }
            });
        }

        private void Burst(Weapon weapon, CombatVector center, int damage, float radius)
        {
            AddZone(WeaponZoneKind.Ripple, weapon, center, radius, 0.35f);
            StrikeAll(weapon, Reachable(Around(center, radius), center), damage, center, melee: false);
        }

        // 이번이 every 번째 휘두르기인가. 무기마다 센다.
        private bool CountSwing(Weapon weapon, int every)
        {
            _stageSwings.TryGetValue(weapon.Id, out int swings);
            swings = (swings + 1) % every;
            _stageSwings[weapon.Id] = swings;
            return swings == 0;
        }

        // 던진 순간: 수정 단검은 여러 자루를 부채꼴로, 프리즘 활은 여러 화살을, 성좌의 지팡이는 광선을 낸다.
        private void ThrownCrystal(PlayerProjectile shot, WeaponStage stage, CombatVector owner)
        {
            Weapon weapon = shot.Weapon;
            if (IsBookWeapon(weapon, "W045") && stage != WeaponStage.Base)
            {
                ThrowDaggerFan(shot, stage);
            }
            else if (IsBookWeapon(weapon, "W047"))
            {
                LoosePrismArrows(shot, stage);
            }
            else if (IsBookWeapon(weapon, "W049"))
            {
                shot.Kill();
                FireConstellationBeam(shot, stage, owner);
            }
        }

        private void ThrowDaggerFan(PlayerProjectile shot, WeaponStage stage)
        {
            float[] degrees = stage == WeaponStage.Awakened
                ? new[] { StormFanDegrees, -StormFanDegrees, StormFanDegrees * 2f, -StormFanDegrees * 2f }
                : new[] { FanDegrees, -FanDegrees };
            DaggerVolley volley = stage == WeaponStage.Awakened ? new DaggerVolley() : null;
            Track(shot, volley);
            foreach (float angle in degrees)
            {
                var blade = new PlayerProjectile(
                    shot.Weapon, shot.Position, Rotate(shot.Direction, angle), shot.Damage,
                    isShard: true, overrideRange: shot.MaxRange, overrideSpeed: shot.Speed);
                _fanBlades.Add(blade);
                Track(blade, volley);
                _field.Launch(blade);
            }
        }

        private void Track(PlayerProjectile blade, DaggerVolley volley)
        {
            if (volley != null)
            {
                volley.Pending++;
                _volleys[blade] = volley;
            }
        }

        // 다섯 자루가 모두 꽂히면 잠시 뒤 함께 터지며 파편이 사방으로 튄다.
        private void StickDagger(PlayerProjectile blade)
        {
            if (!_volleys.TryGetValue(blade, out DaggerVolley volley))
            {
                return;
            }

            _volleys.Remove(blade);
            volley.Spots.Add(blade.Position);
            if (--volley.Pending > 0)
            {
                return;
            }

            Weapon weapon = blade.Weapon;
            int damage = blade.Damage;
            After(StormDelay, () =>
            {
                foreach (CombatVector spot in volley.Spots)
                {
                    Burst(weapon, spot, damage, DaggerStormRadius);
                    LaunchShards(weapon, spot, new CombatVector(1f, 0f), StormShardRange, null, 0f, 45f, 90f, 135f, 180f, 225f, 270f, 315f);
                }
            });
        }

        // 프리즘 활: 진화하면 세 갈래, 각성하면 일곱 빛깔 화살이 각자 벽에서 꺾이며 적을 쫓는다.
        private void LoosePrismArrows(PlayerProjectile shot, WeaponStage stage)
        {
            _prismArrows.Add(shot);
            if (stage == WeaponStage.Awakened)
            {
                _chasers.Add(shot);
            }

            float[] degrees = stage switch
            {
                WeaponStage.Evolved => new[] { PrismFanDegrees, -PrismFanDegrees },
                WeaponStage.Awakened => new[]
                {
                    RainbowFanDegrees, -RainbowFanDegrees, RainbowFanDegrees * 2f, -RainbowFanDegrees * 2f,
                    RainbowFanDegrees * 3f, -RainbowFanDegrees * 3f,
                },
                _ => Array.Empty<float>(),
            };
            foreach (float angle in degrees)
            {
                var arrow = new PlayerProjectile(
                    shot.Weapon, shot.Position, Rotate(shot.Direction, angle), shot.Damage,
                    extraBounces: shot.RemainingBounces - shot.Weapon.InnateBounces, isShard: true,
                    overrideRange: shot.MaxRange, overrideSpeed: shot.Speed);
                _prismArrows.Add(arrow);
                if (stage == WeaponStage.Awakened)
                {
                    _chasers.Add(arrow);
                }

                _field.Launch(arrow);
            }
        }

        // 프리즘 화살은 꺾인 만큼 세게 맞힌다.
        private int BendBonus(PlayerProjectile shot) => _prismArrows.Contains(shot) ? shot.BouncesUsed : 0;

        // 벽에서 꺾인 순간: 쫓는 화살은 아직 맞히지 않은 가장 가까운 적을 노린다.
        private void CrystalBounce(PlayerProjectile shot, CombatVector at)
        {
            if (!_chasers.Contains(shot))
            {
                return;
            }

            List<WeaponTarget> prey = Reachable(Where(target => !shot.HasHit(target.Id)), at);
            if (prey.Count == 0)
            {
                return;
            }

            SortByDistance(prey, at);
            shot.Turn(prey[0].Brain.Position - at);
        }

        // 맞힌 순간: 부채꼴로 던진 단검도 첫 적에서 양옆으로 갈라진다.
        private void CrystalShotHit(PlayerProjectile shot, WeaponTarget target)
        {
            if (_fanBlades.Contains(shot) && shot.HitCount == 1)
            {
                LaunchShards(shot.Weapon, target.Brain.Position, shot.Direction, shot.Weapon.EffectRadius, new[] { target }, 90f, -90f);
            }
        }

        private void EndedCrystal(PlayerProjectile shot)
        {
            StickDagger(shot);
            _fanBlades.Remove(shot);
            _prismArrows.Remove(shot);
            _chasers.Remove(shot);
        }

        // 성좌의 지팡이: 굵은 광선이 벽에서 꺾이며 끝까지 닿는다. 진화하면 두 줄이 되고 두 번 더 꺾이며,
        // 각성하면 광선이 쓸고 지나간 자리마다 별이 터진다.
        private void FireConstellationBeam(PlayerProjectile shot, WeaponStage stage, CombatVector owner)
        {
            float[] degrees = stage == WeaponStage.Base ? new[] { 0f } : new[] { TwinBeamDegrees, -TwinBeamDegrees };
            foreach (float angle in degrees)
            {
                var struck = new HashSet<int>();
                foreach ((CombatVector from, CombatVector to) in TraceBeam(owner, Rotate(shot.Direction, angle), shot.MaxRange, shot.RemainingBounces))
                {
                    AddZone(WeaponZoneKind.Beam, shot.Weapon, from, BeamHalfWidth, BeamSeconds).End = to;
                    foreach (WeaponTarget target in Along(from, to, BeamHalfWidth))
                    {
                        if (struck.Add(target.Id))
                        {
                            _field.Strike(shot.Weapon, target, shot.Damage, from, melee: false);
                        }
                    }

                    if (stage == WeaponStage.Awakened)
                    {
                        ScatterStars(shot.Weapon, from, to);
                    }
                }
            }
        }

        private void ScatterStars(Weapon weapon, CombatVector from, CombatVector to)
        {
            CombatVector path = to - from;
            for (float along = StarGap; along <= path.Length; along += StarGap)
            {
                CombatVector star = from + (path.Normalized * along);
                After(StarDelay, () => Burst(weapon, star, 1, StarRadius));
            }
        }

        // 광선이 지나는 길. 벽에 닿으면 꺾이고, 꺾을 수가 없으면 거기서 멈춘다.
        private List<(CombatVector From, CombatVector To)> TraceBeam(CombatVector origin, CombatVector direction, float length, int bends)
        {
            var segments = new List<(CombatVector, CombatVector)>();
            CombatVector start = origin;
            CombatVector at = origin;
            CombatVector heading = direction.Normalized;
            for (float left = length; left > 0f;)
            {
                CombatVector next = at + (heading * Math.Min(BeamStep, left));
                if (!IsWallBetween(at, next))
                {
                    left -= BeamStep;
                    at = next;
                    continue;
                }

                segments.Add((start, at));
                start = at;
                if (bends-- <= 0)
                {
                    return segments;
                }

                CombatVector normal = WallNormal(at, next, heading);
                float dot = (heading.X * normal.X) + (heading.Z * normal.Z);
                heading = new CombatVector(heading.X - (2f * dot * normal.X), heading.Z - (2f * dot * normal.Z)).Normalized;
            }

            segments.Add((start, at));
            return segments;
        }

        // 벽 면 방향은 축마다 따로 나아가 보고 정한다. 지형이 칸으로 이어져 벽은 거의 축을 따른다.
        private CombatVector WallNormal(CombatVector from, CombatVector to, CombatVector direction)
        {
            bool blockedX = IsWallBetween(from, new CombatVector(to.X, from.Z));
            bool blockedZ = IsWallBetween(from, new CombatVector(from.X, to.Z));
            return blockedX == blockedZ
                ? direction * -1f
                : blockedX ? new CombatVector(-Math.Sign(direction.X), 0f) : new CombatVector(0f, -Math.Sign(direction.Z));
        }

        private void ClearCrystal()
        {
            _fanBlades.Clear();
            _volleys.Clear();
            _prismArrows.Clear();
            _chasers.Clear();
        }

        // 각성한 수정 단검 한 번 던지기의 다섯 자루. 다 꽂혀야 터진다.
        private sealed class DaggerVolley
        {
            public int Pending { get; set; }

            public List<CombatVector> Spots { get; } = new();
        }
    }
}
