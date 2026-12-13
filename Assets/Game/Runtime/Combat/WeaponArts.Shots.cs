using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>던지거나 쏜 주무기가 날아가고, 맞고, 멈출 때의 고유 동작.</summary>
    public sealed partial class WeaponArts
    {
        // PROVISIONAL(확정 아님)
        private const float ImpaleRootSeconds = 2f;
        private const float SlopeCost = 2f;
        private const float MaxDownhillRefund = 0.6f;
        private const float DragReleaseDistance = 1.3f;
        private const float NetOpenPerMetre = 0.14f;
        private const float NetMaxRadius = 1.1f;
        private const float RingRootSeconds = 0.8f;
        private const float CrystalSeconds = 12f;
        private const float CrystalMinGap = 1f;
        private const float ChordInterval = 0.25f;
        private const float ChordHalfWidth = 0.4f;
        private const float ThreadSeconds = 8f;
        private const float ThreadSlack = 0.5f;
        private const float PuffballSeconds = 6f;
        private const float PuffballTouchRadius = 0.5f;

        /// <summary>투척물이 한 프레임 움직인 직후 부른다: 벽 충돌과, 날아가는 동안의 변화를 처리한다.</summary>
        public void TrackShot(PlayerProjectile shot, CombatVector from, CombatVector owner)
        {
            _owner = owner;
            if (shot.Returning)
            {
                if (TryPlantAnchor(shot, owner))
                {
                    return;
                }

                if (!shot.IsShard && _turned.Add(shot))
                {
                    StageTurn(shot, from);
                }

                DragSkewered(shot, from, owner);

                if (shot.Weapon.EffectKind == WeaponEffectKind.NetReturn)
                {
                    shot.Radius = shot.Weapon.EffectRadius;
                    DragInNet(shot, from, owner);
                }

                return;
            }

            CollideWithGround(shot, from);
            SteerForest(shot, from);
            SteerIce(shot, from);
            GrowSnowball(shot, from);
            TrackVolcano(shot);
            HoverSun(shot);
            if (shot.IsShard)
            {
                return;
            }

            switch (shot.Weapon.EffectKind)
            {
                case WeaponEffectKind.DownhillRoll:
                    // 오르막에서는 사거리를 더 쓰고 내리막에서는 덜 쓴다.
                    float step = (shot.Position - from).Length;
                    float rise = _field.HeightAt(shot.Position) - _field.HeightAt(from);
                    shot.Spend(Math.Max(-MaxDownhillRefund * step, rise * SlopeCost));
                    break;
                case WeaponEffectKind.OpeningNet:
                    shot.Radius = Math.Min(NetMaxRadius, 0.25f + (shot.Traveled * NetOpenPerMetre));
                    break;
                case WeaponEffectKind.RollingBells:
                    FollowWithSound(shot);
                    break;
            }
        }

        /// <summary>투척물이 적에 닿았다. 피해를 주고 고유 효과를 건다.</summary>
        public void ShotHit(PlayerProjectile shot, WeaponTarget target)
        {
            Weapon weapon = shot.Weapon;
            EnemyStatus status = target.Brain.Status;
            CombatVector impact = target.Brain.Position;
            _field.Strike(weapon, target, shot.Damage, shot.Position, melee: false);
            IceShotHit(shot, target);
            VolcanoShotHit(shot, target);
            LakeShotHit(shot, target);
            DesertShotHit(shot, target);
            if (shot.IsShard)
            {
                return;
            }

            StageShotHit(shot, target, impact);

            switch (weapon.EffectKind)
            {
                case WeaponEffectKind.ImpaleToWall:
                    if (Push(target, shot.Direction * weapon.EffectStrength))
                    {
                        _field.Strike(weapon, target, 1, shot.Position, melee: false);
                        status.ApplyRoot(ImpaleRootSeconds);
                    }

                    break;
                case WeaponEffectKind.DownhillRoll:
                    Push(target, shot.Direction * weapon.EffectStrength);
                    break;
                case WeaponEffectKind.GrowthRing:
                    EngraveOrDragBack(weapon, target);
                    break;
                case WeaponEffectKind.SnowCore:
                    if (shot.HitCount == 1)
                    {
                        AddZone(WeaponZoneKind.Ripple, weapon, impact, weapon.EffectRadius, 0.4f);
                        Around(impact, weapon.EffectRadius).ForEach(near => near.Brain.Status.ApplyWet(weapon.EffectStrength));
                    }

                    break;
                case WeaponEffectKind.OpeningNet:
                    status.ApplyRoot(weapon.EffectStrength);
                    break;
                case WeaponEffectKind.SideSplit:
                    if (shot.HitCount == 1)
                    {
                        LaunchShards(weapon, impact, shot.Direction, weapon.EffectRadius, new[] { target }, 90f, -90f);
                    }

                    break;
                case WeaponEffectKind.PuffballMine:
                    BurstSpores(weapon, impact);
                    break;
                case WeaponEffectKind.Thread:
                    ThreadThrough(weapon, target);
                    break;
            }
        }

        /// <summary>투척물이 멈췄다(사거리 끝·벽·적). 그 자리에 남는 것을 놓는다.</summary>
        public void ShotEnded(PlayerProjectile shot)
        {
            if (_followers.TryGetValue(shot, out WeaponZone sound))
            {
                _followers.Remove(shot);
                sound.Remaining = shot.Weapon.EffectStrength;
                sound.IsResting = true;
            }

            EndedGrassShard(shot);
            EndedSnow(shot);
            EndedIce(shot);
            EndedVolcano(shot);
            EndedDesert(shot);
            if (shot.IsShard || StageShotEnded(shot))
            {
                return;
            }

            Weapon weapon = shot.Weapon;
            switch (weapon.EffectKind)
            {
                case WeaponEffectKind.WetSplash:
                    AddZone(WeaponZoneKind.Ripple, weapon, shot.Position, weapon.EffectRadius, 0.4f);
                    Around(shot.Position, weapon.EffectRadius).ForEach(near => near.Brain.Status.ApplyWet(weapon.EffectStrength));
                    break;
                case WeaponEffectKind.PeckingBolt:
                    if (shot.HitCount == 0)
                    {
                        AddZone(WeaponZoneKind.Decoy, weapon, shot.Position, 0.3f, weapon.EffectStrength).LureRadius = weapon.EffectRadius;
                    }

                    break;
                case WeaponEffectKind.LanternLure:
                    AddZone(WeaponZoneKind.Lantern, weapon, shot.Position, weapon.EffectRadius, PlantedSeconds).LureRadius = LureRadiusOfPlanted;
                    break;
                case WeaponEffectKind.LanternSeed:
                    AddZone(WeaponZoneKind.LightPool, weapon, shot.Position, weapon.EffectRadius, weapon.EffectStrength);
                    break;
                case WeaponEffectKind.PuffballMine:
                    if (shot.HitCount == 0)
                    {
                        AddZone(WeaponZoneKind.Puffball, weapon, shot.Position, PuffballTouchRadius, PuffballSeconds).LureRadius = LureRadiusOfPlanted;
                    }

                    break;
                case WeaponEffectKind.TriangleChord:
                    PlantCrystal(weapon, shot.Position, shot.Damage);
                    break;
            }
        }

        private void CollideWithGround(PlayerProjectile shot, CombatVector from)
        {
            CombatVector to = shot.Position;
            if (!IsWallBetween(from, to))
            {
                if (shot.Weapon.EffectKind == WeaponEffectKind.LowGlide && IsLedgeBetween(from, to))
                {
                    shot.HitWall(from, default);
                    shot.Kill();
                }

                return;
            }

            // 벽 면 방향은 축마다 따로 나아가 보고 정한다. 지형이 칸으로 이어져 벽은 거의 축을 따른다.
            CombatVector direction = shot.Direction;
            bool blockedX = IsWallBetween(from, new CombatVector(to.X, from.Z));
            bool blockedZ = IsWallBetween(from, new CombatVector(from.X, to.Z));
            CombatVector normal = blockedX == blockedZ
                ? direction * -1f
                : blockedX ? new CombatVector(-Math.Sign(direction.X), 0f) : new CombatVector(0f, -Math.Sign(direction.Z));
            bool bounced = shot.HitWall(from, normal);
            if (bounced && shot.BouncesUsed == 1 && shot.Weapon.EffectKind == WeaponEffectKind.WallBurst && !shot.IsShard)
            {
                LaunchShards(shot.Weapon, from, shot.Direction, 3f, null, 0f, 40f, -40f);
            }

            if (bounced && !shot.IsShard)
            {
                StageBounce(shot, from);
            }
        }

        private void DragInNet(PlayerProjectile shot, CombatVector from, CombatVector owner)
        {
            CombatVector step = shot.Position - from;
            foreach (WeaponTarget target in Around(from, shot.Radius))
            {
                if ((target.Brain.Position - owner).Length > DragReleaseDistance)
                {
                    Push(target, step);
                }
            }
        }

        private void FollowWithSound(PlayerProjectile shot)
        {
            if (!_followers.TryGetValue(shot, out WeaponZone sound))
            {
                sound = AddZone(WeaponZoneKind.Decoy, shot.Weapon, shot.Position, 0.3f, PlantedSeconds);
                sound.LureRadius = shot.Weapon.EffectRadius;
                _followers.Add(shot, sound);
            }

            sound.Position = shot.Position;
        }

        private void EngraveOrDragBack(Weapon weapon, WeaponTarget target)
        {
            CombatVector position = target.Brain.Position;
            WeaponZone ring = Find(WeaponZoneKind.GrowthRing);
            _zones.Remove(ring);
            if (ring != null && ring.TargetId == target.Id && (position - ring.Position).Length > ring.Radius)
            {
                AddZone(WeaponZoneKind.Beam, weapon, position, 0.15f, 0.3f).End = ring.Position;
                Push(target, ring.Position - position);
                target.Brain.Status.ApplyRoot(RingRootSeconds);
                return;
            }

            AddZone(WeaponZoneKind.GrowthRing, weapon, position, weapon.EffectRadius, weapon.EffectStrength).TargetId = target.Id;
        }

        private void ThreadThrough(Weapon weapon, WeaponTarget target)
        {
            WeaponZone thread = _zones.Find(zone => zone.Kind == WeaponZoneKind.Thread && zone.SecondTargetId < 0);
            if (thread == null || !TryFind(thread.TargetId, out WeaponTarget first) || first.Id == target.Id)
            {
                _zones.Remove(thread);
                AddZone(WeaponZoneKind.Thread, weapon, target.Brain.Position, 0.1f, ThreadSeconds).TargetId = target.Id;
                return;
            }

            thread.SecondTargetId = target.Id;
            thread.End = target.Brain.Position;
            thread.Remaining = ThreadSeconds;

            // 꿰는 순간 이미 멀리 있던 둘도 조금 더 벌어져야 팽팽해진다.
            thread.TautLength = Math.Max(weapon.EffectStrength, (first.Brain.Position - target.Brain.Position).Length + ThreadSlack);
        }

        private void PlantCrystal(Weapon weapon, CombatVector position, int damage)
        {
            _zones.RemoveAll(zone => zone.Kind == WeaponZoneKind.Crystal && (zone.Position - position).Length < CrystalMinGap);
            AddZone(WeaponZoneKind.Crystal, weapon, position, 0.3f, CrystalSeconds);
            List<WeaponZone> crystals = _zones.FindAll(zone => zone.Kind == WeaponZoneKind.Crystal);
            if (crystals.Count < 3)
            {
                return;
            }

            crystals.ForEach(crystal => _zones.Remove(crystal));
            for (int i = 0; i < 3; i++)
            {
                CombatVector from = crystals[i].Position;
                CombatVector to = crystals[(i + 1) % 3].Position;
                After(ChordInterval * (i + 1), () =>
                {
                    AddZone(WeaponZoneKind.Beam, weapon, from, ChordHalfWidth, 0.3f).End = to;
                    List<WeaponTarget> onEdge = Along(from, to, ChordHalfWidth);
                    StrikeAll(weapon, onEdge, damage, from, melee: false);
                    onEdge.ForEach(target => target.Brain.Status.ApplyStagger(weapon.EffectStrength));
                });
            }
        }
    }
}
